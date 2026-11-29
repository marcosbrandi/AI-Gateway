using AiGateway.Application.Quota;
using AiGateway.Domain.Quota;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Quota;

public sealed class PostgresQuotaTracker(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IQuotaTracker
{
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
            .ToArrayAsync(cancellationToken);

        // History remains persisted; callers receive the latest observation
        // for each quota scope/unit pair because that is the operational state.
        return observations
            .GroupBy(x => new { x.Scope, x.Unit })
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
