using AiGateway.Domain.Providers;

namespace AiGateway.Application.Providers;

public interface IOfferDiscovery
{
    bool CanDiscover(string providerId);

    Task<DiscoveryResult<ProviderOffer>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken);
}
