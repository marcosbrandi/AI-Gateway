using System.Security.Claims;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace AiGateway.Api;

public static class AdminAuthenticationEndpoints
{
    public const string CookieScheme = "AiGateway.Admin";

    public static IEndpointRouteBuilder MapAdminAuthentication(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/admin/auth/dev-login", async (
            HttpContext httpContext,
            IConfiguration configuration,
            [FromServices] IWebHostEnvironment environment,
            [FromServices] AdminAuthenticationService authenticationService,
            CancellationToken cancellationToken) =>
        {
            // Fail closed: Development alone is not enough. The bypass
            // also requires the explicit AiGateway:DevelopmentAuth:Enabled
            // opt-in, so a Development instance reachable on a network does
            // not offer passwordless Admin by default.
            if (!environment.IsDevelopment() ||
                !configuration.GetValue<bool>("AiGateway:DevelopmentAuth:Enabled"))
                return Results.NotFound();

            var user = await authenticationService.AuthenticateDevelopmentAsync(cancellationToken);

            if (user is null)
                return Results.Unauthorized();

            await SignInAdminAsync(httpContext, user);

            // The Admin UI is hosted on its own origin, so a relative redirect would
            // land the browser on the API host after the cookie is issued.
            return Results.Redirect(AdminOrigins.GetPrimary(configuration) ?? "/");
        }).AllowAnonymous()
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy);

        endpoints.MapGet("/admin/auth/providers", (
            IConfiguration configuration,
            [FromServices] IExternalAuthenticationProviderRegistry providerRegistry) =>
        {
            var providers = providerRegistry.All
                .Select(provider => new
                {
                    id = provider.Id,
                    displayName = provider.Scheme,
                    configured = IsProviderConfigured(provider, configuration)
                })
                .ToArray();

            return Results.Ok(new { providers });
        }).AllowAnonymous()
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy);

        endpoints.MapGet("/admin/auth/login/{provider}", (
            string provider,
            HttpContext httpContext,
            IConfiguration configuration,
            [FromServices] IExternalAuthenticationProviderRegistry providerRegistry) =>
        {
            if (!providerRegistry.TryGet(provider, out var providerDefinition) ||
                !IsProviderConfigured(providerDefinition, configuration))
                return Results.NotFound();

            // Bind the temporary External ticket to the provider that initiated
            // this challenge. The callback route alone is not proof of the issuer.
            var properties = new AuthenticationProperties
            {
                RedirectUri = BuildExternalCallbackRedirectUri(
                    httpContext.Request.PathBase,
                    providerDefinition.Id)
            };
            properties.Items["ai_gateway_provider"] = providerDefinition.Id;

            return Results.Challenge(properties, new[] { providerDefinition.Scheme });
        }).AllowAnonymous()
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy);

        endpoints.MapGet("/admin/auth/callback/{provider}", async (
            string provider,
            HttpContext httpContext,
            [FromServices] IConfiguration configuration,
            [FromServices] IExternalAuthenticationProviderRegistry providerRegistry,
            [FromServices] AdminAuthenticationService authenticationService,
            CancellationToken cancellationToken) =>
        {
            if (!providerRegistry.TryGet(provider, out var providerDefinition) ||
                !IsProviderConfigured(providerDefinition, configuration))
                return Results.NotFound();

            var result = await httpContext.AuthenticateAsync("External");

            if (!result.Succeeded || result.Principal is null)
                return Results.Unauthorized();

            var ticketProvider =
                result.Properties is not null &&
                result.Properties.Items.TryGetValue(
                    "ai_gateway_provider",
                    out var configuredProvider)
                    ? configuredProvider
                    : null;

            if (!string.Equals(
                    ticketProvider,
                    providerDefinition.Id,
                    StringComparison.OrdinalIgnoreCase))
            {
                await httpContext.SignOutAsync("External");
                return Results.Unauthorized();
            }

            var user = await authenticationService.AuthenticateExternalAsync(
                providerDefinition.Id,
                result.Principal,
                cancellationToken);

            if (user is null)
                return Results.Forbid();

            await SignInAdminAsync(httpContext, user);

            await httpContext.SignOutAsync("External");

            var adminOrigin = AdminOrigins.GetPrimary(configuration);

            if (string.IsNullOrWhiteSpace(adminOrigin))
                return Results.Redirect("/");

            return Results.Redirect(adminOrigin);
        }).AllowAnonymous()
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy);

        endpoints.MapGet("/admin/auth/me", (ClaimsPrincipal user) =>
        {
            var email = user.FindFirstValue(ClaimTypes.Email);
            var name = user.FindFirstValue(ClaimTypes.Name);

            return Results.Ok(new
            {
                id = CurrentUserClaims.TryGetLocalUserId(user, out var localUserId) ? localUserId.ToString() : null,
                email,
                name,
                role = user.IsInRole("Admin") ? "Admin" : "User",
                isAdmin = user.IsInRole("Admin"),
                approvalStatus = user.FindFirstValue(AiGatewayClaimTypes.AccountApprovalStatus)
            });
        }).RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.AccountPolicy);

        endpoints.MapPost("/admin/auth/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieScheme);
            return Results.Ok();
        }).RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.AccountPolicy);

        return endpoints;
    }

    public static string BuildExternalCallbackRedirectUri(
        PathString pathBase,
        string providerId) =>
        pathBase.Add(new PathString($"/admin/auth/callback/{providerId}")).ToString();

    private static async Task SignInAdminAsync(HttpContext httpContext, AdminUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(AiGatewayClaimTypes.LocalUserId, user.Id.ToString()),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Email, user.Email),
            new(AiGatewayClaimTypes.AccountApprovalStatus, user.ApprovalStatus.ToString())
        };

        if (user.IsAdmin)
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));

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

    private static bool IsProviderConfigured(
        ExternalAuthenticationProviderDescriptor provider,
        IConfiguration configuration) =>
        provider.RequiredConfigurationKeys.All(
            key => !string.IsNullOrWhiteSpace(configuration[key]));
}
