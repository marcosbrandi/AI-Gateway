namespace AiGateway.Application.Catalog;

/// <summary>Durable lifecycle operations for external-catalog synchronization runs.</summary>
public interface IExternalCatalogSyncRunStore
{
    Task<Guid?> TryEnqueueAsync(string sourceId, CancellationToken cancellationToken);

    Task<ExternalCatalogClaimedRun?> TryClaimNextAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken);
    Task<Guid?> TryStartAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken);

    Task<bool> TryCompleteAsync(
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
        CancellationToken cancellationToken);

    Task<int> RecoverInterruptedAsync(
        TimeSpan minimumAge,
        CancellationToken cancellationToken);
}

public enum ExternalCatalogRunOutcome
{
    Succeeded,
    Failed,
    Cancelled
}

public sealed record ExternalCatalogClaimedRun(
    Guid RunId,
    string SourceId,
    long FencingToken,
    DateTimeOffset StartedAtUtc,
    Guid? PreservedSnapshotId);
