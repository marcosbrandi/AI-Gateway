using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class AdminUserProvisioningServiceTests
{
    [Fact]
    public async Task Verified_new_central_identity_creates_local_user_without_legacy_provider_fields()
    {
        var factory = CreateFactory();
        var service = CreateService(factory, new AdminUserProvisioningOptions());

        var result = await service.ResolveOrProvisionAsync(
            "https://identity.example.test/",
            "new-subject",
            "new@example.com",
            emailVerified: true,
            "New User");

        Assert.True(result.Created);
        Assert.False(result.User.IsAdmin);
        Assert.True(result.User.IsActive);
        Assert.Null(result.User.ExternalProvider);
        Assert.Null(result.User.ExternalSubject);

        var store = new AdminUserIdentityStore(factory);
        Assert.Equal(
            result.User.Id,
            await store.FindUserIdAsync("https://identity.example.test/", "new-subject"));
    }

    [Fact]
    public async Task Existing_central_mapping_resolves_local_user_without_using_email()
    {
        var factory = CreateFactory();
        var user = await CreateLegacyUserAsync(factory, "original@example.com");
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "existing-subject");
        var service = CreateService(factory, new AdminUserProvisioningOptions());

        var result = await service.ResolveOrProvisionAsync(
            "https://identity.example.test/",
            "existing-subject",
            "changed@example.com",
            emailVerified: false,
            "Changed Profile");

        Assert.False(result.Created);
        Assert.Equal(user.Id, result.User.Id);
        Assert.Equal("original@example.com", result.User.Email);
    }

    [Fact]
    public async Task Existing_local_email_requires_explicit_link_and_is_not_auto_linked()
    {
        var factory = CreateFactory();
        var existing = await CreateLegacyUserAsync(factory, "same@example.com");
        var service = CreateService(factory, new AdminUserProvisioningOptions());

        await Assert.ThrowsAsync<AdminUserIdentityLinkRequiredException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "unlinked-subject",
                "same@example.com",
                emailVerified: true,
                "Existing User"));

        var store = new AdminUserIdentityStore(factory);
        Assert.Null(await store.FindUserIdAsync(
            "https://identity.example.test/",
            "unlinked-subject"));
        Assert.NotEqual(Guid.Empty, existing.Id);
    }

    [Fact]
    public async Task Unverified_email_is_rejected_when_local_policy_requires_verification()
    {
        var factory = CreateFactory();
        var service = CreateService(factory, new AdminUserProvisioningOptions());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "unverified-subject",
                "unverified@example.com",
                emailVerified: false,
                "Unverified User"));
    }

    [Fact]
    public async Task Self_registration_can_be_disabled_for_non_bootstrap_identities()
    {
        var factory = CreateFactory();
        var service = CreateService(factory, new AdminUserProvisioningOptions
        {
            AllowSelfRegistration = false
        });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "blocked-subject",
                "blocked@example.com",
                emailVerified: true,
                "Blocked User"));
    }

    [Fact]
    public async Task Bootstrap_admin_is_granted_only_for_the_exact_issuer_and_subject_pair()
    {
        var factory = CreateFactory();
        var service = CreateService(factory, new AdminUserProvisioningOptions
        {
            AllowSelfRegistration = false,
            BootstrapIssuer = "https://identity.example.test/",
            BootstrapSubject = "bootstrap-subject"
        });

        var result = await service.ResolveOrProvisionAsync(
            "https://identity.example.test/",
            "bootstrap-subject",
            "bootstrap@example.com",
            emailVerified: true,
            "Bootstrap Admin");

        Assert.True(result.Created);
        Assert.True(result.User.IsAdmin);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "different-subject",
                "ordinary@example.com",
                emailVerified: true,
                displayName: "Ordinary User"));
    }

    [Fact]
    public async Task Provisioning_rejects_an_issuer_other_than_the_configured_auth_gateway()
    {
        var factory = CreateFactory();
        var service = CreateService(factory, new AdminUserProvisioningOptions());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://untrusted.example.test/",
                "subject",
                "user@example.com",
                emailVerified: true,
                displayName: "User"));
    }

    [Fact]
    public async Task Inactive_local_user_cannot_be_reactivated_by_central_login()
    {
        var factory = CreateFactory();
        var user = await CreateLegacyUserAsync(factory, "inactive@example.com");
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "inactive-subject");

        await using (var db = await factory.CreateDbContextAsync())
        {
            var persisted = await db.AdminUsers.SingleAsync(item => item.Id == user.Id);
            persisted.Deactivate();
            await db.SaveChangesAsync();
        }

        var service = CreateService(factory, new AdminUserProvisioningOptions());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ResolveOrProvisionAsync(
                "https://identity.example.test/",
                "inactive-subject",
                "inactive@example.com",
                emailVerified: true,
                "Inactive User"));
    }

    private static IAdminUserProvisioningService CreateService(
        IDbContextFactory<AiGatewayDbContext> factory,
        AdminUserProvisioningOptions options) =>
        new AdminUserProvisioningService(
            factory,
            Options.Create(options),
            Options.Create(new AuthGatewayConsumerOptions
            {
                Authority = "https://identity.example.test/"
            }));

    private static IDbContextFactory<AiGatewayDbContext> CreateFactory()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TestDbContextFactory(options);
    }

    private static async Task<AdminUser> CreateLegacyUserAsync(
        IDbContextFactory<AiGatewayDbContext> factory,
        string email)
    {
        var user = new AdminUser(
            email,
            "Existing User",
            "Legacy",
            Guid.NewGuid().ToString(),
            isAdmin: false);
        await using var db = await factory.CreateDbContextAsync();
        db.AdminUsers.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    private sealed class TestDbContextFactory(DbContextOptions<AiGatewayDbContext> options)
        : IDbContextFactory<AiGatewayDbContext>
    {
        public AiGatewayDbContext CreateDbContext() => new(options);

        public Task<AiGatewayDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
