using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class InMemoryProviderRegistry : IProviderRegistry
{
    private readonly IReadOnlyDictionary<string, Provider> _providers;

    public InMemoryProviderRegistry(IEnumerable<Provider> providers)
    {
        _providers = providers.ToDictionary(
            provider => provider.Id,
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<Provider> GetAll() => _providers.Values.ToArray();

    public Provider? Get(string providerId) =>
        _providers.GetValueOrDefault(providerId);
}
