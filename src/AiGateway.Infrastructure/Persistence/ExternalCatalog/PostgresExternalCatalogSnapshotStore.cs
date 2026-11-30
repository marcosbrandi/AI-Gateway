using System.Data;
using System.Data.Common;
using System.Text.Json;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>
/// Stages immutable catalog rows and publishes them with one fenced PostgreSQL
/// transaction. No operational provider/model/offer tables are written.
/// </summary>
public sealed class PostgresExternalCatalogSnapshotStore(
    IDbContextFactory<AiGatewayDbContext> contextFactory) : IExternalCatalogSnapshotStore
{
    private const int MaximumMetadataJsonLength = 65_536;

    public async Task<Guid?> TryStageAsync(
        ExternalCatalogLease lease,
        Guid runId,
        ExternalCatalogSnapshotImport snapshot,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        ArgumentNullException.ThrowIfNull(snapshot);
        ValidateSnapshot(snapshot, runId);

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();

        if (!await HasCurrentLeaseAsync(connection, transaction.GetDbTransaction(), lease, cancellationToken))
            return null;

        await using (var runCheck = connection.CreateCommand())
        {
            runCheck.Transaction = transaction.GetDbTransaction();
            runCheck.CommandText = """
                SELECT 1
                FROM external_catalog_sync_runs
                WHERE "Id" = @runId
                  AND "SourceId" = @sourceId
                  AND "FencingToken" = @fencingToken
                  AND "Status" = 'Running'
                FOR UPDATE;
                """;
            AddParameter(runCheck, "runId", runId);
            AddParameter(runCheck, "sourceId", lease.SourceId);
            AddParameter(runCheck, "fencingToken", lease.FencingToken);
            if (await runCheck.ExecuteScalarAsync(cancellationToken) is null)
                return null;
        }

        // One run owns at most one staged snapshot. A retry with identical
        // provenance returns the existing row instead of duplicating catalog data.
        await using (var existingSnapshot = connection.CreateCommand())
        {
            existingSnapshot.Transaction = transaction.GetDbTransaction();
            existingSnapshot.CommandText = """
                SELECT "Id", "SourceSha256", "PayloadSha256", "Status"
                FROM external_catalog_snapshots
                WHERE "SyncRunId" = @runId
                FOR UPDATE;
                """;
            AddParameter(existingSnapshot, "runId", runId);
            await using var existingReader = await existingSnapshot.ExecuteReaderAsync(cancellationToken);
            if (await existingReader.ReadAsync(cancellationToken))
            {
                var existingId = existingReader.GetGuid(0);
                var sameContent = string.Equals(existingReader.GetString(1), snapshot.SourceSha256, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(existingReader.GetString(2), snapshot.PayloadSha256, StringComparison.OrdinalIgnoreCase)
                    && existingReader.GetString(3) == "Staging";
                await existingReader.DisposeAsync();
                if (!sameContent)
                    throw new InvalidOperationException("This synchronization run already owns a different or non-staging snapshot.");
                await transaction.CommitAsync(cancellationToken);
                return existingId;
            }
        }

        var snapshotId = Guid.NewGuid();
        var importedAtUtc = await db.Database.SqlQueryRaw<DateTimeOffset>("SELECT clock_timestamp() AS \"Value\"").SingleAsync(cancellationToken);
        db.ExternalCatalogSnapshots.Add(new ExternalCatalogSnapshot
        {
            Id = snapshotId,
            SourceId = lease.SourceId,
            SyncRunId = runId,
            Status = ExternalCatalogSnapshotStatus.Staging,
            ManifestVersion = snapshot.ManifestVersion,
            SourceContractVersion = snapshot.SourceContractVersion,
            SourceRetrievedAtUtc = snapshot.SourceRetrievedAtUtc,
            ImportedAtUtc = importedAtUtc,
            SourceSha256 = snapshot.SourceSha256.ToLowerInvariant(),
            PayloadSha256 = snapshot.PayloadSha256.ToLowerInvariant(),
            ProviderCount = snapshot.Providers.Count,
            IndependentModelCount = snapshot.IndependentModels.Count,
            ProviderModelCount = snapshot.ProviderModels.Count,
            ValidationSummaryJson = snapshot.ValidationSummaryJson
        });

        db.ExternalCatalogProviders.AddRange(snapshot.Providers.Select(provider =>
            new ExternalCatalogProvider
            {
                SnapshotId = snapshotId,
                ExternalProviderId = provider.ExternalProviderId,
                Name = provider.Name,
                MetadataJson = provider.MetadataJson
            }));
        db.ExternalCatalogIndependentModels.AddRange(snapshot.IndependentModels.Select(model =>
            new ExternalCatalogIndependentModel
            {
                SnapshotId = snapshotId,
                ExternalModelId = model.ExternalModelId,
                Name = model.Name,
                MetadataJson = model.MetadataJson
            }));
        db.ExternalCatalogProviderModels.AddRange(snapshot.ProviderModels.Select(model =>
            new ExternalCatalogProviderModel
            {
                SnapshotId = snapshotId,
                ExternalProviderId = model.ExternalProviderId,
                ExternalModelId = model.ExternalModelId,
                CanonicalModelId = model.CanonicalModelId,
                MetadataJson = model.MetadataJson
            }));

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return snapshotId;
    }

    public async Task<bool> TryPublishAsync(
        ExternalCatalogLease lease,
        Guid runId,
        Guid snapshotId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        if (runId == Guid.Empty)
            throw new ArgumentException("Run ID cannot be empty.", nameof(runId));
        if (snapshotId == Guid.Empty)
            throw new ArgumentException("Snapshot ID cannot be empty.", nameof(snapshotId));

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();

        if (!await HasCurrentLeaseAsync(connection, transaction.GetDbTransaction(), lease, cancellationToken))
            return false;

        Guid? preservedSnapshotId;
        await using (var runCheck = connection.CreateCommand())
        {
            runCheck.Transaction = transaction.GetDbTransaction();
            runCheck.CommandText = """
                SELECT "PreservedSnapshotId"
                FROM external_catalog_sync_runs
                WHERE "Id" = @runId
                  AND "SourceId" = @sourceId
                  AND "FencingToken" = @fencingToken
                  AND "Status" = 'Running'
                FOR UPDATE;
                """;
            AddParameter(runCheck, "runId", runId);
            AddParameter(runCheck, "sourceId", lease.SourceId);
            AddParameter(runCheck, "fencingToken", lease.FencingToken);
            await using var reader = await runCheck.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return false;
            preservedSnapshotId = reader.IsDBNull(0) ? null : reader.GetGuid(0);
        }

        await using (var publishSnapshot = connection.CreateCommand())
        {
            publishSnapshot.Transaction = transaction.GetDbTransaction();
            publishSnapshot.CommandText = """
                UPDATE external_catalog_snapshots
                SET "Status" = 'Published',
                    "PublishedAtUtc" = clock_timestamp(),
                    "FailureCode" = NULL,
                    "FailureMessage" = NULL
                WHERE "Id" = @snapshotId
                  AND "SourceId" = @sourceId
                  AND "SyncRunId" = @runId
                  AND "Status" = 'Staging';
                """;
            AddParameter(publishSnapshot, "snapshotId", snapshotId);
            AddParameter(publishSnapshot, "sourceId", lease.SourceId);
            AddParameter(publishSnapshot, "runId", runId);
            if (await publishSnapshot.ExecuteNonQueryAsync(cancellationToken) != 1)
                return false;
        }

        await using (var updateSource = connection.CreateCommand())
        {
            updateSource.Transaction = transaction.GetDbTransaction();
            updateSource.CommandText = """
                UPDATE external_catalog_sources
                SET "ActiveSnapshotId" = @snapshotId,
                    "LastSuccessAtUtc" = clock_timestamp(),
                    "LastError" = NULL,
                    "UpdatedAtUtc" = clock_timestamp()
                WHERE "Id" = @sourceId
                  AND "Enabled" = TRUE
                  AND "ActiveSnapshotId" IS NOT DISTINCT FROM @preservedSnapshotId
                  AND EXISTS (
                      SELECT 1 FROM external_catalog_sync_leases AS lease
                      WHERE lease."SourceId" = @sourceId
                        AND lease."OwnerId" = @ownerId
                        AND lease."FencingToken" = @fencingToken
                        AND lease."ExpiresAtUtc" > clock_timestamp()
                  );
                """;
            AddParameter(updateSource, "snapshotId", snapshotId);
            AddParameter(updateSource, "sourceId", lease.SourceId);
            AddParameter(updateSource, "preservedSnapshotId", (object?)preservedSnapshotId ?? DBNull.Value);
            AddParameter(updateSource, "ownerId", lease.OwnerId);
            AddParameter(updateSource, "fencingToken", lease.FencingToken);
            if (await updateSource.ExecuteNonQueryAsync(cancellationToken) != 1)
                return false;
        }

        await using (var completeRun = connection.CreateCommand())
        {
            completeRun.Transaction = transaction.GetDbTransaction();
            completeRun.CommandText = """
                UPDATE external_catalog_sync_runs AS run
                SET "Status" = 'Succeeded',
                    "CompletedAtUtc" = clock_timestamp(),
                    "SourceSha256" = snapshot."SourceSha256",
                    "PublishedSnapshotId" = snapshot."Id",
                    "ProviderCount" = snapshot."ProviderCount",
                    "IndependentModelCount" = snapshot."IndependentModelCount",
                    "ProviderModelCount" = snapshot."ProviderModelCount",
                    "FailureCode" = NULL,
                    "FailureMessage" = NULL
                FROM external_catalog_snapshots AS snapshot
                WHERE run."Id" = @runId
                  AND run."SourceId" = @sourceId
                  AND run."FencingToken" = @fencingToken
                  AND run."Status" = 'Running'
                  AND snapshot."Id" = @snapshotId
                  AND snapshot."SourceId" = run."SourceId"
                  AND snapshot."Status" = 'Published';
                """;
            AddParameter(completeRun, "runId", runId);
            AddParameter(completeRun, "sourceId", lease.SourceId);
            AddParameter(completeRun, "fencingToken", lease.FencingToken);
            AddParameter(completeRun, "snapshotId", snapshotId);
            if (await completeRun.ExecuteNonQueryAsync(cancellationToken) != 1)
                return false;
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private static async Task<bool> HasCurrentLeaseAsync(
        DbConnection connection,
        DbTransaction transaction,
        ExternalCatalogLease lease,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT 1
            FROM external_catalog_sync_leases
            WHERE "SourceId" = @sourceId
              AND "OwnerId" = @ownerId
              AND "FencingToken" = @fencingToken
              AND "ExpiresAtUtc" > clock_timestamp()
            FOR UPDATE;
            """;
        AddParameter(command, "sourceId", lease.SourceId);
        AddParameter(command, "ownerId", lease.OwnerId);
        AddParameter(command, "fencingToken", lease.FencingToken);
        return await command.ExecuteScalarAsync(cancellationToken) is not null;
    }

    private static void ValidateSnapshot(ExternalCatalogSnapshotImport snapshot, Guid runId)
    {
        if (runId == Guid.Empty)
            throw new ArgumentException("Run ID cannot be empty.", nameof(runId));
        ValidateRequired(snapshot.ManifestVersion, 50, nameof(snapshot.ManifestVersion));
        ValidateRequired(snapshot.SourceContractVersion, 50, nameof(snapshot.SourceContractVersion));
        ValidateHash(snapshot.SourceSha256, nameof(snapshot.SourceSha256));
        ValidateHash(snapshot.PayloadSha256, nameof(snapshot.PayloadSha256));
        if (snapshot.SourceRetrievedAtUtc == default)
            throw new ArgumentException("Source retrieval timestamp is required.", nameof(snapshot));
        ValidateJson(snapshot.ValidationSummaryJson, nameof(snapshot.ValidationSummaryJson));
        ArgumentNullException.ThrowIfNull(snapshot.Providers);
        ArgumentNullException.ThrowIfNull(snapshot.IndependentModels);
        ArgumentNullException.ThrowIfNull(snapshot.ProviderModels);

        var providerIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var provider in snapshot.Providers)
        {
            ValidateRequired(provider.ExternalProviderId, 200, nameof(provider.ExternalProviderId));
            ValidateOptional(provider.Name, 300, nameof(provider.Name));
            ValidateJson(provider.MetadataJson, nameof(provider.MetadataJson));
            if (!providerIds.Add(provider.ExternalProviderId))
                throw new ArgumentException($"Duplicate external provider ID '{provider.ExternalProviderId}'.", nameof(snapshot));
        }

        var modelIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var model in snapshot.IndependentModels)
        {
            ValidateRequired(model.ExternalModelId, 300, nameof(model.ExternalModelId));
            ValidateOptional(model.Name, 300, nameof(model.Name));
            ValidateJson(model.MetadataJson, nameof(model.MetadataJson));
            if (!modelIds.Add(model.ExternalModelId))
                throw new ArgumentException($"Duplicate independent model ID '{model.ExternalModelId}'.", nameof(snapshot));
        }

        var providerModelIds = new HashSet<(string ProviderId, string ModelId)>();
        foreach (var model in snapshot.ProviderModels)
        {
            ValidateRequired(model.ExternalProviderId, 200, nameof(model.ExternalProviderId));
            ValidateRequired(model.ExternalModelId, 300, nameof(model.ExternalModelId));
            ValidateOptional(model.CanonicalModelId, 300, nameof(model.CanonicalModelId));
            ValidateJson(model.MetadataJson, nameof(model.MetadataJson));
            if (!providerIds.Contains(model.ExternalProviderId))
                throw new ArgumentException($"Provider model references missing provider '{model.ExternalProviderId}'.", nameof(snapshot));
            if (!providerModelIds.Add((model.ExternalProviderId, model.ExternalModelId)))
                throw new ArgumentException($"Duplicate provider/model identity '{model.ExternalProviderId}/{model.ExternalModelId}'.", nameof(snapshot));
        }
    }

    private static void ValidateHash(string? value, string name)
    {
        if (value is null || value.Length != 64 || !value.All(Uri.IsHexDigit))
            throw new ArgumentException("SHA-256 must contain exactly 64 hexadecimal characters.", name);
    }

    private static void ValidateRequired(string? value, int maximumLength, string name)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maximumLength)
            throw new ArgumentException($"Value is required and must not exceed {maximumLength} characters.", name);
    }

    private static void ValidateOptional(string? value, int maximumLength, string name)
    {
        if (value?.Length > maximumLength)
            throw new ArgumentException($"Value must not exceed {maximumLength} characters.", name);
    }

    private static void ValidateJson(string? value, string name)
    {
        if (value is null)
            return;
        if (value.Length > MaximumMetadataJsonLength)
            throw new ArgumentException("JSON projection exceeds the maximum allowed length.", name);
        try
        {
            using var _ = JsonDocument.Parse(value);
        }
        catch (JsonException exception)
        {
            throw new ArgumentException("Value must be valid JSON.", name, exception);
        }
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        if (name == "preservedSnapshotId")
            parameter.DbType = DbType.Guid;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
