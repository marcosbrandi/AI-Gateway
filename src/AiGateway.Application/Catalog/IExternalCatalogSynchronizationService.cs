namespace AiGateway.Application.Catalog;

/// <summary>
/// Shared synchronization boundary used by online refresh and offline bootstrap.
/// The caller supplies a source-document loader; lease, run, parsing, staging and
/// atomic publication remain centralized here.
/// </summary>
public interface IExternalCatalogSynchronizationService
{
    Task<ExternalCatalogSynchronizationResult> SynchronizeAsync(
        string sourceId,
        string ownerId,
        Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
        CancellationToken cancellationToken);

    Task<ExternalCatalogSynchronizationResult> SynchronizeClaimedAsync(
        ExternalCatalogLease lease,
        Guid runId,
        Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
        CancellationToken cancellationToken);

}

public sealed record ExternalCatalogSourceDocument(
    ReadOnlyMemory<byte> Payload,
    ReadOnlyMemory<byte> Manifest,
    int RetryCount = 0);

public sealed record ExternalCatalogSynchronizationResult(
    ExternalCatalogSynchronizationStatus Status,
    Guid? RunId = null,
    Guid? SnapshotId = null,
    string? FailureCode = null,
    string? FailureMessage = null,
    int RetryCount = 0);

public enum ExternalCatalogSynchronizationStatus
{
    Succeeded,
    AlreadyRunning,
    Failed,
    Cancelled
}
