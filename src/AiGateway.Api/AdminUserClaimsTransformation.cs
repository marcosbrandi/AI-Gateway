using System.Security.Claims;
using AiGateway.Application.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AiGateway.Api;

public sealed class AdminUserClaimsTransformation(
    IAdminUserIdentityStore identityStore,
    IOptions<AuthGatewayConsumerOptions> authGatewayOptions) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var identities = principal.Identities.ToArray();
        var authenticatedIdentities = identities
            .Where(identity => identity.IsAuthenticated)
            .ToArray();

        if (authenticatedIdentities.Length == 0 ||
            !identities.Any(identity => identity.HasClaim(claim => claim.Type == "iss")))
            return principal;

        // Once an issuer claim is present, treat this as an OIDC-shaped principal:
        // remove all supplied consumer identity/authorization claims first. This
        // also prevents claims on secondary identities from surviving the mapping.
        foreach (var identity in identities)
        {
            RemoveClaims(identity, AiGatewayClaimTypes.LocalUserId);
            RemoveClaims(identity, ClaimTypes.Role);
            RemoveClaims(identity, "role");
            RemoveClaims(identity, "roles");
        }

        // Never combine iss from one ClaimsIdentity with sub/NameIdentifier from
        // another. The trusted issuer and opaque subject must belong to exactly
        // one authenticated identity. Multiple issuer-bearing identities fail closed.
        var issuerIdentities = authenticatedIdentities
            .Where(identity => !string.IsNullOrWhiteSpace(identity.FindFirst("iss")?.Value))
            .ToArray();

        if (issuerIdentities.Length != 1)
            return principal;

        var centralIdentity = issuerIdentities[0];
        var issuer = centralIdentity.FindFirst("iss")!.Value;

        // Jwt/OIDC handlers may preserve "sub" or map it to NameIdentifier.
        // In either case it remains an opaque string; it is never parsed as a GUID.
        var subject = centralIdentity.FindFirst("sub")?.Value
            ?? centralIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var configuredAuthority = authGatewayOptions.Value.Authority;
        var isConfiguredAuthGateway =
            !string.IsNullOrWhiteSpace(configuredAuthority) &&
            string.Equals(configuredAuthority, issuer, StringComparison.Ordinal);

        if (!isConfiguredAuthGateway || string.IsNullOrWhiteSpace(subject))
            return principal;

        var localUser = await identityStore.ResolveAsync(issuer, subject);
        if (localUser is null || !localUser.IsActive)
            return principal;

        centralIdentity.AddClaim(new Claim(
            AiGatewayClaimTypes.LocalUserId,
            localUser.UserId.ToString()));

        if (localUser.IsAdmin)
            centralIdentity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));

        return principal;
    }

    private static void RemoveClaims(ClaimsIdentity identity, string claimType)
    {
        foreach (var claim in identity.FindAll(claimType).ToArray())
            identity.RemoveClaim(claim);
    }
}
