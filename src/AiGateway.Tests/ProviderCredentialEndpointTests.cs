using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Security.Claims;
using AiGateway.Application.Providers;
using AiGateway.Application.Security;
using AiGateway.Api;
using Microsoft.AspNetCore.Builder;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace AiGateway.Tests;

public sealed class ProviderCredentialEndpointTests
{
    [Fact]
    public async Task GetCredentials_does_not_expose_secret()
    {
        await using var app = CreateApp();
        await SeedProviderAsync(app, "provider-a", "Provider A", "https://provider-a.example/");

        await using (var db = await app.Services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
                         .CreateDbContextAsync())
        {
            var encryption = app.Services.GetRequiredService<AesGcmCredentialEncryption>();
            db.ProviderCredentials.Add(new AiGateway.Domain.Providers.ProviderCredential(
                TestUserId,
                "provider-a",
                encryption.Encrypt("super-secret"),
                DateTimeOffset.UtcNow,
                DateTimeOffset.UtcNow));
            await db.SaveChangesAsync();
        }

        var response = await app.GetTestClient().GetAsync("/account/providers");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("super-secret", body);
        Assert.DoesNotContain("EncryptedSecret", body);
        Assert.Contains("provider-a", body);
        Assert.Contains("https://provider-a.example/", body);
        Assert.Contains("true", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PutCredential_persists_encrypted_secret_and_returns_no_secret()
    {
        await using var app = CreateApp();
        await SeedProviderAsync(app, "provider-a", "Provider A");

        var client = app.GetTestClient();
        var response = await client.PutAsJsonAsync(
            "/account/providers/provider-a/credential",
            new { apiKey = "super-secret" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("super-secret", body);

        await using var db = await app.Services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        var stored = await db.ProviderCredentials.SingleAsync(x => x.ProviderId == "provider-a");
        Assert.True(stored.IsActive);
        Assert.NotEqual("super-secret", stored.EncryptedSecret);
        Assert.Equal("super-secret", app.Services.GetRequiredService<AesGcmCredentialEncryption>()
            .Decrypt(stored.EncryptedSecret));
    }

    [Fact]
    public async Task PutCredential_replaces_existing_secret_without_creating_second_row()
    {
        await using var app = CreateApp();
        await SeedProviderAsync(app, "provider-a", "Provider A");

        var client = app.GetTestClient();
        await client.PutAsJsonAsync(
            "/account/providers/provider-a/credential",
            new { apiKey = "first-secret" });

        var second = await client.PutAsJsonAsync(
            "/account/providers/provider-a/credential",
            new { apiKey = "second-secret" });

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        await using var db = await app.Services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        Assert.Equal(1, await db.ProviderCredentials.CountAsync());

        var stored = await db.ProviderCredentials.SingleAsync();
        Assert.Equal(
            "second-secret",
            app.Services.GetRequiredService<AesGcmCredentialEncryption>()
                .Decrypt(stored.EncryptedSecret));
    }

    [Fact]
    public async Task DeleteCredential_deactivates_existing_secret()
    {
        await using var app = CreateApp();
        await SeedProviderAsync(app, "provider-a", "Provider A");

        var client = app.GetTestClient();
        await client.PutAsJsonAsync(
            "/account/providers/provider-a/credential",
            new { apiKey = "secret" });

        var response = await client.DeleteAsync(
            "/account/providers/provider-a/credential");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await using var db = await app.Services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        var stored = await db.ProviderCredentials.SingleAsync();
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task PutCredential_rejects_unknown_provider()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().PutAsJsonAsync(
            "/account/providers/missing/credential",
            new { apiKey = "secret" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutCredential_rejects_empty_api_key()
    {
        await using var app = CreateApp();
        await SeedProviderAsync(app, "provider-a", "Provider A");

        var response = await app.GetTestClient().PutAsJsonAsync(
            "/account/providers/provider-a/credential",
            new { apiKey = " " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static readonly Guid TestUserId = Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa");

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();
        builder.Configuration["CredentialEncryption:MasterKey"] = "endpoint-test-master-key";

        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        builder.Services.AddSingleton<AesGcmCredentialEncryption>();
        builder.Services.AddSingleton<ICredentialEncryption>(sp => sp.GetRequiredService<AesGcmCredentialEncryption>());
        builder.Services.AddSingleton<IProviderRegistry, TestProviderRegistry>();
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
        app.MapUserProviderEndpoints();

        app.Start();
        return app;
    }

    private static async Task SeedProviderAsync(
        WebApplication app,
        string id,
        string name,
        string? websiteUrl = null)
    {
        await using var db = await app.Services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();

        db.Providers.Add(new AiGateway.Domain.Providers.Provider(
            id,
            name,
            AiGateway.Domain.Providers.ProviderCategory.Direct,
            AiGateway.Domain.Providers.ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"),
            websiteUrl: websiteUrl is null ? null : new Uri(websiteUrl)));

        await db.SaveChangesAsync();
    }

    private sealed class TestProviderRegistry : IProviderRegistry
    {
        public IReadOnlyCollection<AiGateway.Domain.Providers.Provider> GetAll() => Array.Empty<AiGateway.Domain.Providers.Provider>();

        public AiGateway.Domain.Providers.Provider? Get(string providerId) => null;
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
                    new Claim(ClaimTypes.NameIdentifier,
                        Context.Request.Headers["X-Test-UserId"].FirstOrDefault() ?? TestUserId.ToString()),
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
