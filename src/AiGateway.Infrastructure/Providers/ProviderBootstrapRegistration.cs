using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Providers;

public static class ProviderBootstrapRegistration
{
    public static IServiceCollection AddProviderBootstrap(
        this IServiceCollection services)
    {
        services.AddSingleton<JsonProviderSeedLoader>();
        services.AddHostedService<ProviderBootstrapHostedService>();
        return services;
    }
}
