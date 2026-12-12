using AiGateway.Application.Health;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Health;

public static class ProviderHealthRegistration
{
    public static IServiceCollection AddProviderHealth(
        this IServiceCollection services)
    {
        services.AddOptions<ProviderHealthOptions>();
        services.AddSingleton<IProviderHealthTracker, PostgresProviderHealthTracker>();
        services.AddSingleton<IProviderHealthResponseObserver, ProviderHealthResponseObserver>();
        return services;
    }
}
