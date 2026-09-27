using System.Net;
using AiGateway.Application.Health;

namespace AiGateway.Tests;

public sealed class ProviderHealthPolicyTests
{
    [Theory]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public void Retryable_http_failures_are_health_failures(HttpStatusCode statusCode)
    {
        Assert.True(ProviderHealthPolicy.IsRetryableFailure(statusCode));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    public void Ordinary_client_failures_are_not_health_failures(HttpStatusCode statusCode)
    {
        Assert.False(ProviderHealthPolicy.IsRetryableFailure(statusCode));
    }

    [Fact]
    public void Request_exceptions_are_retryable_health_failures()
    {
        Assert.True(ProviderHealthPolicy.IsRetryableException(
            new HttpRequestException("connection failed")));

        Assert.True(ProviderHealthPolicy.IsRetryableException(
            new TaskCanceledException("timeout")));
    }
}
