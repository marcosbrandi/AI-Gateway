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
    IOfferCatalog offerCatalog,
    IProviderRegistry providerRegistry,
    IProviderCredentialStore credentialStore,
    IUserProviderConfigurationStore userProviderConfigurationStore,
    IProviderHealthTracker healthTracker,
    IQuotaTracker quotaTracker,
    RoutingEligibilityPolicy policy)
    : IRoutingEligibilityService
{
    public async Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
        RoutingRequirements requirements,
        CancellationToken cancellationToken)
    {
        if (requirements.UserId is not Guid userId || userId == Guid.Empty)
            return Array.Empty<RoutingCandidateEvaluation>();

        var models = await modelCatalog.GetAvailableAsync(cancellationToken);
        var offers = await offerCatalog.GetAvailableAsync(cancellationToken);

        var offersByModel = offers
            .GroupBy(offer => ModelKey(offer.ProviderId, offer.ModelId))
            .ToDictionary(
                group => group.Key,
                group => group.ToArray(),
                StringComparer.OrdinalIgnoreCase);

        var results = new List<RoutingCandidateEvaluation>();
        var providerCredentials = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        foreach (var model in models)
        {
            var provider = providerRegistry.Get(model.ProviderId);

            if (provider is null || !provider.Enabled)
                continue;

            if (!await userProviderConfigurationStore.IsEnabledAsync(
                    userId, provider.Id, cancellationToken))
                continue;

            if (!providerCredentials.TryGetValue(provider.Id, out var hasCredential))
            {
                var credential = await credentialStore.GetAsync(provider.Id, userId, cancellationToken);
                hasCredential = !string.IsNullOrWhiteSpace(credential);
                providerCredentials.Add(provider.Id, hasCredential);
            }

            if (!hasCredential)
                continue;

            var healthEligible = await healthTracker.IsEligibleAsync(provider.Id, cancellationToken);
            var observations = await quotaTracker.GetAsync(
                provider.Id,
                model.ModelId,
                userId,
                cancellationToken);

            var quotaExhausted = IsQuotaExhausted(observations);
            var key = ModelKey(model.ProviderId, model.ModelId);

            if (offersByModel.TryGetValue(key, out var modelOffers) && modelOffers.Length > 0)
            {
                foreach (var offer in modelOffers)
                {
                    results.Add(policy.Evaluate(
                        new RoutingCandidate(model, provider, offer),
                        requirements,
                        healthEligible,
                        hasCredential,
                        quotaExhausted));
                }

                continue;
            }

            // Keep model-only routing compatible with providers that do not yet
            // expose an offer catalog. Offer-aware providers are represented by
            // concrete ProviderOffer instances above.
            results.Add(policy.Evaluate(
                new RoutingCandidate(model, provider),
                requirements,
                healthEligible,
                hasCredential,
                quotaExhausted));
        }

        return results;
    }

    private static string ModelKey(string providerId, string modelId) =>
        $"{providerId}\u001f{modelId}";

    private static bool IsQuotaExhausted(
        IReadOnlyCollection<QuotaObservation> observations)
    {
        var now = DateTimeOffset.UtcNow;

        return observations.Any(observation =>
            observation.Remaining is <= 0 &&
            (!observation.ResetAt.HasValue || observation.ResetAt.Value > now));
    }
}