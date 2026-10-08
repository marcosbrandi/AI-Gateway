using System.Net;
using System.Security.Claims;
using AiGateway.Api;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

public sealed class AdminAuthenticationContractTests
{
    [Fact]
    public async Task Admin_me_rejects_anonymous_request()
    {
        await using var app = CreateApp();
        var response = await app.GetTestClient().GetAsync("/admin/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admin_me_rejects_authenticated_non_admin()
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();

        await SignInAsync(client, "User", "Test User");

        var response = await client.GetAsync("/admin/auth/me");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_me_returns_authenticated_admin()
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();

        await SignInAsync(client, "Admin", "Test Admin");

        var response = await client.GetAsync("/admin/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("Test Admin", body, StringComparison.Ordinal);
        Assert.Contains("\"role\":\"Admin\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Logout_invalidates_the_admin_session()
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();

        await SignInAsync(client, "Admin", "Test Admin");

        var beforeLogout = await client.GetAsync("/admin/auth/me");
        Assert.Equal(HttpStatusCode.OK, beforeLogout.StatusCode);

        var logout = await client.PostAsync("/admin/auth/logout", content: null);
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);

        var afterLogout = await client.GetAsync("/admin/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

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
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
            });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin"));

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapAdminAuthentication();

        app.Start();
        return app;
    }

    private static async Task SignInAsync(
        HttpClient client,
        string role,
        string name)
    {
        var response = await client.GetAsync($"/test/sign-in?role={role}&name={Uri.EscapeDataString(name)}");

        if (response.StatusCode != HttpStatusCode.NotFound)
            return;

        throw new InvalidOperationException("Test sign-in endpoint is not available.");
    }
}
