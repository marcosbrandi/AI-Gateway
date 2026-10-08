using System.Net;
using System.Security.Claims;
using AiGateway.Api;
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

        var userId = Guid.NewGuid();

        await using (var db = await app.Services
                         .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
                         .CreateDbContextAsync())
        {
            var user = new AdminUser(
                "admin@example.test",
                "Test Admin",
                "Test",
                "test-subject");

            userId = user.Id;
            db.AdminUsers.Add(user);
            await db.SaveChangesAsync();
        }

        var client = app.GetTestClient();

        var login = await client.GetAsync($"/test/login/{userId}");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        Assert.True(
            login.Headers.TryGetValues("Set-Cookie", out var setCookies));

        var adminCookie = setCookies!
            .Select(value => value.Split(';', 2)[0])
            .Single(value => value.StartsWith(
                "ai-gateway-admin=",
                StringComparison.OrdinalIgnoreCase));

        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Add("Cookie", adminCookie);

        var authenticated = await client.GetAsync("/test/protected");
        Assert.Equal(HttpStatusCode.OK, authenticated.StatusCode);

        await using (var db = await app.Services
                         .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
                         .CreateDbContextAsync())
        {
            var user = await db.AdminUsers.SingleAsync(item => item.Id == userId);
            user.Deactivate();
            await db.SaveChangesAsync();
        }

        var revoked = await client.GetAsync("/test/protected");

        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
        Assert.Contains(
            "ai-gateway-admin",
            string.Join(
                ";",
                revoked.Headers.TryGetValues("Set-Cookie", out var cookies)
                    ? cookies
                    : Array.Empty<string>()),
            StringComparison.OrdinalIgnoreCase);
    }

    private static WebApplication CreateApp()
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        builder.Services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        builder.Services.AddScoped<AdminCookieEvents>();

        builder.Services
            .AddAuthentication("Admin")
            .AddCookie("Admin", options =>
            {
                options.Cookie.Name = "ai-gateway-admin";
                options.EventsType = typeof(AdminCookieEvents);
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

        app.MapGet("/test/login/{userId:guid}", async (
            Guid userId,
            HttpContext httpContext) =>
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, "Test Admin"),
                new Claim(ClaimTypes.Role, "Admin")
            };

            await httpContext.SignInAsync(
                "Admin",
                new ClaimsPrincipal(
                    new ClaimsIdentity(claims, "Admin")));

            return Results.Ok();
        });

        app.MapGet("/test/protected", () => Results.Ok())
            .RequireAuthorization("Admin");

        app.Start();
        return app;
    }
}
