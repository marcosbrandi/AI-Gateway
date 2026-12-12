using System.Net;
using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

/// <summary>
/// Regression tests for the three high findings of the 2026-12-12 security
/// audit: SSRF via provider base URL/redirects, missing rate limiting and
/// creation bounds, and the development bypass / AppHost defaults not
/// failing closed.
/// </summary>
public sealed class SecurityAuditHighFindingsTests
{
    private static ProviderEndpointSecurityOptions NoAllowlist => new();

    private static ProviderEndpointSecurityOptions AllowLocalAntseed => new()
    {
        AllowedLocalHosts = ["127.0.0.1:8377"]
    };

    [Theory]
    [InlineData("http://api.example.com/v1")]                 // clear-text credential
    [InlineData("ftp://api.example.com/v1")]                  // non-HTTP scheme
    [InlineData("https://169.254.169.254/latest/meta-data")]  // cloud metadata
    [InlineData("https://10.0.0.5/v1")]                       // private
    [InlineData("https://172.16.0.5/v1")]                     // private
    [InlineData("https://192.168.1.5/v1")]                    // private
    [InlineData("https://127.0.0.1:8377/v1")]                 // loopback, not allowlisted
    [InlineData("https://[::1]/v1")]                          // IPv6 loopback
    [InlineData("https://[fd00::1]/v1")]                      // IPv6 unique local
    [InlineData("https://localhost:5000/v1")]                 // loopback name
    [InlineData("https://postgres:5432/v1")]                  // single-label name is fine only if public; see below
    [InlineData("https://user:pass@api.example.com/v1")]      // userinfo
    public void Provider_base_url_blocks_ssrf_shapes(string baseUrl)
    {
        // "postgres" is a single-label container name: it is not blocked by
        // name, but the connect callback blocks it when it resolves to a
        // private address. Keep that distinction explicit.
        if (baseUrl.Contains("postgres"))
        {
            Assert.False(ProviderEndpointGuard.IsBlockedHost("postgres"));
            return;
        }

        Assert.Throws<InvalidOperationException>(() =>
            ProviderEndpointGuard.ValidateBaseUrl(new Uri(baseUrl), NoAllowlist));
    }

    [Fact]
    public void Provider_base_url_allows_public_https()
    {
        var endpoint = ProviderEndpointGuard.BuildEndpointUri(
            new Uri("https://api.example.com/v1"),
            "chat/completions",
            NoAllowlist);

        Assert.Equal(
            "https://api.example.com/v1/chat/completions",
            endpoint.AbsoluteUri);
    }

    [Fact]
    public void Allowlisted_local_http_provider_is_explicit_opt_in()
    {
        var endpoint = ProviderEndpointGuard.BuildEndpointUri(
            new Uri("http://127.0.0.1:8377/v1"),
            "models",
            AllowLocalAntseed);

        Assert.Equal("http://127.0.0.1:8377/v1/models", endpoint.AbsoluteUri);

        // Same host, different port: not covered by the allowlist entry.
        Assert.Throws<InvalidOperationException>(() =>
            ProviderEndpointGuard.ValidateBaseUrl(
                new Uri("http://127.0.0.1:9999/v1"),
                AllowLocalAntseed));
    }

    [Theory]
    [InlineData("../admin")]
    [InlineData("chat/../../admin")]
    [InlineData("%2e%2e/admin")]
    [InlineData("chat/completions?debug=true")]
    [InlineData("chat\\completions")]
    [InlineData("https://169.254.169.254/latest")]
    public void Provider_endpoint_path_cannot_escape_base_path(string path)
    {
        Assert.Throws<InvalidOperationException>(() =>
            ProviderEndpointGuard.BuildEndpointUri(
                new Uri("https://api.example.com/v1"),
                path,
                NoAllowlist));
    }

    [Fact]
    public void Provider_definition_rejects_non_http_scheme_and_userinfo()
    {
        Assert.Throws<UriFormatException>(() => ProviderDefinitionMapper.Map(
            Definition("ftp://api.example.com/v1")));
        Assert.Throws<UriFormatException>(() => ProviderDefinitionMapper.Map(
            Definition("https://user:pass@api.example.com/v1")));

        // A disabled local seed provider still loads; enforcement is at
        // request time against the configured allowlist.
        var local = ProviderDefinitionMapper.Map(
            Definition("http://127.0.0.1:8377/v1"));
        Assert.NotNull(local.BaseUrl);
    }

    [Fact]
    public void Provider_endpoints_reject_traversal_at_configuration_time()
    {
        var provider = new Provider(
            "acme", "Acme", ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.example.com/v1"));

        Assert.Throws<ArgumentException>(() =>
            provider.ConfigureEndpoints("../admin", null, null));
    }

    [Fact]
    public void Outbound_handler_never_follows_redirects()
    {
        using var handler = ProviderEndpointGuard.CreateHandler(NoAllowlist);
        Assert.False(handler.AllowAutoRedirect);
    }

    [Theory]
    [InlineData("169.254.169.254", true)]
    [InlineData("8.8.8.8", false)]
    [InlineData("100.64.0.1", true)]
    [InlineData("198.51.100.1", true)]
    [InlineData("1.1.1.1", false)]
    public void Blocked_address_classification(string address, bool blocked)
    {
        Assert.Equal(
            blocked,
            ProviderEndpointGuard.IsBlockedAddress(IPAddress.Parse(address)));
    }

    [Fact]
    public async Task Rate_limiting_rejects_beyond_the_configured_limit()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["AiGateway:RateLimiting:AuthPermitLimit"] = "2";
        builder.Services.AddAiGatewayRateLimiting(builder.Configuration);

        await using var app = builder.Build();
        app.UseRateLimiter();
        app.MapGet("/probe", () => Results.Ok())
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy);
        await app.StartAsync();

        using var client = app.GetTestClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/probe")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/probe")).StatusCode);

        var rejected = await client.GetAsync("/probe");
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.True(rejected.Headers.Contains("Retry-After"));
    }

    [Fact]
    public async Task Playground_rate_limit_partitions_by_user_not_authorization_header()
    {
        // Regression test for the pre-merge review of PR #52: Playground
        // chat authenticates by cookie and ignores Authorization, so a
        // partition keyed by that header could be escaped by rotating
        // fake values. The partition must follow the authenticated user.
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["AiGateway:RateLimiting:GatewayPermitLimit"] = "2";
        builder.Services.AddAiGatewayRateLimiting(builder.Configuration);

        await using var app = builder.Build();
        app.Use(async (context, next) =>
        {
            var userId = context.Request.Headers["X-Test-User"].ToString();
            if (!string.IsNullOrWhiteSpace(userId))
            {
                context.User = new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, userId)],
                    authenticationType: "Test"));
            }

            await next();
        });
        app.UseRateLimiter();
        app.MapPost("/playground-probe", () => Results.Ok())
            .RequireRateLimiting(RateLimitingConfiguration.PlaygroundPolicy);
        await app.StartAsync();

        using var client = app.GetTestClient();

        async Task<HttpStatusCode> SendAsync(string userId, string? authorization)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post, "/playground-probe");
            request.Headers.Add("X-Test-User", userId);
            if (authorization is not null)
                request.Headers.Add("Authorization", authorization);
            using var response = await client.SendAsync(request);
            return response.StatusCode;
        }

        var userId = Guid.NewGuid().ToString();
        Assert.Equal(HttpStatusCode.OK, await SendAsync(userId, "Bearer fake-one"));
        Assert.Equal(HttpStatusCode.OK, await SendAsync(userId, "Bearer fake-two"));

        // Rotating (or dropping) the ignored header must not reset the
        // user's allowance.
        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            await SendAsync(userId, "Bearer fake-three"));
        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            await SendAsync(userId, authorization: null));

        // A different authenticated user keeps an independent allowance.
        Assert.Equal(
            HttpStatusCode.OK,
            await SendAsync(Guid.NewGuid().ToString(), "Bearer fake-one"));
    }

    [Theory]
    [InlineData(false, HttpStatusCode.NotFound)]  // Development alone is not enough
    [InlineData(true, HttpStatusCode.Unauthorized)] // opted in, but no bypass email configured
    public async Task Dev_login_requires_explicit_opt_in(
        bool optIn,
        HttpStatusCode expected)
    {
        var builder = WebApplication.CreateBuilder(
            new WebApplicationOptions { EnvironmentName = Environments.Development });
        builder.WebHost.UseTestServer();
        if (optIn)
            builder.Configuration["AiGateway:DevelopmentAuth:Enabled"] = "true";

        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        builder.Services.AddSingleton<AdminAuthenticationService>();
        builder.Services.AddExternalAuthenticationProviders();
        builder.Services.AddAuthentication()
            .AddCookie(AdminAuthenticationEndpoints.CookieScheme)
            .AddCookie("External");
        builder.Services.AddAuthorization();

        await using var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapAdminAuthentication();
        await app.StartAsync();

        using var client = app.GetTestClient();
        var response = await client.GetAsync("/admin/auth/dev-login");
        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("dev-only-master-key-not-for-production")] // known committed default
    [InlineData("short-key")]                              // brute-forceable
    public void Production_master_key_rejects_known_or_weak_values(string masterKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CredentialEncryptionConfiguration.EnvironmentVariableName] = masterKey
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() =>
            CredentialEncryptionConfiguration.ValidateForProduction(configuration));
    }

    private static ProviderDefinition Definition(string baseUrl) => new(
        "acme",
        "Acme",
        "direct",
        "openai-compatible",
        baseUrl,
        "models",
        "chat/completions",
        null,
        null,
        null,
        null,
        true,
        null,
        null,
        false,
        false,
        false,
        null);
}
