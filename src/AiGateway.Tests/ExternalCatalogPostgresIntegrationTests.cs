using AiGateway.Application.Catalog;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text.Json;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AiGateway.Infrastructure.Catalog;
using AiGateway.Infrastructure.Security;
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
    public async Task Concurrent_configured_master_registration_admits_only_one_external_identity()
    {
        await using var database = await TestDatabase.CreateAsync();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AI_GATEWAY_ADMIN_EMAIL"] = "master@example.test"
            })
            .Build();
        var service = new AdminAuthenticationService(database.ContextFactory, configuration);

        static ClaimsPrincipal Principal(string subject) => new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, subject),
            new Claim(ClaimTypes.Email, "master@example.test"),
            new Claim(ClaimTypes.Name, "Master"),
            new Claim("ai_gateway_email_verified", "true")
        ]));

        var results = await Task.WhenAll(
            service.AuthenticateExternalAsync("Google", Principal("google-master"), default),
            service.AuthenticateExternalAsync("GitHub", Principal("github-master"), default));

        Assert.Single(results, user => user is not null);
        Assert.Single(results, user => user?.IsAdmin == true);

        await using var verify = await database.CreateContextAsync();
        var users = await verify.AdminUsers.ToListAsync();
        Assert.Single(users);
        Assert.True(users[0].IsAdmin);
    }

    // Relational concurrency coverage for the Auth-Gateway identity mapping:
    // EF InMemory does not enforce the unique (Issuer, Subject) index, so the
    // insert race can only be exercised against real PostgreSQL.
    [PostgresFact]
    public async Task Concurrent_first_login_provisioning_resolves_to_a_single_local_user()
    {
        await using var database = await TestDatabase.CreateAsync();
        var service = new AdminUserProvisioningService(
            database.ContextFactory,
            Options.Create(new AiGateway.Application.Security.AdminUserProvisioningOptions()),
            Options.Create(new AiGateway.Application.Security.AuthGatewayConsumerOptions
            {
                Authority = "https://identity.example.test/"
            }));

        var results = await Task.WhenAll(
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/", "concurrent-subject",
                "concurrent@example.test", emailVerified: true, "Concurrent User"),
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/", "concurrent-subject",
                "concurrent@example.test", emailVerified: true, "Concurrent User"));

        Assert.Equal(results[0].User.Id, results[1].User.Id);
        Assert.Single(results, result => result.Created);

        await using var verify = await database.CreateContextAsync();
        Assert.Single(await verify.AdminUsers.ToListAsync());
        Assert.Single(await verify.AdminUserIdentities.ToListAsync());
    }

    [PostgresFact]
    public async Task Concurrent_identical_identity_link_is_idempotent()
    {
        await using var database = await TestDatabase.CreateAsync();
        var user = new AdminUser("link@example.test", "Link User", isAdmin: false);
        await using (var db = await database.CreateContextAsync())
        {
            db.AdminUsers.Add(user);
            await db.SaveChangesAsync();
        }

        var store = new AdminUserIdentityStore(database.ContextFactory);
        await Task.WhenAll(
            store.LinkVerifiedIdentityAsync(
                user.Id, "https://identity.example.test/", "concurrent-link-subject"),
            store.LinkVerifiedIdentityAsync(
                user.Id, "https://identity.example.test/", "concurrent-link-subject"));

        await using var verify = await database.CreateContextAsync();
        var identity = Assert.Single(await verify.AdminUserIdentities.ToListAsync());
        Assert.Equal(user.Id, identity.AdminUserId);
    }

    [PostgresFact]
    public async Task User_owned_credential_migration_assigns_legacy_secret_to_admin_without_reencryption()
    {
        await using var database = await TestDatabase.CreateAsync("AddProviderWebsiteUrl");

        var adminId = Guid.NewGuid();
        const string adminEmail = "legacy-admin@example.test";
        const string providerId = "legacy-provider";
        const string encryptedSecret = "ciphertext-that-must-remain-byte-for-byte-identical";
        var now = DateTimeOffset.UtcNow;

        await using (var db = await database.CreateContextAsync())
        {
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO admin_users
                    ("Id", "Email", "DisplayName", "ExternalProvider", "ExternalSubject",
                     "IsActive", "CreatedAt", "LastLoginAt", "IsAdmin")
                VALUES
                    ({adminId}, {adminEmail}, 'Legacy Admin', 'google', 'legacy-admin-subject',
                     TRUE, {now}, {now}, TRUE);
                """);

            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO providers
                    ("Id", "Name", "Category", "Protocol", "BaseUrl", "CredentialReference",
                     "ModelsPath", "ChatCompletionsPath", "ResponsesPath", "VendorHint",
                     "Enabled", "AutoCandidate", "AllowPaidFallback", "DiscoveryEnabled",
                     "DiscoveryMode", "CapabilityHints", "PricingClassHint", "AllowanceTypeHint")
                VALUES
                    ({providerId}, 'Legacy Provider', 'Direct', 'OpenAiCompatible',
                     'https://legacy-provider.example', NULL, NULL, NULL, NULL, NULL,
                     TRUE, FALSE, FALSE, TRUE, 'OpenAiModelsEndpoint', 1, 'Unknown', 'Unknown');
                """);

            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO provider_credentials
                    ("ProviderId", "EncryptedSecret", "IsActive", "CreatedAt", "UpdatedAt")
                VALUES
                    ({providerId}, {encryptedSecret}, TRUE, {now}, {now});
                """);

            await db.Database.MigrateAsync();
        }

        await using var verify = await database.CreateContextAsync();
        var credential = await verify.ProviderCredentials.SingleAsync();
        var configuration = await verify.UserProviderConfigurations.SingleAsync();

        Assert.Equal(adminId, credential.UserId);
        Assert.Equal(providerId, credential.ProviderId);
        Assert.Equal(encryptedSecret, credential.EncryptedSecret);
        Assert.True(credential.IsActive);
        Assert.Equal(adminId, configuration.UserId);
        Assert.Equal(providerId, configuration.ProviderId);
        Assert.True(configuration.IsEnabled);
    }

    [PostgresFact]
    public async Task Pending_queue_probe_only_reports_pending_runs_for_enabled_sources()
    {
        await using var database = await TestDatabase.CreateAsync();
        var store = database.CreateRunStore();

        Assert.False(await store.HasPendingAsync("models.dev", default));
        Assert.NotNull(await store.EnqueueAsync("models.dev", default));
        Assert.True(await store.HasPendingAsync("models.dev", default));

        await using (var db = await database.CreateContextAsync())
        {
            var source = await db.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
            source.Enabled = false;
            await db.SaveChangesAsync();
        }

        Assert.False(await store.HasPendingAsync("models.dev", default));
    }

    [PostgresFact]
    public async Task Synchronization_service_parses_stages_and_publishes_one_valid_snapshot()
    {
        await using var database = await TestDatabase.CreateAsync();
        var payload = File.ReadAllBytes(Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures/ModelsDev/catalog-v1/catalog.json"));
        var manifest = CreateSourceManifest(payload);
        var service = new ExternalCatalogSynchronizationService(
            database.CreateLeaseStore(),
            database.CreateRunStore(),
            database.CreateSnapshotStore(),
            [new ModelsDevCatalogParser()]);

        var result = await service.SynchronizeAsync(
            "models.dev",
            "integration-worker",
            _ => Task.FromResult(new ExternalCatalogSourceDocument(payload, manifest)),
            default);

        Assert.Equal(ExternalCatalogSynchronizationStatus.Succeeded, result.Status);
        Assert.NotNull(result.RunId);
        Assert.NotNull(result.SnapshotId);

        await using var verify = await database.CreateContextAsync();
        var source = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == result.RunId);
        var snapshot = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == result.SnapshotId);
        Assert.Equal(result.SnapshotId, source.ActiveSnapshotId);
        Assert.Equal(ExternalCatalogSyncRunStatus.Succeeded, run.Status);
        Assert.Equal(result.SnapshotId, run.PublishedSnapshotId);
        Assert.Equal(1, snapshot.ProviderCount);
        Assert.Equal(2, snapshot.IndependentModelCount);
        Assert.Equal(9, snapshot.ProviderModelCount);
        Assert.Null(source.LastError);
    }

    [PostgresFact]
    public async Task Offline_seed_bootstrap_uses_the_shared_service_and_keeps_operational_catalog_empty()
    {
        await using var database = await TestDatabase.CreateAsync();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [ModelsDevCatalogSeedLoader.SeedPathConfigurationKey] =
                    "Fixtures/ModelsDev/Seed/catalog.json.gz"
            })
            .Build();
        var parser = new ModelsDevCatalogParser();
        var seedLoader = new ModelsDevCatalogSeedLoader(configuration, parser);
        var service = new ExternalCatalogSynchronizationService(
            database.CreateLeaseStore(),
            database.CreateRunStore(),
            database.CreateSnapshotStore(),
            [parser]);

        var result = await service.SynchronizeAsync(
            "models.dev",
            "deployment-bootstrap",
            cancellationToken => seedLoader.LoadAsync(cancellationToken),
            default);

        Assert.Equal(ExternalCatalogSynchronizationStatus.Succeeded, result.Status);
        Assert.NotNull(result.RunId);
        Assert.NotNull(result.SnapshotId);

        await using var verify = await database.CreateContextAsync();
        var source = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == result.RunId);
        var snapshot = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == result.SnapshotId);
        Assert.Equal(result.SnapshotId, source.ActiveSnapshotId);
        Assert.Equal(ExternalCatalogSyncRunStatus.Succeeded, run.Status);
        Assert.Equal(328, snapshot.ProviderCount);
        Assert.Equal(661, snapshot.IndependentModelCount);
        Assert.Equal(10_162, snapshot.ProviderModelCount);
        Assert.Equal(
            DateTimeOffset.Parse("2026-11-27T14:56:15.094950+00:00"),
            snapshot.SourceRetrievedAtUtc);

        Assert.Equal(328, await verify.ExternalCatalogProviders.CountAsync(x => x.SnapshotId == result.SnapshotId));
        Assert.Equal(661, await verify.ExternalCatalogIndependentModels.CountAsync(x => x.SnapshotId == result.SnapshotId));
        Assert.Equal(10_162, await verify.ExternalCatalogProviderModels.CountAsync(x => x.SnapshotId == result.SnapshotId));

        Assert.Empty(await verify.Providers.ToListAsync());
        Assert.Empty(await verify.DiscoveredModels.ToListAsync());
        Assert.Empty(await verify.ProviderOffers.ToListAsync());
        Assert.Empty(await verify.ProviderCredentials.ToListAsync());
    }

    [PostgresFact]
    public async Task Invalid_source_payload_fails_run_and_preserves_last_known_good_snapshot()
    {
        await using var database = await TestDatabase.CreateAsync();
        var previousSnapshotId = await CreateActiveSnapshotAsync(database);
        var payload = File.ReadAllBytes(Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures/ModelsDev/catalog-v1/catalog.json"));
        var invalidManifest = CreateSourceManifest(payload, new string('0', 64));
        var service = new ExternalCatalogSynchronizationService(
            database.CreateLeaseStore(),
            database.CreateRunStore(),
            database.CreateSnapshotStore(),
            [new ModelsDevCatalogParser()]);

        var result = await service.SynchronizeAsync(
            "models.dev",
            "integration-worker",
            _ => Task.FromResult(new ExternalCatalogSourceDocument(payload, invalidManifest)),
            default);

        Assert.Equal(ExternalCatalogSynchronizationStatus.Failed, result.Status);
        Assert.Equal("InvalidSourcePayload", result.FailureCode);
        Assert.NotNull(result.RunId);

        await using var verify = await database.CreateContextAsync();
        var source = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == result.RunId);
        Assert.Equal(previousSnapshotId, source.ActiveSnapshotId);
        Assert.Equal(ExternalCatalogSyncRunStatus.Failed, run.Status);
        Assert.Equal("InvalidSourcePayload", run.FailureCode);
        Assert.NotNull(source.LastError);
        Assert.Single(await verify.ExternalCatalogSnapshots.ToListAsync());
    }

    [PostgresFact]
    public async Task Synchronization_service_does_not_fetch_when_another_executor_holds_the_lease()
    {
        await using var database = await TestDatabase.CreateAsync();
        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "existing-worker", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);

        var service = new ExternalCatalogSynchronizationService(
            database.CreateLeaseStore(),
            database.CreateRunStore(),
            database.CreateSnapshotStore(),
            [new ModelsDevCatalogParser()]);
        var loadCalled = false;

        var result = await service.SynchronizeAsync(
            "models.dev",
            "second-worker",
            _ =>
            {
                loadCalled = true;
                throw new InvalidOperationException("Source loader must not run while another lease is active.");
            },
            default);

        Assert.Equal(ExternalCatalogSynchronizationStatus.AlreadyRunning, result.Status);
        Assert.False(loadCalled);
        await database.CreateLeaseStore().TryReleaseAsync(lease!, default);
    }


    [PostgresFact]
    public async Task Queue_enqueue_is_idempotent_and_claim_is_fenced_and_single_use()
    {
        await using var database = await TestDatabase.CreateAsync();
        var store = database.CreateRunStore();

        var first = await store.EnqueueAsync("models.dev", default);
        var duplicate = await store.EnqueueAsync("models.dev", default);

        Assert.NotNull(first);
        Assert.Equal(first, duplicate);
        await using (var queuedDb = await database.CreateContextAsync())
        {
            var queued = await queuedDb.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == first);
            Assert.Equal(ExternalCatalogSyncRunStatus.Pending, queued.Status);
            Assert.Null(queued.StartedAtUtc);
            Assert.True(queued.QueuedAtUtc > DateTimeOffset.MinValue);
        }

        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "queue-worker", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        Assert.Equal(first, await store.TryClaimPendingAsync(lease!, default));
        Assert.Null(await store.TryClaimPendingAsync(lease!, default));

        await using var verify = await database.CreateContextAsync();
        var running = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == first);
        Assert.Equal(ExternalCatalogSyncRunStatus.Running, running.Status);
        Assert.NotNull(running.StartedAtUtc);
        Assert.Equal(lease!.FencingToken, running.FencingToken);
    }

    [PostgresFact]
    public async Task Queue_rejects_missing_or_disabled_sources_and_recovery_preserves_pending_work()
    {
        await using var database = await TestDatabase.CreateAsync();
        var store = database.CreateRunStore();
        Assert.Null(await store.EnqueueAsync("missing-source", default));

        await using (var db = await database.CreateContextAsync())
        {
            var source = await db.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
            source.Enabled = false;
            await db.SaveChangesAsync();
        }
        Assert.Null(await store.EnqueueAsync("models.dev", default));

        await using (var db = await database.CreateContextAsync())
        {
            var source = await db.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
            source.Enabled = true;
            await db.SaveChangesAsync();
        }

        var pendingId = await store.EnqueueAsync("models.dev", default);
        Assert.NotNull(pendingId);
        Assert.Equal(0, await store.RecoverInterruptedAsync(TimeSpan.FromSeconds(1), default));
        await using var verify = await database.CreateContextAsync();
        var pending = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == pendingId);
        Assert.Equal(ExternalCatalogSyncRunStatus.Pending, pending.Status);
        Assert.Null(pending.StartedAtUtc);
    }

    [PostgresFact]
    public async Task Migration_applies_to_real_postgres_without_changing_operational_tables()
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var db = await database.CreateContextAsync();

        var migrations = await db.Database.GetAppliedMigrationsAsync();
        Assert.Contains("20261127_AddExternalCatalogPersistence", migrations);
        Assert.Contains("20261128_AddExternalCatalogRunQueue", migrations);
        Assert.NotNull(await db.Database.SqlQueryRaw<string>("SELECT to_regclass('external_catalog_sources')::text AS \"Value\"").SingleAsync());
        Assert.NotNull(await db.Database.SqlQueryRaw<string>("SELECT to_regclass('providers')::text AS \"Value\"").SingleAsync());
    }

    [PostgresFact]
    public async Task External_catalog_publication_cannot_change_manual_provider_economics_credentials_or_policy()
    {
        await using var database = await TestDatabase.CreateAsync();
        const string providerId = "manual-provider";
        const string modelId = "manual-model";
        const string encryptedSecret = "encrypted-manual-secret";

        await using (var seed = await database.CreateContextAsync())
        {
            var provider = new Provider(
                providerId,
                "Manually Managed Provider",
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://manual.example.test/v1"),
                "manual-credential-reference");
            provider.ConfigureEndpoints("models", "chat/completions", null);
            provider.SetVendorHint("manual-vendor");
            provider.SetClassificationHints(
                ModelCapabilities.Chat,
                ModelPricingClass.Paid,
                ModelAllowanceType.Recurring);
            provider.ConfigureInitialPolicy(enabled: true, autoCandidate: true, allowPaidFallback: true);
            provider.DisableDiscovery();

            seed.Providers.Add(provider);
            seed.DiscoveredModels.Add(new DiscoveredModel(
                providerId,
                modelId,
                vendorId: "manual-vendor",
                canonicalModelId: "manual-canonical",
                capabilities: ModelCapabilities.Chat,
                pricingClass: ModelPricingClass.Paid,
                allowanceType: ModelAllowanceType.Recurring,
                hasDiscoveryMetadata: true));
            seed.DiscoveredModels.Add(new DiscoveredModel(providerId, "manual-unknown-price"));
            seed.ProviderOffers.Add(new ProviderOffer(
                providerId,
                modelId,
                pricingClass: ModelPricingClass.Paid,
                allowanceType: ModelAllowanceType.Recurring,
                price: 0.25m,
                priceCurrency: "USD",
                priceUnit: "request",
                inputPrice: 2.5m,
                outputPrice: 7.5m));
            seed.ProviderOffers.Add(new ProviderOffer(providerId, "manual-unknown-price"));
            var credentialOwner = new AdminUser(
                "integration-admin@example.com",
                "Integration Admin",
                "test",
                "integration-admin-subject",
                isAdmin: true);
            seed.AdminUsers.Add(credentialOwner);
            seed.ProviderCredentials.Add(new ProviderCredential(
                credentialOwner.Id,
                providerId,
                encryptedSecret,
                DateTimeOffset.UtcNow,
                DateTimeOffset.UtcNow));
            await seed.SaveChangesAsync();
        }

        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "catalog-worker", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runId = await database.CreateRunStore().TryStartAsync(lease!, default);
        Assert.NotNull(runId);

        var import = CreateValidImport() with
        {
            Providers =
            [
                new ExternalCatalogProviderImport(
                    "external-provider",
                    "External Provider",
                    """{"contextWindow":8192,"supportsTools":true}""")
            ],
            IndependentModels =
            [
                new ExternalCatalogIndependentModelImport(
                    "external-model",
                    "External Model",
                    """{"modalities":["text"],"contextWindow":8192}""")
            ],
            ProviderModels =
            [
                new ExternalCatalogProviderModelImport(
                    "external-provider",
                    "external-model",
                    "external-canonical",
                    """{"supportsTools":true}""")
            ]
        };

        var snapshots = database.CreateSnapshotStore();
        var stagedId = await snapshots.TryStageAsync(lease!, runId!.Value, import, default);
        Assert.NotNull(stagedId);
        Assert.True(await snapshots.TryPublishAsync(lease!, runId.Value, stagedId!.Value, default));

        await using var verify = await database.CreateContextAsync();
        var persistedProvider = await verify.Providers.SingleAsync(x => x.Id == providerId);
        var persistedModel = await verify.DiscoveredModels.SingleAsync(x => x.ProviderId == providerId && x.ModelId == modelId);
        var persistedOffer = await verify.ProviderOffers.SingleAsync(x => x.ProviderId == providerId && x.ModelId == modelId);
        var persistedCredential = await verify.ProviderCredentials.SingleAsync(x => x.ProviderId == providerId);

        Assert.Equal("Manually Managed Provider", persistedProvider.Name);
        Assert.Equal(new Uri("https://manual.example.test/v1"), persistedProvider.BaseUrl);
        Assert.Equal("manual-credential-reference", persistedProvider.CredentialReference);
        Assert.True(persistedProvider.Enabled);
        Assert.True(persistedProvider.AutoCandidate);
        Assert.True(persistedProvider.AllowPaidFallback);
        Assert.False(persistedProvider.DiscoveryEnabled);
        Assert.Equal(ModelPricingClass.Paid, persistedProvider.PricingClassHint);
        Assert.Equal(ModelAllowanceType.Recurring, persistedProvider.AllowanceTypeHint);

        Assert.Equal("manual-canonical", persistedModel.CanonicalModelId);
        Assert.Equal(ModelPricingClass.Paid, persistedModel.PricingClass);
        Assert.Equal(ModelAllowanceType.Recurring, persistedModel.AllowanceType);

        Assert.Equal(ModelPricingClass.Paid, persistedOffer.PricingClass);
        Assert.Equal(ModelAllowanceType.Recurring, persistedOffer.AllowanceType);
        Assert.Equal(0.25m, persistedOffer.Price);
        Assert.Equal(2.5m, persistedOffer.InputPrice);
        Assert.Equal(7.5m, persistedOffer.OutputPrice);
        Assert.False(persistedOffer.IsFree);

        var unknownPriceModel = await verify.DiscoveredModels.SingleAsync(
            x => x.ProviderId == providerId && x.ModelId == "manual-unknown-price");
        var unknownPriceOffer = await verify.ProviderOffers.SingleAsync(
            x => x.ProviderId == providerId && x.ModelId == "manual-unknown-price");
        Assert.Equal(ModelPricingClass.Unknown, unknownPriceModel.PricingClass);
        Assert.Equal(ModelPricingClass.Unknown, unknownPriceOffer.PricingClass);
        Assert.Null(unknownPriceOffer.Price);
        Assert.Null(unknownPriceOffer.InputPrice);
        Assert.Null(unknownPriceOffer.OutputPrice);
        Assert.False(unknownPriceOffer.IsFree);

        Assert.Equal(encryptedSecret, persistedCredential.EncryptedSecret);
        Assert.True(persistedCredential.IsActive);
        Assert.DoesNotContain("manual-provider", await verify.ExternalCatalogProviders
            .Where(x => x.SnapshotId == stagedId)
            .Select(x => x.ExternalProviderId)
            .ToListAsync());
        Assert.Equal("external-provider", (await verify.ExternalCatalogProviders
            .SingleAsync(x => x.SnapshotId == stagedId)).ExternalProviderId);
        Assert.Equal(1, await verify.Providers.CountAsync());
        Assert.Equal(2, await verify.DiscoveredModels.CountAsync());
        Assert.Equal(2, await verify.ProviderOffers.CountAsync());
        Assert.Equal(1, await verify.ProviderCredentials.CountAsync());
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

        var firstLease = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromSeconds(2), default);
        Assert.NotNull(firstLease);
        var runId = await runs.TryStartAsync(firstLease!, default);
        Assert.NotNull(runId);
        await Task.Delay(TimeSpan.FromMilliseconds(2300));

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

    [PostgresFact]
    public async Task Staging_and_publication_atomically_replace_the_active_snapshot()
    {
        await using var database = await TestDatabase.CreateAsync();
        var previousSnapshotId = await CreateActiveSnapshotAsync(database);
        var leases = database.CreateLeaseStore();
        var lease = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runStore = database.CreateRunStore();
        var runId = await runStore.TryStartAsync(lease!, default);
        Assert.NotNull(runId);

        var snapshotStore = database.CreateSnapshotStore();
        var stagedSnapshotId = await snapshotStore.TryStageAsync(
            lease!, runId!.Value, CreateValidImport(), default);
        Assert.NotNull(stagedSnapshotId);
        var retriedSnapshotId = await snapshotStore.TryStageAsync(
            lease!, runId.Value, CreateValidImport(), default);
        Assert.Equal(stagedSnapshotId, retriedSnapshotId);

        await using (var staged = await database.CreateContextAsync())
        {
            var source = await staged.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
            var snapshot = await staged.ExternalCatalogSnapshots.SingleAsync(x => x.Id == stagedSnapshotId);
            Assert.Equal(previousSnapshotId, source.ActiveSnapshotId);
            Assert.Equal(ExternalCatalogSnapshotStatus.Staging, snapshot.Status);
            Assert.Equal(runId, snapshot.SyncRunId);
            Assert.Equal(1, snapshot.ProviderCount);
            Assert.Equal(2, snapshot.IndependentModelCount);
            Assert.Equal(2, snapshot.ProviderModelCount);
        }

        Assert.True(await snapshotStore.TryPublishAsync(lease!, runId.Value, stagedSnapshotId!.Value, default));

        await using var verify = await database.CreateContextAsync();
        var publishedSource = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var previous = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == previousSnapshotId);
        var current = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == stagedSnapshotId.Value);
        var completedRun = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId.Value);
        Assert.Equal(stagedSnapshotId, publishedSource.ActiveSnapshotId);
        Assert.Equal(ExternalCatalogSnapshotStatus.Published, previous.Status);
        Assert.Equal(ExternalCatalogSnapshotStatus.Published, current.Status);
        Assert.Equal(ExternalCatalogSyncRunStatus.Succeeded, completedRun.Status);
        Assert.Equal(stagedSnapshotId, completedRun.PublishedSnapshotId);
        Assert.Equal(previousSnapshotId, completedRun.PreservedSnapshotId);
        Assert.Equal(1, await verify.ExternalCatalogProviders.CountAsync(x => x.SnapshotId == stagedSnapshotId));
        Assert.Equal(2, await verify.ExternalCatalogIndependentModels.CountAsync(x => x.SnapshotId == stagedSnapshotId));
        Assert.Equal(2, await verify.ExternalCatalogProviderModels.CountAsync(x => x.SnapshotId == stagedSnapshotId));
        Assert.Null(publishedSource.LastError);
    }

    [PostgresFact]
    public async Task Expired_executor_cannot_publish_staged_snapshot_after_lease_takeover()
    {
        await using var database = await TestDatabase.CreateAsync();
        var previousSnapshotId = await CreateActiveSnapshotAsync(database);
        var leases = database.CreateLeaseStore();
        var oldLease = await leases.TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromSeconds(2), default);
        Assert.NotNull(oldLease);
        var runId = await database.CreateRunStore().TryStartAsync(oldLease!, default);
        Assert.NotNull(runId);

        var snapshots = database.CreateSnapshotStore();
        var stagedId = await snapshots.TryStageAsync(oldLease!, runId!.Value, CreateValidImport(), default);
        Assert.NotNull(stagedId);
        await Task.Delay(TimeSpan.FromMilliseconds(2300));

        var replacement = await leases.TryAcquireAsync("models.dev", "worker-b", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(replacement);
        Assert.False(await snapshots.TryPublishAsync(oldLease!, runId.Value, stagedId!.Value, default));

        await using var verify = await database.CreateContextAsync();
        var source = await verify.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        var staged = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == stagedId.Value);
        var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId.Value);
        Assert.Equal(previousSnapshotId, source.ActiveSnapshotId);
        Assert.Equal(ExternalCatalogSnapshotStatus.Staging, staged.Status);
        Assert.Equal(ExternalCatalogSyncRunStatus.Running, run.Status);
    }

    [PostgresFact]
    public async Task Terminal_run_completion_terminates_staged_snapshots_for_failure_and_cancellation()
    {
        foreach (var outcome in new[]
        {
            ExternalCatalogRunOutcome.Failed,
            ExternalCatalogRunOutcome.Cancelled
        })
        {
            await using var database = await TestDatabase.CreateAsync();
            var lease = await database.CreateLeaseStore()
                .TryAcquireAsync("models.dev", "terminal-state-test", TimeSpan.FromMinutes(1), default);
            Assert.NotNull(lease);
            var runs = database.CreateRunStore();
            var runId = await runs.TryStartAsync(lease!, default);
            Assert.NotNull(runId);
            var import = CreateValidImport();
            var snapshotId = await database.CreateSnapshotStore()
                .TryStageAsync(lease!, runId!.Value, import, default);
            Assert.NotNull(snapshotId);

            var failureCode = outcome == ExternalCatalogRunOutcome.Cancelled ? "Cancelled" : "TestFailure";
            var failureMessage = "The synchronization did not publish this staged snapshot.";
            var completed = await runs.TryCompleteAsync(
                lease!,
                runId.Value,
                outcome,
                import.SourceSha256,
                import.Providers.Count,
                import.IndependentModels.Count,
                import.ProviderModels.Count,
                0,
                failureCode,
                failureMessage,
                default);

            Assert.True(completed);
            await using var verify = await database.CreateContextAsync();
            var snapshot = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == snapshotId);
            var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId);
            Assert.Equal(
                outcome == ExternalCatalogRunOutcome.Cancelled
                    ? ExternalCatalogSnapshotStatus.Cancelled
                    : ExternalCatalogSnapshotStatus.Failed,
                snapshot.Status);
            Assert.Equal(run.FailureCode, snapshot.FailureCode);
            Assert.Equal(run.FailureMessage, snapshot.FailureMessage);
        }
    }

    [PostgresFact]
    public async Task Interrupted_run_recovery_marks_its_staged_snapshot_failed()
    {
        await using var database = await TestDatabase.CreateAsync();
        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "interrupted-run-test", TimeSpan.FromSeconds(1), default);
        Assert.NotNull(lease);
        var runs = database.CreateRunStore();
        var runId = await runs.TryStartAsync(lease!, default);
        Assert.NotNull(runId);
        var snapshotId = await database.CreateSnapshotStore()
            .TryStageAsync(lease!, runId!.Value, CreateValidImport(), default);
        Assert.NotNull(snapshotId);

        await Task.Delay(TimeSpan.FromMilliseconds(1_200));
        var recovered = await runs.RecoverInterruptedAsync(TimeSpan.FromMilliseconds(1), default);

        Assert.Equal(1, recovered);
        await using var verify = await database.CreateContextAsync();
        var snapshot = await verify.ExternalCatalogSnapshots.SingleAsync(x => x.Id == snapshotId);
        var run = await verify.ExternalCatalogSyncRuns.SingleAsync(x => x.Id == runId);
        Assert.Equal(ExternalCatalogSnapshotStatus.Failed, snapshot.Status);
        Assert.Equal("Interrupted", snapshot.FailureCode);
        Assert.Equal(ExternalCatalogSyncRunStatus.Failed, run.Status);
    }

    [PostgresFact]
    public async Task Snapshot_validation_rejects_duplicate_provider_model_identity_before_writing()
    {
        await using var database = await TestDatabase.CreateAsync();
        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "worker-a", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runId = await database.CreateRunStore().TryStartAsync(lease!, default);
        Assert.NotNull(runId);

        var invalid = CreateValidImport() with
        {
            ProviderModels =
            [
                new ExternalCatalogProviderModelImport("provider-a", "model-a", "canonical-a"),
                new ExternalCatalogProviderModelImport("provider-a", "model-a", "canonical-a")
            ]
        };
        await Assert.ThrowsAsync<ArgumentException>(() =>
            database.CreateSnapshotStore().TryStageAsync(lease!, runId!.Value, invalid, default));

        await using var verify = await database.CreateContextAsync();
        Assert.Empty(await verify.ExternalCatalogSnapshots.ToListAsync());
        Assert.Empty(await verify.ExternalCatalogProviders.ToListAsync());
    }

    [PostgresFact]
    public async Task Source_state_reader_returns_enabled_source_without_active_snapshot()
    {
        await using var database = await TestDatabase.CreateAsync();

        var state = await database.CreateSourceStateReader().GetAsync("models.dev", default);

        Assert.NotNull(state);
        Assert.Equal("models.dev", state.SourceId);
        Assert.True(state.Enabled);
        Assert.Null(state.ActiveSnapshotId);
        Assert.Null(state.ActiveProviderCount);
        Assert.Null(state.LastSuccessAtUtc);
        Assert.Null(state.LatestRunId);
    }

    [PostgresFact]
    public async Task Source_state_reader_returns_active_snapshot_and_latest_run_consistently()
    {
        await using var database = await TestDatabase.CreateAsync();
        var activeSnapshotId = await CreateActiveSnapshotAsync(database);
        var lease = await database.CreateLeaseStore()
            .TryAcquireAsync("models.dev", "state-reader-test", TimeSpan.FromMinutes(1), default);
        Assert.NotNull(lease);
        var runId = await database.CreateRunStore().TryStartAsync(lease!, default);
        Assert.NotNull(runId);

        var state = await database.CreateSourceStateReader().GetAsync("models.dev", default);

        Assert.NotNull(state);
        Assert.Equal(activeSnapshotId, state.ActiveSnapshotId);
        Assert.Equal(0, state.ActiveProviderCount);
        Assert.Equal("Running", state.LatestRunStatus);
        Assert.Equal(runId, state.LatestRunId);
        Assert.Equal(activeSnapshotId, state.LatestRunPreservedSnapshotId);
        Assert.Null(state.LatestRunPublishedSnapshotId);
    }

    private static byte[] CreateSourceManifest(byte[] payload, string? sourceSha256 = null)
    {
        var sha256 = sourceSha256 ??
            Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
        return JsonSerializer.SerializeToUtf8Bytes(new
        {
            manifestVersion = ModelsDevCatalogParser.SupportedManifestVersion,
            sourceContractVersion = ModelsDevCatalogParser.SupportedSourceContractVersion,
            status = "complete",
            source = new
            {
                id = ModelsDevCatalogParser.SourceId,
                requestedUrl = "https://models.dev/catalog.json?type=all",
                finalUrl = "https://models.dev/catalog.json?type=all",
                retrievedAtUtc = "2026-11-27T14:56:15.094950+00:00",
                httpStatus = 200,
                contentType = "application/json",
                byteCount = payload.Length,
                sha256
            }
        });
    }

    private static ExternalCatalogSnapshotImport CreateValidImport() => new(
        "1.0.0",
        "1.0.0",
        DateTimeOffset.Parse("2026-11-27T14:56:15.094950+00:00"),
        new string('a', 64),
        new string('b', 64),
        "{\"validation\":\"passed\"}",
        [new ExternalCatalogProviderImport("provider-a", "Provider A", "{\"kind\":\"provider\"}")],
        [
            new ExternalCatalogIndependentModelImport("model-a", "Model A"),
            new ExternalCatalogIndependentModelImport("model-unused", "Unused Model")
        ],
        [
            new ExternalCatalogProviderModelImport("provider-a", "model-a", "canonical-a"),
            new ExternalCatalogProviderModelImport("provider-a", "model-b", null)
        ]);

    private static async Task<Guid> CreateActiveSnapshotAsync(TestDatabase database)
    {
        var snapshotId = Guid.NewGuid();
        await using var db = await database.CreateContextAsync();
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
            SourceSha256 = new string('c', 64),
            PayloadSha256 = new string('d', 64)
        });
        await db.SaveChangesAsync();
        var source = await db.ExternalCatalogSources.SingleAsync(x => x.Id == "models.dev");
        source.ActiveSnapshotId = snapshotId;
        await db.SaveChangesAsync();
        return snapshotId;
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

        public static async Task<TestDatabase> CreateAsync(string? targetMigrationName = null)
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
            services.AddDbContextFactory<AiGatewayDbContext>(options =>
                options.UseNpgsql(
                    isolatedConnection,
                    npgsql => npgsql.MigrationsAssembly(typeof(AiGatewayDbContext).Assembly.GetName().Name))
                    .ReplaceService<IMigrationsIdGenerator, LegacyCompatibleMigrationsIdGenerator>());
            var provider = services.BuildServiceProvider();
            var database = new TestDatabase(connectionString, schema, provider);

            try
            {
                await using var db = await database.CreateContextAsync();
                if (targetMigrationName is null)
                {
                    await db.Database.MigrateAsync();
                }
                else
                {
                    // Resolve the target from the exact context that will execute the migration.
                    // This also makes a migrations-assembly mismatch explicit before attempting DDL.
                    var availableMigrations = db.Database.GetMigrations().ToArray();
                    var targetMigrationId = availableMigrations.SingleOrDefault(
                        id => id.EndsWith("_" + targetMigrationName, StringComparison.Ordinal));
                    if (targetMigrationId is null)
                    {
                        throw new InvalidOperationException(
                            $"Migration '{targetMigrationName}' was not found in " +
                            $"'{db.GetType().Assembly.GetName().Name}'. Available migrations: " +
                            string.Join(", ", availableMigrations));
                    }

                    await db.Database.MigrateAsync(targetMigrationId);
                }

                if (targetMigrationName is null)
                {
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
                }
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

        public IDbContextFactory<AiGatewayDbContext> ContextFactory =>
            _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>();

        public IExternalCatalogLeaseStore CreateLeaseStore() =>
            new PostgresExternalCatalogLeaseStore(
                _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>());

        public IExternalCatalogSyncRunStore CreateRunStore() =>
            new PostgresExternalCatalogSyncRunStore(
                _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>());

        public IExternalCatalogSnapshotStore CreateSnapshotStore() =>
            new PostgresExternalCatalogSnapshotStore(
                _services.GetRequiredService<IDbContextFactory<AiGatewayDbContext>>());

        public IExternalCatalogSourceStateReader CreateSourceStateReader() =>
            new PostgresExternalCatalogSourceStateReader(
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
