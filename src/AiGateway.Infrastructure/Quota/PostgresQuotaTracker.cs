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
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = db.QuotaObservations
            .AsNoTracking()
            .Where(x => x.ProviderId == providerId);

        if (modelId is not null)
            query = query.Where(x => x.ModelId == modelId);

        return await query
            .OrderByDescending(x => x.ObservedAt)
            .ToArrayAsync(cancellationToken);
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
