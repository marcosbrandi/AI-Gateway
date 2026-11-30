namespace AiGateway.Application.Providers;

public interface IOfferCatalogSynchronizer
{
    Task<OfferCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken);
}

public sealed record OfferCatalogSyncResult(
    int ProvidersProcessed,
    int ProvidersFailed,
    int ProvidersSkipped,
    int OffersDiscovered,
    int OffersAdded,
    int OffersUpdated,
    int OffersMarkedUnavailable);
