namespace AiGateway.Application.Catalog;

/// <summary>
/// Persists a fully validated source snapshot and atomically publishes it as the
/// source's active snapshot. Staging and publication are separate fenced operations.
/// </summary>
public interface IExternalCatalogSnapshotStore
{
    Task<Guid?> TryStageAsync(
        ExternalCatalogLease lease,
        Guid runId,
        ExternalCatalogSnapshotImport snapshot,
        CancellationToken cancellationToken);

    Task<bool> TryPublishAsync(
        ExternalCatalogLease lease,
        Guid runId,
        Guid snapshotId,
        CancellationToken cancellationToken);
}

/// <summary>Validated source provenance and allowlisted catalog projection to stage.</summary>
public sealed record ExternalCatalogSnapshotImport(
    string ManifestVersion,
    string SourceContractVersion,
    DateTimeOffset SourceRetrievedAtUtc,
    string SourceSha256,
    string PayloadSha256,
    string? ValidationSummaryJson,
    IReadOnlyCollection<ExternalCatalogProviderImport> Providers,
    IReadOnlyCollection<ExternalCatalogIndependentModelImport> IndependentModels,
    IReadOnlyCollection<ExternalCatalogProviderModelImport> ProviderModels);

public sealed record ExternalCatalogProviderImport(
    string ExternalProviderId,
    string? Name,
    string? MetadataJson = null);

public sealed record ExternalCatalogIndependentModelImport(
    string ExternalModelId,
    string? Name,
    string? MetadataJson = null);

public sealed record ExternalCatalogProviderModelImport(
    string ExternalProviderId,
    string ExternalModelId,
    string? CanonicalModelId,
    string? MetadataJson = null);
