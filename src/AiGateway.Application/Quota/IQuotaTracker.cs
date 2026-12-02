using AiGateway.Domain.Quota;

namespace AiGateway.Application.Quota;

public interface IQuotaTracker
{
    Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
        string providerId,
        string? modelId,
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Reads model-scoped quota observations for several models in one operation.
    /// Implementations that do not support batching retain a compatible fallback.
    /// </summary>
    async Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
        string providerId,
        IReadOnlyCollection<string> modelIds,
        Guid userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(modelIds);
        var observations = new List<QuotaObservation>();
        foreach (var modelId in modelIds.Where(id => !string.IsNullOrWhiteSpace(id))
                     .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            observations.AddRange(await GetAsync(providerId, modelId, userId, cancellationToken));
        }

        return observations;
    }

    Task RecordAsync(
        QuotaObservation observation,
        CancellationToken cancellationToken);
}
