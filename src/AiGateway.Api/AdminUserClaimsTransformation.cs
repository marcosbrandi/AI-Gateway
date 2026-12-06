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

        if (!principal.Identities.Any(identity => identity.IsAuthenticated))
            return principal;

        var issuer = principal.FindFirst("iss")?.Value;
        if (string.IsNullOrWhiteSpace(issuer))
            return principal;

        // Jwt/OIDC handlers may preserve "sub" or map it to NameIdentifier.
        // In either case it remains an opaque string; it is never parsed as a GUID.
        var subject = principal.FindFirst("sub")?.Value
            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // Claims supplied by the central issuer are not consumer authorization.
        // Remove any client-local identity and role claims before resolving the
        // exact central identity against AI-Gateway's own database.
        var configuredAuthority = authGatewayOptions.Value.Authority;
        var isConfiguredAuthGateway =
            !string.IsNullOrWhiteSpace(configuredAuthority) &&
            string.Equals(configuredAuthority, issuer, StringComparison.Ordinal);
        foreach (var identity in principal.Identities)
        {
            RemoveClaims(identity, AiGatewayClaimTypes.LocalUserId);
            RemoveClaims(identity, ClaimTypes.Role);
            RemoveClaims(identity, "role");
            RemoveClaims(identity, "roles");
        }

        if (!isConfiguredAuthGateway || string.IsNullOrWhiteSpace(subject))
            return principal;

        var localUser = await identityStore.ResolveAsync(issuer, subject);
        if (localUser is null || !localUser.IsActive)
            return principal;

        var authenticatedIdentity = principal.Identities
            .FirstOrDefault(identity => identity.IsAuthenticated);
        if (authenticatedIdentity is not ClaimsIdentity claimsIdentity)
            return principal;

        claimsIdentity.AddClaim(new Claim(
            AiGatewayClaimTypes.LocalUserId,
            localUser.UserId.ToString()));

        if (localUser.IsAdmin)
            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));

        return principal;
    }

    private static void RemoveClaims(ClaimsIdentity identity, string claimType)
    {
        foreach (var claim in identity.FindAll(claimType).ToArray())
            identity.RemoveClaim(claim);
    }
}
