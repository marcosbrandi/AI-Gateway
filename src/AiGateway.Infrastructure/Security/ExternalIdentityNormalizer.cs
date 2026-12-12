using System.Security.Claims;

namespace AiGateway.Infrastructure.Security;

public sealed record ExternalIdentity(string Provider, string Subject, string Email, string DisplayName);

public static class ExternalIdentityNormalizer
{
    public static ExternalIdentity? Normalize(string provider, ClaimsPrincipal principal)
    {
        var canonicalProvider = NormalizeProvider(provider);
        if (canonicalProvider is null)
            return null;

        var subject = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value.Trim();
        var email = principal.FindFirst(ClaimTypes.Email)?.Value.Trim();
        var displayName =
            principal.Identity?.Name?.Trim() ??
            principal.FindFirst(ClaimTypes.Name)?.Value.Trim() ??
            principal.FindFirst(ClaimTypes.GivenName)?.Value.Trim();
        var emailVerified = principal.FindFirst("ai_gateway_email_verified")?.Value;

        if (string.IsNullOrWhiteSpace(subject) ||
            string.IsNullOrWhiteSpace(email) ||
            !string.Equals(emailVerified, "true", StringComparison.OrdinalIgnoreCase))
            return null;

        return new ExternalIdentity(canonicalProvider, subject, email,
            string.IsNullOrWhiteSpace(displayName) ? email : displayName);
    }

    public static string? NormalizeProvider(string? provider) =>
        string.IsNullOrWhiteSpace(provider) ? null : provider.Trim().ToLowerInvariant();
}
