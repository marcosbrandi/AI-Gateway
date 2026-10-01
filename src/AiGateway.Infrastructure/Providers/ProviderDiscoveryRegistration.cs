using AiGateway.Application.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Providers;

public static class ProviderDiscoveryRegistration
{
    public static IServiceCollection AddProviderDiscovery(
        this IServiceCollection services)
    {
        services.AddHttpClient("provider-discovery", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AiGateway/0.1");
        });

        services.AddSingleton<IProviderCredentialStore, EnvironmentProviderCredentialStore>();
        services.AddSingleton<IProviderDiscovery, OpenAiCompatibleProviderDiscovery>();
        services.AddSingleton<IOfferDiscovery, OpenAiCompatibleOfferDiscovery>();
        services.AddSingleton<IOfferDiscovery, AntseedOfferDiscovery>();

        return services;
    }
}
