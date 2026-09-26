using AiGateway.Application.Quota;

namespace AiGateway.Infrastructure.Quota;

public sealed class QuotaResponseObserver(
    IQuotaTracker tracker)
    : IQuotaResponseObserver
{
    public async Task ObserveAsync(
        string providerId,
        string? modelId,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var observations = QuotaHeaderParser.Parse(
            providerId,
            modelId,
            response.Headers,
            response.StatusCode);

        foreach (var observation in observations)
            await tracker.RecordAsync(observation, cancellationToken);
    }
}
