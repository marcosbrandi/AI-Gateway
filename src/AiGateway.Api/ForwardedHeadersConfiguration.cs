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

        var configuredProxies = GetKnownProxies(configuration);

        if (configuredProxies.Count == 0)
            return;

        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();

        foreach (var address in configuredProxies)
            options.KnownProxies.Add(address);
    }

    public static IReadOnlyList<IPAddress> GetKnownProxies(
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var configuredProxies = configuration
            .GetSection(KnownProxiesConfigurationKey)
            .Get<string[]>() ?? [];

        var addresses = new List<IPAddress>(configuredProxies.Length);

        foreach (var value in configuredProxies)
        {
            if (!IPAddress.TryParse(value, out var address))
            {
                throw new InvalidOperationException(
                    $"'{value}' is not a valid IP address in {KnownProxiesConfigurationKey}.");
            }

            addresses.Add(address);
        }

        return addresses;
    }
}
