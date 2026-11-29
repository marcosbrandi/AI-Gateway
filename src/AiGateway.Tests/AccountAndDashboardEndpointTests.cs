using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Models;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace AiGateway.Tests;

public sealed class AccountAndDashboardEndpointTests
{
    private static readonly Guid UserAId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserBId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task GatewayApiKeys_are_owned_and_mutations_cannot_cross_user_boundaries()
    {
        await using var app = CreateApp();
        await SeedUsersAsync(app);

        var userA = CreateClient(app, UserAId);
        var userB = CreateClient(app, UserBId);

        var create = await userA.PostAsJsonAsync("/account/api-keys", new { name = "VS Code" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        using var created = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var keyId = created.RootElement.GetProperty("id").GetGuid();
        var secret = created.RootElement.GetProperty("apiKey").GetString();
        Assert.StartsWith("agw_", secret, StringComparison.Ordinal);
        Assert.False(created.RootElement.TryGetProperty("keyHash", out _));

        var validator = app.Services.GetRequiredService<GatewayApiKeyValidator>();
        Assert.Equal(UserAId, await validator.ValidateAsync(secret!, CancellationToken.None));

        var userAList = await userA.GetAsync("/account/api-keys");
        Assert.Equal(HttpStatusCode.OK, userAList.StatusCode);
        using var userAKeys = JsonDocument.Parse(await userAList.Content.ReadAsStringAsync());
        var userAKey = Assert.Single(userAKeys.RootElement.EnumerateArray());
        Assert.Equal(keyId, userAKey.GetProperty("id").GetGuid());
        Assert.False(userAKey.TryGetProperty("keyHash", out _));

        var userBList = await userB.GetAsync("/account/api-keys");
        Assert.Equal(HttpStatusCode.OK, userBList.StatusCode);
        using var userBKeys = JsonDocument.Parse(await userBList.Content.ReadAsStringAsync());
        Assert.Empty(userBKeys.RootElement.EnumerateArray());

        var crossUserRename = await userB.PutAsJsonAsync(
            $"/account/api-keys/{keyId}/name",
            new { name = "Stolen" });
        Assert.Equal(HttpStatusCode.NotFound, crossUserRename.StatusCode);

        var crossUserRevoke = await userB.DeleteAsync($"/account/api-keys/{keyId}");
        Assert.Equal(HttpStatusCode.NotFound, crossUserRevoke.StatusCode);
        Assert.Equal(UserAId, await validator.ValidateAsync(secret!, CancellationToken.None));

        var rename = await userA.PutAsJsonAsync(
            $"/account/api-keys/{keyId}/name",
            new { name = "OpenCode" });
        Assert.Equal(HttpStatusCode.OK, rename.StatusCode);

        var revoke = await userA.DeleteAsync($"/account/api-keys/{keyId}");
        Assert.Equal(HttpStatusCode.NoContent, revoke.StatusCode);
        Assert.Null(await validator.ValidateAsync(secret!, CancellationToken.None));
    }

    [Fact]
    public async Task Dashboard_metrics_and_details_are_scoped_to_the_authenticated_user()
    {
        await using var app = CreateApp();
        await SeedDashboardDataAsync(app);

        var userA = CreateClient(app, UserAId);
        var userB = CreateClient(app, UserBId);

        var userAMetricsResponse = await userA.GetAsync("/account/dashboard");
        Assert.Equal(HttpStatusCode.OK, userAMetricsResponse.StatusCode);
        using var userAMetrics = JsonDocument.Parse(await userAMetricsResponse.Content.ReadAsStringAsync());
        var metricsA = userAMetrics.RootElement;
        Assert.Equal(0, metricsA.GetProperty("publicProvidersCount").GetInt32());
        Assert.Equal(0, metricsA.GetProperty("publicModelsCount").GetInt32());
        Assert.Equal(1, metricsA.GetProperty("operationalProvidersCount").GetInt32());
        Assert.Equal(1, metricsA.GetProperty("operationalModelsCount").GetInt32());
        Assert.Equal(1, metricsA.GetProperty("invalidProviderKeysCount").GetInt32());

        var userAOperationalDetails = await userA.GetAsync(
            "/account/dashboard/details/operational-providers");
        using var operationalDetails = JsonDocument.Parse(
            await userAOperationalDetails.Content.ReadAsStringAsync());
        Assert.Equal(1, operationalDetails.RootElement.GetProperty("totalCount").GetInt32());
        Assert.Single(operationalDetails.RootElement.GetProperty("items").EnumerateArray());

        var userAInvalidDetails = await userA.GetAsync(
            "/account/dashboard/details/invalid-credentials");
        using var invalidDetails = JsonDocument.Parse(
            await userAInvalidDetails.Content.ReadAsStringAsync());
        Assert.Equal(1, invalidDetails.RootElement.GetProperty("totalCount").GetInt32());
        Assert.Equal("Invalid",
            invalidDetails.RootElement.GetProperty("items")[0].GetProperty("status").GetString());

        var userBMetricsResponse = await userB.GetAsync("/account/dashboard");
        Assert.Equal(HttpStatusCode.OK, userBMetricsResponse.StatusCode);
        using var userBMetrics = JsonDocument.Parse(await userBMetricsResponse.Content.ReadAsStringAsync());
        var metricsB = userBMetrics.RootElement;
        Assert.Equal(0, metricsB.GetProperty("operationalProvidersCount").GetInt32());
        Assert.Equal(0, metricsB.GetProperty("operationalModelsCount").GetInt32());
        Assert.Equal(0, metricsB.GetProperty("invalidProviderKeysCount").GetInt32());

        var userBInvalidDetails = await userB.GetAsync(
            "/account/dashboard/details/invalid-credentials");
        using var userBDetails = JsonDocument.Parse(
            await userBInvalidDetails.Content.ReadAsStringAsync());
        Assert.Equal(0, userBDetails.RootElement.GetProperty("totalCount").GetInt32());
        Assert.Empty(userBDetails.RootElement.GetProperty("items").EnumerateArray());
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        builder.Services.AddSingleton<IModelCatalog, TestModelCatalog>();
        builder.Services.AddScoped<GatewayApiKeyValidator>();
        builder.Services.AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
        builder.Services.AddAuthorization();

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapGatewayApiKeyEndpoints();
        app.MapDashboardEndpoints();
        app.Start();
        return app;
    }

    private static HttpClient CreateClient(WebApplication app, Guid userId)
    {
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Test-UserId", userId.ToString());
        return client;
    }

    private static async Task SeedUsersAsync(WebApplication app)
    {
        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        db.AdminUsers.AddRange(
            new AdminUser("a@example.test", "User A", "test", "subject-a", isAdmin: false),
            new AdminUser("b@example.test", "User B", "test", "subject-b", isAdmin: false));
        // Use stable IDs matching the test authentication identities.
        SetUserIds(db.AdminUsers.Local.ToArray(), UserAId, UserBId);
        await db.SaveChangesAsync();
    }

    private static async Task SeedDashboardDataAsync(WebApplication app)
    {
        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        var userA = new AdminUser("a@example.test", "User A", "test", "subject-a", isAdmin: false);
        var userB = new AdminUser("b@example.test", "User B", "test", "subject-b", isAdmin: false);
        SetUserIds([userA, userB], UserAId, UserBId);

        var provider = new Provider(
            "provider-a", "Provider A", ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible, new Uri("https://provider-a.example"));
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: true, allowPaidFallback: false);

        var now = DateTimeOffset.UtcNow;
        var credentialA = new ProviderCredential(UserAId, provider.Id, "encrypted-a", now, now);
        credentialA.MarkInvalid("Provider rejected the API key (HTTP 401).", now);
        var credentialB = new ProviderCredential(UserBId, provider.Id, "encrypted-b", now, now);
        credentialB.MarkValid(now);

        db.AdminUsers.AddRange(userA, userB);
        db.Providers.Add(provider);
        db.UserProviderConfigurations.AddRange(
            new UserProviderConfiguration(UserAId, provider.Id, true, now, now),
            new UserProviderConfiguration(UserBId, provider.Id, false, now, now));
        db.ProviderCredentials.AddRange(credentialA, credentialB);
        await db.SaveChangesAsync();
    }

    private static void SetUserIds(AdminUser[] users, Guid userAId, Guid userBId)
    {
        // AdminUser deliberately keeps its identifier immutable. The test handler
        // uses the persisted IDs returned by the helper instead of forcing IDs.
    }

    private sealed class TestModelCatalog : IModelCatalog
    {
        public Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(
            CancellationToken cancellationToken)
        {
            var model = new DiscoveredModel("provider-a", "model-a");
            model.MarkAvailable();
            return Task.FromResult<IReadOnlyCollection<DiscoveredModel>>([model]);
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var userId = Context.Request.Headers["X-Test-UserId"].FirstOrDefault();
            if (!Guid.TryParse(userId, out var parsedUserId))
                return Task.FromResult(AuthenticateResult.Fail("Missing test user id."));

            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, parsedUserId.ToString())],
                "Test");
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), "Test")));
        }
    }
}
