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
        endpoints.MapGet("/admin/auth/login/{provider}", (
            string provider,
            HttpContext httpContext,
            IConfiguration configuration) =>
        {
            var scheme = ResolveScheme(provider);

            if (scheme is null || !IsProviderConfigured(provider, configuration))
                return Results.NotFound();

            var returnUrl = httpContext.Request.Query["returnUrl"].ToString();

            if (string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/'))
                returnUrl = "/";

            var properties = new AuthenticationProperties
            {
                RedirectUri = $"/admin/auth/callback/{provider}"
            };

            properties.Items["returnUrl"] = returnUrl;

            return Results.Challenge(properties, new[] { scheme });
        }).AllowAnonymous();

        endpoints.MapGet("/admin/auth/callback/{provider}", async (
            string provider,
            HttpContext httpContext,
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

            var returnUrl = result.Properties?.Items.TryGetValue("returnUrl", out var value) == true
                ? value
                : "/";

            if (string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/'))
                returnUrl = "/";

            return Results.Redirect(returnUrl);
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
