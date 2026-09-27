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
}
