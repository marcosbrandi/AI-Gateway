using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace AiGateway.Api;

public static class ForwardedHeadersConfiguration
{
    public const string KnownProxiesConfigurationKey =
        "AiGateway:ForwardedHeaders:KnownProxies";

    public static void Configure(
        ForwardedHeadersOptions options,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(configuration);

        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto |
            ForwardedHeaders.XForwardedHost |
            ForwardedHeaders.XForwardedPrefix;
        options.ForwardLimit = 1;

        var configuredProxies = configuration
            .GetSection(KnownProxiesConfigurationKey)
            .Get<string[]>() ?? [];

        if (configuredProxies.Length == 0)
            return;

        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();

        foreach (var value in configuredProxies)
        {
            if (!IPAddress.TryParse(value, out var address))
            {
                throw new InvalidOperationException(
                    $"'{value}' is not a valid IP address in {KnownProxiesConfigurationKey}.");
            }

            options.KnownProxies.Add(address);
        }
    }
}
