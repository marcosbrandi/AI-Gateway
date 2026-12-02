using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
namespace AiGateway.Tests;

public sealed class ProviderCredentialStoreTests
{
    [Fact]
    public async Task GetAsync_returns_decrypted_active_credential()
    {
        var options = CreateOptions();
        var userId = Guid.NewGuid();
        var configuration = BuildConfiguration("store-master-key");
        var encryption = new AesGcmCredentialEncryption(configuration);
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.ProviderCredentials.Add(
                new AiGateway.Domain.Providers.ProviderCredential(
                    userId,
                    "provider-a",
                    encryption.Encrypt("secret-a"),
                    DateTimeOffset.UtcNow,
                    DateTimeOffset.UtcNow));

            await db.SaveChangesAsync();
        }

        var store = new PostgresProviderCredentialStore(factory, encryption);

        Assert.Equal(
            "secret-a",
            await store.GetAsync("provider-a", userId, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_returns_only_the_authenticated_users_credential()
    {
        var options = CreateOptions();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var encryption = new AesGcmCredentialEncryption(BuildConfiguration("store-master-key"));
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);

        await using (var db = await factory.CreateDbContextAsync())
        {
            var now = DateTimeOffset.UtcNow;
            db.ProviderCredentials.Add(new AiGateway.Domain.Providers.ProviderCredential(
                userA, "provider-a", encryption.Encrypt("user-a-secret"), now, now));
            db.ProviderCredentials.Add(new AiGateway.Domain.Providers.ProviderCredential(
                userB, "provider-a", encryption.Encrypt("user-b-secret"), now, now));
            await db.SaveChangesAsync();
        }

        var store = new PostgresProviderCredentialStore(factory, encryption);
        Assert.Equal("user-a-secret", await store.GetAsync("provider-a", userA, CancellationToken.None));
        Assert.Equal("user-b-secret", await store.GetAsync("provider-a", userB, CancellationToken.None));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Stale_response_cannot_change_validation_state_after_credential_rotation(
        bool markValid)
    {
        var options = CreateOptions();
        var userId = Guid.NewGuid();
        var encryption = new AesGcmCredentialEncryption(BuildConfiguration("store-master-key"));
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);
        var originalVersion = DateTimeOffset.UtcNow.AddMinutes(-2);

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.ProviderCredentials.Add(new AiGateway.Domain.Providers.ProviderCredential(
                userId,
                "provider-a",
                encryption.Encrypt("old-secret"),
                originalVersion,
                originalVersion));
            await db.SaveChangesAsync();
        }

        var store = new PostgresProviderCredentialStore(factory, encryption);
        var inFlightCredential = await store.GetCredentialAsync(
            "provider-a", userId, CancellationToken.None);
        Assert.NotNull(inFlightCredential);
        Assert.Equal("old-secret", inFlightCredential.Secret);

        var replacementVersion = originalVersion.AddMinutes(1);
        await using (var db = await factory.CreateDbContextAsync())
        {
            var current = await db.ProviderCredentials.SingleAsync();
            current.ReplaceSecret(encryption.Encrypt("new-secret"), replacementVersion);
            await db.SaveChangesAsync();
        }

        if (markValid)
        {
            await store.MarkValidAsync(
                "provider-a", userId, inFlightCredential.Version, CancellationToken.None);
        }
        else
        {
            await store.MarkInvalidAsync(
                "provider-a",
                userId,
                inFlightCredential.Version,
                "Provider rejected the API key (HTTP 401).",
                CancellationToken.None);
        }

        await using var verificationDb = await factory.CreateDbContextAsync();
        var replacement = await verificationDb.ProviderCredentials.SingleAsync();
        Assert.Equal("Unknown", replacement.ValidationStatus.ToString());
        Assert.Equal("new-secret", encryption.Decrypt(replacement.EncryptedSecret));
        Assert.Equal(replacementVersion, replacement.UpdatedAt);
    }

    [Fact]
    public async Task GetAsync_returns_null_for_missing_credential()
    {
        var options = CreateOptions();
        var encryption = new AesGcmCredentialEncryption(BuildConfiguration("store-master-key"));
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);
        var store = new PostgresProviderCredentialStore(factory, encryption);

        Assert.Null(await store.GetAsync("missing-provider", Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_returns_null_for_inactive_credential()
    {
        var options = CreateOptions();
        var userId = Guid.NewGuid();
        var encryption = new AesGcmCredentialEncryption(BuildConfiguration("store-master-key"));
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);
        var now = DateTimeOffset.UtcNow;

        await using (var db = await factory.CreateDbContextAsync())
        {
            var credential = new AiGateway.Domain.Providers.ProviderCredential(
                userId,
                "provider-a",
                encryption.Encrypt("secret-a"),
                now,
                now);

            credential.Deactivate(now.AddMinutes(1));
            db.ProviderCredentials.Add(credential);

            await db.SaveChangesAsync();
        }

        var store = new PostgresProviderCredentialStore(factory, encryption);

        Assert.Null(await store.GetAsync("provider-a", userId, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_uses_current_encryption_key()
    {
        var options = CreateOptions();
        var userId = Guid.NewGuid();
        var writeEncryption = new AesGcmCredentialEncryption(BuildConfiguration("key-a"));
        var readEncryption = new AesGcmCredentialEncryption(BuildConfiguration("key-b"));
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.ProviderCredentials.Add(
                new AiGateway.Domain.Providers.ProviderCredential(
                    userId,
                    "provider-a",
                    writeEncryption.Encrypt("secret-a"),
                    DateTimeOffset.UtcNow,
                    DateTimeOffset.UtcNow));

            await db.SaveChangesAsync();
        }

        var store = new PostgresProviderCredentialStore(factory, readEncryption);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => store.GetAsync("provider-a", userId, CancellationToken.None));
    }

    private static DbContextOptions<AiGatewayDbContext> CreateOptions() =>
        new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private static IConfiguration BuildConfiguration(string masterKey) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["CredentialEncryption:MasterKey"] = masterKey
            })
            .Build();
}
