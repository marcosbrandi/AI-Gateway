namespace AiGateway.Application.Catalog;

/// <summary>
/// Read-only view of one external source and the snapshot currently published
/// for it. This is intended for bootstrap decisions and operational status queries.
/// </summary>
public interface IExternalCatalogSourceStateReader
{
    Task<ExternalCatalogSourceState?> GetAsync(
        string sourceId,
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
