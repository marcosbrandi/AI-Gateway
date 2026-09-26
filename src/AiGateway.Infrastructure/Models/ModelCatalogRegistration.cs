using AiGateway.Application.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Models;

public static class ModelCatalogRegistration
{
    public static IServiceCollection AddModelCatalog(
        this IServiceCollection services)
    {
        services.AddSingleton<IModelCatalog, PostgresModelCatalog>();\n        services.AddSingleton<IModelClassifier, SeedModelClassifier>();\n        services.AddSingleton<IModelCatalogSynchronizer, ModelCatalogSynchronizer>();
        return services;
    }

}
