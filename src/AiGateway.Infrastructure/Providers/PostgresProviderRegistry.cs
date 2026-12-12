using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Providers;

public sealed class PostgresProviderRegistry(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IProviderRegistry
{
    private IReadOnlyDictionary<string, Provider> _providers =
        new Dictionary<string, Provider>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<Provider> GetAll() => _providers.Values.ToArray();

    public Provider? Get(string providerId) =>
        _providers.GetValueOrDefault(providerId);

    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var providers = await db.Providers
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        _providers = providers.ToDictionary(
            provider => provider.Id,
            StringComparer.OrdinalIgnoreCase);
    }
}
