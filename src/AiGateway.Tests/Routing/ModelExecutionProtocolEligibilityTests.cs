using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Tests.Routing;

public sealed class ModelExecutionProtocolEligibilityTests
{
    [Fact]
    public void Responses_IsRejectedWhenModelDoesNotSupportIt()
    {
        var provider = new Provider(
            "command-code",
            "Command Code",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.commandcode.ai/provider/v1"),
            "COMMAND_CODE_API_KEY");
        provider.Enable();
        provider.ConfigureEndpoints("models", "chat/completions", "responses");

        var model = new DiscoveredModel(
            provider.Id,
            "claude-sonnet",
            capabilities: ModelCapabilities.Chat,
            supportedExecutionProtocols: ModelExecutionProtocols.OpenAiChatCompletions,
            hasExecutionProtocolMetadata: true);
        model.MarkAvailable();

        var evaluation = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(
                ModelCapabilities.Chat,
                ExecutionProtocol: ExecutionProtocol.OpenAiResponses),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.ProtocolMismatch, evaluation.Status);
    }

    [Fact]
    public void Responses_IsAcceptedWhenModelAdvertisesIt()
    {
        var provider = new Provider(
            "command-code",
            "Command Code",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.commandcode.ai/provider/v1"),
            "COMMAND_CODE_API_KEY");
        provider.Enable();
        provider.ConfigureEndpoints("models", "chat/completions", "responses");

        var model = new DiscoveredModel(
            provider.Id,
            "gpt-5",
            capabilities: ModelCapabilities.Chat,
            supportedExecutionProtocols: ModelExecutionProtocols.OpenAiChatCompletions |
                                        ModelExecutionProtocols.OpenAiResponses,
            hasExecutionProtocolMetadata: true);
        model.MarkAvailable();

        var evaluation = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(
                ModelCapabilities.Chat,
                ExecutionProtocol: ExecutionProtocol.OpenAiResponses),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.Eligible, evaluation.Status);
    }
}
