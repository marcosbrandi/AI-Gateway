using AiGateway.Domain.Models;

namespace AiGateway.Application.Routing;

public sealed class AutoRouter(
    IRoutingEligibilityService eligibilityService)
    : IAutoRouter
{
    public async Task<RouteDecision> RouteAsync(
        AutoRoutingRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RequestedModel))
            throw new ArgumentException("Requested model is required.", nameof(request));

        var evaluations = await eligibilityService.EvaluateAsync(
            new RoutingRequirements(
                request.RequiredCapabilities,
                request.FreeOnly,
                request.ExecutionProtocol),
            cancellationToken);

        var eligible = evaluations
            .Where(evaluation => evaluation.IsEligible)
            .ToArray();

        var explicitCandidates = eligible
            .Where(evaluation =>
                string.Equals(evaluation.Candidate.Model.ModelId, request.RequestedModel, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(evaluation.Candidate.Model.CanonicalModelId, request.RequestedModel, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var isAutoRequest = request.RequestedModel.StartsWith("auto", StringComparison.OrdinalIgnoreCase);

        var candidates = (isAutoRequest ? eligible : explicitCandidates)
            .Where(evaluation => isAutoRequest
                ? evaluation.Candidate.Provider.AutoCandidate
                : evaluation.Candidate.Provider.Enabled)
            .Where(evaluation =>
                request.ExcludedProviders is null ||
                !request.ExcludedProviders.Contains(
                    evaluation.Candidate.Provider.Id,
                    StringComparer.OrdinalIgnoreCase))
            .ToArray();

        if (candidates.Length == 0)
            throw new NoRouteAvailableException("No eligible AUTO routing candidate is available.");

        var selectedPool = isAutoRequest
            ? SelectAutoPool(candidates)
            : candidates;

        if (selectedPool.Length == 0)
            throw new NoRouteAvailableException(
                isAutoRequest
                    ? "No eligible AUTO fallback candidate is available."
                    : $"No eligible route is available for model '{request.RequestedModel}'.");

        var selected = selectedPool
            .OrderBy(candidate => AllowanceRank(candidate.Candidate.Model.AllowanceType))
            .ThenBy(candidate => PricingRank(candidate.Candidate.Model.PricingClass))
            .ThenBy(candidate => candidate.Candidate.Provider.Id, StringComparer.OrdinalIgnoreCase)
            .ThenBy(candidate => candidate.Candidate.Model.ModelId, StringComparer.OrdinalIgnoreCase)
            .First()
            .Candidate;

        return new RouteDecision(
            request.RequestedModel,
            selected.Provider.Id,
            selected.Model.ModelId,
            request.RoutingProfile,
            FallbackUsed: request.ExcludedProviders is { Count: > 0 });
    }

    private static RoutingCandidateEvaluation[] SelectAutoPool(
        RoutingCandidateEvaluation[] candidates)
    {
        var freeCandidates = candidates
            .Where(candidate => candidate.Candidate.Model.PricingClass == ModelPricingClass.Free)
            .ToArray();

        return freeCandidates.Length > 0
            ? freeCandidates
            : candidates
                .Where(candidate => candidate.Candidate.Provider.AllowPaidFallback)
                .ToArray();
    }

    private static int PricingRank(ModelPricingClass pricingClass) =>
        pricingClass switch
        {
            ModelPricingClass.Free => 0,
            ModelPricingClass.Cheap => 1,
            ModelPricingClass.Paid => 2,
            _ => 3
        };

    private static int AllowanceRank(ModelAllowanceType allowanceType) =>
        allowanceType switch
        {
            ModelAllowanceType.Recurring => 0,
            ModelAllowanceType.OneTime => 1,
            ModelAllowanceType.Trial => 2,
            ModelAllowanceType.Promotional => 3,
            ModelAllowanceType.None => 4,
            _ => 5
        };
}
