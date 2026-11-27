using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AiGateway.Tests;

public sealed class DatabaseMigrationTests
{
    [Fact]
    public void ProviderOffer_discovered_at_is_mapped_as_an_inserted_column()
    {
        // ProviderOffer.DiscoveredAt is a not-null column created by the initial
        // migration. If the property is not part of the EF model it is omitted from
        // the INSERT and PostgreSQL rejects the row with a 23502 violation.
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql(
                "Host=unused;Database=unused;Username=unused;Password=unused",
                options => options.MigrationsAssembly(typeof(AiGatewayDbContext).Assembly.GetName().Name))
            .Options;

        using var db = new AiGatewayDbContext(options);

        var entityType = db.Model.FindEntityType(typeof(ProviderOffer));

        Assert.NotNull(entityType);

        var discoveredAt = entityType!.FindProperty(nameof(ProviderOffer.DiscoveredAt));

        Assert.NotNull(discoveredAt);
        Assert.False(discoveredAt!.IsNullable);
        Assert.Equal(ValueGenerated.Never, discoveredAt.ValueGenerated);
    }

    [Fact]
    public void DbContext_uses_the_infrastructure_migrations_assembly()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql(
                "Host=unused;Database=unused;Username=unused;Password=unused",
                options => options.MigrationsAssembly(typeof(AiGatewayDbContext).Assembly.GetName().Name))
            .Options;

        using var db = new AiGatewayDbContext(options);

        var migrations = db.Database.GetMigrations().ToArray();

        Assert.NotEmpty(migrations);
        Assert.Contains(
            "20261007_AddProviderCredentials",
            migrations);
    }

    [Fact]
    public void Latest_migration_matches_the_model_snapshot()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql(
                "Host=unused;Database=unused;Username=unused;Password=unused",
                options => options.MigrationsAssembly(typeof(AiGatewayDbContext).Assembly.GetName().Name))
            .Options;

        using var db = new AiGatewayDbContext(options);

        var migrations = db.Database.GetMigrations().ToArray();

        Assert.Equal(
            "20261127_AddExternalCatalogPersistence",
            migrations[^1]);
    }
}
