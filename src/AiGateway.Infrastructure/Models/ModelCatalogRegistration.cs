using AiGateway.Application.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Models;

public static class ModelCatalogRegistration
{
    public static IServiceCollection AddModelCatalog(
        this IServiceCollection services)
    {
        services.AddSingleton<IModelCatalog, ModelCatalogService>();
        return services;
    }

}
