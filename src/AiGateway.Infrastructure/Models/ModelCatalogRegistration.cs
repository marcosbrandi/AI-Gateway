using AiGateway.Application.Catalog;
using AiGateway.Application.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Models;

public static class ModelCatalogRegistration
{
    public static IServiceCollection AddModelCatalog(
        this IServiceCollection services)
    {
        services.AddSingleton<ICatalogSynchronizationGate, CatalogSynchronizationGate>();
        services.AddSingleton<IModelCatalog, PostgresModelCatalog>();
        services.AddSingleton<IModelClassifier, SeedModelClassifier>();
        services.AddSingleton<IModelCatalogSynchronizer, ModelCatalogSynchronizer>();
        services.AddSingleton<ICatalogSynchronizer, CatalogSynchronizer>();
        return services;
    }
}
