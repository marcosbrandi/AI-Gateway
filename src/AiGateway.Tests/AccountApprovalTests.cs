using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

/// <summary>
/// Owner product decisions (2026-12-13): open registration with approval,
/// verified email required, one local account per central identity, and
/// the existing rate/creation limits kept as the decided defaults.
/// </summary>
public sealed class AccountApprovalTests
{
    [Fact]
    public async Task New_external_registration_starts_pending()
    {
        var options = CreateDbOptions();
        var service = CreateAuthenticationService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("new-subject", "new@example.com", "New User"),
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.False(user.IsAdmin);
        Assert.Equal(AccountApprovalStatus.Pending, user.ApprovalStatus);
        Assert.False(user.IsApproved);
    }

    [Fact]
    public async Task Configured_master_registration_is_approved_immediately()
    {
        var options = CreateDbOptions();
        var service = CreateAuthenticationService(options, new Dictionary<string, string?>
        {
            ["AI_GATEWAY_ADMIN_EMAIL"] = "admin@example.com"
        });

        var user = await service.AuthenticateExternalAsync(
            "GitHub",
            Principal("master-subject", "admin@example.com", "Admin"),
            CancellationToken.None);

        Assert.NotNull(user);
        Assert.True(user.IsAdmin);
        Assert.Equal(AccountApprovalStatus.Approved, user.ApprovalStatus);
    }

    [Fact]
    public async Task New_central_identity_provisioning_starts_pending()
    {
        var factory = CreateFactory();
        var service = CreateProvisioningService(factory, new AdminUserProvisioningOptions());

        var result = await service.ResolveOrProvisionAsync(
            "https://identity.example.test/",
            "pending-subject",
            "pending@example.com",
            emailVerified: true,
            "Pending User");

        Assert.True(result.Created);
        Assert.Equal(AccountApprovalStatus.Pending, result.User.ApprovalStatus);
    }

    [Fact]
    public async Task Bootstrap_central_identity_is_approved_immediately()
    {
        var factory = CreateFactory();
        var service = CreateProvisioningService(factory, new AdminUserProvisioningOptions
        {
            BootstrapIssuer = "https://identity.example.test/",
            BootstrapSubject = "bootstrap-subject"
        });

        var result = await service.ResolveOrProvisionAsync(
            "https://identity.example.test/",
            "bootstrap-subject",
            "bootstrap@example.com",
            emailVerified: true,
            "Bootstrap Admin");

        Assert.True(result.User.IsAdmin);
        Assert.Equal(AccountApprovalStatus.Approved, result.User.ApprovalStatus);
    }

    [Fact]
    public async Task Unverified_email_cannot_provision_a_local_account()
    {
        var factory = CreateFactory();
        var service = CreateProvisioningService(factory, new AdminUserProvisioningOptions());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "unverified-subject",
                "unverified@example.com",
                emailVerified: false,
                "Unverified User"));
    }

    [Fact]
    public async Task Gateway_key_of_pending_owner_is_blocked_until_approved()
    {
        var factory = CreateFactory();
        var owner = new AdminUser(
            "pending@example.com", "Pending User",
            approvalStatus: AccountApprovalStatus.Pending);
        const string presentedKey = "pending-owner-key";
        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(presentedKey)));

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.AdminUsers.Add(owner);
            db.GatewayApiKeys.Add(new GatewayApiKey("Pending key", "pending", hash, owner.Id));
            await db.SaveChangesAsync();
        }

        var validator = new GatewayApiKeyValidator(factory);
        Assert.Null(await validator.ValidateAsync(presentedKey, CancellationToken.None));

        await using (var db = await factory.CreateDbContextAsync())
        {
            var stored = await db.AdminUsers.SingleAsync(user => user.Id == owner.Id);
            stored.Approve();
            await db.SaveChangesAsync();
        }

        Assert.Equal(owner.Id, await validator.ValidateAsync(presentedKey, CancellationToken.None));
    }

    [Fact]
    public void Decided_product_defaults_are_kept()
    {
        var provisioning = new AdminUserProvisioningOptions();
        Assert.True(provisioning.AllowSelfRegistration);
        Assert.True(provisioning.RequireVerifiedEmail);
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

    private static IDbContextFactory<AiGatewayDbContext> CreateFactory() =>
        new TestDbContextFactory(CreateDbOptions());

    private static AdminAuthenticationService CreateAuthenticationService(
        DbContextOptions<AiGatewayDbContext> options,
        IDictionary<string, string?> configuration) =>
        new(new TestDbContextFactory(options),
            new ConfigurationBuilder().AddInMemoryCollection(configuration).Build());

    private static IAdminUserProvisioningService CreateProvisioningService(
        IDbContextFactory<AiGatewayDbContext> factory,
        AdminUserProvisioningOptions options) =>
        new AdminUserProvisioningService(
            factory,
            Options.Create(options),
            Options.Create(new AuthGatewayConsumerOptions
            {
                Authority = "https://identity.example.test/"
            }));

    private sealed class TestDbContextFactory(DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => new(options);

        public Task<AiGatewayDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
