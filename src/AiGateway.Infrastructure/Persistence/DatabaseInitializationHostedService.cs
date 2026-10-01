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

        logger.LogInformation(
            "AI Gateway PostgreSQL database migrations are applied and the PostgreSQL database is ready.");
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
