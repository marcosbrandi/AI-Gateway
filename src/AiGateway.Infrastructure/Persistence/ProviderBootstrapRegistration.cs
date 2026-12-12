using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Persistence;

public static class ProviderBootstrapRegistration
{
    public static IServiceCollection AddProviderBootstrap(
        this IServiceCollection services)
    {
        services.AddScoped<ProviderBootstrapper>();
        services.AddSingleton<AiGateway.Infrastructure.Providers.JsonProviderSeedLoader>();

        // The registry is a cache: ProviderRegistryHostedService populates it at startup
        // and IProviderRegistry consumers read from it. It must therefore be a single
        // shared instance. Registering the concrete type and the interface separately
        // creates two caches, and the one behind IProviderRegistry stays permanently
        // empty. Map the interface onto the same singleton instead.
        services.AddSingleton<AiGateway.Infrastructure.Providers.PostgresProviderRegistry>();
        services.AddSingleton<AiGateway.Application.Providers.IProviderRegistry>(provider =>
            provider.GetRequiredService<AiGateway.Infrastructure.Providers.PostgresProviderRegistry>());

        services.AddHostedService<AiGateway.Infrastructure.Providers.ProviderBootstrapHostedService>();
        return services;
    }
}
