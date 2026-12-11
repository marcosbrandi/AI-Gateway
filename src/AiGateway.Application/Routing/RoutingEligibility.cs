using AiGateway.Application.Execution;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Application.Routing;

public sealed record RoutingCandidate(
    DiscoveredModel Model,
    Provider Provider,
    ProviderOffer? Offer = null);

public enum RoutingEligibilityStatus
{
    Eligible,
    MissingCredential,
    QuotaExhausted,
    Unhealthy,
    Retired,
    CapabilityMismatch,
    ProtocolMismatch,
    PolicyBlocked,
    ProviderDisabled
}

public sealed record RoutingCandidateEvaluation(
    RoutingCandidate Candidate,
    RoutingEligibilityStatus Status,
    string? Reason = null)
{
    public bool IsEligible => Status == RoutingEligibilityStatus.Eligible;
}

public sealed record RoutingRequirements(
    ModelCapabilities RequiredCapabilities,
    bool FreeOnly = false,
    ExecutionProtocol ExecutionProtocol = ExecutionProtocol.OpenAiChatCompletions,
    Guid? UserId = null);