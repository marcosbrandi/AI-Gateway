using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Catalog;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Api;

public static class CatalogBootstrapCommand
{
    private const int MaximumSeedAttempts = 3;
    private static readonly TimeSpan SeedRetryDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan CompetingRunWaitLimit = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan CompetingRunPollInterval = TimeSpan.FromSeconds(2);

    public static async Task<int> RunAsync()
    {
        try
        {
            var builder = Host.CreateApplicationBuilder(Array.Empty<string>());
            builder.Services.AddPersistence(builder.Configuration);
            builder.Services.AddHttpClient<IExternalCatalogSourceFetcher, ModelsDevCatalogHttpFetcher>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("AI-Gateway");
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
                ProviderEndpointGuard.CreateHandler(
                    ProviderEndpointSecurityOptions.FromConfiguration(
                        builder.Configuration)));

            using var host = builder.Build();

            var stateReader = host.Services.GetRequiredService<IExternalCatalogSourceStateReader>();
            var seedLoader = host.Services.GetRequiredService<IExternalCatalogSourceSeedLoader>();
            var fetcher = host.Services.GetRequiredService<IExternalCatalogSourceFetcher>();
            var synchronization = host.Services.GetRequiredService<IExternalCatalogSynchronizationService>();
            var sourceId = seedLoader.SourceId;
            var state = await stateReader.GetAsync(sourceId, CancellationToken.None);

            if (state is null)
                throw new InvalidOperationException($"External catalog source '{sourceId}' is not registered. API initialization must complete first.");
            if (!state.Enabled)
                throw new InvalidOperationException($"External catalog source '{sourceId}' is disabled; bootstrap will not override that decision.");

            var ownerId = $"bootstrap-{Environment.MachineName}-{Guid.NewGuid():N}";
            if (state.ActiveSnapshotId is null)
            {
                var seedAttempt = await SynchronizeUntilNotBusyAsync(
                    stateReader, synchronization, sourceId, ownerId, seedLoader.LoadAsync,
                    retryTransientFailures: true);

                state = await stateReader.GetAsync(sourceId, CancellationToken.None);
                if (state?.ActiveSnapshotId is null)
                {
                    var result = seedAttempt.Result;
                    Console.Error.WriteLine(
                        $"External catalog offline bootstrap failed: {result.FailureCode ?? result.Status.ToString()}: {result.FailureMessage ?? "No valid snapshot was published."}");
                    return 1;
                }

                Console.WriteLine(
                    $"External catalog '{sourceId}' has active snapshot {state.ActiveSnapshotId}; attempting online refresh.");
            }
            else
            {
                Console.WriteLine(
                    $"External catalog '{sourceId}' already has active snapshot {state.ActiveSnapshotId}; packaged seed will not replace it. Attempting online refresh.");
            }

            var onlineAttempt = await SynchronizeUntilNotBusyAsync(
                stateReader, synchronization, sourceId, ownerId, fetcher.FetchAsync);
            state = await stateReader.GetAsync(sourceId, CancellationToken.None);

            if (onlineAttempt.Result.Status == ExternalCatalogSynchronizationStatus.Succeeded &&
                state?.ActiveSnapshotId is not null)
            {
                Console.WriteLine(
                    $"External catalog '{sourceId}' online refresh published snapshot {state.ActiveSnapshotId} (run {onlineAttempt.Result.RunId}).");
                return 0;
            }

            if (state?.ActiveSnapshotId is not null)
            {
                Console.Error.WriteLine(
                    $"Online refresh did not replace the last-known-good snapshot. Snapshot {state.ActiveSnapshotId} remains active. Result: {onlineAttempt.Result.FailureCode ?? onlineAttempt.Result.Status.ToString()}.");
                return 0;
            }

            Console.Error.WriteLine(
                $"External catalog online bootstrap failed: {onlineAttempt.Result.FailureCode ?? onlineAttempt.Result.Status.ToString()}: {onlineAttempt.Result.FailureMessage ?? "No valid snapshot is active."}");
            return 1;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"External catalog bootstrap failed: {exception.Message}");
            return 1;
        }
    }

    private static async Task<(ExternalCatalogSynchronizationResult Result, bool ActiveSnapshotObserved)>
        SynchronizeUntilNotBusyAsync(
            IExternalCatalogSourceStateReader stateReader,
            IExternalCatalogSynchronizationService synchronization,
            string sourceId,
            string ownerId,
            Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
            bool retryTransientFailures = false)
    {
        var deadline = DateTimeOffset.UtcNow + CompetingRunWaitLimit;
        var transientFailureAttempts = 0;
        while (true)
        {
            var result = await synchronization.SynchronizeAsync(
                sourceId, ownerId, loadSourceAsync, CancellationToken.None);

            if (result.Status == ExternalCatalogSynchronizationStatus.Failed &&
                retryTransientFailures &&
                string.Equals(result.FailureCode, "SynchronizationFailed", StringComparison.Ordinal) &&
                transientFailureAttempts < MaximumSeedAttempts - 1)
            {
                var stateAfterFailure = await stateReader.GetAsync(sourceId, CancellationToken.None);
                if (stateAfterFailure?.ActiveSnapshotId is not null)
                    return (result, true);
                if (stateAfterFailure is null || !stateAfterFailure.Enabled)
                    return (result, false);

                transientFailureAttempts++;
                await Task.Delay(
                    TimeSpan.FromTicks(SeedRetryDelay.Ticks * transientFailureAttempts),
                    CancellationToken.None);
                continue;
            }

            if (result.Status != ExternalCatalogSynchronizationStatus.AlreadyRunning)
                return (result, false);

            var state = await stateReader.GetAsync(sourceId, CancellationToken.None);
            if (state?.ActiveSnapshotId is not null)
                return (result, true);

            if (DateTimeOffset.UtcNow >= deadline)
                return (result, false);

            await Task.Delay(CompetingRunPollInterval, CancellationToken.None);
        }
    }
}
