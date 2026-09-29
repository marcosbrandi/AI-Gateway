using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class RoutingExecutionProtocolTests
{
    [Fact]
    public void ResponsesProtocol_RequiresProviderEndpoint()
    {
        var provider = CreateProvider();
        var model = CreateModel();

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(
                ModelCapabilities.Chat,
                ExecutionProtocol: ExecutionProtocol.OpenAiResponses),
            true,
            true,
            false);

        Assert.Equal(RoutingEligibilityStatus.ProtocolMismatch, result.Status);
    }

    [Fact]
    public void ResponsesProtocol_IsEligibleWhenProviderExposesEndpoint()
    {
        var provider = CreateProvider();
        provider.ConfigureEndpoints("models", "chat/completions", "responses");
        var model = CreateModel();

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(
                ModelCapabilities.Chat,
                ExecutionProtocol: ExecutionProtocol.OpenAiResponses),
            true,
            true,
            false);

        Assert.Equal(RoutingEligibilityStatus.Eligible, result.Status);
    }

    private static Provider CreateProvider()
    {
        var provider = new Provider(
            "test",
            "Test",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        provider.Enable();
        return provider;
    }

    private static DiscoveredModel CreateModel()
    {
        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();
        return model;
    }
}
