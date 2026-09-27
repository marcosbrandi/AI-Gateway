namespace AiGateway.Application.Routing;

public interface IAutoRouter
{
    Task<RouteDecision> RouteAsync(
        AutoRoutingRequest request,
        CancellationToken cancellationToken);
}
