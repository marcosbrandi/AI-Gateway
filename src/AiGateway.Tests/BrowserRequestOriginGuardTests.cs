using AiGateway.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AiGateway.Tests;

public sealed class BrowserRequestOriginGuardTests
{
    [Fact]
    public void Allows_same_origin_requests()
    {
        var context = CreateContext("https://api.example.test");
        var configuration = CreateConfiguration();

        Assert.True(BrowserRequestOriginGuard.IsAllowedOrigin(context, configuration));
    }

    [Fact]
    public void Allows_configured_admin_origin()
    {
        var context = CreateContext("https://admin.example.test");
        var configuration = CreateConfiguration(
            ("AiGateway:AdminOrigins:0", "https://admin.example.test"));

        Assert.True(BrowserRequestOriginGuard.IsAllowedOrigin(context, configuration));
    }

    [Fact]
    public void Rejects_unconfigured_origin_even_when_it_is_same_site()
    {
        var context = CreateContext("https://untrusted.example.test");
        var configuration = CreateConfiguration(
            ("AiGateway:AdminOrigins:0", "https://admin.example.test"));

        Assert.False(BrowserRequestOriginGuard.IsAllowedOrigin(context, configuration));
    }

    [Fact]
    public void Uses_referer_when_origin_header_is_absent()
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("api.example.test");
        context.Request.Headers.Referer = "https://admin.example.test/account";

        var configuration = CreateConfiguration(
            ("AiGateway:AdminOrigins:0", "https://admin.example.test"));

        Assert.True(BrowserRequestOriginGuard.IsAllowedOrigin(context, configuration));
    }

    [Fact]
    public void Rejects_missing_or_malformed_origin_and_referer()
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("api.example.test");
        context.Request.Headers.Origin = "null";

        Assert.False(BrowserRequestOriginGuard.IsAllowedOrigin(
            context,
            CreateConfiguration()));
    }

    private static DefaultHttpContext CreateContext(string origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("api.example.test");
        context.Request.Headers.Origin = origin;
        return context;
    }

    private static IConfiguration CreateConfiguration(
        params (string Key, string Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.ToDictionary(item => item.Key, item => (string?)item.Value))
            .Build();
}
