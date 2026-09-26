using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Models;

public static class ModelDiscoveryRegistration
{
    public static IServiceCollection AddModelDiscovery(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ModelDiscoveryOptions>(
            configuration.GetSection("ModelDiscovery"));

        services.AddHostedService<ModelDiscoveryHostedService>();

        return services;
    }
}
