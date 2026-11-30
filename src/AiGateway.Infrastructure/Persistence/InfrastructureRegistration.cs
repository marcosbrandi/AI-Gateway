using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AiGateway.Application.Catalog;
using AiGateway.Application.Health;
using AiGateway.Application.Security;
using AiGateway.Infrastructure.Catalog;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Infrastructure.Persistence;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ai-gateway");
        if (string.IsNullOrWhiteSpace(connectionString))
            return services;

        // All persistence consumers use the pooled context factory. Registering
        // AddDbContext alongside AddPooledDbContextFactory for the same context
        // creates incompatible DbContextOptions lifetimes.
        services.AddPooledDbContextFactory<AiGatewayDbContext>(options =>
            options.UseNpgsql(connectionString)
                .ReplaceService<IMigrationsIdGenerator, LegacyCompatibleMigrationsIdGenerator>());

        services.AddSingleton<IExternalCatalogLeaseStore, PostgresExternalCatalogLeaseStore>();
        services.AddSingleton<IExternalCatalogSyncRunStore, PostgresExternalCatalogSyncRunStore>();
        services.AddSingleton<IExternalCatalogSnapshotStore, PostgresExternalCatalogSnapshotStore>();
        services.AddSingleton<IExternalCatalogSourceStateReader, PostgresExternalCatalogSourceStateReader>();
        services.AddSingleton<IExternalCatalogSyncRunReader, PostgresExternalCatalogSyncRunReader>();
        services.AddSingleton<ModelsDevCatalogParser>();
        services.AddSingleton<IExternalCatalogSourceParser>(provider =>
            provider.GetRequiredService<ModelsDevCatalogParser>());
        services.AddSingleton<IExternalCatalogSourceSeedLoader, ModelsDevCatalogSeedLoader>();
        services.AddSingleton<IExternalCatalogSynchronizationService, ExternalCatalogSynchronizationService>();
        services.AddSingleton<IDatabaseReadiness, PostgresDatabaseReadiness>();
        services.AddSingleton<IGatewayApiKeyValidator, GatewayApiKeyValidator>();
        return services;
    }
}
