namespace AiGateway.Application.Health;

public interface IProviderHealthResponseObserver
{
    Task ObserveExceptionAsync(
        string providerId,
        Exception exception,
        CancellationToken cancellationToken);

    Task ObserveAsync(
        string providerId,
        HttpResponseMessage response,
        CancellationToken cancellationToken);
}
