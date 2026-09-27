using AiGateway.Application.Health;
using AiGateway.Domain.Health;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Health;

public sealed class PostgresProviderHealthTracker(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    IOptions<ProviderHealthOptions> options)
    : IProviderHealthTracker
{
    private ProviderHealthOptions Options => options.Value;

    public async Task<ProviderHealth> GetAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var state = await db.ProviderHealth
            .SingleOrDefaultAsync(x => x.ProviderId == providerId, cancellationToken);

        if (state is not null)
            return state;

        state = new ProviderHealth(providerId);
        db.ProviderHealth.Add(state);
        await db.SaveChangesAsync(cancellationToken);
        return state;
    }

    public async Task<IReadOnlyCollection<ProviderHealth>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.ProviderHealth
            .AsNoTracking()
            .OrderBy(x => x.ProviderId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task RecordSuccessAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var state = await GetOrCreateAsync(db, providerId, cancellationToken);
        state.RecordSuccess(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordFailureAsync(
        string providerId,
        string error,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var state = await GetOrCreateAsync(db, providerId, cancellationToken);
        state.RecordFailure(
            DateTimeOffset.UtcNow,
            error,
            Math.Max(1, Options.RetirementFailureThreshold),
            Options.RetirementCooldown);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> IsEligibleAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var state = await GetAsync(providerId, cancellationToken);
        return state.IsEligible(DateTimeOffset.UtcNow);
    }

    private static async Task<ProviderHealth> GetOrCreateAsync(
        AiGatewayDbContext db,
        string providerId,
        CancellationToken cancellationToken)
    {
        var state = await db.ProviderHealth
            .SingleOrDefaultAsync(x => x.ProviderId == providerId, cancellationToken);

        if (state is not null)
            return state;

        state = new ProviderHealth(providerId);
        db.ProviderHealth.Add(state);
        return state;
    }
}
