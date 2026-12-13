using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AiGateway.Tests;

public sealed class AdminUserIdentityStoreTests
{
    [Fact]
    public async Task Verified_identity_is_resolved_by_exact_issuer_and_subject()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, "person@example.com");
        var store = new AdminUserIdentityStore(factory);

        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "opaque-subject-123");

        var resolved = await store.FindUserIdAsync(
            "https://identity.example.test/",
            "opaque-subject-123");

        Assert.Equal(user.Id, resolved);
        Assert.Null(await store.FindUserIdAsync(
            "https://identity.example.test",
            "opaque-subject-123"));
        Assert.Null(await store.FindUserIdAsync(
            "https://identity.example.test/",
            "another-subject"));
    }

    [Fact]
    public async Task Identity_cannot_be_linked_to_two_local_users()
    {
        var factory = CreateFactory();
        var first = await CreateUserAsync(factory, "first@example.com");
        var second = await CreateUserAsync(factory, "second@example.com");
        var store = new AdminUserIdentityStore(factory);

        await store.LinkVerifiedIdentityAsync(
            first.Id,
            "https://identity.example.test/",
            "same-subject");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            store.LinkVerifiedIdentityAsync(
                second.Id,
                "https://identity.example.test/",
                "same-subject"));
    }

    [Fact]
    public async Task Local_user_cannot_be_linked_to_a_second_central_identity()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, "person@example.com");
        var store = new AdminUserIdentityStore(factory);

        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "first-subject");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            store.LinkVerifiedIdentityAsync(
                user.Id,
                "https://identity.example.test/",
                "second-subject"));
    }

    [Fact]
    public async Task Matching_email_does_not_create_an_identity_link()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, "same@example.com");
        var store = new AdminUserIdentityStore(factory);

        var resolved = await store.FindUserIdAsync(
            "https://identity.example.test/",
            "subject-with-same-email");

        Assert.Null(resolved);
        Assert.NotEqual(Guid.Empty, user.Id);
    }

    private static IDbContextFactory<AiGatewayDbContext> CreateFactory()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TestDbContextFactory(options);
    }

    private static async Task<AdminUser> CreateUserAsync(
        IDbContextFactory<AiGatewayDbContext> factory,
        string email)
    {
        var user = new AdminUser(email, "Test User", "Legacy", Guid.NewGuid().ToString(), isAdmin: false);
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
