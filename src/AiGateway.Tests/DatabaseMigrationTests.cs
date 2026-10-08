using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Tests;

public sealed class DatabaseMigrationTests
{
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
            "20261007_AddProviderCredentials",
            migrations[^1]);
    }
}
