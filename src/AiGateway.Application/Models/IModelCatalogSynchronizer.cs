using AiGateway.Application.Models;

namespace AiGateway.Application.Models;

public interface IModelCatalogSynchronizer
{
    Task<ModelCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken);
}

public sealed record ModelCatalogSyncResult(
    int ProvidersProcessed,
    int ProvidersFailed,
    int ProvidersSkipped,
    int ModelsDiscovered,
    int ModelsAdded,
    int ModelsReactivated,
    int ModelsMarkedUnavailable);
