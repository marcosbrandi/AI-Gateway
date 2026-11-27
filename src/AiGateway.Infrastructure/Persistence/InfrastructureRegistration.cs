using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AiGateway.Application.Catalog;
using AiGateway.Application.Health;
using AiGateway.Application.Security;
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

        // Only the pooled factory is registered. Registering AddDbContext alongside
        // AddPooledDbContextFactory for the same context is invalid: AddDbContext binds
        // DbContextOptions to the scoped lifetime while the pooled factory binds it to
        // singleton, and the container's scope validation rejects the result at startup.
        // All consumers inject IDbContextFactory<AiGatewayDbContext>, so the factory
        // registration alone is sufficient.
        services.AddPooledDbContextFactory<AiGatewayDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<IExternalCatalogLeaseStore, PostgresExternalCatalogLeaseStore>();
        services.AddSingleton<IDatabaseReadiness, PostgresDatabaseReadiness>();
        services.AddSingleton<IGatewayApiKeyValidator, GatewayApiKeyValidator>();

        return services;
    }
}
