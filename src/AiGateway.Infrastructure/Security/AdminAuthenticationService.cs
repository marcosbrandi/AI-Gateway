using System.Security.Claims;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Security;

public sealed class AdminAuthenticationService(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    IConfiguration configuration)
{
    public async Task<AdminUser?> AuthenticateDevelopmentAsync(CancellationToken cancellationToken)
    {
        var bypassEmail = configuration["AI_GATEWAY_ADMIN_BYPASS_EMAIL"];
        if (string.IsNullOrWhiteSpace(bypassEmail))
            return null;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var normalizedEmail = bypassEmail.Trim().ToUpperInvariant();
        var user = await db.AdminUsers.SingleOrDefaultAsync(
            item => item.Email.ToUpper() == normalizedEmail, cancellationToken);

        if (user is not null)
        {
            if (!user.IsActive)
                return null;
            user.PromoteToAdmin();
            user.Approve();
            user.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return user;
        }

        user = new AdminUser(bypassEmail.Trim(), "Development Administrator",
            "Development", bypassEmail.Trim(), isAdmin: true);
        db.AdminUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<AdminUser?> AuthenticateExternalAsync(
        string provider, ClaimsPrincipal externalPrincipal, CancellationToken cancellationToken)
    {
        var identity = ExternalIdentityNormalizer.Normalize(provider, externalPrincipal);
        if (identity is null)
            return null;

        var masterEmail = configuration["AdminUser:Email"];
        if (string.IsNullOrWhiteSpace(masterEmail))
            masterEmail = configuration["AI_GATEWAY_ADMIN_EMAIL"];
        var isConfiguredMaster = !string.IsNullOrWhiteSpace(masterEmail) &&
            string.Equals(masterEmail.Trim(), identity.Email, StringComparison.OrdinalIgnoreCase);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var masterTransaction =
            isConfiguredMaster && db.Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL"
                ? await db.Database.BeginTransactionAsync(cancellationToken)
                : null;

        if (masterTransaction is not null)
        {
            await using var masterLock = db.Database.GetDbConnection().CreateCommand();
            masterLock.Transaction = masterTransaction.GetDbTransaction();
            masterLock.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(@email, 0));";
            var emailParameter = masterLock.CreateParameter();
            emailParameter.ParameterName = "email";
            emailParameter.Value = masterEmail!.Trim().ToUpperInvariant();
            masterLock.Parameters.Add(emailParameter);
            await masterLock.ExecuteScalarAsync(cancellationToken);
        }

        var user = await db.AdminUsers.SingleOrDefaultAsync(
            item => item.ExternalProvider == identity.Provider &&
                    item.ExternalSubject == identity.Subject, cancellationToken);

        if (user is not null)
        {
            if (!user.IsActive)
                return null;
            if (isConfiguredMaster)
            {
                var anotherIdentityUsesMasterEmail = await db.AdminUsers.AnyAsync(
                    item => item.Id != user.Id &&
                            item.Email.ToUpper() == masterEmail!.Trim().ToUpperInvariant(),
                    cancellationToken);
                if (anotherIdentityUsesMasterEmail)
                    return null;

                user.PromoteToAdmin();
                user.Approve();
                await AssignLegacyGatewayApiKeysToMasterAsync(db, user.Id, cancellationToken);
            }
            user.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            if (masterTransaction is not null)
                await masterTransaction.CommitAsync(cancellationToken);
            return user;
        }

        // Never link external identities by email. If the configured master
        // email already belongs to another external subject, fail closed.
        if (isConfiguredMaster && await db.AdminUsers.AnyAsync(
                item => item.Email.ToUpper() == masterEmail!.Trim().ToUpperInvariant(),
                cancellationToken))
            return null;

        // Open registration with approval (owner decision, 2026-12-13):
        // a new account starts Pending and stays blocked until an
        // administrator approves it. The configured master is the
        // bootstrap administrator and is approved immediately.
        user = new AdminUser(identity.Email, identity.DisplayName,
            identity.Provider, identity.Subject, isAdmin: isConfiguredMaster,
            approvalStatus: isConfiguredMaster
                ? AccountApprovalStatus.Approved
                : AccountApprovalStatus.Pending);
        db.AdminUsers.Add(user);

        if (isConfiguredMaster)
            await AssignLegacyGatewayApiKeysToMasterAsync(db, user.Id, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        if (masterTransaction is not null)
            await masterTransaction.CommitAsync(cancellationToken);
        return user;
    }

    private static async Task AssignLegacyGatewayApiKeysToMasterAsync(
        AiGatewayDbContext db,
        Guid masterUserId,
        CancellationToken cancellationToken)
    {
        var ownerlessKeys = await db.GatewayApiKeys
            .Where(key => key.UserId == null)
            .ToListAsync(cancellationToken);

        foreach (var key in ownerlessKeys)
            key.AssignToUser(masterUserId);
    }
}
