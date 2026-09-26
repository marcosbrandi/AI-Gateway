namespace AiGateway.Application.Quota;

public interface IQuotaResponseObserver
{
    Task ObserveAsync(
        string providerId,
        string? modelId,
        HttpResponseMessage response,
        CancellationToken cancellationToken);
}
