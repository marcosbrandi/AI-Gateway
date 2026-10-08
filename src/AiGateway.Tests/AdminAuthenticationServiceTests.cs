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
        await using var db = CreateDb();
        var existing = new AdminUser(
            "admin@example.com",
            "Existing Admin",
            "google",
            "google-subject");

        db.AdminUsers.Add(existing);
        await db.SaveChangesAsync();

        var service = CreateService(db, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var principal = Principal(
            "google-subject",
            "admin@example.com",
            "Existing Admin");

        var user = await service.AuthenticateExternalAsync(
            "Google",
            principal,
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal(existing.Id, user.Id);
    }

    [Fact]
    public async Task Bootstrap_persists_the_canonical_provider()
    {
        await using var db = CreateDb();

        var service = CreateService(db, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("12345", "admin@example.com", "Admin"),
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal("github", user.ExternalProvider);
        Assert.Equal("12345", user.ExternalSubject);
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

    private static AiGatewayDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AiGatewayDbContext(options);
    }

    private static AdminAuthenticationService CreateService(
        AiGatewayDbContext db,
        IDictionary<string, string?> configuration)
    {
        var factory = new TestDbContextFactory(db);
        return new AdminAuthenticationService(
            factory,
            new ConfigurationBuilder()
                .AddInMemoryCollection(configuration)
                .Build());
    }

    private sealed class TestDbContextFactory(AiGatewayDbContext context)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => context;

        public Task<AiGatewayDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult(context);
    }
}
