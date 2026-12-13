using System.Reflection;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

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
            "20261205_AllowCentralIdentityProvisioning",
            migrations[^1]);
    }

    [Fact]
    public void User_scoped_quota_downgrade_checks_data_safety_before_destructive_ddl()
    {
        var builder = new MigrationBuilder("Npgsql");
        var migration = new UserScopedQuotaObservations();
        var down = typeof(UserScopedQuotaObservations).GetMethod(
            "Down",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(down);
        down!.Invoke(migration, [builder]);

        var guard = Assert.IsType<SqlOperation>(builder.Operations[0]);
        Assert.Contains("Cannot downgrade multi-user ownership", guard.Sql);
        Assert.Contains("DO $$", guard.Sql);
        Assert.Contains("END $$;", guard.Sql);
        Assert.Contains("FROM quota_observations", guard.Sql);
        Assert.Contains("FROM provider_credentials", guard.Sql);
        Assert.Contains("FROM user_provider_configurations", guard.Sql);
        Assert.Contains("provider.\"Enabled\" IS TRUE", guard.Sql);
        Assert.Contains("master_user_id IS NULL", guard.Sql);
        Assert.Contains("OR NOT EXISTS", guard.Sql);
        Assert.Contains("configuration.\"UserId\" = master_user_id", guard.Sql);
        Assert.Contains("configuration.\"ProviderId\" = provider.\"Id\"", guard.Sql);
        Assert.Contains("an enabled provider has no legacy master-user setting", guard.Sql);
        Assert.Contains("FROM gateway_api_keys", guard.Sql);
        Assert.Contains("master_user_id IS NULL AND EXISTS", guard.Sql);
        Assert.Contains("no legacy master administrator account is available", guard.Sql);
        Assert.Contains("configuration.\"IsEnabled\" IS DISTINCT FROM provider.\"Enabled\"", guard.Sql);
        Assert.IsType<DropForeignKeyOperation>(builder.Operations[1]);
    }

    [Fact]
    public void Gateway_api_key_ownership_downgrade_checks_data_safety_before_destructive_ddl()
    {
        var builder = new MigrationBuilder("Npgsql");
        var migration = new AddGatewayApiKeyOwners();
        var down = typeof(AddGatewayApiKeyOwners).GetMethod(
            "Down",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(down);
        down!.Invoke(migration, [builder]);

        var guard = Assert.IsType<SqlOperation>(builder.Operations[0]);
        Assert.Contains("Cannot downgrade Gateway API key ownership", guard.Sql);
        Assert.Contains("DO $$", guard.Sql);
        Assert.Contains("END $$;", guard.Sql);
        Assert.Contains("master_user_id IS NULL AND EXISTS", guard.Sql);
        Assert.Contains("no legacy master administrator account is available", guard.Sql);
        Assert.IsType<DropForeignKeyOperation>(builder.Operations[1]);
    }

    [Fact]
    public void User_owned_credential_downgrade_checks_data_safety_before_destructive_ddl()
    {
        var builder = new MigrationBuilder("Npgsql");
        var migration = new UserOwnedProviderCredentials();
        var down = typeof(UserOwnedProviderCredentials).GetMethod(
            "Down",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(down);
        down!.Invoke(migration, [builder]);

        var guard = Assert.IsType<SqlOperation>(builder.Operations[0]);
        Assert.Contains("Cannot downgrade user-owned provider credentials", guard.Sql);
        Assert.Contains("provider.\"Enabled\" IS TRUE", guard.Sql);
        Assert.Contains("NOT EXISTS", guard.Sql);
        Assert.Contains("configuration.\"UserId\" = master_user_id", guard.Sql);
        Assert.Contains("configuration.\"ProviderId\" = provider.\"Id\"", guard.Sql);
        Assert.Contains("an enabled provider has no legacy master-user setting", guard.Sql);
        Assert.IsType<DropForeignKeyOperation>(builder.Operations[1]);
    }
    [Fact]
    public void Admin_user_legacy_external_identity_columns_are_optional()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql(
                "Host=unused;Database=unused;Username=unused;Password=unused",
                options => options.MigrationsAssembly(typeof(AiGatewayDbContext).Assembly.GetName().Name))
            .Options;

        using var db = new AiGatewayDbContext(options);
        var entityType = db.Model.FindEntityType(typeof(AiGateway.Domain.Security.AdminUser));

        Assert.NotNull(entityType);
        Assert.True(entityType!.FindProperty(nameof(AiGateway.Domain.Security.AdminUser.ExternalProvider))!.IsNullable);
        Assert.True(entityType.FindProperty(nameof(AiGateway.Domain.Security.AdminUser.ExternalSubject))!.IsNullable);
    }

    [Fact]
    public void Admin_user_identity_downgrade_checks_for_existing_links_before_dropping_the_table()
    {
        var builder = new MigrationBuilder("Npgsql");
        var migration = new AddAdminUserIdentities();
        var down = typeof(AddAdminUserIdentities).GetMethod(
            "Down",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(down);
        down!.Invoke(migration, [builder]);

        var guard = Assert.IsType<SqlOperation>(builder.Operations[0]);
        Assert.Contains("Cannot downgrade while Auth-Gateway identity links exist", guard.Sql);
        Assert.Contains("DO $$", guard.Sql);
        Assert.Contains("END $$;", guard.Sql);
        Assert.Contains("FROM admin_user_identities", guard.Sql);
        Assert.IsType<DropTableOperation>(builder.Operations[1]);
    }

}
