namespace AiGateway.Application.Quota;

public interface IQuotaResponseObserver
{
    Task ObserveAsync(
        string providerId,
        string? modelId,
        Guid userId,
        HttpResponseMessage response,
        CancellationToken cancellationToken);
}
