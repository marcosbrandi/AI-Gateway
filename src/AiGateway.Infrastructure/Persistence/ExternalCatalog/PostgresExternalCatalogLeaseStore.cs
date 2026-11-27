using System.Data;
using System.Data.Common;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>PostgreSQL distributed lease using the database clock and fencing tokens.</summary>
public sealed class PostgresExternalCatalogLeaseStore(
    IDbContextFactory<AiGatewayDbContext> contextFactory) : IExternalCatalogLeaseStore
{
    public async Task<ExternalCatalogLease?> TryAcquireAsync(string sourceId, string ownerId, TimeSpan duration, CancellationToken cancellationToken)
    {
        Validate(sourceId, ownerId, duration);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();

        // Coordinate lease acquisition with run start and interrupted-run recovery.
        await using (var sourceLock = connection.CreateCommand())
        {
            sourceLock.Transaction = transaction.GetDbTransaction();
            sourceLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@sourceId, 0));";
            AddParameter(sourceLock, "sourceId", sourceId);
            await sourceLock.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = """
            INSERT INTO external_catalog_sync_leases
                ("SourceId", "OwnerId", "ExpiresAtUtc", "FencingToken", "AcquiredAtUtc", "RenewedAtUtc")
            SELECT @sourceId, @ownerId, clock_timestamp() + @duration, 1, clock_timestamp(), clock_timestamp()
            FROM external_catalog_sources
            WHERE "Id" = @sourceId AND "Enabled" = TRUE
            ON CONFLICT ("SourceId") DO UPDATE
            SET "OwnerId" = EXCLUDED."OwnerId",
                "ExpiresAtUtc" = clock_timestamp() + @duration,
                "FencingToken" = external_catalog_sync_leases."FencingToken" + 1,
                "AcquiredAtUtc" = clock_timestamp(),
                "RenewedAtUtc" = clock_timestamp()
            WHERE external_catalog_sync_leases."ExpiresAtUtc" <= clock_timestamp()
            RETURNING "FencingToken", "ExpiresAtUtc";
            """;
        AddParameter(command, "sourceId", sourceId);
        AddParameter(command, "ownerId", ownerId);
        AddParameter(command, "duration", duration);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        var lease = new ExternalCatalogLease(sourceId, ownerId, reader.GetInt64(0), reader.GetFieldValue<DateTimeOffset>(1));
        await reader.DisposeAsync();
        await transaction.CommitAsync(cancellationToken);
        return lease;
    }

    public async Task<bool> TryRenewAsync(ExternalCatalogLease lease, TimeSpan duration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        Validate(lease.SourceId, lease.OwnerId, duration);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var close = connection.State != ConnectionState.Open;
        if (close) await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE external_catalog_sync_leases
                SET "ExpiresAtUtc" = clock_timestamp() + @duration,
                    "RenewedAtUtc" = clock_timestamp()
                WHERE "SourceId" = @sourceId AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken
                  AND "ExpiresAtUtc" > clock_timestamp();
                """;
            AddParameter(command, "duration", duration);
            AddParameter(command, "sourceId", lease.SourceId);
            AddParameter(command, "ownerId", lease.OwnerId);
            AddParameter(command, "fencingToken", lease.FencingToken);
            return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
        finally { if (close) await db.Database.CloseConnectionAsync(); }
    }

    public async Task<bool> TryReleaseAsync(ExternalCatalogLease lease, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var close = connection.State != ConnectionState.Open;
        if (close) await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            await using var command = connection.CreateCommand();
            // Keep the row: deleting it would reset the fencing-token sequence.
            command.CommandText = """
                UPDATE external_catalog_sync_leases
                SET "ExpiresAtUtc" = clock_timestamp(), "RenewedAtUtc" = clock_timestamp()
                WHERE "SourceId" = @sourceId AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken;
                """;
            AddParameter(command, "sourceId", lease.SourceId);
            AddParameter(command, "ownerId", lease.OwnerId);
            AddParameter(command, "fencingToken", lease.FencingToken);
            return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
        finally { if (close) await db.Database.CloseConnectionAsync(); }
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

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
