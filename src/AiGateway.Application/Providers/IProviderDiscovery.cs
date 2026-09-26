using AiGateway.Domain.Models;

namespace AiGateway.Application.Providers;

public interface IProviderDiscovery
{
    Task<IReadOnlyCollection<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken);
}
