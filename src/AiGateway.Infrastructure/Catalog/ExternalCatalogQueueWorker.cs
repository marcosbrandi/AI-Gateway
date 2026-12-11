using AiGateway.Application.Catalog;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Catalog;

/// <summary>
/// Drains durable external-catalog runs. Each source is protected by the
/// PostgreSQL lease and fencing token, so multiple API replicas may run this
/// hosted service safely.
/// </summary>
public sealed class ExternalCatalogQueueWorker(
    IEnumerable<IExternalCatalogSourceFetcher> sourceFetchers,
    IExternalCatalogLeaseStore leaseStore,
    IExternalCatalogSyncRunStore runStore,
    IExternalCatalogSynchronizationService synchronization,
    IOptions<ExternalCatalogQueueWorkerOptions> options,
    ILogger<ExternalCatalogQueueWorker> logger)
    : BackgroundService
{
    private readonly ExternalCatalogQueueWorkerOptions settings = Validate(options.Value);
    private readonly IReadOnlyList<IExternalCatalogSourceFetcher> fetchers = BuildFetcherRegistry(sourceFetchers);
    private readonly string ownerId = $"catalog-worker-{Environment.MachineName}-{Environment.ProcessId}-{Guid.NewGuid():N}";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "External catalog queue worker started. Sources={SourceCount}, PollInterval={PollInterval}, LeaseDuration={LeaseDuration}.",
            fetchers.Count,
            settings.PollInterval,
            settings.LeaseDuration);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "External catalog queue polling cycle failed.");
            }

            try
            {
                await Task.Delay(settings.PollInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        logger.LogInformation("External catalog queue worker stopped.");
    }

    /// <summary>Processes at most one queued run per registered source.</summary>
    public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken)
    {
        var recoveredCount = await runStore.RecoverInterruptedAsync(
            settings.RecoveryMinimumAge,
            cancellationToken);
        if (recoveredCount > 0)
        {
            logger.LogWarning(
                "Recovered {RecoveredCount} interrupted external catalog runs with no live lease.",
                recoveredCount);
        }

        var claimedCount = 0;
        foreach (var fetcher in fetchers)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (await ProcessSourceAsync(fetcher, cancellationToken))
                    claimedCount++;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "External catalog queue processing failed for source {SourceId}.", fetcher.SourceId);
            }
        }

        return claimedCount;
    }

    private async Task<bool> ProcessSourceAsync(
        IExternalCatalogSourceFetcher fetcher,
        CancellationToken stoppingToken)
    {
        // Do not acquire a source lease merely to discover that the durable queue
        // is empty. Bootstrap uses the same lease for direct synchronization.
        if (!await runStore.HasPendingAsync(fetcher.SourceId, stoppingToken))
            return false;

        var lease = await leaseStore.TryAcquireAsync(
            fetcher.SourceId,
            ownerId,
            settings.LeaseDuration,
            stoppingToken);
        if (lease is null)
            return false;

        var leaseTransferredToSynchronization = false;
        try
        {
            var runId = await runStore.TryClaimPendingAsync(lease, stoppingToken);
            if (runId is null)
                return false;

            using var executionCancellation = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            using var renewalCancellation = new CancellationTokenSource();
            var renewalTask = MaintainLeaseAsync(lease, executionCancellation, renewalCancellation.Token);

            try
            {
                // SynchronizeClaimedAsync owns lease release once invoked.
                leaseTransferredToSynchronization = true;
                var result = await synchronization.SynchronizeClaimedAsync(
                    lease,
                    runId.Value,
                    fetcher.FetchAsync,
                    executionCancellation.Token);

                logger.LogInformation(
                    "External catalog queued run finished. Source={SourceId}, RunId={RunId}, Status={Status}, SnapshotId={SnapshotId}, Retries={RetryCount}, FailureCode={FailureCode}.",
                    fetcher.SourceId,
                    runId,
                    result.Status,
                    result.SnapshotId,
                    result.RetryCount,
                    result.FailureCode);
            }
            finally
            {
                renewalCancellation.Cancel();
                try
                {
                    await renewalTask;
                }
                catch (OperationCanceledException)
                {
                    // Expected when the run finishes or the host is stopping.
                }
            }

            return true;
        }
        finally
        {
            if (!leaseTransferredToSynchronization)
                await ReleaseLeaseAsync(lease);
        }
    }

    private async Task MaintainLeaseAsync(
        ExternalCatalogLease lease,
        CancellationTokenSource executionCancellation,
        CancellationToken renewalCancellation)
    {
        try
        {
            while (!renewalCancellation.IsCancellationRequested)
            {
                await Task.Delay(settings.LeaseRenewalInterval, renewalCancellation);
                if (!await leaseStore.TryRenewAsync(
                        lease,
                        settings.LeaseDuration,
                        renewalCancellation))
                {
                    logger.LogWarning(
                        "External catalog lease renewal was rejected; cancelling run {SourceId} with fencing token {FencingToken}.",
                        lease.SourceId,
                        lease.FencingToken);
                    executionCancellation.Cancel();
                    return;
                }
            }
        }
        catch (OperationCanceledException) when (renewalCancellation.IsCancellationRequested)
        {
            // Normal completion or host shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "External catalog lease renewal failed; cancelling run {SourceId} with fencing token {FencingToken}.",
                lease.SourceId,
                lease.FencingToken);
            executionCancellation.Cancel();
        }
    }

    private async Task ReleaseLeaseAsync(ExternalCatalogLease lease)
    {
        try
        {
            await leaseStore.TryReleaseAsync(lease, CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Could not release unused external catalog lease for source {SourceId}; database expiry remains the fallback.",
                lease.SourceId);
        }
    }

    private static IReadOnlyList<IExternalCatalogSourceFetcher> BuildFetcherRegistry(
        IEnumerable<IExternalCatalogSourceFetcher> sourceFetchers)
    {
        ArgumentNullException.ThrowIfNull(sourceFetchers);
        var registry = new Dictionary<string, IExternalCatalogSourceFetcher>(StringComparer.Ordinal);
        foreach (var fetcher in sourceFetchers)
        {
            ArgumentNullException.ThrowIfNull(fetcher);
            if (string.IsNullOrWhiteSpace(fetcher.SourceId))
                throw new InvalidOperationException("External catalog fetcher source ID is required.");
            if (!registry.TryAdd(fetcher.SourceId, fetcher))
                throw new InvalidOperationException(
                    $"More than one external catalog fetcher is registered for source '{fetcher.SourceId}'.");
        }

        return registry.Values.ToArray();
    }

    private static ExternalCatalogQueueWorkerOptions Validate(ExternalCatalogQueueWorkerOptions value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.PollInterval <= TimeSpan.Zero || value.PollInterval > TimeSpan.FromMinutes(5))
            throw new InvalidOperationException("External catalog worker poll interval must be greater than zero and at most five minutes.");
        if (value.LeaseDuration <= TimeSpan.Zero || value.LeaseDuration > TimeSpan.FromHours(1))
            throw new InvalidOperationException("External catalog worker lease duration must be greater than zero and at most one hour.");
        if (value.LeaseRenewalInterval <= TimeSpan.Zero || value.LeaseRenewalInterval >= value.LeaseDuration / 2)
            throw new InvalidOperationException("External catalog lease renewal interval must be less than half the lease duration.");
        if (value.RecoveryMinimumAge <= value.LeaseDuration || value.RecoveryMinimumAge > TimeSpan.FromDays(7))
            throw new InvalidOperationException("External catalog recovery age must exceed the lease duration and be at most seven days.");
        return value;
    }
}

public sealed class ExternalCatalogQueueWorkerOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(10);
    public TimeSpan LeaseRenewalInterval { get; set; } = TimeSpan.FromMinutes(2);
    public TimeSpan RecoveryMinimumAge { get; set; } = TimeSpan.FromMinutes(15);
}

public static class ExternalCatalogQueueWorkerRegistration
{
    public static IServiceCollection AddExternalCatalogQueueWorker(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString("ai-gateway")))
            return services;

        services.Configure<ExternalCatalogQueueWorkerOptions>(
            configuration.GetSection("ExternalCatalog:Worker"));
        services.AddHostedService<ExternalCatalogQueueWorker>();
        return services;
    }
}
