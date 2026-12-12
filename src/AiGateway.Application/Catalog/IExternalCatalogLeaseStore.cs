namespace AiGateway.Application.Catalog;

/// <summary>
/// Coordinates one source synchronization across processes using a durable,
/// source-scoped lease and fencing token.
/// </summary>
public interface IExternalCatalogLeaseStore
{
    Task<ExternalCatalogLease?> TryAcquireAsync(
        string sourceId,
        string ownerId,
        TimeSpan duration,
        CancellationToken cancellationToken);

    Task<bool> TryRenewAsync(
        ExternalCatalogLease lease,
        TimeSpan duration,
        CancellationToken cancellationToken);

    Task<bool> TryReleaseAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken);
}

/// <summary>
/// A lease capability. The fencing token must accompany every later write
/// that can publish data, so an expired executor cannot publish after takeover.
/// </summary>
public sealed record ExternalCatalogLease(
    string SourceId,
    string OwnerId,
    long FencingToken,
    DateTimeOffset ExpiresAtUtc);
