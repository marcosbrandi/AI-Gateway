using System.Net;
using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

public sealed class AdminExternalCallbackTests
{
    [Fact]
    public async Task External_callback_reads_ticket_from_external_cookie_and_establishes_admin_session()
    {
        await using var app = CreateApp();
        using var client = app.GetTestClient();

        var externalSignIn = await client.GetAsync("/test/sign-in-external");
        Assert.Equal(HttpStatusCode.OK, externalSignIn.StatusCode);

        var externalCookie = GetCookie(externalSignIn, ".AspNetCore.External");
        client.DefaultRequestHeaders.Add("Cookie", externalCookie);

        var callback = await client.GetAsync("/admin/auth/callback/github");

        Assert.Equal(HttpStatusCode.Redirect, callback.StatusCode);
        Assert.Equal(
            new Uri("https://admin.example.test/"),
            callback.Headers.Location);

        var adminCookie = GetCookie(callback, "ai-gateway-admin");
        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Add("Cookie", adminCookie);

        var session = await client.GetAsync("/admin/auth/me");

        Assert.Equal(HttpStatusCode.OK, session.StatusCode);
        var body = await session.Content.ReadAsStringAsync();
        Assert.Contains("admin@example.com", body, StringComparison.Ordinal);
        Assert.Contains("GitHub Administrator", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task External_callback_rejects_ticket_from_a_different_provider()
    {
        await using var app = CreateApp();
        using var client = app.GetTestClient();

        var externalSignIn = await client.GetAsync("/test/sign-in-external?provider=google");
        Assert.Equal(HttpStatusCode.OK, externalSignIn.StatusCode);

        var externalCookie = GetCookie(externalSignIn, ".AspNetCore.External");
        client.DefaultRequestHeaders.Add("Cookie", externalCookie);

        var callback = await client.GetAsync("/admin/auth/callback/github");

        Assert.Equal(HttpStatusCode.Unauthorized, callback.StatusCode);
        var adminCookies = callback.Headers.TryGetValues("Set-Cookie", out var cookies)
            ? cookies.Where(value => value.StartsWith(
                "ai-gateway-admin=",
                StringComparison.OrdinalIgnoreCase)).ToArray()
            : Array.Empty<string>();

        Assert.Empty(adminCookies);
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();

        builder.Configuration["Authentication:GitHub:ClientId"] = "github-client-id";
        builder.Configuration["Authentication:GitHub:ClientSecret"] = "github-client-secret";
        builder.Configuration["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com";
        builder.Configuration["AiGateway:AdminOrigin"] = "https://admin.example.test";

        var databaseOptions = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        builder.Services.AddSingleton<IDbContextFactory<AiGatewayDbContext>>(
            new TestDbContextFactory(databaseOptions));
        builder.Services.AddSingleton<AdminAuthenticationService>();
        builder.Services.AddExternalAuthenticationProviders();

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AdminAuthenticationEndpoints.CookieScheme;
                options.DefaultSignInScheme = AdminAuthenticationEndpoints.CookieScheme;
                options.DefaultChallengeScheme = AdminAuthenticationEndpoints.CookieScheme;
            })
            .AddCookie(AdminAuthenticationEndpoints.CookieScheme, options =>
            {
                options.Cookie.Name = "ai-gateway-admin";
            })
            .AddCookie("External", options =>
            {
                options.Cookie.Name = ".AspNetCore.External";
            })
            // The real GitHub handler is a remote handler. A separate cookie
            // scheme here ensures the callback cannot accidentally authenticate
            // a ticket from the provider scheme instead of the External cookie.
            .AddCookie("GitHub");

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin"));

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapAdminAuthentication();

        app.MapGet("/test/sign-in-external", async (
            HttpContext context,
            string provider = "github") =>
        {
            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "github-user-123"),
                new Claim(ClaimTypes.Email, "admin@example.com"),
                new Claim(ClaimTypes.Name, "GitHub Administrator"),
                new Claim("ai_gateway_email_verified", "true")
            ],
            "External");

            var properties = new AuthenticationProperties();
            properties.Items["ai_gateway_provider"] = provider;

            await context.SignInAsync(
                "External",
                new ClaimsPrincipal(identity),
                properties);

            return Results.Ok();
        });

        app.Start();
        return app;
    }

    private static string GetCookie(HttpResponseMessage response, string cookieName)
    {
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var setCookies));

        var cookie = setCookies!
            .Select(value => value.Split(';', 2)[0])
            .SingleOrDefault(value => value.StartsWith(
                cookieName + "=",
                StringComparison.OrdinalIgnoreCase));

        Assert.False(string.IsNullOrWhiteSpace(cookie));
        return cookie!;
    }

    private sealed class TestDbContextFactory(
        DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() =>
            new(options);

        public Task<AiGatewayDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
