using AiGateway.Application.Catalog;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;

namespace AiGateway.Infrastructure.Models;

public sealed class CatalogSynchronizer(
    IModelCatalogSynchronizer modelSynchronizer,
    IOfferCatalogSynchronizer offerSynchronizer) : ICatalogSynchronizer
{
    public async Task<CatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken)
    {
        var models = await modelSynchronizer.SynchronizeAsync(cancellationToken);
        var offers = await offerSynchronizer.SynchronizeAsync(cancellationToken);

        return new CatalogSyncResult(models, offers);
    }
}
