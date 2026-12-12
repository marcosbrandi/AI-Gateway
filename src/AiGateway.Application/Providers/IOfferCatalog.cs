using AiGateway.Domain.Providers;

namespace AiGateway.Application.Providers;

public interface IOfferCatalog
{
    Task<IReadOnlyCollection<ProviderOffer>> GetAvailableAsync(
        CancellationToken cancellationToken);
}
