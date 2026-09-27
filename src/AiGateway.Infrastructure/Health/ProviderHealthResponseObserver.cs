using AiGateway.Application.Health;

namespace AiGateway.Infrastructure.Health;

public sealed class ProviderHealthResponseObserver(
    IProviderHealthTracker tracker)
    : IProviderHealthResponseObserver
{
    public async Task ObserveExceptionAsync(
        string providerId,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (!ProviderHealthPolicy.IsRetryableException(exception))
            return;

        await tracker.RecordFailureAsync(
            providerId,
            exception.Message,
            cancellationToken);
    }

    public async Task ObserveAsync(
        string providerId,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (ProviderHealthPolicy.IsRetryableFailure(response.StatusCode))
        {
            await tracker.RecordFailureAsync(
                providerId,
                $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}".Trim(),
                cancellationToken);
            return;
        }

        if ((int)response.StatusCode is >= 200 and < 400)
            await tracker.RecordSuccessAsync(providerId, cancellationToken);
    }
}
