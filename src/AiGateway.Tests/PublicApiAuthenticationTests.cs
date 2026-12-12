using AiGateway.Api;

namespace AiGateway.Tests;

public sealed class PublicApiAuthenticationTests
{
    [Theory]
    [InlineData("Bearer secret", "secret", true)]
    [InlineData("bearer secret", "secret", true)]
    [InlineData("Bearer secret ", "secret", true)]
    [InlineData("Basic secret", "secret", false)]
    [InlineData("Bearer wrong", "secret", false)]
    [InlineData("", "secret", false)]
    public void IsBearerTokenValid_ReturnsExpectedResult(
        string authorization,
        string expectedKey,
        bool expected)
    {
        Assert.Equal(
            expected,
            GatewayApiAuthentication.IsBearerTokenValid(authorization, expectedKey));
    }
}
