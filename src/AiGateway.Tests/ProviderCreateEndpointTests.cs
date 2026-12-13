using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using AiGateway.Application.Providers;
using AiGateway.Application.Security;
using AiGateway.Api;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class ProviderCreateEndpointTests
{
    [Fact]
    public async Task PostProvider_persists_provider_and_refreshes_registry()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new
            {
                id = "acme-ai",
                name = "Acme AI",
                category = "hosted-gateway",
                protocol = "openai-compatible",
                baseUrl = "https://api.acme.test/v1",
                websiteUrl = "https://acme.test/",
                modelsPath = "models",
                chatCompletionsPath = "chat/completions",
                capabilities = new[] { "chat", "tools" },
                economicClass = "free-capable",
                autoCandidate = true
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            "/internal/providers/acme-ai",
            response.Headers.Location?.OriginalString);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("https://acme.test/", created.GetProperty("websiteUrl").GetString());

        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        var stored = await db.Providers.SingleAsync(item => item.Id == "acme-ai");

        Assert.Equal("Acme AI", stored.Name);
        Assert.Equal(ProviderCategory.HostedGateway, stored.Category);
        Assert.Equal(new Uri("https://api.acme.test/v1"), stored.BaseUrl);
        Assert.Equal(new Uri("https://acme.test/"), stored.WebsiteUrl);
        Assert.Equal("models", stored.ModelsPath);
        Assert.True(stored.DiscoveryEnabled);
        Assert.True(stored.AutoCandidate);
        Assert.True(stored.CapabilityHints.HasFlag(ModelCapabilities.ToolCalling));

        // The registry cache is refreshed by the endpoint, so the new provider is
        // immediately visible to discovery and routing.
        var registry = app.Services.GetRequiredService<IProviderRegistry>();
        Assert.NotNull(registry.Get("acme-ai"));

        var listed = await app.GetTestClient().GetFromJsonAsync<JsonElement[]>("/internal/providers");
        Assert.NotNull(listed);
        Assert.Equal("https://acme.test/", listed.Single().GetProperty("websiteUrl").GetString());
    }

    [Fact]
    public async Task PutProviderEnabled_updates_only_the_authenticated_users_configuration()
    {
        await using var app = CreateApp();
        await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id = "toggle-me", name = "Toggle Me", enabled = false });

        var response = await app.GetTestClient().PutAsJsonAsync(
            "/account/providers/toggle-me/enabled",
            new { enabled = true });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var listed = await app.GetTestClient().GetFromJsonAsync<JsonElement[]>("/account/providers");
        Assert.NotNull(listed);
        Assert.True(listed.Single().GetProperty("enabled").GetBoolean());

        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        var setting = await db.UserProviderConfigurations.SingleAsync();
        Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), setting.UserId);
        Assert.Equal("toggle-me", setting.ProviderId);
        Assert.True(setting.IsEnabled);

        // Per-user enablement must not mutate the global provider definition/cache.
        Assert.False(app.Services.GetRequiredService<IProviderRegistry>().Get("toggle-me")!.Enabled);
    }

    [Fact]
    public async Task PutAllProvidersEnabled_updates_every_provider_for_the_authenticated_user_only()
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();
        await client.PostAsJsonAsync("/internal/providers", new { id = "provider-a", name = "Provider A" });
        await client.PostAsJsonAsync("/internal/providers", new { id = "provider-b", name = "Provider B" });

        var response = await client.PutAsJsonAsync(
            "/account/providers/enabled",
            new { enabled = true });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var listed = await client.GetFromJsonAsync<JsonElement[]>("/account/providers");
        Assert.NotNull(listed);
        Assert.Equal(2, listed.Length);
        Assert.All(listed, provider => Assert.True(provider.GetProperty("enabled").GetBoolean()));

        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        var settings = await db.UserProviderConfigurations.ToListAsync();
        Assert.Equal(2, settings.Count);
        Assert.All(settings, setting =>
        {
            Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), setting.UserId);
            Assert.True(setting.IsEnabled);
        });
        Assert.All(
            app.Services.GetRequiredService<IProviderRegistry>().GetAll(),
            provider => Assert.False(provider.Enabled));
    }

    [Fact]
    public async Task PutProviderEnabled_returns_not_found_for_unknown_provider()
    {
        await using var app = CreateApp();
        var response = await app.GetTestClient().PutAsJsonAsync(
            "/internal/providers/missing/enabled",
            new { enabled = true });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostProvider_applies_defaults_for_a_minimal_body()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id = "minimal", name = "Minimal" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        var stored = await db.Providers.SingleAsync(item => item.Id == "minimal");

        Assert.Equal(ProviderCategory.Direct, stored.Category);
        Assert.Equal(ProviderProtocol.OpenAiCompatible, stored.Protocol);
        Assert.Null(stored.BaseUrl);
        Assert.True(stored.DiscoveryEnabled);
        Assert.False(stored.Enabled);
        Assert.False(stored.AutoCandidate);
    }

    [Fact]
    public async Task PostProvider_rejects_a_duplicate_id()
    {
        await using var app = CreateApp();

        var client = app.GetTestClient();

        var first = await client.PostAsJsonAsync(
            "/internal/providers",
            new { id = "dupe", name = "Dupe" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await client.PostAsJsonAsync(
            "/internal/providers",
            new { id = "dupe", name = "Dupe Again" });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        Assert.Equal(1, await db.Providers.CountAsync(item => item.Id == "dupe"));
    }

    [Theory]
    [InlineData("", "Name")]
    [InlineData("valid-id", "")]
    [InlineData("Has Spaces", "Name")]
    [InlineData("Upper-Case", "Name")]
    public async Task PostProvider_rejects_invalid_identity(
        string id,
        string name)
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id, name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostProvider_rejects_an_unknown_category()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id = "weird", name = "Weird", category = "not-a-category" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("/relative")]
    public async Task PostProvider_rejects_non_http_website_urls(string websiteUrl)
    {
        await using var app = CreateApp();
        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id = "unsafe-site", name = "Unsafe Site", websiteUrl });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostProvider_rejects_a_relative_base_url()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PostAsJsonAsync(
            "/internal/providers",
            new { id = "relative", name = "Relative", baseUrl = "not-a-uri" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        // Mirror the production wiring: one shared registry cache behind both the
        // concrete type and IProviderRegistry, so a refresh is observable.
        builder.Services.AddSingleton<PostgresProviderRegistry>();
        builder.Services.AddSingleton<IProviderRegistry>(provider =>
            provider.GetRequiredService<PostgresProviderRegistry>());

        // The credential endpoint takes ICredentialEncryption as a bare (inferred)
        // service parameter, so it must be resolvable at endpoint-build time.
        builder.Services.AddSingleton<AesGcmCredentialEncryption>();
        builder.Services.AddSingleton<ICredentialEncryption>(provider =>
            provider.GetRequiredService<AesGcmCredentialEncryption>());

        builder.Services.AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                "Test",
                _ => { });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin"));

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapManagementApi();
        app.MapUserProviderEndpoints();

        app.Start();
        return app;
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "11111111-1111-1111-1111-111111111111"),
                    new Claim(AiGatewayClaimTypes.LocalUserId, "11111111-1111-1111-1111-111111111111"),
                    new Claim(ClaimTypes.Name, "Test Admin"),
                    new Claim(ClaimTypes.Role, "Admin")
                },
                "Test");

            return Task.FromResult(
                AuthenticateResult.Success(
                    new AuthenticationTicket(
                        new ClaimsPrincipal(identity),
                        "Test")));
        }
    }
}
