namespace AiGateway.Application.Health;

public interface IProviderHealthResponseObserver
{
    Task ObserveAsync(
        string providerId,
        HttpResponseMessage response,
        CancellationToken cancellationToken);
}
