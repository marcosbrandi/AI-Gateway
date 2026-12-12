using AiGateway.Application.Providers;
using AiGateway.Application.Models;

namespace AiGateway.Application.Catalog;

public interface ICatalogSynchronizer
{
    Task<CatalogSyncResult> SynchronizeAsync(CancellationToken cancellationToken);
}

public sealed record CatalogSyncResult(
    ModelCatalogSyncResult Models,
    OfferCatalogSyncResult Offers);
