using System.Net;

namespace AiGateway.Application.Health;

public static class ProviderHealthPolicy
{
    public static bool IsRetryableFailure(HttpStatusCode statusCode) =>
        statusCode == HttpStatusCode.RequestTimeout ||
        statusCode == (HttpStatusCode)429 ||
        (int)statusCode >= 500;

    public static bool IsRetryableException(Exception exception) =>
        exception is HttpRequestException or TaskCanceledException;

    public static ProviderFailureCategory ClassifyFailure(HttpStatusCode statusCode) =>
        statusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                ProviderFailureCategory.Authentication,
            (HttpStatusCode)429 =>
                ProviderFailureCategory.RateLimit,
            HttpStatusCode.RequestTimeout =>
                ProviderFailureCategory.Timeout,
            >= HttpStatusCode.InternalServerError =>
                ProviderFailureCategory.Upstream,
            _ => ProviderFailureCategory.Client
        };

    public static ProviderFailureCategory ClassifyException(Exception exception) =>
        exception switch
        {
            TaskCanceledException => ProviderFailureCategory.Timeout,
            HttpRequestException => ProviderFailureCategory.Transport,
            _ => ProviderFailureCategory.Unknown
        };
}

public enum ProviderFailureCategory
{
    Authentication,
    RateLimit,
    Timeout,
    Transport,
    Upstream,
    Client,
    Unknown
}
