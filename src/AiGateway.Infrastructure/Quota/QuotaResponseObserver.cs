using AiGateway.Application.Quota;

namespace AiGateway.Infrastructure.Quota;

public sealed class QuotaResponseObserver(
    IQuotaTracker tracker)
    : IQuotaResponseObserver
{
    public async Task ObserveAsync(
        string providerId,
        string? modelId,
        Guid userId,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var observations = QuotaHeaderParser.Parse(
            userId,
            providerId,
            modelId,
            response.Headers,
            response.StatusCode);

        foreach (var observation in observations)
            await tracker.RecordAsync(observation, cancellationToken);
    }
}
