using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class AdminUserClaimsTransformationTests
{
    [Fact]
    public async Task Central_identity_resolves_to_local_guid_and_ignores_central_roles_and_local_id_claims()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: false);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(user.Id, "https://identity.example.test/", "opaque-subject");
        var transformation = CreateTransformation(store);
        var forgedLocalId = Guid.NewGuid();

        var principal = CreateCentralPrincipal(
            "opaque-subject",
            new Claim(ClaimTypes.NameIdentifier, "opaque-subject"),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim("role", "Admin"),
            new Claim(AiGatewayClaimTypes.LocalUserId, forgedLocalId.ToString()));

        var transformed = await transformation.TransformAsync(principal);

        Assert.True(CurrentUserClaims.TryGetLocalUserId(transformed, out var localUserId));
        Assert.Equal(user.Id, localUserId);
        Assert.NotEqual(forgedLocalId, localUserId);
        Assert.False(transformed.IsInRole("Admin"));
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == "role");
    }

    [Fact]
    public async Task Central_identity_receives_admin_role_only_when_local_user_is_admin()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(user.Id, "https://identity.example.test/", "admin-subject");
        var transformation = CreateTransformation(store);

        var transformed = await transformation.TransformAsync(
            CreateCentralPrincipal("admin-subject"));

        Assert.True(CurrentUserClaims.TryGetLocalUserId(transformed, out var localUserId));
        Assert.Equal(user.Id, localUserId);
        Assert.True(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Unmapped_central_identity_cannot_use_central_admin_role_or_local_user_claim()
    {
        var store = new AdminUserIdentityStore(CreateFactory());
        var transformation = CreateTransformation(store);
        var forgedLocalId = Guid.NewGuid();

        var transformed = await transformation.TransformAsync(
            CreateCentralPrincipal(
                "unmapped-subject",
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(AiGatewayClaimTypes.LocalUserId, forgedLocalId.ToString())));

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Oidc_name_identifier_is_resolved_as_an_opaque_subject_not_as_a_local_guid()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: false);
        var store = new AdminUserIdentityStore(factory);
        var guidShapedSubject = Guid.NewGuid().ToString();
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            guidShapedSubject);
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim(ClaimTypes.NameIdentifier, guidShapedSubject)
            ],
            "AuthGateway.Bff"));

        var transformed = await transformation.TransformAsync(principal);

        Assert.True(CurrentUserClaims.TryGetLocalUserId(transformed, out var localUserId));
        Assert.Equal(user.Id, localUserId);
        Assert.NotEqual(Guid.Parse(guidShapedSubject), localUserId);
    }

    [Fact]
    public async Task Issuer_and_subject_on_different_identities_are_never_combined()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "subject-on-secondary-identity");
        var transformation = CreateTransformation(store);

        var principal = new ClaimsPrincipal(
        [
            new ClaimsIdentity(
                [
                    new Claim("iss", "https://identity.example.test/"),
                    new Claim(ClaimTypes.Role, "Admin")
                ],
                "AuthGateway.Bff"),
            new ClaimsIdentity(
                [
                    new Claim("sub", "subject-on-secondary-identity"),
                    new Claim(AiGatewayClaimTypes.LocalUserId, user.Id.ToString())
                ],
                "SecondaryAuthenticatedScheme")
        ]);

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
        Assert.DoesNotContain(transformed.Claims, claim => claim.Type == AiGatewayClaimTypes.LocalUserId);
    }

    [Fact]
    public async Task Multiple_authenticated_issuer_identities_fail_closed()
    {
        var store = new AdminUserIdentityStore(CreateFactory());
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(
        [
            new ClaimsIdentity(
                [
                    new Claim("iss", "https://identity.example.test/"),
                    new Claim("sub", "first-subject"),
                    new Claim(ClaimTypes.Role, "Admin")
                ],
                "AuthGateway.Bff"),
            new ClaimsIdentity(
                [
                    new Claim("iss", "https://identity.example.test/"),
                    new Claim("sub", "second-subject"),
                    new Claim(ClaimTypes.Role, "Admin")
                ],
                "AnotherAuthenticatedScheme")
        ]);

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Duplicated_issuer_claims_fail_closed()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "duplicated-issuer-subject");
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim("iss", "https://identity.example.test/"),
                new Claim("sub", "duplicated-issuer-subject"),
                new Claim(ClaimTypes.Role, "Admin")
            ],
            "AuthGateway.Bff"));

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Duplicated_subject_claims_fail_closed()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "duplicated-subject");
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim("sub", "duplicated-subject"),
                new Claim("sub", "duplicated-subject"),
                new Claim(ClaimTypes.Role, "Admin")
            ],
            "AuthGateway.Bff"));

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Subject_and_name_identifier_with_different_values_fail_closed()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "real-subject");
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://identity.example.test/"),
                new Claim("sub", "real-subject"),
                new Claim(ClaimTypes.NameIdentifier, "different-subject"),
                new Claim(ClaimTypes.Role, "Admin")
            ],
            "AuthGateway.Bff"));

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Inactive_local_user_does_not_receive_a_local_identity_or_admin_role()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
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

        var transformation = CreateTransformation(store);
        var transformed = await transformation.TransformAsync(
            CreateCentralPrincipal(
                "inactive-subject",
                new Claim(ClaimTypes.Role, "Admin")));

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    [Fact]
    public async Task Untrusted_issuer_cannot_resolve_a_central_identity_or_retain_admin_role()
    {
        var factory = CreateFactory();
        var user = await CreateUserAsync(factory, isAdmin: true);
        var store = new AdminUserIdentityStore(factory);
        await store.LinkVerifiedIdentityAsync(
            user.Id,
            "https://identity.example.test/",
            "subject");
        var transformation = CreateTransformation(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("iss", "https://untrusted.example.test/"),
                new Claim("sub", "subject"),
                new Claim(ClaimTypes.Role, "Admin")
            ],
            "UntrustedOidc"));

        var transformed = await transformation.TransformAsync(principal);

        Assert.False(CurrentUserClaims.TryGetLocalUserId(transformed, out _));
        Assert.False(transformed.IsInRole("Admin"));
    }

    private static AdminUserClaimsTransformation CreateTransformation(
        IAdminUserIdentityStore store) =>
        new(
            store,
            Options.Create(new AuthGatewayConsumerOptions
            {
                Authority = "https://identity.example.test/"
            }));

    private static ClaimsPrincipal CreateCentralPrincipal(
        string subject,
        params Claim[] additionalClaims)
    {
        var claims = new List<Claim>
        {
            new("iss", "https://identity.example.test/"),
            new("sub", subject)
        };
        claims.AddRange(additionalClaims);
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "AuthGateway.Bff"));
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
        bool isAdmin)
    {
        var user = new AdminUser(
            "local@example.com",
            "Local User",
            isAdmin: isAdmin);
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
