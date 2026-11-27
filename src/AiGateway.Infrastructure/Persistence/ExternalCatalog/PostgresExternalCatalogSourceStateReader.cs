using System.Data;
using AiGateway.Application.Catalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

/// <summary>
/// Reads source status and its active snapshot/latest run in one PostgreSQL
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

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.OpenConnectionAsync(cancellationToken);
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT
                source."Id",
                source."Enabled",
                source."ActiveSnapshotId",
                snapshot."SourceRetrievedAtUtc",
                snapshot."ImportedAtUtc",
                snapshot."ProviderCount",
                snapshot."IndependentModelCount",
                snapshot."ProviderModelCount",
                source."LastAttemptAtUtc",
                source."LastSuccessAtUtc",
                source."LastError",
                latest."Id",
                latest."Status",
                latest."StartedAtUtc",
                latest."CompletedAtUtc",
                latest."PreservedSnapshotId",
                latest."PublishedSnapshotId",
                latest."FailureCode",
                latest."FailureMessage"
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
                ORDER BY run."StartedAtUtc" DESC, run."Id" DESC
                LIMIT 1
            ) AS latest ON TRUE
            WHERE source."Id" = @sourceId;
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "sourceId";
        parameter.DbType = DbType.String;
        parameter.Value = sourceId;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new ExternalCatalogSourceState(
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
            Nullable<string>(reader, 10),
            Nullable<Guid>(reader, 11),
            Nullable<string>(reader, 12),
            Nullable<DateTimeOffset>(reader, 13),
            Nullable<DateTimeOffset>(reader, 14),
            Nullable<Guid>(reader, 15),
            Nullable<Guid>(reader, 16),
            Nullable<string>(reader, 17),
            Nullable<string>(reader, 18));
    }

    private static T? Nullable<T>(System.Data.Common.DbDataReader reader, int ordinal)
        where T : struct =>
        reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

    private static string? Nullable(System.Data.Common.DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
}
