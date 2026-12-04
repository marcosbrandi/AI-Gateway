using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Catalog;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class ExternalCatalogQueueWorkerTests
{
    [Fact]
    public async Task ProcessPendingAsync_WhenNoRunIsPending_ReleasesLeaseWithoutFetching()
    {
        var lease = CreateLease();
        var leaseStore = new FakeLeaseStore(lease);
        var runStore = new FakeRunStore(null);
        var fetcher = new FakeFetcher();
        var synchronization = new FakeSynchronizationService(leaseStore);
        var worker = CreateWorker(fetcher, leaseStore, runStore, synchronization);

        var processed = await worker.ProcessPendingAsync(CancellationToken.None);

        Assert.Equal(0, processed);
        Assert.Equal(0, fetcher.FetchCount);
        Assert.Equal(0, synchronization.ClaimedExecutionCount);
        Assert.Equal(0, runStore.StartCount);
        Assert.Equal(1, runStore.RecoveryCount);
        Assert.Equal(TimeSpan.FromMinutes(15), runStore.LastRecoveryMinimumAge);
        Assert.Equal(0, leaseStore.AcquireCount);
        Assert.Equal(0, leaseStore.ReleaseCount);
        Assert.Equal(1, runStore.HasPendingCheckCount);
    }

    [Fact]
    public async Task ProcessPendingAsync_WhenRunIsClaimed_UsesClaimedExecutionWithoutStartingAnotherRun()
    {
        var lease = CreateLease();
        var leaseStore = new FakeLeaseStore(lease);
        var runId = Guid.NewGuid();
        var runStore = new FakeRunStore(runId);
        var fetcher = new FakeFetcher();
        var synchronization = new FakeSynchronizationService(leaseStore);
        var worker = CreateWorker(fetcher, leaseStore, runStore, synchronization);

        var processed = await worker.ProcessPendingAsync(CancellationToken.None);

        Assert.Equal(1, processed);
        Assert.Equal(1, fetcher.FetchCount);
        Assert.Equal(1, synchronization.ClaimedExecutionCount);
        Assert.Equal(runId, synchronization.LastClaimedRunId);
        Assert.Equal(0, synchronization.StartCount);
        Assert.Equal(0, runStore.StartCount);
        Assert.Equal(1, runStore.RecoveryCount);
        Assert.Equal(TimeSpan.FromMinutes(15), runStore.LastRecoveryMinimumAge);
        Assert.Equal(1, leaseStore.AcquireCount);
        Assert.Equal(1, leaseStore.ReleaseCount);
        Assert.Equal(1, runStore.HasPendingCheckCount);
    }

    [Fact]
    public async Task ProcessPendingAsync_WhenLeaseRenewalIsRejected_CancelsClaimedExecution()
    {
        var lease = CreateLease();
        var leaseStore = new FakeLeaseStore(lease, renewalsSucceed: false);
        var runStore = new FakeRunStore(Guid.NewGuid());
        var fetcher = new FakeFetcher(waitForCancellation: true);
        var synchronization = new FakeSynchronizationService(leaseStore);
        var worker = CreateWorker(
            fetcher,
            leaseStore,
            runStore,
            synchronization,
            leaseDuration: TimeSpan.FromMinutes(1),
            renewalInterval: TimeSpan.FromMilliseconds(10),
            recoveryMinimumAge: TimeSpan.FromMinutes(2));

        var processed = await worker.ProcessPendingAsync(CancellationToken.None);

        Assert.Equal(1, processed);
        Assert.True(leaseStore.RenewalCount >= 1);
        Assert.True(synchronization.ExecutionCancelled);
        Assert.Equal(1, leaseStore.ReleaseCount);
    }

    private static ExternalCatalogQueueWorker CreateWorker(
        FakeFetcher fetcher,
        FakeLeaseStore leaseStore,
        FakeRunStore runStore,
        FakeSynchronizationService synchronization,
        TimeSpan? leaseDuration = null,
        TimeSpan? renewalInterval = null,
        TimeSpan? recoveryMinimumAge = null) =>
        new(
            [fetcher],
            leaseStore,
            runStore,
            synchronization,
            Options.Create(new ExternalCatalogQueueWorkerOptions
            {
                PollInterval = TimeSpan.FromSeconds(10),
                LeaseDuration = leaseDuration ?? TimeSpan.FromMinutes(10),
                LeaseRenewalInterval = renewalInterval ?? TimeSpan.FromMinutes(2),
                RecoveryMinimumAge = recoveryMinimumAge ?? TimeSpan.FromMinutes(15)
            }),
            NullLogger<ExternalCatalogQueueWorker>.Instance);

    private static ExternalCatalogLease CreateLease() =>
        new("models.dev", "test-worker", 7, DateTimeOffset.UtcNow.AddMinutes(10));

    private sealed class FakeFetcher(bool waitForCancellation = false) : IExternalCatalogSourceFetcher
    {
        public string SourceId => "models.dev";
        public int FetchCount { get; private set; }

        public async Task<ExternalCatalogSourceDocument> FetchAsync(CancellationToken cancellationToken)
        {
            FetchCount++;
            if (waitForCancellation)
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

            return new ExternalCatalogSourceDocument(
                ReadOnlyMemory<byte>.Empty,
                ReadOnlyMemory<byte>.Empty);
        }
    }

    private sealed class FakeLeaseStore(
        ExternalCatalogLease lease,
        bool renewalsSucceed = true) : IExternalCatalogLeaseStore
    {
        public int AcquireCount { get; private set; }
        public int ReleaseCount { get; private set; }
        public int RenewalCount { get; private set; }

        public Task<ExternalCatalogLease?> TryAcquireAsync(
            string sourceId,
            string ownerId,
            TimeSpan duration,
            CancellationToken cancellationToken)
        {
            AcquireCount++;
            return Task.FromResult<ExternalCatalogLease?>(lease with { SourceId = sourceId, OwnerId = ownerId });
        }

        public Task<bool> TryRenewAsync(
            ExternalCatalogLease currentLease,
            TimeSpan duration,
            CancellationToken cancellationToken)
        {
            RenewalCount++;
            return Task.FromResult(renewalsSucceed);
        }

        public Task<bool> TryReleaseAsync(
            ExternalCatalogLease currentLease,
            CancellationToken cancellationToken)
        {
            ReleaseCount++;
            return Task.FromResult(true);
        }
    }

    private sealed class FakeRunStore(Guid? claimedRunId) : IExternalCatalogSyncRunStore
    {
        public int StartCount { get; private set; }
        public int RecoveryCount { get; private set; }
        public int HasPendingCheckCount { get; private set; }
        public TimeSpan? LastRecoveryMinimumAge { get; private set; }

        public Task<Guid?> EnqueueAsync(string sourceId, CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(null);

        public Task<bool> HasPendingAsync(string sourceId, CancellationToken cancellationToken)
        {
            HasPendingCheckCount++;
            return Task.FromResult(claimedRunId is not null);
        }

        public Task<Guid?> TryClaimPendingAsync(
            ExternalCatalogLease lease,
            CancellationToken cancellationToken) =>
            Task.FromResult(claimedRunId);

        public Task<Guid?> TryStartAsync(
            ExternalCatalogLease lease,
            CancellationToken cancellationToken)
        {
            StartCount++;
            return Task.FromResult<Guid?>(Guid.NewGuid());
        }

        public Task<bool> TryCompleteAsync(
            ExternalCatalogLease lease,
            Guid runId,
            ExternalCatalogRunOutcome outcome,
            string? sourceSha256,
            int providerCount,
            int independentModelCount,
            int providerModelCount,
            int retryCount,
            string? failureCode,
            string? failureMessage,
            CancellationToken cancellationToken) =>
            Task.FromResult(true);

        public Task<int> RecoverInterruptedAsync(
            TimeSpan minimumAge,
            CancellationToken cancellationToken)
        {
            RecoveryCount++;
            LastRecoveryMinimumAge = minimumAge;
            return Task.FromResult(0);
        }
    }

    private sealed class FakeSynchronizationService(FakeLeaseStore leaseStore)
        : IExternalCatalogSynchronizationService
    {
        public int ClaimedExecutionCount { get; private set; }
        public int StartCount { get; private set; }
        public Guid? LastClaimedRunId { get; private set; }
        public bool ExecutionCancelled { get; private set; }

        public Task<ExternalCatalogSynchronizationResult> SynchronizeAsync(
            string sourceId,
            string ownerId,
            Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
            CancellationToken cancellationToken)
        {
            StartCount++;
            throw new InvalidOperationException("Queued work must not start a second run.");
        }

        public async Task<ExternalCatalogSynchronizationResult> SynchronizeClaimedAsync(
            ExternalCatalogLease lease,
            Guid runId,
            Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
            CancellationToken cancellationToken)
        {
            ClaimedExecutionCount++;
            LastClaimedRunId = runId;
            try
            {
                await loadSourceAsync(cancellationToken);
                return new ExternalCatalogSynchronizationResult(
                    ExternalCatalogSynchronizationStatus.Succeeded,
                    runId);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                ExecutionCancelled = true;
                return new ExternalCatalogSynchronizationResult(
                    ExternalCatalogSynchronizationStatus.Cancelled,
                    runId);
            }
            finally
            {
                await leaseStore.TryReleaseAsync(lease, CancellationToken.None);
            }
        }
    }
}
