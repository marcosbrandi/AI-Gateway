using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AiGateway.Api;

/// <summary>
/// Rejects cross-origin state-changing requests authenticated by the browser session.
/// CORS alone is not a CSRF defense for simple requests, and SameSite=Lax does not
/// isolate sibling subdomains that share a registrable site.
/// </summary>
public static class BrowserRequestOriginGuard
{
    public static IApplicationBuilder UseBrowserRequestOriginGuard(
        this IApplicationBuilder app,
        IConfiguration configuration) =>
        app.Use(async (context, next) =>
        {
            if (!IsUnsafeMethod(context.Request.Method) ||
                !context.User.Identities.Any(identity =>
                    identity.IsAuthenticated &&
                    string.Equals(
                        identity.AuthenticationType,
                        AdminAuthenticationEndpoints.CookieScheme,
                        StringComparison.Ordinal)))
            {
                await next(context);
                return;
            }

            if (!IsAllowedOrigin(context, configuration))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "The browser request origin is not allowed."
                });
                return;
            }

            await next(context);
        });

    internal static bool IsAllowedOrigin(
        HttpContext context,
        IConfiguration configuration)
    {
        var originValue = context.Request.Headers.Origin.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(originValue))
        {
            var referer = context.Request.Headers.Referer.FirstOrDefault();
            if (!Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
                return false;

            originValue = refererUri.GetLeftPart(UriPartial.Authority);
        }

        if (!Uri.TryCreate(originValue, UriKind.Absolute, out var originUri) ||
            (originUri.Scheme != Uri.UriSchemeHttp &&
             originUri.Scheme != Uri.UriSchemeHttps) ||
            !string.IsNullOrEmpty(originUri.UserInfo))
            return false;

        var normalizedOrigin = originUri.GetLeftPart(UriPartial.Authority);
        var requestOrigin = $"{context.Request.Scheme}://{context.Request.Host}";

        if (string.Equals(
                normalizedOrigin,
                requestOrigin,
                StringComparison.OrdinalIgnoreCase))
            return true;

        return AdminOrigins.GetAll(configuration).Any(configuredOrigin =>
            Uri.TryCreate(configuredOrigin, UriKind.Absolute, out var configuredUri) &&
            (configuredUri.Scheme == Uri.UriSchemeHttp ||
             configuredUri.Scheme == Uri.UriSchemeHttps) &&
            string.IsNullOrEmpty(configuredUri.UserInfo) &&
            string.Equals(
                normalizedOrigin,
                configuredUri.GetLeftPart(UriPartial.Authority),
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsUnsafeMethod(string method) =>
        !HttpMethods.IsGet(method) &&
        !HttpMethods.IsHead(method) &&
        !HttpMethods.IsOptions(method) &&
        !HttpMethods.IsTrace(method);
}
