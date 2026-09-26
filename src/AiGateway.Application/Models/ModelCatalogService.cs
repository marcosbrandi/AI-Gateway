using AiGateway.Application.Providers;
using AiGateway.Domain.Models;

namespace AiGateway.Application.Models;

public sealed class ModelCatalogService : IModelCatalog
{
    private readonly IProviderRegistry _providers;
    private readonly IProviderDiscovery _discovery;

    public ModelCatalogService(
        IProviderRegistry providers,
        IProviderDiscovery discovery)
    {
        _providers = providers;
        _discovery = discovery;
    }

    public async Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(
        CancellationToken cancellationToken)
    {
        var enabledProviders = _providers
            .GetAll()
            .Where(provider => provider.Enabled && provider.DiscoveryEnabled)
            .ToArray();

        var results = new List<DiscoveredModel>();

        foreach (var provider in enabledProviders)
        {
            var models = await _discovery.DiscoverAsync(
                provider.Id,
                cancellationToken);

            results.AddRange(models);
        }

        return results;
    }
}
