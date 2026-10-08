using System.Security.Claims;

namespace AiGateway.Infrastructure.Security;

public sealed record ExternalIdentity(
    string Provider,
    string Subject,
    string Email,
    string DisplayName);

public static class ExternalIdentityNormalizer
{
    public static ExternalIdentity? Normalize(
        string provider,
        ClaimsPrincipal principal)
    {
        var canonicalProvider = NormalizeProvider(provider);
        if (canonicalProvider is null)
            return null;

        var subject = principal.FindFirstValue(ClaimTypes.NameIdentifier)?.Trim();
        var email = principal.FindFirstValue(ClaimTypes.Email)?.Trim();
        var displayName =
            principal.Identity?.Name?.Trim() ??
            principal.FindFirstValue(ClaimTypes.Name)?.Trim() ??
            principal.FindFirstValue(ClaimTypes.GivenName)?.Trim();

        if (string.IsNullOrWhiteSpace(subject) ||
            string.IsNullOrWhiteSpace(email))
            return null;

        return new ExternalIdentity(
            canonicalProvider,
            subject,
            email,
            string.IsNullOrWhiteSpace(displayName) ? email : displayName);
    }

    public static string? NormalizeProvider(string provider) =>
        provider.Trim().ToLowerInvariant() switch
        {
            "google" => "google",
            "github" => "github",
            _ => null
        };
}
