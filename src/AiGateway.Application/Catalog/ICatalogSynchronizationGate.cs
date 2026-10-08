namespace AiGateway.Application.Catalog;

public interface ICatalogSynchronizationGate
{
    Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken);
}
