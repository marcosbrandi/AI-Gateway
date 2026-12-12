using AiGateway.Application.Providers;
using AiGateway.Application.Security;
using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AiGateway.Infrastructure.Providers;

public static class ProviderDiscoveryRegistration
{
    public static IServiceCollection AddProviderDiscovery(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var endpointSecurity =
            ProviderEndpointSecurityOptions.FromConfiguration(configuration);
        services.TryAddSingleton(endpointSecurity);

        services.AddHttpClient("provider-discovery", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AiGateway/0.1");
        })
        // Discovery sends the user's credential too, so it gets the same
        // no-redirect / no-private-address handler as execution.
        .ConfigurePrimaryHttpMessageHandler(() =>
            ProviderEndpointGuard.CreateHandler(endpointSecurity));

        services.AddSingleton<ICredentialEncryption, AesGcmCredentialEncryption>();
        services.AddSingleton<IProviderCredentialStore, PostgresProviderCredentialStore>();
        services.AddSingleton<IUserProviderConfigurationStore, PostgresUserProviderConfigurationStore>();
        services.AddSingleton<IProviderDiscovery, OpenAiCompatibleProviderDiscovery>();
        services.AddSingleton<IOfferDiscovery, OpenAiCompatibleOfferDiscovery>();
        services.AddSingleton<IOfferDiscovery, AntseedOfferDiscovery>();

        return services;
    }
}
