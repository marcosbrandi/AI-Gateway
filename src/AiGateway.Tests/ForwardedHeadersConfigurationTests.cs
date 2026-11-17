using System.Net;
using AiGateway.Api;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class ForwardedHeadersConfigurationTests
{
    [Fact]
    public void Configured_proxy_addresses_are_parsed()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AiGateway:ForwardedHeaders:KnownProxies:0"] = "172.30.100.10"
            })
            .Build();

        var proxies = ForwardedHeadersConfiguration.GetKnownProxies(configuration);

        var proxy = Assert.Single(proxies);
        Assert.Equal(IPAddress.Parse("172.30.100.10"), proxy);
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
            ForwardedHeadersConfiguration.GetKnownProxies(configuration));
    }
}
