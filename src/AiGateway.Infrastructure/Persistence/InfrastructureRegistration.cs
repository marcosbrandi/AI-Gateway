using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        services.AddDbContext<AiGatewayDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddPooledDbContextFactory<AiGatewayDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}
