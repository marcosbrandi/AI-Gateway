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
        var existing = new AdminUser(
            "admin@example.com",
            "Existing Admin",
            "google",
            "google-subject");

        db.AdminUsers.Add(existing);
        await db.SaveChangesAsync();

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            " Google ",
            Principal("google-subject", "admin@example.com", "Existing Admin"),
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal(existing.Id, user.Id);
    }

    [Fact]
    public async Task Bootstrap_persists_the_canonical_provider()
    {
        var options = CreateDbOptions();
        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            " Microsoft ",
            Principal("12345", "admin@example.com", "Admin"),
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal("microsoft", user.ExternalProvider);
        Assert.Equal("12345", user.ExternalSubject);
    }

    [Theory]
    [InlineData(null, "admin@example.com")]
    [InlineData("provider-subject", null)]
    [InlineData("", "admin@example.com")]
    [InlineData("provider-subject", "")]
    public async Task External_authentication_rejects_missing_required_claims(
        string? subject,
        string? email)
    {
        var options = CreateDbOptions();
        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var claims = new List<Claim>();

        if (subject is not null)
            claims.Add(new Claim(ClaimTypes.NameIdentifier, subject));

        if (email is not null)
            claims.Add(new Claim(ClaimTypes.Email, email));

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            new ClaimsPrincipal(new ClaimsIdentity(claims)),
            CancellationToken.None);

        Assert.Null(user);

        await using var verificationDb = new AiGatewayDbContext(options);
        Assert.Empty(await verificationDb.AdminUsers.ToListAsync());
    }

    [Fact]
    public async Task External_authentication_rejects_an_existing_inactive_user()
    {
        var options = CreateDbOptions();
        var existing = new AdminUser(
            "admin@example.com",
            "Inactive Admin",
            "github",
            "github-subject");
        existing.Deactivate();

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(existing);
            await seedDb.SaveChangesAsync();
        }

        var previousLogin = existing.LastLoginAt;
        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("github-subject", "admin@example.com", "Inactive Admin"),
            CancellationToken.None);

        Assert.Null(user);
        Assert.False(existing.IsActive);
        Assert.Equal(previousLogin, existing.LastLoginAt);
    }

    [Fact]
    public async Task Bootstrap_rejects_an_identity_that_does_not_match_the_configured_admin_email()
    {
        var options = CreateDbOptions();
        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("github-subject", "other@example.com", "Other User"),
            CancellationToken.None);

        Assert.Null(user);

        await using var verificationDb = new AiGatewayDbContext(options);
        Assert.Empty(await verificationDb.AdminUsers.ToListAsync());
    }

    [Fact]
    public async Task Bootstrap_is_not_allowed_after_an_admin_user_already_exists()
    {
        var options = CreateDbOptions();

        await using (var seedDb = new AiGatewayDbContext(options))
        {
            seedDb.AdminUsers.Add(new AdminUser(
                "first@example.com",
                "First Admin",
                "google",
                "google-subject"));
            await seedDb.SaveChangesAsync();
        }

        var service = CreateService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("github-subject", "admin@example.com", "Second User"),
            CancellationToken.None);

        Assert.Null(user);

        await using var verificationDb = new AiGatewayDbContext(options);
        Assert.Single(await verificationDb.AdminUsers.ToListAsync());
    }

    private static ClaimsPrincipal Principal(
        string subject,
        string email,
        string name) =>
        new(
            new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, subject),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, name)
            ]));

    private static DbContextOptions<AiGatewayDbContext> CreateDbOptions() =>
        new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private static AdminAuthenticationService CreateService(
        DbContextOptions<AiGatewayDbContext> options,
        IDictionary<string, string?> configuration)
    {
        var factory = new TestDbContextFactory(options);
        return new AdminAuthenticationService(
            factory,
            new ConfigurationBuilder()
                .AddInMemoryCollection(configuration)
                .Build());
    }

    private sealed class TestDbContextFactory(
        DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => new(options);

        public Task<AiGatewayDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
