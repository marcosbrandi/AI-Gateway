using System.Data.Common;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>
/// Persists synchronization run lifecycle using the database clock and the
/// current lease capability. Every state transition is guarded by its fencing token.
/// </summary>
public sealed class PostgresExternalCatalogSyncRunStore(
    IDbContextFactory<AiGatewayDbContext> contextFactory) : IExternalCatalogSyncRunStore
{

    public async Task<Guid?> EnqueueAsync(string sourceId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        await using (var sourceLock = connection.CreateCommand())
        {
            sourceLock.Transaction = transaction.GetDbTransaction();
            sourceLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@sourceId, 0));";
            AddParameter(sourceLock, "sourceId", sourceId);
            await sourceLock.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var existing = connection.CreateCommand())
        {
            existing.Transaction = transaction.GetDbTransaction();
            existing.CommandText = """
                SELECT run."Id"
                FROM external_catalog_sync_runs AS run
                INNER JOIN external_catalog_sources AS source ON source."Id" = run."SourceId"
                WHERE run."SourceId" = @sourceId AND source."Enabled" = TRUE
                  AND run."Status" IN ('Pending', 'Running')
                ORDER BY run."QueuedAtUtc" LIMIT 1;
                """;
            AddParameter(existing, "sourceId", sourceId);
            var activeId = await existing.ExecuteScalarAsync(cancellationToken);
            if (activeId is Guid activeRunId)
            {
                await transaction.CommitAsync(cancellationToken);
                return activeRunId;
            }
        }

        await using var enqueue = connection.CreateCommand();
        enqueue.Transaction = transaction.GetDbTransaction();
        enqueue.CommandText = """
            INSERT INTO external_catalog_sync_runs
                ("Id", "SourceId", "Status", "FencingToken", "QueuedAtUtc", "StartedAtUtc",
                 "CompletedAtUtc", "PreservedSnapshotId", "ProviderCount", "IndependentModelCount",
                 "ProviderModelCount", "RetryCount")
            SELECT @runId, source."Id", 'Pending', 0, clock_timestamp(), NULL,
                   NULL, NULL, 0, 0, 0, 0
            FROM external_catalog_sources AS source
            WHERE source."Id" = @sourceId AND source."Enabled" = TRUE
            RETURNING "Id";
            """;
        AddParameter(enqueue, "runId", Guid.NewGuid());
        AddParameter(enqueue, "sourceId", sourceId);
        var result = await enqueue.ExecuteScalarAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result is Guid runId ? runId : null;
    }

    public async Task<bool> HasPendingAsync(string sourceId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.OpenConnectionAsync(cancellationToken);
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT EXISTS (
                SELECT 1
                FROM external_catalog_sync_runs AS run
                INNER JOIN external_catalog_sources AS source ON source."Id" = run."SourceId"
                WHERE run."SourceId" = @sourceId
                  AND run."Status" = 'Pending'
                  AND source."Enabled" = TRUE
            );
            """;
        AddParameter(command, "sourceId", sourceId);
        return Convert.ToBoolean(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<Guid?> TryClaimPendingAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        await using (var sourceLock = connection.CreateCommand())
        {
            sourceLock.Transaction = transaction.GetDbTransaction();
            sourceLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@sourceId, 0));";
            AddParameter(sourceLock, "sourceId", lease.SourceId);
            await sourceLock.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var leaseCheck = connection.CreateCommand())
        {
            leaseCheck.Transaction = transaction.GetDbTransaction();
            leaseCheck.CommandText = """
                SELECT 1 FROM external_catalog_sync_leases
                WHERE "SourceId" = @sourceId AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken
                  AND "ExpiresAtUtc" > clock_timestamp()
                FOR UPDATE;
                """;
            AddParameter(leaseCheck, "sourceId", lease.SourceId);
            AddParameter(leaseCheck, "ownerId", lease.OwnerId);
            AddParameter(leaseCheck, "fencingToken", lease.FencingToken);
            if (await leaseCheck.ExecuteScalarAsync(cancellationToken) is null)
                return null;
        }

        await using var claim = connection.CreateCommand();
        claim.Transaction = transaction.GetDbTransaction();
        claim.CommandText = """
            WITH candidate AS (
                SELECT run."Id"
                FROM external_catalog_sync_runs AS run
                INNER JOIN external_catalog_sources AS source ON source."Id" = run."SourceId"
                WHERE run."SourceId" = @sourceId AND run."Status" = 'Pending'
                  AND source."Enabled" = TRUE
                ORDER BY run."QueuedAtUtc", run."Id"
                LIMIT 1
                FOR UPDATE OF run SKIP LOCKED
            )
            UPDATE external_catalog_sync_runs AS run
            SET "Status" = 'Running', "FencingToken" = @fencingToken,
                "StartedAtUtc" = clock_timestamp(),
                "PreservedSnapshotId" = source."ActiveSnapshotId"
            FROM candidate, external_catalog_sources AS source
            WHERE run."Id" = candidate."Id" AND source."Id" = run."SourceId"
            RETURNING run."Id";
            """;
        AddParameter(claim, "sourceId", lease.SourceId);
        AddParameter(claim, "fencingToken", lease.FencingToken);
        var result = await claim.ExecuteScalarAsync(cancellationToken);
        if (result is not Guid runId)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        await using var sourceUpdate = connection.CreateCommand();
        sourceUpdate.Transaction = transaction.GetDbTransaction();
        sourceUpdate.CommandText = """
            UPDATE external_catalog_sources
            SET "LastAttemptAtUtc" = clock_timestamp(), "UpdatedAtUtc" = clock_timestamp()
            WHERE "Id" = @sourceId;
            """;
        AddParameter(sourceUpdate, "sourceId", lease.SourceId);
        await sourceUpdate.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return runId;
    }

    public async Task<Guid?> TryStartAsync(
        ExternalCatalogLease lease,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();

        // Serialize starts per source even if the same lease capability is submitted twice.
        await using (var sourceLock = connection.CreateCommand())
        {
            sourceLock.Transaction = transaction.GetDbTransaction();
            sourceLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@sourceId, 0));";
            AddParameter(sourceLock, "sourceId", lease.SourceId);
            await sourceLock.ExecuteNonQueryAsync(cancellationToken);
        }

        // Lock and validate the lease row for the whole state transition. A takeover
        // cannot race this run creation; clock_timestamp avoids transaction-start time.
        await using (var leaseCheck = connection.CreateCommand())
        {
            leaseCheck.Transaction = transaction.GetDbTransaction();
            leaseCheck.CommandText = """
                SELECT 1
                FROM external_catalog_sync_leases
                WHERE "SourceId" = @sourceId
                  AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken
                  AND "ExpiresAtUtc" > clock_timestamp()
                FOR UPDATE;
                """;
            AddParameter(leaseCheck, "sourceId", lease.SourceId);
            AddParameter(leaseCheck, "ownerId", lease.OwnerId);
            AddParameter(leaseCheck, "fencingToken", lease.FencingToken);
            if (await leaseCheck.ExecuteScalarAsync(cancellationToken) is null)
                return null;
        }

        await using var command = connection.CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = """
            INSERT INTO external_catalog_sync_runs
                ("Id", "SourceId", "Status", "FencingToken", "QueuedAtUtc", "StartedAtUtc", "PreservedSnapshotId",
                 "ProviderCount", "IndependentModelCount", "ProviderModelCount", "RetryCount")
            SELECT
                @runId, source."Id", 'Running', @fencingToken, clock_timestamp(), clock_timestamp(), source."ActiveSnapshotId",
                0, 0, 0, 0
            FROM external_catalog_sources AS source
            WHERE source."Id" = @sourceId
              AND source."Enabled" = TRUE
              AND NOT EXISTS (
                  SELECT 1 FROM external_catalog_sync_runs AS active
                  WHERE active."SourceId" = source."Id"
                    AND active."Status" IN ('Pending', 'Running')
              )
            RETURNING "Id";
            """;
        AddParameter(command, "runId", Guid.NewGuid());
        AddParameter(command, "fencingToken", lease.FencingToken);
        AddParameter(command, "sourceId", lease.SourceId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is null or DBNull)
            return null;

        var runId = (Guid)result;
        await using var update = connection.CreateCommand();
        update.Transaction = transaction.GetDbTransaction();
        update.CommandText = """
            UPDATE external_catalog_sources
            SET "LastAttemptAtUtc" = clock_timestamp(),
                "UpdatedAtUtc" = clock_timestamp()
            WHERE "Id" = @sourceId;
            """;
        AddParameter(update, "sourceId", lease.SourceId);
        await update.ExecuteNonQueryAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return runId;
    }

    public async Task<bool> TryCompleteAsync(
        ExternalCatalogLease lease,
        Guid runId,
        ExternalCatalogRunOutcome outcome,
        string? sourceSha256,
        int providerCount,
        int independentModelCount,
        int providerModelCount,
        int retryCount,
        string? failureCode,
        string? failureMessage,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        if (runId == Guid.Empty)
            throw new ArgumentException("Run ID cannot be empty.", nameof(runId));
        if (providerCount < 0 || independentModelCount < 0 || providerModelCount < 0 || retryCount < 0)
            throw new ArgumentOutOfRangeException(nameof(providerCount), "Counts and retry count cannot be negative.");
        if (sourceSha256 is not null && (sourceSha256.Length != 64 || !sourceSha256.All(Uri.IsHexDigit)))
            throw new ArgumentException("Source SHA-256 must contain exactly 64 hexadecimal characters.", nameof(sourceSha256));
        if (failureCode?.Length > 100 || failureMessage?.Length > 2000)
            throw new ArgumentException("Failure details exceed their persistence limits.");

        var status = outcome switch
        {
            ExternalCatalogRunOutcome.Succeeded => "Succeeded",
            ExternalCatalogRunOutcome.Failed => "Failed",
            ExternalCatalogRunOutcome.Cancelled => "Cancelled",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome))
        };

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();

        // Hold the lease row lock until the run and source status are committed.
        // This prevents a new fencing token from being issued during completion.
        await using (var leaseCheck = connection.CreateCommand())
        {
            leaseCheck.Transaction = transaction.GetDbTransaction();
            leaseCheck.CommandText = """
                SELECT 1
                FROM external_catalog_sync_leases
                WHERE "SourceId" = @sourceId
                  AND "OwnerId" = @ownerId
                  AND "FencingToken" = @fencingToken
                  AND "ExpiresAtUtc" > clock_timestamp()
                FOR UPDATE;
                """;
            AddParameter(leaseCheck, "sourceId", lease.SourceId);
            AddParameter(leaseCheck, "ownerId", lease.OwnerId);
            AddParameter(leaseCheck, "fencingToken", lease.FencingToken);
            if (await leaseCheck.ExecuteScalarAsync(cancellationToken) is null)
                return false;
        }

        await using var command = connection.CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = """
            UPDATE external_catalog_sync_runs
            SET "Status" = @status,
                "CompletedAtUtc" = clock_timestamp(),
                "SourceSha256" = @sourceSha256,
                "ProviderCount" = @providerCount,
                "IndependentModelCount" = @independentModelCount,
                "ProviderModelCount" = @providerModelCount,
                "RetryCount" = @retryCount,
                "FailureCode" = @failureCode,
                "FailureMessage" = @failureMessage
            WHERE "Id" = @runId
              AND "SourceId" = @sourceId
              AND "FencingToken" = @fencingToken
              AND "Status" = 'Running';
            """;
        AddParameter(command, "status", status);
        AddParameter(command, "sourceSha256", (object?)sourceSha256 ?? DBNull.Value);
        AddParameter(command, "providerCount", providerCount);
        AddParameter(command, "independentModelCount", independentModelCount);
        AddParameter(command, "providerModelCount", providerModelCount);
        AddParameter(command, "retryCount", retryCount);
        AddParameter(command, "failureCode", (object?)failureCode ?? DBNull.Value);
        AddParameter(command, "failureMessage", (object?)failureMessage ?? DBNull.Value);
        AddParameter(command, "runId", runId);
        AddParameter(command, "sourceId", lease.SourceId);
        AddParameter(command, "fencingToken", lease.FencingToken);

        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
            return false;

        if (outcome is ExternalCatalogRunOutcome.Failed or ExternalCatalogRunOutcome.Cancelled)
        {
            await using var snapshotUpdate = connection.CreateCommand();
            snapshotUpdate.Transaction = transaction.GetDbTransaction();
            snapshotUpdate.CommandText = """
                UPDATE external_catalog_snapshots
                SET "Status" = @snapshotStatus,
                    "FailureCode" = @failureCode,
                    "FailureMessage" = @failureMessage
                WHERE "SourceId" = @sourceId
                  AND "SyncRunId" = @runId
                  AND "Status" = 'Staging';
                """;
            AddParameter(snapshotUpdate, "snapshotStatus",
                outcome == ExternalCatalogRunOutcome.Cancelled ? "Cancelled" : "Failed");
            AddParameter(snapshotUpdate, "failureCode", (object?)failureCode ?? DBNull.Value);
            AddParameter(snapshotUpdate, "failureMessage", (object?)failureMessage ?? DBNull.Value);
            AddParameter(snapshotUpdate, "sourceId", lease.SourceId);
            AddParameter(snapshotUpdate, "runId", runId);
            await snapshotUpdate.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var sourceUpdate = connection.CreateCommand();
        sourceUpdate.Transaction = transaction.GetDbTransaction();
        sourceUpdate.CommandText = """
            UPDATE external_catalog_sources
            SET "LastSuccessAtUtc" = CASE WHEN @succeeded THEN clock_timestamp() ELSE "LastSuccessAtUtc" END,
                "LastError" = @lastError,
                "UpdatedAtUtc" = clock_timestamp()
            WHERE "Id" = @sourceId;
            """;
        AddParameter(sourceUpdate, "succeeded", outcome == ExternalCatalogRunOutcome.Succeeded);
        object lastError = outcome == ExternalCatalogRunOutcome.Succeeded
            ? DBNull.Value
            : (object?)failureMessage ?? failureCode ?? "Synchronization did not succeed.";
        AddParameter(sourceUpdate, "lastError", lastError);
        AddParameter(sourceUpdate, "sourceId", lease.SourceId);
        await sourceUpdate.ExecuteNonQueryAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<int> RecoverInterruptedAsync(
        TimeSpan minimumAge,
        CancellationToken cancellationToken)
    {
        if (minimumAge <= TimeSpan.Zero || minimumAge > TimeSpan.FromDays(7))
            throw new ArgumentOutOfRangeException(nameof(minimumAge), "Recovery age must be greater than zero and at most seven days.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var recovered = 0;

        // Recheck each candidate under the same advisory lock used by lease acquisition
        // and run start. This also closes the race when no lease row exists yet.
        var sourceIds = new List<string>();
        await using (var candidates = connection.CreateCommand())
        {
            candidates.Transaction = transaction.GetDbTransaction();
            candidates.CommandText = """
                SELECT DISTINCT "SourceId"
                FROM external_catalog_sync_runs
                WHERE "Status" = 'Running'
                  AND "StartedAtUtc" <= clock_timestamp() - @minimumAge;
                """;
            AddParameter(candidates, "minimumAge", minimumAge);
            await using var reader = await candidates.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                sourceIds.Add(reader.GetString(0));
        }

        foreach (var sourceId in sourceIds)
        {
            await using (var sourceLock = connection.CreateCommand())
            {
                sourceLock.Transaction = transaction.GetDbTransaction();
                sourceLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@sourceId, 0));";
                AddParameter(sourceLock, "sourceId", sourceId);
                await sourceLock.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (var liveLease = connection.CreateCommand())
            {
                liveLease.Transaction = transaction.GetDbTransaction();
                liveLease.CommandText = """
                    SELECT 1 FROM external_catalog_sync_leases
                    WHERE "SourceId" = @sourceId
                      AND "ExpiresAtUtc" > clock_timestamp()
                    FOR UPDATE;
                    """;
                AddParameter(liveLease, "sourceId", sourceId);
                if (await liveLease.ExecuteScalarAsync(cancellationToken) is not null)
                    continue;
            }

            await using (var recoverSnapshots = connection.CreateCommand())
            {
                recoverSnapshots.Transaction = transaction.GetDbTransaction();
                recoverSnapshots.CommandText = """
                    UPDATE external_catalog_snapshots
                    SET "Status" = 'Failed',
                        "FailureCode" = 'Interrupted',
                        "FailureMessage" = 'Execution ended without a terminal state; no unexpired source lease remains.'
                    WHERE "SourceId" = @sourceId
                      AND "Status" = 'Staging'
                      AND "SyncRunId" IN (
                          SELECT "Id"
                          FROM external_catalog_sync_runs
                          WHERE "SourceId" = @sourceId
                            AND "Status" = 'Running'
                            AND "StartedAtUtc" <= clock_timestamp() - @minimumAge
                      );
                    """;
                AddParameter(recoverSnapshots, "sourceId", sourceId);
                AddParameter(recoverSnapshots, "minimumAge", minimumAge);
                await recoverSnapshots.ExecuteNonQueryAsync(cancellationToken);
            }

            await using var recover = connection.CreateCommand();
            recover.Transaction = transaction.GetDbTransaction();
            recover.CommandText = """
                UPDATE external_catalog_sync_runs
                SET "Status" = 'Failed',
                    "CompletedAtUtc" = clock_timestamp(),
                    "FailureCode" = 'Interrupted',
                    "FailureMessage" = 'Execution ended without a terminal state; no unexpired source lease remains.'
                WHERE "SourceId" = @sourceId
                  AND "Status" = 'Running'
                  AND "StartedAtUtc" <= clock_timestamp() - @minimumAge;
                """;
            AddParameter(recover, "sourceId", sourceId);
            AddParameter(recover, "minimumAge", minimumAge);
            var count = await recover.ExecuteNonQueryAsync(cancellationToken);
            recovered += count;

            if (count > 0)
            {
                await using var sourceUpdate = connection.CreateCommand();
                sourceUpdate.Transaction = transaction.GetDbTransaction();
                sourceUpdate.CommandText = """
                    UPDATE external_catalog_sources
                    SET "LastError" = 'Execution ended without a terminal state; no unexpired source lease remains.',
                        "UpdatedAtUtc" = clock_timestamp()
                    WHERE "Id" = @sourceId;
                    """;
                AddParameter(sourceUpdate, "sourceId", sourceId);
                await sourceUpdate.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return recovered;
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
