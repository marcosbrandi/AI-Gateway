using System.Security.Claims;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class AdminAuthenticationServiceTests
{
    [Fact]
    public async Task External_identity_lookup_uses_the_canonical_provider()
    {
        var options = CreateDbOptions();
        await using var db = new AiGatewayDbContext(options);
        var existing = new AdminUser("admin@example.com", "Existing Admin", "google", "google-subject");
        db.AdminUsers.Add(existing);
        await db.SaveChangesAsync();

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            " Google ", Principal("google-subject", "admin@example.com", "Existing Admin"), CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal(existing.Id, user.Id);
        Assert.True(user.IsAdmin);
    }

    [Fact]
    public async Task Configured_master_is_created_as_an_admin()
    {
        var options = CreateDbOptions();
        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            " Microsoft ", Principal("12345", "admin@example.com", "Admin"), CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal("microsoft", user.ExternalProvider);
        Assert.Equal("12345", user.ExternalSubject);
        Assert.True(user.IsAdmin);
    }

    [Fact]
    public async Task Configured_master_registration_assigns_ownerless_legacy_keys_without_changing_key_data()
    {
        var options = CreateDbOptions();
        var legacyKey = new GatewayApiKey("Legacy Bootstrap", "legacy-prefix", "LEGACYHASH");
        var lastUsedAt = DateTimeOffset.UtcNow.AddDays(-2);
        var revokedAt = DateTimeOffset.UtcNow.AddDays(-1);
        legacyKey.RecordUse(lastUsedAt);
        legacyKey.Revoke(revokedAt);

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.GatewayApiKeys.Add(legacyKey);
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AdminUser:Email"] = "master@example.com"
        });

        var master = await service.AuthenticateExternalAsync(
            "GitHub", Principal("master-subject", "master@example.com", "Master"), CancellationToken.None);

        Assert.NotNull(master);
        Assert.True(master.IsAdmin);

        await using var verifyDb = new AiGatewayDbContext(options);
        var persistedKey = await verifyDb.GatewayApiKeys.SingleAsync();
        Assert.Equal(legacyKey.Id, persistedKey.Id);
        Assert.Equal(master.Id, persistedKey.UserId);
        Assert.Equal("Legacy Bootstrap", persistedKey.Name);
        Assert.Equal("legacy-prefix", persistedKey.KeyPrefix);
        Assert.Equal("LEGACYHASH", persistedKey.KeyHash);
        Assert.False(persistedKey.IsActive);
        Assert.Equal(legacyKey.CreatedAt, persistedKey.CreatedAt);
        Assert.Equal(lastUsedAt, persistedKey.LastUsedAt);
        Assert.Equal(revokedAt, persistedKey.RevokedAt);
    }

    [Fact]
    public async Task Existing_configured_master_admin_claims_ownerless_legacy_keys_on_login()
    {
        var options = CreateDbOptions();
        var existingMaster = new AdminUser(
            "master@example.com", "Existing Master", "github", "master-subject", isAdmin: true);
        var legacyKey = new GatewayApiKey("Legacy Bootstrap", "legacy-prefix", "LEGACYHASH");
        var lastUsedAt = DateTimeOffset.UtcNow.AddDays(-2);
        var revokedAt = DateTimeOffset.UtcNow.AddDays(-1);
        legacyKey.RecordUse(lastUsedAt);
        legacyKey.Revoke(revokedAt);

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(existingMaster);
            seedDb.GatewayApiKeys.Add(legacyKey);
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AdminUser:Email"] = "master@example.com"
        });

        var authenticatedMaster = await service.AuthenticateExternalAsync(
            "GitHub", Principal("master-subject", "master@example.com", "Existing Master"),
            CancellationToken.None);

        Assert.NotNull(authenticatedMaster);
        Assert.Equal(existingMaster.Id, authenticatedMaster.Id);
        Assert.True(authenticatedMaster.IsAdmin);

        await using var verifyDb = new AiGatewayDbContext(options);
        var persistedKey = await verifyDb.GatewayApiKeys.SingleAsync();
        Assert.Equal(legacyKey.Id, persistedKey.Id);
        Assert.Equal(existingMaster.Id, persistedKey.UserId);
        Assert.Equal("Legacy Bootstrap", persistedKey.Name);
        Assert.Equal("legacy-prefix", persistedKey.KeyPrefix);
        Assert.Equal("LEGACYHASH", persistedKey.KeyHash);
        Assert.False(persistedKey.IsActive);
        Assert.Equal(legacyKey.CreatedAt, persistedKey.CreatedAt);
        Assert.Equal(lastUsedAt, persistedKey.LastUsedAt);
        Assert.Equal(revokedAt, persistedKey.RevokedAt);
        Assert.Equal(1, await verifyDb.AdminUsers.CountAsync());
    }

    [Fact]
    public async Task Ordinary_user_registration_does_not_claim_ownerless_legacy_keys()
    {
        var options = CreateDbOptions();
        var legacyKey = new GatewayApiKey("Legacy Bootstrap", "legacy-prefix", "LEGACYHASH");

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.GatewayApiKeys.Add(legacyKey);
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AdminUser:Email"] = "master@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub", Principal("ordinary-subject", "user@example.com", "Ordinary User"), CancellationToken.None);

        Assert.NotNull(user);
        Assert.False(user.IsAdmin);

        await using var verifyDb = new AiGatewayDbContext(options);
        var persistedKey = await verifyDb.GatewayApiKeys.SingleAsync();
        Assert.Null(persistedKey.UserId);
    }

    [Fact]
    public async Task Configured_master_can_register_after_ordinary_users_exist()
    {
        var options = CreateDbOptions();
        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(new AdminUser(
                "ordinary@example.com", "Ordinary User", "google", "ordinary-subject", isAdmin: false));
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AdminUser:Email"] = "master@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub", Principal("master-subject", "master@example.com", "Master"), CancellationToken.None);

        Assert.NotNull(user);
        Assert.True(user.IsAdmin);

        await using var verificationDb = new AiGatewayDbContext(options);
        Assert.Equal(2, await verificationDb.AdminUsers.CountAsync());
    }

    [Fact]
    public async Task Configured_master_does_not_promote_an_identity_when_email_is_ambiguous()
    {
        var options = CreateDbOptions();
        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.AddRange(
                new AdminUser("master@example.com", "Google Master", "google", "google-subject", isAdmin: false),
                new AdminUser("master@example.com", "GitHub Master", "github", "github-subject", isAdmin: false));
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "master@example.com"
        });

        var google = await service.AuthenticateExternalAsync(
            "Google", Principal("google-subject", "master@example.com", "Google Master"), CancellationToken.None);
        var github = await service.AuthenticateExternalAsync(
            "GitHub", Principal("github-subject", "master@example.com", "GitHub Master"), CancellationToken.None);

        Assert.Null(google);
        Assert.Null(github);

        await using var verify = new AiGatewayDbContext(options);
        Assert.All(await verify.AdminUsers.ToListAsync(), user => Assert.False(user.IsAdmin));
    }

    [Fact]
    public async Task External_authentication_rejects_missing_required_claims()
    {
        var options = CreateDbOptions();
        var service = CreateService(options, new Dictionary<string, string?>());

        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "subject"),
            new Claim(ClaimTypes.Email, "user@example.com")
        ]));

        var user = await service.AuthenticateExternalAsync("Google", principal, CancellationToken.None);

        Assert.Null(user);
        await using var verificationDb = new AiGatewayDbContext(options);
        Assert.Empty(await verificationDb.AdminUsers.ToListAsync());
    }

    [Fact]
    public async Task External_authentication_rejects_an_existing_inactive_user()
    {
        var options = CreateDbOptions();
        var existing = new AdminUser("admin@example.com", "Inactive Admin", "github", "github-subject");
        existing.Deactivate();

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var previousLogin = existing.LastLoginAt;
        var service = CreateService(options, new Dictionary<string, string?>());
        var user = await service.AuthenticateExternalAsync(
            "GitHub", Principal("github-subject", "admin@example.com", "Inactive Admin"), CancellationToken.None);

        Assert.Null(user);
        Assert.False(existing.IsActive);
        Assert.Equal(previousLogin, existing.LastLoginAt);
    }

    [Fact]
    public async Task Configured_master_email_cannot_be_claimed_by_a_different_external_identity()
    {
        var options = CreateDbOptions();
        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(new AdminUser(
                "master@example.com", "Existing Master", "google", "google-subject", isAdmin: true));
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AdminUser:Email"] = "master@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub", Principal("different-subject", "master@example.com", "Master"), CancellationToken.None);

        Assert.Null(user);
    }

    private static ClaimsPrincipal Principal(string subject, string email, string name) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, subject),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, name),
            new Claim("ai_gateway_email_verified", "true")
        ]));

    private static DbContextOptions<AiGatewayDbContext> CreateDbOptions() =>
        new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private static AdminAuthenticationService CreateService(
        DbContextOptions<AiGatewayDbContext> options,
        IDictionary<string, string?> configuration) =>
        new(new TestDbContextFactory(options),
            new ConfigurationBuilder().AddInMemoryCollection(configuration).Build());

    private sealed class TestDbContextFactory(DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => new(options);
        public Task<AiGatewayDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
