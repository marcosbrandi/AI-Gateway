using AiGateway.Application.Execution;
using AiGateway.Domain.Models;

namespace AiGateway.Application.Routing;

public sealed record RouteDecision(
    string RequestedModel,
    string Provider,
    string ActualModel,
    string? RoutingProfile,
    bool FallbackUsed,
    Guid? OfferId = null,
    string? SelectionReason = null,
    IReadOnlyCollection<RoutingCandidateExplanation>? CandidatesEvaluated = null);

public sealed record RoutingCandidateExplanation(
    string Provider,
    string Model,
    Guid? OfferId,
    RoutingEligibilityStatus Status,
    string? Reason,
    bool Selected);

public sealed record AutoRoutingRequest(
    string RequestedModel,
    ModelCapabilities RequiredCapabilities = ModelCapabilities.Chat,
    bool FreeOnly = false,
    string? RoutingProfile = null,
    IReadOnlySet<string>? ExcludedProviders = null,
    ExecutionProtocol ExecutionProtocol = ExecutionProtocol.OpenAiChatCompletions,
    Guid? UserId = null);

public sealed class NoRouteAvailableException(string message) : InvalidOperationException(message);