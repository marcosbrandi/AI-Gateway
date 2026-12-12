namespace AiGateway.Application.Catalog;

/// <summary>Read-only administrative queries for durable external-catalog runs.</summary>
public interface IExternalCatalogSyncRunReader
{
    Task<ExternalCatalogSyncRunPage> ListAsync(
        string? sourceId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<ExternalCatalogSyncRunDetails?> GetAsync(
        Guid runId,
        CancellationToken cancellationToken);
}

public sealed record ExternalCatalogSyncRunSummary(
    Guid Id,
    string SourceId,
    string Status,
    long FencingToken,
    DateTimeOffset QueuedAtUtc,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    Guid? PublishedSnapshotId,
    int ProviderCount,
    int IndependentModelCount,
    int ProviderModelCount,
    int RetryCount,
    string? FailureCode);

public sealed record ExternalCatalogSyncRunDetails(
    Guid Id,
    string SourceId,
    string Status,
    long FencingToken,
    DateTimeOffset QueuedAtUtc,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    string? SourceSha256,
    Guid? PublishedSnapshotId,
    Guid? PreservedSnapshotId,
    int ProviderCount,
    int IndependentModelCount,
    int ProviderModelCount,
    int RetryCount,
    string? FailureCode,
    string? FailureMessage);

public sealed record ExternalCatalogSyncRunPage(
    IReadOnlyList<ExternalCatalogSyncRunSummary> Items,
    int Page,
    int PageSize,
    int TotalCount);
