using AiGateway.Application.Health;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Quota;

namespace AiGateway.Application.Routing;

public sealed class RoutingEligibilityService(
    IModelCatalog modelCatalog,
    IProviderRegistry providerRegistry,
    IProviderCredentialStore credentialStore,
    IProviderHealthTracker healthTracker,
    IQuotaTracker quotaTracker,
    RoutingEligibilityPolicy policy)
    : IRoutingEligibilityService
{
    public async Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
        RoutingRequirements requirements,
        CancellationToken cancellationToken)
    {
        var models = await modelCatalog.GetAvailableAsync(cancellationToken);
        var results = new List<RoutingCandidateEvaluation>(models.Count);

        foreach (var model in models)
        {
            var provider = providerRegistry.Get(model.ProviderId);

            if (provider is null)
                continue;

            var credential = await credentialStore.GetAsync(provider.Id, cancellationToken);
            var healthEligible = await healthTracker.IsEligibleAsync(provider.Id, cancellationToken);
            var observations = await quotaTracker.GetAsync(
                provider.Id,
                model.ModelId,
                cancellationToken);

            var quotaExhausted = IsQuotaExhausted(observations);

            results.Add(policy.Evaluate(
                new RoutingCandidate(model, provider),
                requirements,
                healthEligible,
                !string.IsNullOrWhiteSpace(credential),
                quotaExhausted));
        }

        return results;
    }

    private static bool IsQuotaExhausted(
        IReadOnlyCollection<QuotaObservation> observations)
    {
        var now = DateTimeOffset.UtcNow;

        return observations.Any(observation =>
            observation.Remaining is <= 0 &&
            (!observation.ResetAt.HasValue || observation.ResetAt.Value > now));
    }
}
