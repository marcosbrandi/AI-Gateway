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

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, ProviderFailureCategory.Authentication)]
    [InlineData(HttpStatusCode.Forbidden, ProviderFailureCategory.Authentication)]
    [InlineData(HttpStatusCode.TooManyRequests, ProviderFailureCategory.RateLimit)]
    [InlineData(HttpStatusCode.RequestTimeout, ProviderFailureCategory.Timeout)]
    [InlineData(HttpStatusCode.BadGateway, ProviderFailureCategory.Upstream)]
    [InlineData(HttpStatusCode.ServiceUnavailable, ProviderFailureCategory.Upstream)]
    [InlineData(HttpStatusCode.BadRequest, ProviderFailureCategory.Client)]
    [InlineData(HttpStatusCode.NotFound, ProviderFailureCategory.Client)]
    public void Http_failures_are_classified_by_cause(
        HttpStatusCode statusCode,
        ProviderFailureCategory expected)
    {
        Assert.Equal(expected, ProviderHealthPolicy.ClassifyFailure(statusCode));
    }

    [Fact]
    public void Transport_and_timeout_exceptions_are_classified_separately()
    {
        Assert.Equal(
            ProviderFailureCategory.Transport,
            ProviderHealthPolicy.ClassifyException(new HttpRequestException("connection failed")));

        Assert.Equal(
            ProviderFailureCategory.Timeout,
            ProviderHealthPolicy.ClassifyException(new TaskCanceledException("timeout")));

        Assert.Equal(
            ProviderFailureCategory.Unknown,
            ProviderHealthPolicy.ClassifyException(new InvalidOperationException("configuration error")));
    }
}
