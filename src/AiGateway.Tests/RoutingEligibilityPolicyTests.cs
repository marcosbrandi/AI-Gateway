using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class RoutingEligibilityPolicyTests
{
    [Fact]
    public void DisabledProvider_IsNotEligible()
    {
        var provider = new Provider(
            "test",
            "Test",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(ModelCapabilities.Chat),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.ProviderDisabled, result.Status);
    }

    [Fact]
    public void FreeOnly_RejectsPaidModel()
    {
        var provider = CreateEnabledProvider();
        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();
        model.SetClassification(
            ModelCapabilities.Chat,
            ModelPricingClass.Paid,
            ModelAllowanceType.None);

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(ModelCapabilities.Chat, FreeOnly: true),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.PolicyBlocked, result.Status);
    }

    [Fact]
    public void FreeOnly_AcceptsFreeOfferOnPaidModel()
    {
        var provider = CreateEnabledProvider();
        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();
        model.SetClassification(
            ModelCapabilities.Chat,
            ModelPricingClass.Paid,
            ModelAllowanceType.None);

        var freeOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "free-peer",
            pricingClass: ModelPricingClass.Free,
            allowanceType: ModelAllowanceType.Promotional);

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider, freeOffer),
            new RoutingRequirements(ModelCapabilities.Chat, FreeOnly: true),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.Eligible, result.Status);
    }

    [Fact]
    public void MissingCapability_IsRejected()
    {
        var provider = CreateEnabledProvider();
        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();
        model.SetClassification(
            ModelCapabilities.Chat,
            ModelPricingClass.Free,
            ModelAllowanceType.Recurring);

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(ModelCapabilities.Chat | ModelCapabilities.Coding),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: false);

        Assert.Equal(RoutingEligibilityStatus.CapabilityMismatch, result.Status);
    }

    [Fact]
    public void ExhaustedQuota_IsRejected()
    {
        var provider = CreateEnabledProvider();
        var model = new DiscoveredModel("test", "model");
        model.MarkAvailable();

        var result = new RoutingEligibilityPolicy().Evaluate(
            new RoutingCandidate(model, provider),
            new RoutingRequirements(ModelCapabilities.Chat),
            healthEligible: true,
            hasCredential: true,
            quotaExhausted: true);

        Assert.Equal(RoutingEligibilityStatus.QuotaExhausted, result.Status);
    }

    private static Provider CreateEnabledProvider()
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
}
