using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AiGateway.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AiGatewayDbContext>
{
    public AiGatewayDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("AI_GATEWAY_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=ai_gateway;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseNpgsql(connectionString)
            .ReplaceService<IMigrationsIdGenerator, LegacyCompatibleMigrationsIdGenerator>()
            .Options;

        return new AiGatewayDbContext(options);
    }
}
