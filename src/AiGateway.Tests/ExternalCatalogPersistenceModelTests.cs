using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Tests;

public sealed class ExternalCatalogPersistenceModelTests
{
    private static AiGatewayDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql("Host=unused;Database=unused;Username=unused;Password=unused")
            .Options;
        return new AiGatewayDbContext(options);
    }

    [Fact]
    public void Persistence_registration_exposes_distributed_lease_and_run_stores()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ai-gateway"] = "Host=localhost;Database=ai_gateway;Username=test;Password=test"
            })
            .Build();
        var services = new ServiceCollection();

        services.AddPersistence(configuration);

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(AiGateway.Application.Catalog.IExternalCatalogLeaseStore));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(AiGateway.Application.Catalog.IExternalCatalogSyncRunStore));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(AiGateway.Application.Catalog.IExternalCatalogSourceParser));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(AiGateway.Application.Catalog.IExternalCatalogSynchronizationService));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(AiGateway.Application.Catalog.IExternalCatalogSourceSeedLoader));
    }

    [Fact]
    public void External_catalog_uses_separate_tables_and_source_scoped_keys()
    {
        using var db = CreateContext();

        Assert.Equal("external_catalog_sources", db.Model.FindEntityType(typeof(ExternalCatalogSource))!.GetTableName());
        Assert.Equal("external_catalog_snapshots", db.Model.FindEntityType(typeof(ExternalCatalogSnapshot))!.GetTableName());
        Assert.Equal("external_catalog_sync_runs", db.Model.FindEntityType(typeof(ExternalCatalogSyncRun))!.GetTableName());
        Assert.Equal("external_catalog_sync_leases", db.Model.FindEntityType(typeof(ExternalCatalogSyncLease))!.GetTableName());
        Assert.Equal("external_catalog_providers", db.Model.FindEntityType(typeof(ExternalCatalogProvider))!.GetTableName());
        Assert.Equal("external_catalog_independent_models", db.Model.FindEntityType(typeof(ExternalCatalogIndependentModel))!.GetTableName());
        Assert.Equal("external_catalog_provider_models", db.Model.FindEntityType(typeof(ExternalCatalogProviderModel))!.GetTableName());

        Assert.Equal(
            new[] { nameof(ExternalCatalogProvider.SnapshotId), nameof(ExternalCatalogProvider.ExternalProviderId) },
            db.Model.FindEntityType(typeof(ExternalCatalogProvider))!.FindPrimaryKey()!.Properties.Select(x => x.Name));
        Assert.Equal(
            new[] { nameof(ExternalCatalogIndependentModel.SnapshotId), nameof(ExternalCatalogIndependentModel.ExternalModelId) },
            db.Model.FindEntityType(typeof(ExternalCatalogIndependentModel))!.FindPrimaryKey()!.Properties.Select(x => x.Name));
        Assert.Equal(
            new[] { nameof(ExternalCatalogProviderModel.SnapshotId), nameof(ExternalCatalogProviderModel.ExternalProviderId), nameof(ExternalCatalogProviderModel.ExternalModelId) },
            db.Model.FindEntityType(typeof(ExternalCatalogProviderModel))!.FindPrimaryKey()!.Properties.Select(x => x.Name));
    }

    [Fact]
    public void Sync_run_lifecycle_has_durable_status_and_recovery_fields()
    {
        using var db = CreateContext();
        var entity = db.Model.FindEntityType(typeof(ExternalCatalogSyncRun))!;

        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.Status)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.FencingToken)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.CreatedAtUtc)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.StartedAtUtc)));
        Assert.True(entity.FindProperty(nameof(ExternalCatalogSyncRun.StartedAtUtc))!.IsNullable);
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.CompletedAtUtc)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.PreservedSnapshotId)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.PublishedSnapshotId)));
        Assert.NotNull(entity.FindProperty(nameof(ExternalCatalogSyncRun.RetryCount)));
        Assert.Contains(entity.GetIndexes(), index =>
            index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(ExternalCatalogSyncRun.SourceId), nameof(ExternalCatalogSyncRun.Status), nameof(ExternalCatalogSyncRun.CreatedAtUtc) }));
    }

    [Fact]
    public void Canonical_reference_is_nullable_and_not_a_foreign_key()
    {
        using var db = CreateContext();
        var entity = db.Model.FindEntityType(typeof(ExternalCatalogProviderModel))!;
        var canonical = entity.FindProperty(nameof(ExternalCatalogProviderModel.CanonicalModelId));

        Assert.NotNull(canonical);
        Assert.True(canonical!.IsNullable);
        Assert.DoesNotContain(
            entity.GetForeignKeys(),
            foreignKey => foreignKey.Properties.Contains(canonical));
    }

    [Fact]
    public void External_catalog_metadata_is_jsonb_and_does_not_reuse_operational_entities()
    {
        using var db = CreateContext();
        var provider = db.Model.FindEntityType(typeof(ExternalCatalogProvider))!;
        var metadata = provider.FindProperty(nameof(ExternalCatalogProvider.MetadataJson));

        Assert.Equal("jsonb", metadata!.GetColumnType());
        var operationalProvider = db.Model.FindEntityType(typeof(AiGateway.Domain.Providers.Provider))!;
        Assert.DoesNotContain(
            operationalProvider.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(ExternalCatalogProvider));
        Assert.DoesNotContain(
            provider.GetForeignKeys(),
            foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(AiGateway.Domain.Providers.Provider));
    }
}
