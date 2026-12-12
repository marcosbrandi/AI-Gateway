using AiGateway.Application.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Routing;

public static class RoutingRegistration
{
    public static IServiceCollection AddRoutingFoundation(this IServiceCollection services)
    {
        services.AddSingleton<RoutingEligibilityPolicy>();
        services.AddScoped<IRoutingEligibilityService, RoutingEligibilityService>();
        services.AddScoped<IAutoRouter, AutoRouter>();

        return services;
    }
}
