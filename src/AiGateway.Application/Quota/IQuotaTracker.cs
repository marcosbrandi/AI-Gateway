using AiGateway.Domain.Quota;

namespace AiGateway.Application.Quota;

public interface IQuotaTracker
{
    Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
        string providerId,
        string? modelId,
        CancellationToken cancellationToken);

    Task RecordAsync(
        QuotaObservation observation,
        CancellationToken cancellationToken);
}
