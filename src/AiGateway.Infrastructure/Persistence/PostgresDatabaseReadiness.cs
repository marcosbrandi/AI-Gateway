using AiGateway.Application.Health;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Persistence;

public sealed class PostgresDatabaseReadiness(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    ILogger<PostgresDatabaseReadiness> logger) : IDatabaseReadiness
{
    private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(3);

    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(ConnectionTimeout);

        try
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(timeout.Token);
            return await db.Database.CanConnectAsync(timeout.Token);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "PostgreSQL readiness check failed.");
            return false;
        }
    }
}
