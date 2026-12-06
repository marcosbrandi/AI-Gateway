using System.Net;
using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

public sealed class AdminSessionRevocationTests
{
    [Fact]
    public async Task Inactive_admin_is_rejected_by_an_existing_cookie_session()
    {
        await using var app = CreateApp();
        var user = new AdminUser("admin@example.test", "Test Admin", "Test", "test-subject");
        await SaveUserAsync(app, user);

        var client = app.GetTestClient();
        await SignInAsync(client, user.Id);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/test/protected")).StatusCode);

        await UpdateUserAsync(app, user.Id, account => account.Deactivate());

        var revoked = await client.GetAsync("/test/protected");
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
    }

    [Fact]
    public async Task Demoted_admin_loses_admin_access_without_signing_out()
    {
        await using var app = CreateApp();
        var user = new AdminUser("admin@example.test", "Test Admin", "Test", "demoted-subject");
        await SaveUserAsync(app, user);

        var client = app.GetTestClient();
        await SignInAsync(client, user.Id);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/test/protected")).StatusCode);

        await UpdateUserAsync(app, user.Id, account => account.DemoteFromAdmin());

        var denied = await client.GetAsync("/test/protected");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Promoted_user_receives_admin_access_in_an_existing_cookie_session()
    {
        await using var app = CreateApp();
        var user = new AdminUser(
            "user@example.test",
            "Test User",
            "Test",
            "promoted-subject",
            isAdmin: false);
        await SaveUserAsync(app, user);

        var client = app.GetTestClient();
        await SignInAsync(client, user.Id);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/test/protected")).StatusCode);

        await UpdateUserAsync(app, user.Id, account => account.PromoteToAdmin());

        var authorized = await client.GetAsync("/test/protected");
        Assert.Equal(HttpStatusCode.OK, authorized.StatusCode);
    }

    [Fact]
    public async Task Legacy_cookie_scheme_rejects_a_central_oidc_principal_even_with_a_local_id_claim()
    {
        await using var app = CreateApp();
        var user = new AdminUser("admin@example.test", "Test Admin", "Test", "central-cookie-subject");
        await SaveUserAsync(app, user);

        var client = app.GetTestClient();
        var login = await client.GetAsync($"/test/login-central/{user.Id}");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.True(login.Headers.TryGetValues("Set-Cookie", out var setCookies));

        var cookie = setCookies!
            .Select(value => value.Split(';', 2)[0])
            .Single(value => value.StartsWith(
                "ai-gateway-admin=",
                StringComparison.OrdinalIgnoreCase));
        client.DefaultRequestHeaders.Add("Cookie", cookie);

        var denied = await client.GetAsync("/test/protected");
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
    }

    private static async Task SaveUserAsync(WebApplication app, AdminUser user)
    {
        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        db.AdminUsers.Add(user);
        await db.SaveChangesAsync();
    }

    private static async Task UpdateUserAsync(
        WebApplication app,
        Guid userId,
        Action<AdminUser> update)
    {
        await using var db = await app.Services
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
            .CreateDbContextAsync();
        var user = await db.AdminUsers.SingleAsync(item => item.Id == userId);
        update(user);
        await db.SaveChangesAsync();
    }

    private static async Task SignInAsync(HttpClient client, Guid userId)
    {
        var login = await client.GetAsync($"/test/login/{userId}");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.True(login.Headers.TryGetValues("Set-Cookie", out var setCookies));

        var cookie = setCookies!
            .Select(value => value.Split(';', 2)[0])
            .Single(value => value.StartsWith(
                "ai-gateway-admin=",
                StringComparison.OrdinalIgnoreCase));

        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Add("Cookie", cookie);
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();

        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        builder.Services.AddScoped<AdminCookieEvents>();

        builder.Services
            .AddAuthentication(AdminAuthenticationEndpoints.CookieScheme)
            .AddCookie(AdminAuthenticationEndpoints.CookieScheme, options =>
            {
                options.Cookie.Name = "ai-gateway-admin";
                options.EventsType = typeof(AdminCookieEvents);
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin"));

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGet("/test/login/{userId:guid}", async (
            Guid userId,
            HttpContext httpContext,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory) =>
        {
            await using var db = await dbContextFactory.CreateDbContextAsync();
            var user = await db.AdminUsers.SingleAsync(item => item.Id == userId);
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.ToString()),
                new(ClaimTypes.Name, user.DisplayName)
            };

            if (user.IsAdmin)
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));

            await httpContext.SignInAsync(
                AdminAuthenticationEndpoints.CookieScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, AdminAuthenticationEndpoints.CookieScheme)));

            return Results.Ok();
        });

        app.MapGet("/test/login-central/{userId:guid}", async (
            Guid userId,
            HttpContext httpContext) =>
        {
            var claims = new List<Claim>
            {
                new("iss", "https://identity.example.test/"),
                new("sub", "central-opaque-subject"),
                new(AiGatewayClaimTypes.LocalUserId, userId.ToString()),
                new(ClaimTypes.Role, "Admin")
            };

            await httpContext.SignInAsync(
                AdminAuthenticationEndpoints.CookieScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, AdminAuthenticationEndpoints.CookieScheme)));

            return Results.Ok();
        });

        app.MapGet("/test/protected", () => Results.Ok())
            .RequireAuthorization("Admin");

        app.Start();
        return app;
    }
}
