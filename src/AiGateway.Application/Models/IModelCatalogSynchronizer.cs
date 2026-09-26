namespace AiGateway.Application.Models;

public interface IModelCatalogSynchronizer
{
    Task<ModelCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken);
}

public sealed record ModelCatalogSyncResult(
    int ProvidersProcessed,
    int ModelsDiscovered,
    int ModelsAdded,
    int ModelsReactivated,
    int ModelsMarkedUnavailable);
