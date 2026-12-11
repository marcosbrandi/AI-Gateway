using System.Security.Cryptography;
using System.Text;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiGateway.Tests;

public sealed class GatewayApiKeyBootstrapperTests
{
    [Fact]
    public async Task Existing_ownerless_bootstrap_key_is_assigned_to_master_without_replacement()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var master = new AdminUser(
            "master@example.com", "Master", "google", "master-subject", isAdmin: true);
        var secret = "legacy-bootstrap-secret";
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
        var legacyKey = new GatewayApiKey("Legacy key", "legacy-prefix", hash);
        var lastUsedAt = DateTimeOffset.UtcNow.AddDays(-1);
        legacyKey.RecordUse(lastUsedAt);
        legacyKey.Revoke(DateTimeOffset.UtcNow);

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(master);
            seedDb.GatewayApiKeys.Add(legacyKey);
            await seedDb.SaveChangesAsync();
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AI_GATEWAY_API_KEY"] = secret,
                ["AdminUser:Email"] = "master@example.com"
            })
            .Build();
        var bootstrapper = new GatewayApiKeyBootstrapper(
            new TestDbContextFactory(options),
            configuration,
            NullLogger<GatewayApiKeyBootstrapper>.Instance);

        await bootstrapper.StartAsync(CancellationToken.None);

        await using var verifyDb = new AiGatewayDbContext(options);
        var persistedKey = await verifyDb.GatewayApiKeys.SingleAsync();
        Assert.Equal(legacyKey.Id, persistedKey.Id);
        Assert.Equal(master.Id, persistedKey.UserId);
        Assert.Equal("Legacy key", persistedKey.Name);
        Assert.Equal("legacy-prefix", persistedKey.KeyPrefix);
        Assert.Equal(hash, persistedKey.KeyHash);
        Assert.False(persistedKey.IsActive);
        Assert.Equal(legacyKey.CreatedAt, persistedKey.CreatedAt);
        Assert.Equal(lastUsedAt, persistedKey.LastUsedAt);
        Assert.Equal(legacyKey.RevokedAt, persistedKey.RevokedAt);
    }

    private sealed class TestDbContextFactory(DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => new(options);
        public Task<AiGatewayDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
