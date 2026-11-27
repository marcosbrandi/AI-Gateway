using System.Data;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>
/// PostgreSQL-backed distributed lease. Acquisition is a single atomic
/// INSERT .. ON CONFLICT .. WHERE statement; no process-local lock is used.
/// </summary>
public sealed class PostgresExternalCatalogLeaseStore(
    IDbContextFactory<AiGatewayDbContext> contextFactory,
    TimeProvider timeProvider) : IExternalCatalogLeaseStore
{
    public async Task<ExternalCatalogLease?> TryAcquireAsync(
        string sourceId,
        string ownerId,
        TimeSpan duration,
        CancellationToken cancellationToken)
    {
        Validate(sourceId, ownerId, duration);

        var now = timeProvider.GetUtcNow();
        var expiresAt = now.Add(duration);

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != ConnectionState.Open;
        if (closeConnection)
            await db.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO external_catalog_sync_leases
                    ("SourceId", "OwnerId", "ExpiresAtUtc", "FencingToken", "AcquiredAtUtc", "RenewedAtUtc")
                VALUES
                    (@sourceId, @ownerId, @expiresAt, 1, @now, @now)
                ON CONFLICT ("SourceId") DO UPDATE
                SET "OwnerId" = EXCLUDED."OwnerId",
                    "ExpiresAtUtc" = EXCLUDED."ExpiresAtUtc",
                    "FencingToken" = external_catalog_sync_leases."FencingToken" + 1,
                    "AcquiredAtUtc" = EXCLUDED."AcquiredAtUtc",
                    "RenewedAtUtc" = EXCLUDED."RenewedAtUtc"
                WHERE external_catalog_sync_leases."ExpiresAtUtc" <= @now
                RETURNING "FencingToken";
                """;
            AddParameter(command, "sourceId", sourceId);
            AddParameter(command, "ownerId", ownerId);
            AddParameter(command, "expiresAt", expiresAt);
            AddParameter(command, "now", now);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            if (result is null or DBNull)
                return null;

            return new ExternalCatalogLease(sourceId, ownerId, Convert.ToInt64(result), expiresAt);
        }
        finally
        {
            if (closeConnection)
                await db.Database.CloseConnectionAsync();
        }
    }

    public async Task<bool> TryRenewAsync(
        ExternalCatalogLease lease,
        TimeSpan duration,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        Validate(lease.SourceId, lease.OwnerId, duration);

        var now = timeProvider.GetUtcNow();
        var expiresAt = now.Add(duration);

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != ConnectionState.Open;
        if (closeConnection)
            await db.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE external_catalog_sync_leases
                SET "ExpiresAtUtc" = @expiresAt,
                    "RenewedAtUtc" = @now
                WHERE "SourceId" = @sourceId
                  AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken
                  AND "ExpiresAtUtc" > @now;
                """;
            AddParameter(command, "expiresAt", expiresAt);
            AddParameter(command, "now", now);
            AddParameter(command, "sourceId", lease.SourceId);
            AddParameter(command, "ownerId", lease.OwnerId);
            AddParameter(command, "fencingToken", lease.FencingToken);

            return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
        finally
        {
            if (closeConnection)
                await db.Database.CloseConnectionAsync();
        }
    }

    public async Task<bool> TryReleaseAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        var now = timeProvider.GetUtcNow();

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != ConnectionState.Open;
        if (closeConnection)
            await db.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            // Keep the row and fencing token: deleting it would reset the token
            // on the next insert and allow an old executor's token to be reused.
            command.CommandText = """
                UPDATE external_catalog_sync_leases
                SET "ExpiresAtUtc" = @now,
                    "RenewedAtUtc" = @now
                WHERE "SourceId" = @sourceId
                  AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken;
                """;
            AddParameter(command, "now", now);
            AddParameter(command, "sourceId", lease.SourceId);
            AddParameter(command, "ownerId", lease.OwnerId);
            AddParameter(command, "fencingToken", lease.FencingToken);

            return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
        finally
        {
            if (closeConnection)
                await db.Database.CloseConnectionAsync();
        }
    }

    private static void Validate(string sourceId, string ownerId, TimeSpan duration)
    {
        if (string.IsNullOrWhiteSpace(sourceId) || sourceId.Length > 100)
            throw new ArgumentException("Source ID must contain between 1 and 100 characters.", nameof(sourceId));
        if (string.IsNullOrWhiteSpace(ownerId) || ownerId.Length > 200)
            throw new ArgumentException("Owner ID must contain between 1 and 200 characters.", nameof(ownerId));
        if (duration <= TimeSpan.Zero || duration > TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(duration), "Lease duration must be greater than zero and at most one hour.");
    }

    private static void AddParameter(System.Data.Common.DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
