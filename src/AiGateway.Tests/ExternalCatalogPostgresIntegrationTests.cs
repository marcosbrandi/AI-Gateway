using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AiGateway.Tests;

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("AI_GATEWAY_TEST_POSTGRES")))
            Skip = "Set AI_GATEWAY_TEST_POSTGRES to run PostgreSQL integration tests.";
    }
}

public sealed class ExternalCatalogPostgresIntegrationTests
{
    [PostgresFact]
    public async Task Migration_applies_to_real_postgres_without_changing_operational_tables()
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var db = await database.CreateContextAsync();

        var migrations = await db.Database.GetAppliedMigrationsAsync();
        Assert.Contains("20261127_AddExternalCatalogPersistence", migrations);
        Assert.NotNull(await db.Database.SqlQueryRaw<string>("SELECT to_regclass('external_catalog_sources')::text AS \"Value\"").SingleAsync());
        Assert.NotNull(await db.Database.SqlQueryRaw<string>("SELECT to_regclass('providers')::text AS \"Value\"").SingleAsync());
    }

    [PostgresFact]
    public async Task Lease_takeover_increments_fencing_token_and_rejects_old_owner()
    {
        await using var database = await TestDatabase.CreateAsync();
        var leases = database.CreateLeaseStore();

        var first = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMilliseconds(150), default);
        Assert.NotNull(first);
        await Task.Delay(350);

        var second = await leases.TryAcquireAsync("models.dev", "worker-b", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(second);
        Assert.True(second!.FencingToken > first!.FencingToken);
        Assert.False(await leases.TryRenewAsync(first, TimeSpan.FromMinutes(1), default));
        Assert.False(await leases.TryReleaseAsync(first, default));
        Assert.True(await leases.TryRenewAsync(second, TimeSpan.FromMinutes(1), default));
    }

    [PostgresFact]
    public async Task Concurrent_run_starts_for_one_source_create_exactly_one_run()
    {
        await using var database = await TestDatabase.CreateAsync();
        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);

        var runs = database.CreateRunStore();
        var results = await Task.WhenAll(
            runs.TryStartAsync(lease!, default),
            runs.TryStartAsync(lease!, default));

        Assert.Single(results, result => result.HasValue);
        await using var db = await database.CreateContextAsync();
        Assert.Equal(1, await db.ExternalCatalogSyncRuns.CountAsync());
    }

    [PostgresFact]
    public async Task Run_completion_requires_the_fencing_token_that_started_the_run()
    {
        await using var database = await TestDatabase.CreateAsync();
        var leases = database.CreateLeaseStore();
        var runs = database.CreateRunStore();

        var firstLease = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMilliseconds(150), default);
        Assert.NotNull(firstLease);
        var runId = await runs.TryStartAsync(firstLease!, default);
        Assert.NotNull(runId);
        await Task.Delay(350);

        var replacementLease = await leases.TryAcquireAsync("models.dev", "worker-b", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(replacementLease);

        Assert.False(await runs.TryCompleteAsync(
            replacementLease!, runId!.Value, ExternalCatalogRunOutcome.Succeeded,
            new string('a', 64), 1, 1, 1, 0, null, null, default));
        Assert.False(await runs.TryCompleteAsync(
            firstLease!, runId.Value, ExternalCatalogRunOutcome.Succeeded,
            new string('a', 64), 1, 1, 1, 0, null, null, default));

        await using var db = await database.CreateContextAsync();
        var persisted = await db.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId.Value);
        Assert.Equal(ExternalCatalogSyncRunStatus.Running, persisted.Status);
        Assert.Equal(firstLease!.FencingToken, persisted.FencingToken);
    }

    [PostgresFact]
    public async Task Recovery_preserves_runs_with_live_lease_and_closes_them_after_release()
    {
        await using var database = await TestDatabase.CreateAsync();
        var leases = database.CreateLeaseStore();
        var runs = database.CreateRunStore();
        var lease = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runId = await runs.TryStartAsync(lease!, default);
        Assert.NotNull(runId);

        await using (var db = await database.CreateContextAsync())
        {
            await db.Database.ExecuteSqlAsync(
                $"UPDATE external_catalog_sync_runs SET \"StartedAtUtc\" = clock_timestamp() - interval '10 minutes' WHERE \"Id\" = {runId!.Value}");
        }

        Assert.Equal(0, await runs.RecoverInterruptedAsync(TimeSpan.FromMinutes(1), default));
        Assert.True(await leases.TryReleaseAsync(lease!, default));
        Assert.Equal(1, await runs.RecoverInterruptedAsync(TimeSpan.FromMinutes(1), default));

        await using var verify = await database.CreateContextAsync();
        var recovered = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId!.Value);
        Assert.Equal(ExternalCatalogSyncRunStatus.Failed, recovered.Status);
        Assert.Equal("Interrupted", recovered.FailureCode);
        var source = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        Assert.Contains("Execution ended", source.LastError ?? string.Empty);
    }

    [PostgresFact]
    public async Task Failed_run_keeps_the_previous_active_snapshot()
    {
        await using var database = await TestDatabase.CreateAsync();
        var snapshotId = Guid.NewGuid();
        await using (var db = await database.CreateContextAsync())
        {
            db.ExternalCatalogSnapshots.Add(new ExternalCatalogSnapshot
            {
                Id = snapshotId,
                SourceId = "models.dev",
                Status = ExternalCatalogSnapshotStatus.Published,
                ManifestVersion = "1.0.0",
                SourceContractVersion = "1.0.0",
                SourceRetrievedAtUtc = DateTimeOffset.UtcNow,
                ImportedAtUtc = DateTimeOffset.UtcNow,
                PublishedAtUtc = DateTimeOffset.UtcNow,
                SourceSha256 = new string('a', 64),
                PayloadSha256 = new string('b', 64)
            });
            await db.SaveChangesAsync();
            var source = await db.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
            source.ActiveSnapshotId = snapshotId;
            await db.SaveChangesAsync();
        }

        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runs = database.CreateRunStore();
        var runId = await runs.TryStartAsync(lease!, default);
        Assert.NotNull(runId);
        Assert.True(await runs.TryCompleteAsync(
            lease!, runId!.Value, ExternalCatalogRunOutcome.Failed,
            null, 0, 0, 0, 0, "SourceUnavailable", "Source could not be reached.", default));

        await using var verify = await database.CreateContextAsync();
        var sourceAfter = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var runAfter = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId.Value);
        Assert.Equal(snapshotId, sourceAfter.ActiveSnapshotId);
        Assert.Equal(snapshotId, runAfter.PreservedSnapshotId);
        Assert.Equal("Source could not be reached.", sourceAfter.LastError);
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly string _adminConnectionString;
        private readonly string _schema;
        private readonly ServiceProvider _services;

        private TestDatabase(string adminConnectionString, string schema, ServiceProvider services)
        {
            _adminConnectionString = adminConnectionString;
            _schema = schema;
            _services = services;
        }

        public static async Task<TestDatabase> CreateAsync()
        {
            var connectionString = Environment.GetEnvironmentVariable("AI_GATEWAY_TEST_POSTGRES")
                ?? throw new InvalidOperationException("AI_GATEWAY_TEST_POSTGRES is required.");
            var schema = "external_catalog_test_" + Guid.NewGuid().ToString("N");

            var adminServices = new ServiceCollection();
            adminServices.AddDbContextFactory<AiGatewayDbContext>(options => options.UseNpgsql(connectionString));
            await using var adminProvider = adminServices.BuildServiceProvider();
            var adminFactory = adminProvider.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>();
            await using (var admin = await adminFactory.CreateDbContextAsync())
            {
                await admin.Database.OpenConnectionAsync();
                await using var createSchema = admin.Database.GetDbConnection().CreateCommand();
                // Schema is generated from a fixed prefix and a GUID, so it is a safe SQL identifier.
                createSchema.CommandText = $"CREATE SCHEMA \"{schema}\"";
                await createSchema.ExecuteNonQueryAsync();
            }

            var isolatedConnection = connectionString + $";Search Path={schema}";
            var services = new ServiceCollection();
            services.AddDbContextFactory<AiGatewayDbContext>(options => options.UseNpgsql(isolatedConnection));
            var provider = services.BuildServiceProvider();
            var database = new TestDatabase(connectionString, schema, provider);

            try
            {
                await using var db = await database.CreateContextAsync();
                await db.Database.MigrateAsync();
                db.ExternalCatalogSources.Add(new ExternalCatalogSource
                {
                    Id = "models.dev",
                    Name = "models.dev",
                    RequestedUrl = "https://models.dev/catalog.json?type=all",
                    Enabled = true,
                    StaleAfterSeconds = 604800,
                    CreatedAtUtc = DateTimeOffset.UtcNow,
                    UpdatedAtUtc = DateTimeOffset.UtcNow
                });
                await db.SaveChangesAsync();
                return database;
            }
            catch
            {
                await database.DisposeAsync();
                throw;
            }
        }

        public Task<AiGatewayDbContext> CreateContextAsync() =>
            _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>()
                .CreateDbContextAsync();

        public IExternalCatalogLeaseStore CreateLeaseStore() =>
            new PostgresExternalCatalogLeaseStore(
                _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>());

        public IExternalCatalogSyncRunStore CreateRunStore() =>
            new PostgresExternalCatalogSyncRunStore(
                _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>());

        public async ValueTask DisposeAsync()
        {
            await _services.DisposeAsync();
            var cleanupServices = new ServiceCollection();
            cleanupServices.AddDbContextFactory<AiGatewayDbContext>(options => options.UseNpgsql(_adminConnectionString));
            await using var cleanupProvider = cleanupServices.BuildServiceProvider();
            var factory = cleanupProvider.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>();
            await using var db = await factory.CreateDbContextAsync();
            await db.Database.OpenConnectionAsync();
            await using var dropSchema = db.Database.GetDbConnection().CreateCommand();
            // Schema is generated from a fixed prefix and a GUID, so it is a safe SQL identifier.
            dropSchema.CommandText = $"DROP SCHEMA IF EXISTS \"{_schema}\" CASCADE";
            await dropSchema.ExecuteNonQueryAsync();
        }
    }
}
