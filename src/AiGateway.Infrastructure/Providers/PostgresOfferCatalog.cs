using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Providers;

public sealed class PostgresOfferCatalog(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IOfferCatalog
{
    public async Task<IReadOnlyCollection<ProviderOffer>> GetAvailableAsync(
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.ProviderOffers
            .AsNoTracking()
            .Where(offer => offer.State == ProviderOfferState.Available)
            .OrderBy(offer => offer.ProviderId)
            .ThenBy(offer => offer.ModelId)
            .ThenBy(offer => offer.PeerId)
            .ToArrayAsync(cancellationToken);
    }
}
