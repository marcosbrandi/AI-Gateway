using AiGateway.Application.Execution;
using AiGateway.Domain.Models;

namespace AiGateway.Application.Routing;

public sealed class RoutingEligibilityPolicy
{
    public RoutingCandidateEvaluation Evaluate(
        RoutingCandidate candidate,
        RoutingRequirements requirements,
        bool healthEligible,
        bool hasCredential,
        bool quotaExhausted)
    {
        if (!candidate.Provider.Enabled)
            return new(candidate, RoutingEligibilityStatus.ProviderDisabled, "Provider is disabled.");

        if (!hasCredential)
            return new(candidate, RoutingEligibilityStatus.MissingCredential, "Provider credential is not ready.");

        if (!healthEligible)
            return new(candidate, RoutingEligibilityStatus.Unhealthy, "Provider health is not eligible.");

        if (candidate.Model.State != ModelDiscoveryState.Available)
            return new(candidate, RoutingEligibilityStatus.PolicyBlocked, "Model is not available.");

        if ((candidate.Model.Capabilities & requirements.RequiredCapabilities) != requirements.RequiredCapabilities)
            return new(candidate, RoutingEligibilityStatus.CapabilityMismatch, "Model does not satisfy required capabilities.");

        if (requirements.ExecutionProtocol == ExecutionProtocol.OpenAiResponses)
        {
            if (candidate.Model.HasExecutionProtocolMetadata)
            {
                if (!candidate.Model.SupportedExecutionProtocols.HasFlag(ModelExecutionProtocols.OpenAiResponses))
                    return new(candidate, RoutingEligibilityStatus.ProtocolMismatch, "Model does not support OpenAI Responses.");
            }
            else if (string.IsNullOrWhiteSpace(candidate.Provider.ResponsesPath))
            {
                return new(candidate, RoutingEligibilityStatus.ProtocolMismatch, "Provider does not expose an OpenAI Responses endpoint.");
            }
        }

        if (requirements.ExecutionProtocol == ExecutionProtocol.OpenAiChatCompletions &&
            candidate.Model.HasExecutionProtocolMetadata &&
            !candidate.Model.SupportedExecutionProtocols.HasFlag(ModelExecutionProtocols.OpenAiChatCompletions))
        {
            return new(candidate, RoutingEligibilityStatus.ProtocolMismatch, "Model does not support OpenAI Chat Completions.");
        }

        if (requirements.FreeOnly && GetPricing(candidate) != ModelPricingClass.Free)
            return new(candidate, RoutingEligibilityStatus.PolicyBlocked, "Candidate offer/model is not classified as free.");

        if (quotaExhausted)
            return new(candidate, RoutingEligibilityStatus.QuotaExhausted, "Applicable quota is exhausted.");

        return new(candidate, RoutingEligibilityStatus.Eligible);
    }

    private static ModelPricingClass GetPricing(RoutingCandidate candidate) =>
        candidate.Offer?.PricingClass ?? candidate.Model.PricingClass;
}
