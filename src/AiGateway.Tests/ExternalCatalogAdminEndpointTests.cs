using Microsoft.Extensions.DependencyInjection;
using System.Net;
using AiGateway.Api;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;

namespace AiGateway.Tests;

public sealed class ExternalCatalogAdminEndpointTests
{
    [Theory]
    [InlineData("GET", "/internal/external-catalog")]
    [InlineData("GET", "/internal/external-catalog/runs")]
    [InlineData("GET", "/internal/external-catalog/runs/00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "/internal/external-catalog/synchronize")]
    public async Task All_external_catalog_admin_routes_require_admin_authorization(
        string method, string path)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services
            .AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, RejectAuthenticationHandler>("Test", _ => { });
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy => policy.RequireAuthenticatedUser().RequireRole("Admin"));

        await using var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapExternalCatalogAdmin();

        await app.StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed class RejectAuthenticationHandler(
        Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options,
        Microsoft.Extensions.Logging.ILoggerFactory logger,
        System.Text.Encodings.Web.UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
            Task.FromResult(AuthenticateResult.NoResult());
    }
}
