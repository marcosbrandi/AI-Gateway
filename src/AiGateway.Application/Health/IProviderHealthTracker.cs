using AiGateway.Domain.Health;

namespace AiGateway.Application.Health;

public interface IProviderHealthTracker
{
    Task<ProviderHealth> GetAsync(
        string providerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ProviderHealth>> GetAllAsync(
        CancellationToken cancellationToken);

    Task RecordSuccessAsync(
        string providerId,
        CancellationToken cancellationToken);

    Task RecordFailureAsync(
        string providerId,
        string error,
        CancellationToken cancellationToken);

    Task<bool> IsEligibleAsync(
        string providerId,
        CancellationToken cancellationToken);
}
