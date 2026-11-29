using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>Read-only paginated view over durable external-catalog run history.</summary>
public sealed class PostgresExternalCatalogSyncRunReader(
    IDbContextFactory<AiGatewayDbContext> contextFactory) : IExternalCatalogSyncRunReader
{
    public async Task<ExternalCatalogSyncRunPage> ListAsync(
        string? sourceId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize));
        if ((long)(page - 1) * pageSize > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(page), "The requested page offset exceeds the supported range.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.ExternalCatalogSyncRuns.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(sourceId))
            query = query.Where(run => run.SourceId == sourceId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(run => run.QueuedAtUtc)
            .ThenByDescending(run => run.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(run => new ExternalCatalogSyncRunSummary(
                run.Id,
                run.SourceId,
                run.Status.ToString(),
                run.FencingToken,
                run.QueuedAtUtc,
                run.StartedAtUtc,
                run.CompletedAtUtc,
                run.PublishedSnapshotId,
                run.ProviderCount,
                run.IndependentModelCount,
                run.ProviderModelCount,
                run.RetryCount,
                run.FailureCode))
            .ToListAsync(cancellationToken);

        return new ExternalCatalogSyncRunPage(items, page, pageSize, totalCount);
    }

    public async Task<ExternalCatalogSyncRunDetails?> GetAsync(
        Guid runId,
        CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.ExternalCatalogSyncRuns
            .AsNoTracking()
            .Where(run => run.Id == runId)
            .Select(run => new ExternalCatalogSyncRunDetails(
                run.Id,
                run.SourceId,
                run.Status.ToString(),
                run.FencingToken,
                run.QueuedAtUtc,
                run.StartedAtUtc,
                run.CompletedAtUtc,
                run.SourceSha256,
                run.PublishedSnapshotId,
                run.PreservedSnapshotId,
                run.ProviderCount,
                run.IndependentModelCount,
                run.ProviderModelCount,
                run.RetryCount,
                run.FailureCode,
                run.FailureMessage))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
