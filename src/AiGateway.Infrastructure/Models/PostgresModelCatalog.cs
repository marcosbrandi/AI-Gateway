using AiGateway.Application.Models;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Models;

public sealed class PostgresModelCatalog(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IModelCatalog
{
    public async Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.DiscoveredModels
            .AsNoTracking()
            .Where(model => model.State == ModelDiscoveryState.Available)
            .OrderBy(model => model.ProviderId)
            .ThenBy(model => model.ModelId)
            .ToArrayAsync(cancellationToken);
    }
}
