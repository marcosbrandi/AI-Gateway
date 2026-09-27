using AiGateway.Application.Routing;

namespace AiGateway.Application.Execution;

public interface IAutoExecutionService
{
    Task<ProviderExecutionResult> ExecuteAsync(
        AutoRoutingRequest request,
        ProviderExecutionRequest executionRequest,
        CancellationToken cancellationToken);
}
