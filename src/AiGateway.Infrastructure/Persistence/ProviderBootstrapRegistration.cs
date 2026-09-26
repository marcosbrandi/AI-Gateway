using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Persistence;

public static class ProviderBootstrapRegistration
{
    public static IServiceCollection AddProviderBootstrap(
        this IServiceCollection services)
    {
        services.AddScoped<ProviderBootstrapper>();
        services.AddSingleton<AiGateway.Infrastructure.Providers.PostgresProviderRegistry>();
        return services;
    }
}
