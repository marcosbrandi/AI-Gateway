using AiGateway.Application.Security;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Security;

public static class ExternalAuthenticationRegistration
{
    public static IServiceCollection AddExternalAuthenticationProviders(
        this IServiceCollection services)
    {
        services.AddSingleton<ExternalAuthenticationProviderDescriptor>(
            new(
                "google",
                "Google",
                [
                    "Authentication:Google:ClientId",
                    "Authentication:Google:ClientSecret"
                ]));

        services.AddSingleton<ExternalAuthenticationProviderDescriptor>(
            new(
                "github",
                "GitHub",
                [
                    "Authentication:GitHub:ClientId",
                    "Authentication:GitHub:ClientSecret"
                ]));

        services.AddSingleton<IExternalAuthenticationProviderRegistry,
            ExternalAuthenticationProviderRegistry>();

        return services;
    }
}
