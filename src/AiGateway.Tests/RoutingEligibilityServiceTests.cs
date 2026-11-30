using AiGateway.Application.Health;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Application.Routing;
using AiGateway.Domain.Health;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Quota;

namespace AiGateway.Tests;

public sealed class RoutingEligibilityServiceTests
{
    [Fact]
    public async Task EvaluateAsync_loads_provider_state_once_and_uses_batched_model_quotas()
    {
        var userId = Guid.NewGuid();
        var provider = new Provider(
            "provider-a",
            "Provider A",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider-a.example"));
        provider.Enable();

        var models = new[]
        {
            CreateAvailableModel(provider.Id, "model-a"),
            CreateAvailableModel(provider.Id, "model-b")
        };
        var configuration = new TestUserProviderConfigurationStore();
        var credentials = new TestProviderCredentialStore();
        var health = new TestProviderHealthTracker();
        var quotas = new TestQuotaTracker(userId);
        var service = new RoutingEligibilityService(
            new TestModelCatalog(models),
            new TestOfferCatalog(),
            new TestProviderRegistry(provider),
            credentials,
            configuration,
            health,
            quotas,
            new RoutingEligibilityPolicy());

        var result = await service.EvaluateAsync(
            new RoutingRequirements(ModelCapabilities.Chat, UserId: userId),
            CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal(
            RoutingEligibilityStatus.QuotaExhausted,
            Assert.Single(result.Where(x => x.Candidate.Model.ModelId == "model-a")).Status);
        Assert.Equal(
            RoutingEligibilityStatus.Eligible,
            Assert.Single(result.Where(x => x.Candidate.Model.ModelId == "model-b")).Status);
        Assert.Equal(1, configuration.CallCount);
        Assert.Equal(1, credentials.UserScopedCallCount);
        Assert.Equal(1, health.EligibilityCallCount);
        Assert.Equal(1, quotas.BatchCallCount);
        Assert.Equal(0, quotas.SingleModelCallCount);
        Assert.Equal(new[] { "model-a", "model-b" }, quotas.RequestedModelIds.Order().ToArray());
        Assert.Equal(userId, quotas.RequestedUserId);
    }

    private static DiscoveredModel CreateAvailableModel(string providerId, string modelId)
    {
        var model = new DiscoveredModel(providerId, modelId);
        model.MarkAvailable();
        return model;
    }

    private sealed class TestModelCatalog(IReadOnlyCollection<DiscoveredModel> models) : IModelCatalog
    {
        public Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(CancellationToken cancellationToken) =>
            Task.FromResult(models);
    }

    private sealed class TestOfferCatalog : IOfferCatalog
    {
        public Task<IReadOnlyCollection<ProviderOffer>> GetAvailableAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<ProviderOffer>>(Array.Empty<ProviderOffer>());
    }

    private sealed class TestProviderRegistry(Provider provider) : IProviderRegistry
    {
        public IReadOnlyCollection<Provider> GetAll() => [provider];
        public Provider? Get(string providerId) =>
            string.Equals(providerId, provider.Id, StringComparison.OrdinalIgnoreCase) ? provider : null;
    }

    private sealed class TestProviderCredentialStore : IProviderCredentialStore
    {
        public int UserScopedCallCount { get; private set; }

        public Task<string?> GetAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(null);

        public Task<string?> GetAsync(string providerId, Guid requestedUserId, CancellationToken cancellationToken)
        {
            UserScopedCallCount++;
            return Task.FromResult<string?>("user-owned-secret");
        }
    }

    private sealed class TestUserProviderConfigurationStore : IUserProviderConfigurationStore
    {
        public int CallCount { get; private set; }

        public Task<bool> IsEnabledAsync(Guid requestedUserId, string providerId, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(true);
        }
    }

    private sealed class TestProviderHealthTracker : IProviderHealthTracker
    {
        public int EligibilityCallCount { get; private set; }

        public Task<ProviderHealth> GetAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderHealth(providerId));

        public Task<IReadOnlyCollection<ProviderHealth>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<ProviderHealth>>(Array.Empty<ProviderHealth>());

        public Task RecordSuccessAsync(string providerId, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task RecordFailureAsync(string providerId, string error, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<bool> IsEligibleAsync(string providerId, CancellationToken cancellationToken)
        {
            EligibilityCallCount++;
            return Task.FromResult(true);
        }
    }

    private sealed class TestQuotaTracker(Guid userId) : IQuotaTracker
    {
        public int BatchCallCount { get; private set; }
        public int SingleModelCallCount { get; private set; }
        public IReadOnlyCollection<string> RequestedModelIds { get; private set; } = Array.Empty<string>();
        public Guid? RequestedUserId { get; private set; }

        public Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
            string providerId,
            string? modelId,
            Guid requestedUserId,
            CancellationToken cancellationToken)
        {
            SingleModelCallCount++;
            return Task.FromResult<IReadOnlyCollection<QuotaObservation>>(Array.Empty<QuotaObservation>());
        }

        public Task<IReadOnlyCollection<QuotaObservation>> GetAsync(
            string providerId,
            IReadOnlyCollection<string> modelIds,
            Guid requestedUserId,
            CancellationToken cancellationToken)
        {
            BatchCallCount++;
            RequestedModelIds = modelIds;
            RequestedUserId = requestedUserId;
            var now = DateTimeOffset.UtcNow;
            IReadOnlyCollection<QuotaObservation> observations =
            [
                new QuotaObservation(
                    userId, providerId, "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 0, 100, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "Test:model-a", now),
                new QuotaObservation(
                    userId, providerId, "model-b", QuotaScope.Model, QuotaUnit.Requests,
                    100, 50, 50, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "Test:model-b", now)
            ];
            return Task.FromResult(observations);
        }

        public Task RecordAsync(QuotaObservation observation, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
