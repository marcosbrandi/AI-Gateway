using AiGateway.Application.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Providers;

public static class ProviderReadinessRegistration
{
    public static IServiceCollection AddProviderReadiness(
        this IServiceCollection services)
    {
        services.AddSingleton<ProviderReadinessService>();
        return services;
    }
}
