using System.Net;
using AiGateway.Api;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class ForwardedHeadersConfigurationTests
{
    [Fact]
    public void Configured_proxy_replaces_default_trust_list()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AiGateway:ForwardedHeaders:KnownProxies:0"] = "172.30.100.10"
            })
            .Build();
        var options = new ForwardedHeadersOptions();

        ForwardedHeadersConfiguration.Configure(options, configuration);

        Assert.Contains(IPAddress.Parse("172.30.100.10"), options.KnownProxies);
        Assert.Empty(options.KnownIPNetworks);
        Assert.DoesNotContain(IPAddress.Loopback, options.KnownProxies);
        Assert.Equal(1, options.ForwardLimit);
    }

    [Fact]
    public void Invalid_proxy_address_fails_fast()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AiGateway:ForwardedHeaders:KnownProxies:0"] = "not-an-ip"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() =>
            ForwardedHeadersConfiguration.Configure(
                new ForwardedHeadersOptions(),
                configuration));
    }
}
