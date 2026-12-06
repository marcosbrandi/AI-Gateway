using System.Security.Claims;
using AiGateway.Application.Security;

namespace AiGateway.Api;

public static class CurrentUserClaims
{
    public static bool TryGetLocalUserId(ClaimsPrincipal principal, out Guid userId)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var value = principal.FindFirstValue(AiGatewayClaimTypes.LocalUserId);

        // Compatibility for existing AI-Gateway cookie tickets only. OIDC subjects
        // from Auth-Gateway must be resolved through (iss, sub) and then projected
        // into LocalUserId; they are never parsed as local GUIDs.
        if (string.IsNullOrWhiteSpace(value) &&
            principal.FindFirst("iss") is null &&
            string.Equals(
                principal.Identity?.AuthenticationType,
                AdminAuthenticationEndpoints.CookieScheme,
                StringComparison.Ordinal))
            value = principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out userId) && userId != Guid.Empty;
    }
}
