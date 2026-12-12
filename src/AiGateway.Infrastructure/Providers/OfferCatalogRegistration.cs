using AiGateway.Application.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Providers;

public static class OfferCatalogRegistration
{
    public static IServiceCollection AddOfferCatalog(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OfferCatalogOptions>(
            configuration.GetSection("OfferCatalog"));

        services.AddSingleton<IOfferCatalog, PostgresOfferCatalog>();
        services.AddSingleton<IOfferCatalogSynchronizer, OfferCatalogSynchronizer>();
        services.AddHostedService<OfferCatalogHostedService>();

        return services;
    }
}
