namespace AiGateway.Application.Catalog;

/// <summary>
/// Read-only view of external source status and the snapshot currently published
/// for it. Intended for bootstrap decisions and administrative status queries.
/// </summary>
public interface IExternalCatalogSourceStateReader
{
    Task<ExternalCatalogSourceState?> GetAsync(
        string sourceId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ExternalCatalogSourceState>> ListAsync(
        CancellationToken cancellationToken);
}

public sealed record ExternalCatalogSourceState(
    string SourceId,
    bool Enabled,
    Guid? ActiveSnapshotId,
    DateTimeOffset? ActiveSnapshotRetrievedAtUtc,
    DateTimeOffset? ActiveSnapshotImportedAtUtc,
    int? ActiveProviderCount,
    int? ActiveIndependentModelCount,
    int? ActiveProviderModelCount,
    DateTimeOffset? LastAttemptAtUtc,
    DateTimeOffset? LastSuccessAtUtc,
    string? LastError,
    Guid? LatestRunId,
    string? LatestRunStatus,
    DateTimeOffset? LatestRunStartedAtUtc,
    DateTimeOffset? LatestRunCompletedAtUtc,
    Guid? LatestRunPreservedSnapshotId,
    Guid? LatestRunPublishedSnapshotId,
    string? LatestRunFailureCode,
    string? LatestRunFailureMessage);
