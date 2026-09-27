namespace AiGateway.Application.Routing;

public interface IRoutingEligibilityService
{
    Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
        RoutingRequirements requirements,
        CancellationToken cancellationToken);
}
