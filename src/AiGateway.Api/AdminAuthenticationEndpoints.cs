using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authentication.Google;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Api;

public static class AdminAuthenticationEndpoints
{
    public const string CookieScheme = "AiGateway.Admin";

    public static IEndpointRouteBuilder MapAdminAuthentication(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/admin/auth/dev-login", async (
            HttpContext httpContext,
            IWebHostEnvironment environment,
            AdminAuthenticationService authenticationService,
            CancellationToken cancellationToken) =>
        {
            if (!environment.IsDevelopment())
                return Results.NotFound();

            var user = await authenticationService.AuthenticateDevelopmentAsync(cancellationToken);

            if (user is null)
                return Results.Unauthorized();

            await SignInAdminAsync(httpContext, user);

            return Results.Redirect("/");
        }).AllowAnonymous();

        endpoints.MapGet("/admin/auth/login/{provider}", (
            string provider,
            HttpContext httpContext,
            IConfiguration configuration) =>
        {
            var scheme = ResolveScheme(provider);

            if (scheme is null || !IsProviderConfigured(provider, configuration))
                return Results.NotFound();

            var properties = new AuthenticationProperties
            {
                RedirectUri = $"/admin/auth/callback/{provider}"
            };

            return Results.Challenge(properties, new[] { scheme });
        }).AllowAnonymous();

        endpoints.MapGet("/admin/auth/callback/{provider}", async (
            string provider,
            HttpContext httpContext,
            IConfiguration configuration,
            AdminAuthenticationService authenticationService,
            CancellationToken cancellationToken) =>
        {
            var scheme = ResolveScheme(provider);

            if (scheme is null)
                return Results.NotFound();

            var result = await httpContext.AuthenticateAsync(scheme);

            if (!result.Succeeded || result.Principal is null)
                return Results.Unauthorized();

            var user = await authenticationService.AuthenticateExternalAsync(
                provider,
                result.Principal,
                cancellationToken);

            if (user is null)
                return Results.Forbid();

            await SignInAdminAsync(httpContext, user);

            var identity = new ClaimsIdentity(
                claims,
                CookieScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(
                CookieScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    AllowRefresh = true
                });

            await httpContext.SignOutAsync(scheme);

            var adminOrigin = configuration["AiGateway:AdminOrigin"];

            if (string.IsNullOrWhiteSpace(adminOrigin))
                return Results.Redirect("/");

            return Results.Redirect(adminOrigin);
        }).AllowAnonymous();

        endpoints.MapGet("/admin/auth/me", (ClaimsPrincipal user) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = user.FindFirstValue(ClaimTypes.Email);
            var name = user.FindFirstValue(ClaimTypes.Name);

            return Results.Ok(new
            {
                id = userId,
                email,
                name,
                role = "Admin"
            });
        }).RequireAuthorization("Admin");

        endpoints.MapPost("/admin/auth/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieScheme);
            return Results.Ok();
        }).RequireAuthorization("Admin");

        return endpoints;
    }

    private static async Task SignInAdminAsync(HttpContext httpContext, AdminUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieScheme,
            ClaimTypes.Name,
            ClaimTypes.Role);

        await httpContext.SignInAsync(
            CookieScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            });
    }

    private static string? ResolveScheme(string provider) =>
        provider.ToLowerInvariant() switch
        {
            "google" => "Google",
            "github" => "GitHub",
            _ => null
        };

    private static bool IsProviderConfigured(
        string provider,
        IConfiguration configuration) =>
        provider.ToLowerInvariant() switch
        {
            "google" =>
                !string.IsNullOrWhiteSpace(configuration["Authentication:Google:ClientId"]) &&
                !string.IsNullOrWhiteSpace(configuration["Authentication:Google:ClientSecret"]),
            "github" =>
                !string.IsNullOrWhiteSpace(configuration["Authentication:GitHub:ClientId"]) &&
                !string.IsNullOrWhiteSpace(configuration["Authentication:GitHub:ClientSecret"]),
            _ => false
        };
}
