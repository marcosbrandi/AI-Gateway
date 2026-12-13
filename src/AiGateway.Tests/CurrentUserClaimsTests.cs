using System.Security.Claims;
using AiGateway.Application.Security;
using AiGateway.Api;

namespace AiGateway.Tests;

public sealed class CurrentUserClaimsTests
{
    [Fact]
    public void Local_user_id_claim_is_used_as_the_consumer_identity()
    {
        var expected = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(AiGatewayClaimTypes.LocalUserId, expected.ToString())],
            "AuthGateway.Bff"));

        Assert.True(CurrentUserClaims.TryGetLocalUserId(principal, out var actual));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Oidc_subject_is_never_parsed_as_a_local_guid()
    {
        var guidShapedSubject = Guid.NewGuid().ToString();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim("sub", guidShapedSubject),
                new Claim(ClaimTypes.NameIdentifier, guidShapedSubject)
            ],
            "AuthGateway.Bff"));

        Assert.False(CurrentUserClaims.TryGetLocalUserId(principal, out _));
    }

    [Fact]
    public void Oidc_subject_is_not_parsed_as_local_guid_even_on_legacy_cookie_scheme()
    {
        var guidShapedSubject = Guid.NewGuid().ToString();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim("sub", guidShapedSubject),
                new Claim(ClaimTypes.NameIdentifier, guidShapedSubject)
            ],
            AdminAuthenticationEndpoints.CookieScheme));

        Assert.False(CurrentUserClaims.TryGetLocalUserId(principal, out _));
    }

    [Fact]
    public void Local_user_id_claim_on_unauthenticated_secondary_identity_is_rejected()
    {
        var principal = new ClaimsPrincipal(
        [
            new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "Authenticated User")],
                "AuthGateway.Bff"),
            // No authentication type: this identity is not authenticated, so a
            // local user claim planted on it must never resolve.
            new ClaimsIdentity(
                [new Claim(AiGatewayClaimTypes.LocalUserId, Guid.NewGuid().ToString())])
        ]);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(principal, out _));
    }

    [Fact]
    public void Duplicated_local_user_id_claims_fail_closed()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(AiGatewayClaimTypes.LocalUserId, Guid.NewGuid().ToString()),
                new Claim(AiGatewayClaimTypes.LocalUserId, Guid.NewGuid().ToString())
            ],
            "AuthGateway.Bff"));

        Assert.False(CurrentUserClaims.TryGetLocalUserId(principal, out _));
    }

    [Fact]
    public void Legacy_ai_gateway_cookie_can_be_upgraded_from_its_local_name_identifier()
    {
        var expected = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, expected.ToString())],
            AdminAuthenticationEndpoints.CookieScheme));

        Assert.True(CurrentUserClaims.TryGetLocalUserId(principal, out var actual));
        Assert.Equal(expected, actual);
    }
}
