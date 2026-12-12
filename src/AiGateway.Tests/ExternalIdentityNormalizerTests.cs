using System.Security.Claims;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Tests;

public sealed class ExternalIdentityNormalizerTests
{
    [Theory]
    [InlineData("Google", "google", "google-subject", "USER@EXAMPLE.COM", "Google User")]
    [InlineData("github", "github", "12345", "user@example.com", "GitHub User")]
    [InlineData(" Microsoft ", "microsoft", "ms-subject", "user@example.com", "Microsoft User")]
    public void Normalize_returns_a_canonical_external_identity(
        string provider,
        string expectedProvider,
        string subject,
        string email,
        string displayName)
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, subject),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, displayName),
                new Claim("ai_gateway_email_verified", "true")
            ]));

        var identity = ExternalIdentityNormalizer.Normalize(provider, principal);

        Assert.NotNull(identity);
        Assert.Equal(expectedProvider, identity.Provider);
        Assert.Equal(subject, identity.Subject);
        Assert.Equal(email.Trim(), identity.Email);
        Assert.Equal(displayName, identity.DisplayName);
    }

    [Fact]
    public void Normalize_falls_back_to_email_for_missing_display_name()
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "subject"),
                new Claim(ClaimTypes.Email, "user@example.com"),
                new Claim("ai_gateway_email_verified", "true")
            ]));

        var identity = ExternalIdentityNormalizer.Normalize("google", principal);

        Assert.NotNull(identity);
        Assert.Equal("user@example.com", identity.DisplayName);
    }

    [Fact]
    public void Normalize_rejects_missing_subject_or_email()
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "subject")
            ]));

        Assert.Null(
            ExternalIdentityNormalizer.Normalize("google", principal));
    }

    [Fact]
    public void Normalize_rejects_missing_provider()
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "subject"),
                new Claim(ClaimTypes.Email, "user@example.com")
            ]));

        Assert.Null(
            ExternalIdentityNormalizer.Normalize(" ", principal));
    }
}
