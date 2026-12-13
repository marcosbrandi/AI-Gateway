using System.Security.Claims;
using AiGateway.Application.Security;

namespace AiGateway.Api;

public static class CurrentUserClaims
{
    public static bool TryGetLocalUserId(ClaimsPrincipal principal, out Guid userId)
    {
        ArgumentNullException.ThrowIfNull(principal);
        userId = Guid.Empty;

        var identities = principal.Identities.ToArray();

        // The local user claim is accepted only as a single value carried by
        // an authenticated identity. A copy on a secondary unauthenticated
        // identity, or duplicated values, fail closed instead of resolving
        // to whichever claim happens to be found first.
        var localUserClaims = identities
            .SelectMany(identity => identity.FindAll(AiGatewayClaimTypes.LocalUserId)
                .Select(claim => (Identity: identity, Claim: claim)))
            .ToArray();

        if (localUserClaims.Length > 0)
        {
            if (localUserClaims.Length != 1 || !localUserClaims[0].Identity.IsAuthenticated)
                return false;

            return Guid.TryParse(localUserClaims[0].Claim.Value, out userId) &&
                   userId != Guid.Empty;
        }

        // Compatibility for existing AI-Gateway cookie tickets only. OIDC subjects
        // from Auth-Gateway must be resolved through (iss, sub) and then projected
        // into LocalUserId; they are never parsed as local GUIDs.
        if (identities.Any(identity => identity.HasClaim(claim => claim.Type == "iss")))
            return false;

        var legacyClaims = identities
            .Where(identity => identity.IsAuthenticated &&
                               string.Equals(
                                   identity.AuthenticationType,
                                   AdminAuthenticationEndpoints.CookieScheme,
                                   StringComparison.Ordinal))
            .SelectMany(identity => identity.FindAll(ClaimTypes.NameIdentifier))
            .ToArray();

        if (legacyClaims.Length != 1)
            return false;

        return Guid.TryParse(legacyClaims[0].Value, out userId) && userId != Guid.Empty;
    }
}
