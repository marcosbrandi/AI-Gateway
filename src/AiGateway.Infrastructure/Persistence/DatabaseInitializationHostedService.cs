using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Persistence;

public sealed class DatabaseInitializationHostedService(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    ILogger<DatabaseInitializationHostedService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);

        // Register the source after its table exists. Existing operator settings are preserved.
        await db.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO external_catalog_sources
                ("Id", "Name", "RequestedUrl", "Enabled", "StaleAfterSeconds", "CreatedAtUtc", "UpdatedAtUtc")
            VALUES
                ('models.dev', 'models.dev', 'https://models.dev/catalog.json?type=all',
                 TRUE, 604800, clock_timestamp(), clock_timestamp())
            ON CONFLICT ("Id") DO NOTHING;
            """,
            cancellationToken);

        logger.LogInformation("AI Gateway PostgreSQL database migrations are applied and the PostgreSQL database is ready.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
