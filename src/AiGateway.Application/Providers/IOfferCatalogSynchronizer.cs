namespace AiGateway.Application.Providers;

public interface IOfferCatalogSynchronizer
{
    Task<OfferCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken);
}

public sealed record OfferCatalogSyncResult(
    int ProvidersProcessed,
    int OffersDiscovered,
    int OffersAdded,
    int OffersUpdated,
    int OffersMarkedUnavailable);
