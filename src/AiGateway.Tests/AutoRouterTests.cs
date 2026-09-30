using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class AutoRouterTests
{
    [Fact]
    public async Task Auto_SelectsFreeAutoCandidateBeforePaidFallback()
    {
        var freeProvider = CreateProvider("free", autoCandidate: true, allowPaidFallback: false);
        var paidProvider = CreateProvider("paid", autoCandidate: true, allowPaidFallback: true);

        var freeModel = CreateModel(freeProvider.Id, "free-model", ModelPricingClass.Free, ModelAllowanceType.Recurring);
        var paidModel = CreateModel(paidProvider.Id, "paid-model", ModelPricingClass.Paid, ModelAllowanceType.None);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(freeModel, freeProvider),
            Evaluation(paidModel, paidProvider)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto"),
            CancellationToken.None);

        Assert.Equal("free", result.Provider);
        Assert.Equal("free-model", result.ActualModel);
    }

    [Fact]
    public async Task AutoFree_RequiresFreeOnly()
    {
        var paidProvider = CreateProvider("paid", autoCandidate: true, allowPaidFallback: true);
        var paidModel = CreateModel(paidProvider.Id, "paid-model", ModelPricingClass.Paid, ModelAllowanceType.None);
        var service = new StubEligibilityService(Evaluation(paidModel, paidProvider));
        var router = new AutoRouter(service);

        await Assert.ThrowsAsync<NoRouteAvailableException>(() =>
            router.RouteAsync(
                new AutoRoutingRequest("auto/free"),
                CancellationToken.None));

        Assert.True(service.LastRequirements!.FreeOnly);
    }

    [Fact]
    public async Task AutoFreeCoding_RequiresFreeOnlyAndCoding()
    {
        var provider = CreateProvider("free-coding", autoCandidate: true, allowPaidFallback: false);
        var model = CreateModel(
            provider.Id,
            "coding-model",
            ModelPricingClass.Free,
            ModelAllowanceType.Recurring,
            ModelCapabilities.Chat | ModelCapabilities.Coding);
        var service = new StubEligibilityService(Evaluation(model, provider));
        var router = new AutoRouter(service);

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto/free-coding"),
            CancellationToken.None);

        Assert.Equal("free-coding", result.Provider);
        Assert.True(service.LastRequirements!.FreeOnly);
        Assert.True(service.LastRequirements.RequiredCapabilities.HasFlag(ModelCapabilities.Coding));
    }

    [Fact]
    public async Task AutoFreeReasoning_RequiresFreeOnlyAndReasoning()
    {
        var provider = CreateProvider("free-reasoning", autoCandidate: true, allowPaidFallback: false);
        var model = CreateModel(
            provider.Id,
            "reasoning-model",
            ModelPricingClass.Free,
            ModelAllowanceType.Recurring,
            ModelCapabilities.Chat | ModelCapabilities.Reasoning);
        var service = new StubEligibilityService(Evaluation(model, provider));
        var router = new AutoRouter(service);

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto/free-reasoning"),
            CancellationToken.None);

        Assert.Equal("free-reasoning", result.Provider);
        Assert.True(service.LastRequirements!.FreeOnly);
        Assert.True(service.LastRequirements.RequiredCapabilities.HasFlag(ModelCapabilities.Reasoning));
    }

    [Fact]
    public async Task ExplicitModel_SelectsTheRequestedModel()
    {
        var firstProvider = CreateProvider("first", autoCandidate: true, allowPaidFallback: false);
        var requestedProvider = CreateProvider("requested", autoCandidate: false, allowPaidFallback: false);

        var firstModel = CreateModel(firstProvider.Id, "other-model", ModelPricingClass.Free, ModelAllowanceType.Recurring);
        var requestedModel = CreateModel(requestedProvider.Id, "requested-model", ModelPricingClass.Paid, ModelAllowanceType.None);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(requestedModel, requestedProvider)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("requested-model"),
            CancellationToken.None);

        Assert.Equal("requested", result.Provider);
        Assert.Equal("requested-model", result.ActualModel);
    }

    [Fact]
    public async Task Auto_PrefersFreeOfferOverPaidOfferForTheSameModel()
    {
        var provider = CreateProvider("provider", autoCandidate: true, allowPaidFallback: true);
        var model = CreateModel(provider.Id, "shared-model", ModelPricingClass.Paid, ModelAllowanceType.None);

        var paidOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "paid-peer",
            pricingClass: ModelPricingClass.Paid,
            allowanceType: ModelAllowanceType.None,
            price: 1m,
            priceCurrency: "USD",
            priceUnit: "per-million-tokens");

        var freeOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "free-peer",
            pricingClass: ModelPricingClass.Free,
            allowanceType: ModelAllowanceType.Promotional);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(model, provider, paidOffer),
            Evaluation(model, provider, freeOffer)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto"),
            CancellationToken.None);

        Assert.Equal(provider.Id, result.Provider);
        Assert.Equal(model.ModelId, result.ActualModel);
        Assert.Equal(freeOffer.Id, result.OfferId);
    }

    [Fact]
    public async Task ExplicitModel_SelectsTheCheapestEligibleOffer()
    {
        var provider = CreateProvider("provider", autoCandidate: false, allowPaidFallback: false);
        var model = CreateModel(provider.Id, "shared-model", ModelPricingClass.Paid, ModelAllowanceType.None);

        var expensiveOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "expensive-peer",
            pricingClass: ModelPricingClass.Paid,
            allowanceType: ModelAllowanceType.None,
            price: 2m);

        var cheapOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "cheap-peer",
            pricingClass: ModelPricingClass.Paid,
            allowanceType: ModelAllowanceType.None,
            price: 0.25m);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(model, provider, expensiveOffer),
            Evaluation(model, provider, cheapOffer)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest(model.ModelId),
            CancellationToken.None);

        Assert.Equal(cheapOffer.Id, result.OfferId);
    }

    [Fact]
    public async Task Auto_ExplainsSelectedOfferAndEvaluatedCandidates()
    {
        var provider = CreateProvider("provider", autoCandidate: true, allowPaidFallback: true);
        var model = CreateModel(provider.Id, "model", ModelPricingClass.Paid, ModelAllowanceType.None);
        var freeOffer = new ProviderOffer(
            provider.Id,
            model.ModelId,
            peerId: "free-peer",
            pricingClass: ModelPricingClass.Free,
            allowanceType: ModelAllowanceType.Recurring);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(model, provider, freeOffer)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto"),
            CancellationToken.None);

        Assert.Equal(freeOffer.Id, result.OfferId);
        Assert.NotNull(result.SelectionReason);
        Assert.Contains("offer economics", result.SelectionReason);
        var explanation = Assert.Single(result.CandidatesEvaluated!);
        Assert.Equal(provider.Id, explanation.Provider);
        Assert.Equal(freeOffer.Id, explanation.OfferId);
        Assert.True(explanation.Selected);
        Assert.Equal(RoutingEligibilityStatus.Eligible, explanation.Status);
    }

    [Fact]
    public async Task Auto_IgnoresProviderThatIsNotAnAutoCandidate()
    {
        var wally = CreateProvider("runanywhere-wally", autoCandidate: false, allowPaidFallback: false);
        var freeProvider = CreateProvider("free", autoCandidate: true, allowPaidFallback: false);

        var wallyModel = CreateModel(wally.Id, "mimo-v2.6-pro", ModelPricingClass.Paid, ModelAllowanceType.Promotional);
        var freeModel = CreateModel(freeProvider.Id, "free-model", ModelPricingClass.Free, ModelAllowanceType.Recurring);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(wallyModel, wally),
            Evaluation(freeModel, freeProvider)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto"),
            CancellationToken.None);

        Assert.Equal("free", result.Provider);
    }

    [Fact]
    public async Task Auto_UsesPaidFallbackOnlyWhenProviderAllowsIt()
    {
        var blocked = CreateProvider("blocked-paid", autoCandidate: true, allowPaidFallback: false);
        var allowed = CreateProvider("allowed-paid", autoCandidate: true, allowPaidFallback: true);

        var blockedModel = CreateModel(blocked.Id, "blocked-model", ModelPricingClass.Paid, ModelAllowanceType.None);
        var allowedModel = CreateModel(allowed.Id, "allowed-model", ModelPricingClass.Paid, ModelAllowanceType.None);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(blockedModel, blocked),
            Evaluation(allowedModel, allowed)));

        var result = await router.RouteAsync(
            new AutoRoutingRequest("auto"),
            CancellationToken.None);

        Assert.Equal("allowed-paid", result.Provider);
    }

    private static RoutingCandidateEvaluation Evaluation(
        DiscoveredModel model,
        Provider provider,
        ProviderOffer? offer = null) =>
        new(new RoutingCandidate(model, provider, offer), RoutingEligibilityStatus.Eligible);

    private static Provider CreateProvider(
        string id,
        bool autoCandidate,
        bool allowPaidFallback)
    {
        var provider = new Provider(
            id,
            id,
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        provider.Enable();
        provider.ConfigureInitialPolicy(
            enabled: true,
            autoCandidate: autoCandidate,
            allowPaidFallback: allowPaidFallback);

        return provider;
    }

    private static DiscoveredModel CreateModel(
        string providerId,
        string modelId,
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType,
        ModelCapabilities capabilities = ModelCapabilities.Chat)
    {
        var model = new DiscoveredModel(providerId, modelId);
        model.SetClassification(capabilities, pricingClass, allowanceType);
        model.MarkAvailable();
        return model;
    }

    private sealed class StubEligibilityService(
        params RoutingCandidateEvaluation[] evaluations)
        : IRoutingEligibilityService
    {
        public RoutingRequirements? LastRequirements { get; private set; }

        public Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
            RoutingRequirements requirements,
            CancellationToken cancellationToken)
        {
            LastRequirements = requirements;
            return Task.FromResult<IReadOnlyCollection<RoutingCandidateEvaluation>>(evaluations);
        }
    }
}
