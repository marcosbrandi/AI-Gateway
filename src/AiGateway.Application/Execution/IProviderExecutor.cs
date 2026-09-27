using AiGateway.Application.Routing;

namespace AiGateway.Application.Execution;

public interface IProviderExecutor
{
    Task<ProviderExecutionResult> ExecuteAsync(
        RouteDecision decision,
        ProviderExecutionRequest request,
        CancellationToken cancellationToken);
}
