using System.Data;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>
/// Reads source status, its active snapshot and latest run in one PostgreSQL
/// statement so callers never combine values from separate read snapshots.
/// </summary>
public sealed class PostgresExternalCatalogSourceStateReader(
    IDbContextFactory<AiGatewayDbContext> contextFactory) : IExternalCatalogSourceStateReader
{
    public async Task<ExternalCatalogSourceState?> GetAsync(
        string sourceId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        var states = await ReadAsync(sourceId, cancellationToken);
        return states.SingleOrDefault();
    }

    public Task<IReadOnlyList<ExternalCatalogSourceState>> ListAsync(
        CancellationToken cancellationToken) =>
        ReadAsync(null, cancellationToken);

    private async Task<IReadOnlyList<ExternalCatalogSourceState>> ReadAsync(
        string? sourceId,
        CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.OpenConnectionAsync(cancellationToken);
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT
                source."Id", source."Enabled", source."ActiveSnapshotId",
                snapshot."SourceRetrievedAtUtc", snapshot."ImportedAtUtc",
                snapshot."ProviderCount", snapshot."IndependentModelCount",
                snapshot."ProviderModelCount", source."LastAttemptAtUtc",
                source."LastSuccessAtUtc", source."LastError", latest."Id",
                latest."Status", latest."StartedAtUtc", latest."CompletedAtUtc",
                latest."PreservedSnapshotId", latest."PublishedSnapshotId",
                latest."FailureCode", latest."FailureMessage"
            FROM external_catalog_sources AS source
            LEFT JOIN external_catalog_snapshots AS snapshot
                ON snapshot."SourceId" = source."Id"
               AND snapshot."Id" = source."ActiveSnapshotId"
            LEFT JOIN LATERAL (
                SELECT run."Id", run."Status", run."StartedAtUtc",
                       run."CompletedAtUtc", run."PreservedSnapshotId",
                       run."PublishedSnapshotId", run."FailureCode",
                       run."FailureMessage"
                FROM external_catalog_sync_runs AS run
                WHERE run."SourceId" = source."Id"
                ORDER BY run."QueuedAtUtc" DESC, run."Id" DESC
                LIMIT 1
            ) AS latest ON TRUE
            WHERE (@sourceId IS NULL OR source."Id" = @sourceId)
            ORDER BY source."Id";
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "sourceId";
        parameter.DbType = DbType.String;
        parameter.Value = (object?)sourceId ?? DBNull.Value;
        command.Parameters.Add(parameter);

        var states = new List<ExternalCatalogSourceState>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            states.Add(new ExternalCatalogSourceState(
                reader.GetString(0),
                reader.GetBoolean(1),
                Nullable<Guid>(reader, 2),
                Nullable<DateTimeOffset>(reader, 3),
                Nullable<DateTimeOffset>(reader, 4),
                Nullable<int>(reader, 5),
                Nullable<int>(reader, 6),
                Nullable<int>(reader, 7),
                Nullable<DateTimeOffset>(reader, 8),
                Nullable<DateTimeOffset>(reader, 9),
                NullableString(reader, 10),
                Nullable<Guid>(reader, 11),
                NullableString(reader, 12),
                Nullable<DateTimeOffset>(reader, 13),
                Nullable<DateTimeOffset>(reader, 14),
                Nullable<Guid>(reader, 15),
                Nullable<Guid>(reader, 16),
                NullableString(reader, 17),
                NullableString(reader, 18)));
        }

        return states;
    }

    private static T? Nullable<T>(System.Data.Common.DbDataReader reader, int ordinal)
        where T : struct =>
        reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

    private static string? NullableString(System.Data.Common.DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
}
