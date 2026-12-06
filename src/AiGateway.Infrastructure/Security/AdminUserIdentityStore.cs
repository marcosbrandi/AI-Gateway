using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Security;

public sealed class AdminUserIdentityStore(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory) : IAdminUserIdentityStore
{
    public async Task<AdminUserIdentityResolution?> ResolveAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await (
            from identity in db.AdminUserIdentities.AsNoTracking()
            join user in db.AdminUsers.AsNoTracking()
                on identity.AdminUserId equals user.Id
            where identity.Issuer == issuer && identity.Subject == subject
            select new AdminUserIdentityResolution(user.Id, user.IsActive, user.IsAdmin))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid?> FindUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.AdminUserIdentities.AsNoTracking()
            .Where(identity => identity.Issuer == issuer && identity.Subject == subject)
            .Select(identity => (Guid?)identity.AdminUserId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task LinkVerifiedIdentityAsync(
        Guid adminUserId,
        string issuer,
        string subject,
        CancellationToken cancellationToken = default)
    {
        var identity = new AdminUserIdentity(adminUserId, issuer, subject);
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (!await db.AdminUsers.AnyAsync(user => user.Id == adminUserId, cancellationToken))
            throw new InvalidOperationException("The local AI-Gateway user does not exist.");

        var existingIdentity = await db.AdminUserIdentities.SingleOrDefaultAsync(
            item => item.Issuer == identity.Issuer && item.Subject == identity.Subject,
            cancellationToken);
        if (existingIdentity is not null)
        {
            if (existingIdentity.AdminUserId == adminUserId)
                return;

            throw new InvalidOperationException(
                "This Auth-Gateway identity is already linked to another AI-Gateway user.");
        }

        if (await db.AdminUserIdentities.AnyAsync(
                item => item.AdminUserId == adminUserId,
                cancellationToken))
            throw new InvalidOperationException(
                "This AI-Gateway user already has a linked Auth-Gateway identity.");

        db.AdminUserIdentities.Add(identity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
