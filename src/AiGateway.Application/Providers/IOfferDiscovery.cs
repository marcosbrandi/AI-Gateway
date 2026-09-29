using AiGateway.Domain.Providers;

namespace AiGateway.Application.Providers;

public interface IOfferDiscovery
{
    Task<IReadOnlyCollection<ProviderOffer>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken);
}
