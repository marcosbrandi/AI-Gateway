using AiGateway.Application.Health;
using AiGateway.Application.Routing;

namespace AiGateway.Application.Execution;

public sealed class AutoExecutionService(
    IAutoRouter router,
    IProviderExecutor executor)
    : IAutoExecutionService
{
    public async Task<ProviderExecutionResult> ExecuteAsync(
        AutoRoutingRequest request,
        ProviderExecutionRequest executionRequest,
        CancellationToken cancellationToken)
    {
        var excludedProviders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        ProviderExecutionResult? lastRetryableResult = null;
        Exception? lastRetryableException = null;

        try
        {
            while (true)
            {
                var routeRequest = request with
                {
                    ExcludedProviders = excludedProviders
                };
                var scopedExecutionRequest = executionRequest with { UserId = request.UserId };

                RouteDecision route;

                try
                {
                    route = await router.RouteAsync(routeRequest, cancellationToken);
                }
                catch (NoRouteAvailableException) when (
                    lastRetryableResult is not null ||
                    lastRetryableException is not null)
                {
                    if (lastRetryableResult is not null)
                    {
                        var result = lastRetryableResult;
                        lastRetryableResult = null;
                        return result;
                    }

                    throw lastRetryableException!;
                }

                try
                {
                    var result = await executor.ExecuteAsync(
                        route,
                        scopedExecutionRequest,
                        cancellationToken);

                    if (!ProviderHealthPolicy.IsRetryableFailure(
                            (System.Net.HttpStatusCode)result.StatusCode))
                    {
                        await lastRetryableResult.DisposeIfPresentAsync();
                        lastRetryableResult = null;
                        return result;
                    }

                    excludedProviders.Add(route.Provider);
                    await lastRetryableResult.DisposeIfPresentAsync();
                    lastRetryableResult = result;
                    lastRetryableException = null;
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    excludedProviders.Add(route.Provider);
                    lastRetryableException = new TimeoutException(
                        $"Provider '{route.Provider}' request timed out.");
                }
                catch (Exception exception) when (
                    ProviderHealthPolicy.IsRetryableException(exception) &&
                    !cancellationToken.IsCancellationRequested)
                {
                    excludedProviders.Add(route.Provider);
                    lastRetryableException = exception;
                }
            }
        }
        finally
        {
            await lastRetryableResult.DisposeIfPresentAsync();
        }
    }
}

internal static class ProviderExecutionResultExtensions
{
    public static async ValueTask DisposeIfPresentAsync(
        this ProviderExecutionResult? result)
    {
        if (result is not null)
            await result.DisposeAsync();
    }
}
