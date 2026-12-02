using System.Net;
using System.Net.Http.Headers;
using AiGateway.Application.Quota;
using AiGateway.Domain.Quota;
using Xunit;

namespace AiGateway.Tests;

public sealed class QuotaHeaderParserTests
{
    private static readonly Guid TestUserId = Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa");
    [Fact]
    public void Parses_request_and_token_headers()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add("x-ratelimit-limit-requests", "60");
        response.Headers.Add("x-ratelimit-remaining-requests", "47");
        response.Headers.Add("x-ratelimit-used-requests", "13");
        response.Headers.Add("x-ratelimit-reset-requests", "30");
        response.Headers.Add("x-ratelimit-limit-tokens", "6000");
        response.Headers.Add("x-ratelimit-remaining-tokens", "4200");

        var observedAt = new DateTimeOffset(2026, 9, 26, 21, 0, 0, TimeSpan.Zero);
        var result = QuotaHeaderParser.Parse(
            TestUserId,
            "groq",
            "model-a",
            response.Headers,
            response.StatusCode,
            observedAt);

        var requests = result.Single(x => x.Unit == QuotaUnit.Requests);
        var tokens = result.Single(x => x.Unit == QuotaUnit.Tokens);

        Assert.Equal(60, requests.Limit);
        Assert.Equal(47, requests.Remaining);
        Assert.Equal(13, requests.Used);
        Assert.Equal(observedAt.AddSeconds(30), requests.ResetAt);
        Assert.Equal(6000, tokens.Limit);
        Assert.Equal(4200, tokens.Remaining);
        Assert.Equal(QuotaConfidence.Observed, requests.Confidence);
        Assert.Equal<Guid?>(TestUserId, requests.UserId);
        Assert.Equal(QuotaScope.Model, requests.Scope);
    }

    [Fact]
    public void Parses_standard_rate_limit_headers_as_requests()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add("RateLimit-Limit", "100");
        response.Headers.Add("RateLimit-Remaining", "12");
        response.Headers.Add("RateLimit-Reset", "45");

        var observedAt = new DateTimeOffset(2026, 9, 26, 21, 0, 0, TimeSpan.Zero);
        var result = QuotaHeaderParser.Parse(
            TestUserId,
            "provider",
            null,
            response.Headers,
            response.StatusCode,
            observedAt);

        var observation = Assert.Single(result);

        Assert.Equal(QuotaUnit.Requests, observation.Unit);
        Assert.Equal(100, observation.Limit);
        Assert.Equal(12, observation.Remaining);
        Assert.Equal(observedAt.AddSeconds(45), observation.ResetAt);
        Assert.Equal(QuotaScope.Provider, observation.Scope);
    }

    [Fact]
    public void Parses_retry_after_for_429_without_rate_limit_headers()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(20));

        var observedAt = new DateTimeOffset(2026, 9, 26, 21, 0, 0, TimeSpan.Zero);
        var result = QuotaHeaderParser.Parse(
            TestUserId,
            "provider",
            "model-a",
            response.Headers,
            response.StatusCode,
            observedAt);

        var observation = Assert.Single(result);

        Assert.Equal(QuotaUnit.Requests, observation.Unit);
        Assert.Equal(0, observation.Remaining);
        Assert.Equal(observedAt.AddSeconds(20), observation.ResetAt);
        Assert.Equal("ResponseHeaders:retry-after", observation.Source);
    }

    [Fact]
    public void Parses_duration_style_reset()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add("x-ratelimit-limit-requests", "10");
        response.Headers.Add("x-ratelimit-remaining-requests", "3");
        response.Headers.Add("x-ratelimit-reset-requests", "1m");

        var observedAt = new DateTimeOffset(2026, 9, 26, 21, 0, 0, TimeSpan.Zero);
        var result = QuotaHeaderParser.Parse(
            TestUserId,
            "provider",
            null,
            response.Headers,
            response.StatusCode,
            observedAt);

        var observation = Assert.Single(result);
        Assert.Equal(observedAt.AddMinutes(1), observation.ResetAt);
    }

    [Fact]
    public void Ignores_malformed_values_without_creating_false_quota_state()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add("x-ratelimit-limit-requests", "not-a-number");
        response.Headers.Add("x-ratelimit-remaining-requests", "also-invalid");

        var result = QuotaHeaderParser.Parse(
            TestUserId,
            "provider",
            "model-a",
            response.Headers,
            response.StatusCode);

        Assert.Empty(result);
    }
}
