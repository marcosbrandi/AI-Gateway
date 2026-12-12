using AiGateway.Domain.Models;

namespace AiGateway.Application.Providers;

public interface IProviderDiscovery
{
    Task<DiscoveryResult<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken);
}
