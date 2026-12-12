using AiGateway.Application.Quota;
using AiGateway.Domain.Quota;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Quota;

public sealed class PostgresQuotaTracker(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IQuotaTracker
{
    private const int MaximumHistoryScan = 5_000;

    public async Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
        string providerId,
        string? modelId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
            return Array.Empty<QuotaObservation>();

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = db.QuotaObservations
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.ProviderId == providerId);

        if (modelId is not null)
            query = query.Where(x => x.ModelId == modelId);

        var observations = await query
            .OrderByDescending(x => x.ObservedAt)
            // Bounded scan: callers only need the latest observation per
            // scope/unit, so an ever-growing history must not be loaded
            // whole on every routing decision.
            .Take(MaximumHistoryScan)
            .ToArrayAsync(cancellationToken);

        // History remains persisted; callers receive the latest observation
        // for each quota scope/unit pair because this query is model-specific.
        return observations
            .GroupBy(x => new { x.Scope, x.Unit })
            .Select(group => group.First())
            .ToArray();
    }

    public async Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
        string providerId,
        IReadOnlyCollection<string> modelIds,
        Guid userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(modelIds);
        if (userId == Guid.Empty || modelIds.Count == 0)
            return Array.Empty<QuotaObservation>();

        var requestedModelIds = modelIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (requestedModelIds.Length == 0)
            return Array.Empty<QuotaObservation>();

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var observations = await db.QuotaObservations
            .AsNoTracking()
            .Where(x => x.UserId == userId &&
                        x.ProviderId == providerId &&
                        x.ModelId != null &&
                        requestedModelIds.Contains(x.ModelId))
            .OrderByDescending(x => x.ObservedAt)
            // Bounded scan: callers only need the latest observation per
            // scope/unit, so an ever-growing history must not be loaded
            // whole on every routing decision.
            .Take(MaximumHistoryScan)
            .ToArrayAsync(cancellationToken);

        // ModelId is part of the grouping key: one model's exhausted quota
        // must never hide or overwrite another model's quota state.
        return observations
            .GroupBy(x => new { x.ModelId, x.Scope, x.Unit })
            .Select(group => group.First())
            .ToArray();
    }

    public async Task RecordAsync(
        QuotaObservation observation,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        db.QuotaObservations.Add(observation);
        await db.SaveChangesAsync(cancellationToken);
    }
}
