using AiGateway.Application.Catalog;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Tests;

public sealed class CatalogSynchronizerTests
{
    [Fact]
    public async Task ModelCatalog_Adds_newly_discovered_model()
    {
        var provider = CreateProvider();
        var discovered = CreateModel(provider.Id, "model-a");
        var discovery = new StubModelDiscovery(discovered);
        var factory = CreateDbFactory();

        var synchronizer = new ModelCatalogSynchronizer(
            new StubProviderRegistry(provider),
            discovery,
            new StubModelClassifier(),
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();

        Assert.Equal(1, result.ProvidersProcessed);
        Assert.Equal(0, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(1, result.ModelsDiscovered);
        Assert.Equal(1, result.ModelsAdded);
        Assert.Equal(0, result.ModelsReactivated);
        Assert.Equal(0, result.ModelsMarkedUnavailable);
        Assert.Equal("model-a", Assert.Single(db.DiscoveredModels).ModelId);
        Assert.Equal(ModelDiscoveryState.Available, db.DiscoveredModels.Single().State);
    }

    [Fact]
    public async Task ModelCatalog_Marks_missing_model_unavailable_after_valid_empty_discovery()
    {
        var provider = CreateProvider();
        var factory = CreateDbFactory();

        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.DiscoveredModels.Add(CreateModel(provider.Id, "model-a"));
            await seedDb.SaveChangesAsync();
        }

        var synchronizer = new ModelCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new StubModelDiscovery(),
            new StubModelClassifier(),
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var model = Assert.Single(db.DiscoveredModels);

        Assert.Equal(0, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(0, result.ModelsAdded);
        Assert.Equal(1, result.ModelsMarkedUnavailable);
        Assert.Equal(ModelDiscoveryState.Unavailable, model.State);
    }

    [Fact]
    public async Task ModelCatalog_Does_not_mark_models_unavailable_after_discovery_failure()
    {
        var provider = CreateProvider();
        var factory = CreateDbFactory();

        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.DiscoveredModels.Add(CreateModel(provider.Id, "model-a"));
            await seedDb.SaveChangesAsync();
        }

        var synchronizer = new ModelCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new StubModelDiscovery(
                DiscoveryResult<DiscoveredModel>.Failed("upstream unavailable")),
            new StubModelClassifier(),
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var model = Assert.Single(db.DiscoveredModels);

        Assert.Equal(1, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(0, result.ModelsDiscovered);
        Assert.Equal(0, result.ModelsMarkedUnavailable);
        Assert.Equal(ModelDiscoveryState.Discovered, model.State);
    }

    [Fact]
    public async Task ModelCatalog_Reactivates_existing_model_and_refreshes_classification()
    {
        var provider = CreateProvider();
        var existing = CreateModel(provider.Id, "model-a");
        existing.MarkUnavailable();

        var factory = CreateDbFactory();
        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.DiscoveredModels.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var discovered = CreateModel(provider.Id, "model-a");
        discovered.SetClassification(
            ModelCapabilities.Chat | ModelCapabilities.Coding,
            ModelPricingClass.Free,
            ModelAllowanceType.Recurring,
            hasDiscoveryMetadata: true);

        var synchronizer = new ModelCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new StubModelDiscovery(discovered),
            new StubModelClassifier(),
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var model = Assert.Single(db.DiscoveredModels);

        Assert.Equal(1, result.ModelsReactivated);
        Assert.Equal(ModelDiscoveryState.Available, model.State);
        Assert.Equal(ModelCapabilities.Chat | ModelCapabilities.Coding, model.Capabilities);
        Assert.Equal(ModelPricingClass.Free, model.PricingClass);
        Assert.Equal(ModelAllowanceType.Recurring, model.AllowanceType);
    }

    [Fact]
    public async Task OfferCatalog_Adds_new_offer()
    {
        var provider = CreateProvider();
        var offer = CreateOffer(provider.Id, "model-a", "peer-a");
        var factory = CreateDbFactory();

        var synchronizer = new OfferCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new[] { new StubOfferDiscovery(provider.Id, offer) },
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();

        Assert.Equal(1, result.ProvidersProcessed);
        Assert.Equal(0, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(1, result.OffersDiscovered);
        Assert.Equal(1, result.OffersAdded);
        Assert.Equal(0, result.OffersUpdated);
        Assert.Equal(0, result.OffersMarkedUnavailable);
        Assert.Equal("peer-a", Assert.Single(db.ProviderOffers).PeerId);
    }

    [Fact]
    public async Task OfferCatalog_Updates_existing_offer_without_replacing_identity()
    {
        var provider = CreateProvider();
        var existing = CreateOffer(provider.Id, "model-a", "peer-a");

        var factory = CreateDbFactory();
        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.ProviderOffers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var discovered = CreateOffer(
            provider.Id,
            "model-a",
            "peer-a",
            ModelPricingClass.Paid,
            ModelAllowanceType.None,
            0.42m,
            91);

        var synchronizer = new OfferCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new[] { new StubOfferDiscovery(provider.Id, discovered) },
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var offer = Assert.Single(db.ProviderOffers);

        Assert.Equal(1, result.OffersUpdated);
        Assert.Equal(existing.Id, offer.Id);
        Assert.Equal(ModelPricingClass.Paid, offer.PricingClass);
        Assert.Equal(0.42m, offer.Price);
        Assert.Equal(91, offer.TrustScore);
        Assert.Equal(ProviderOfferState.Available, offer.State);
    }

    [Fact]
    public async Task OfferCatalog_Marks_missing_offer_unavailable_after_valid_empty_discovery()
    {
        var provider = CreateProvider();
        var existing = CreateOffer(provider.Id, "model-a", "peer-a");

        var factory = CreateDbFactory();
        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.ProviderOffers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var synchronizer = new OfferCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new[] { new StubOfferDiscovery(provider.Id) },
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var offer = Assert.Single(db.ProviderOffers);

        Assert.Equal(0, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(1, result.OffersMarkedUnavailable);
        Assert.Equal(ProviderOfferState.Unavailable, offer.State);
    }

    [Fact]
    public async Task OfferCatalog_Does_not_mark_offers_unavailable_after_discovery_failure()
    {
        var provider = CreateProvider();
        var existing = CreateOffer(provider.Id, "model-a", "peer-a");

        var factory = CreateDbFactory();
        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.ProviderOffers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var synchronizer = new OfferCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new[]
            {
                new StubOfferDiscovery(
                    provider.Id,
                    DiscoveryResult<ProviderOffer>.Failed("upstream unavailable"))
            },
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var offer = Assert.Single(db.ProviderOffers);

        Assert.Equal(1, result.ProvidersFailed);
        Assert.Equal(0, result.ProvidersSkipped);
        Assert.Equal(0, result.OffersDiscovered);
        Assert.Equal(0, result.OffersMarkedUnavailable);
        Assert.Equal(ProviderOfferState.Available, offer.State);
    }

    [Fact]
    public async Task ModelCatalog_Rejects_duplicate_model_ids_without_mutating_existing_catalog()
    {
        var provider = CreateProvider();
        var factory = CreateDbFactory();
        var existing = CreateModel(provider.Id, "model-a");
        existing.MarkAvailable();

        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.DiscoveredModels.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var synchronizer = new ModelCatalogSynchronizer(
            new StubProviderRegistry(provider),
            new StubModelDiscovery(
                CreateModel(provider.Id, "model-b"),
                CreateModel(provider.Id, "MODEL-B")),
            new StubModelClassifier(),
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var persisted = Assert.Single(db.DiscoveredModels);

        Assert.Equal(1, result.ProvidersFailed);
        Assert.Equal(0, result.ModelsDiscovered);
        Assert.Equal(0, result.ModelsAdded);
        Assert.Equal(0, result.ModelsMarkedUnavailable);
        Assert.Equal("model-a", persisted.ModelId);
        Assert.Equal(ModelDiscoveryState.Available, persisted.State);
    }

    [Fact]
    public async Task OfferCatalog_Rejects_duplicate_offer_identities_across_discovery_adapters()
    {
        var provider = CreateProvider();
        var factory = CreateDbFactory();
        var existing = CreateOffer(
            provider.Id,
            "model-a",
            "peer-a",
            ModelPricingClass.Paid,
            ModelAllowanceType.None,
            0.10m,
            70);

        await using (var seedDb = await factory.CreateDbContextAsync())
        {
            seedDb.ProviderOffers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var discoveries = new IOfferDiscovery[]
        {
            new StubOfferDiscovery(
                provider.Id,
                CreateOffer(
                    provider.Id,
                    "model-b",
                    "peer-b",
                    ModelPricingClass.Paid,
                    ModelAllowanceType.None,
                    0.25m,
                    75)),
            new StubOfferDiscovery(
                provider.Id,
                CreateOffer(
                    provider.Id,
                    "MODEL-B",
                    "peer-b",
                    ModelPricingClass.Paid,
                    ModelAllowanceType.None,
                    0.50m,
                    95))
        };

        var synchronizer = new OfferCatalogSynchronizer(
            new StubProviderRegistry(provider),
            discoveries,
            factory,
            new CatalogSynchronizationGate());

        var result = await synchronizer.SynchronizeAsync(CancellationToken.None);

        await using var db = await factory.CreateDbContextAsync();
        var persisted = Assert.Single(db.ProviderOffers);

        Assert.Equal(1, result.ProvidersFailed);
        Assert.Equal(0, result.OffersDiscovered);
        Assert.Equal(0, result.OffersAdded);
        Assert.Equal(0, result.OffersUpdated);
        Assert.Equal(existing.Id, persisted.Id);
        Assert.Equal(0.10m, persisted.Price);
        Assert.Equal(70, persisted.TrustScore);
    }

    private static Provider CreateProvider()
    {
        var provider = new Provider(
            "provider-test",
            "Provider Test",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        provider.ConfigureInitialPolicy(true, true, false);
        return provider;
    }

    private static DiscoveredModel CreateModel(string providerId, string modelId) =>
        new(providerId, modelId);

    private static ProviderOffer CreateOffer(
        string providerId,
        string modelId,
        string peerId,
        ModelPricingClass pricingClass = ModelPricingClass.Free,
        ModelAllowanceType allowanceType = ModelAllowanceType.Promotional,
        decimal? price = null,
        int trustScore = 80) =>
        new(
            providerId,
            modelId,
            peerId: peerId,
            pricingClass: pricingClass,
            allowanceType: allowanceType,
            price: price,
            trustScore: trustScore);

    private static IDbContextFactory<AiGatewayDbContext> CreateDbFactory()
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<AiGatewayDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString("N")));

        return services.BuildServiceProvider()
            .GetRequiredService<IDbContextFactory<AiGatewayDbContext>>();
    }

    private sealed class StubProviderRegistry(Provider provider) : IProviderRegistry
    {
        public IReadOnlyCollection<Provider> GetAll() => new[] { provider };

        public Provider? Get(string providerId) =>
            string.Equals(provider.Id, providerId, StringComparison.OrdinalIgnoreCase)
                ? provider
                : null;
    }

    private sealed class StubModelDiscovery : IProviderDiscovery
    {
        private readonly DiscoveryResult<DiscoveredModel> _result;

        public StubModelDiscovery(params DiscoveredModel[] models)
        {
            _result = DiscoveryResult<DiscoveredModel>.Success(models);
        }

        public StubModelDiscovery(DiscoveryResult<DiscoveredModel> result)
        {
            _result = result;
        }

        public Task<DiscoveryResult<DiscoveredModel>> DiscoverAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult(_result);
    }

    private sealed class StubModelClassifier : IModelClassifier
    {
        public ModelClassification Classify(Provider provider, string modelId) =>
            new(ModelCapabilities.Chat, ModelPricingClass.Unknown, ModelAllowanceType.Unknown);
    }

    private sealed class StubOfferDiscovery : IOfferDiscovery
    {
        private readonly string _providerId;
        private readonly DiscoveryResult<ProviderOffer> _result;

        public StubOfferDiscovery(string providerId, params ProviderOffer[] offers)
        {
            _providerId = providerId;
            _result = DiscoveryResult<ProviderOffer>.Success(offers);
        }

        public StubOfferDiscovery(
            string providerId,
            DiscoveryResult<ProviderOffer> result)
        {
            _providerId = providerId;
            _result = result;
        }

        public bool CanDiscover(string providerId) =>
            string.Equals(_providerId, providerId, StringComparison.OrdinalIgnoreCase);

        public Task<DiscoveryResult<ProviderOffer>> DiscoverAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult(_result);
    }
}
