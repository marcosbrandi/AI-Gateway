using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Security;

public sealed class AdminUserProvisioningService(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    IOptions<AdminUserProvisioningOptions> options,
    IOptions<AuthGatewayConsumerOptions> authGatewayOptions) : IAdminUserProvisioningService
{
    public async Task<AdminUserProvisioningResult> ResolveOrProvisionAsync(
        string issuer,
        string subject,
        string? email,
        bool emailVerified,
        string? displayName,
        CancellationToken cancellationToken = default)
    {
        ValidateCentralIdentity(issuer, subject);

        var configuredAuthority = authGatewayOptions.Value.Authority;
        if (string.IsNullOrWhiteSpace(configuredAuthority) ||
            !string.Equals(configuredAuthority, issuer, StringComparison.Ordinal))
            throw new UnauthorizedAccessException(
                "The issuer does not match the configured Auth-Gateway authority.");

        var settings = options.Value;
        var hasBootstrapIssuer = !string.IsNullOrWhiteSpace(settings.BootstrapIssuer);
        var hasBootstrapSubject = !string.IsNullOrWhiteSpace(settings.BootstrapSubject);
        if (hasBootstrapIssuer != hasBootstrapSubject)
            throw new InvalidOperationException(
                "BootstrapIssuer and BootstrapSubject must either both be configured or both be empty.");
        if (hasBootstrapIssuer &&
            !string.Equals(settings.BootstrapIssuer, configuredAuthority, StringComparison.Ordinal))
            throw new InvalidOperationException(
                "BootstrapIssuer must exactly match the configured Auth-Gateway Authority.");

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existingUser = await (
            from identity in db.AdminUserIdentities
            join user in db.AdminUsers on identity.AdminUserId equals user.Id
            where identity.Issuer == issuer && identity.Subject == subject
            select user)
            .SingleOrDefaultAsync(cancellationToken);

        if (existingUser is not null)
        {
            if (!existingUser.IsActive)
                throw new UnauthorizedAccessException("The local AI-Gateway account is inactive.");

            existingUser.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return new AdminUserProvisioningResult(existingUser, Created: false);
        }

        if (settings.RequireVerifiedEmail && !emailVerified)
            throw new UnauthorizedAccessException(
                "A verified email address is required by the AI-Gateway local registration policy.");

        if (string.IsNullOrWhiteSpace(email))
            throw new UnauthorizedAccessException(
                "An email address is required to create a local AI-Gateway account.");

        var normalizedEmail = email.Trim();
        var existingEmail = await db.AdminUsers.AnyAsync(
            user => user.Email.ToUpper() == normalizedEmail.ToUpper(),
            cancellationToken);
        if (existingEmail)
        {
            // A concurrent first login for this same central identity may have
            // committed between the mapping check above and this email check.
            // That is an idempotent replay, not an explicit-link conflict:
            // only a local account with this email but no mapping for this
            // exact (issuer, subject) requires linking.
            var concurrentWinner = await (
                from identity in db.AdminUserIdentities
                join user in db.AdminUsers on identity.AdminUserId equals user.Id
                where identity.Issuer == issuer && identity.Subject == subject
                select user)
                .SingleOrDefaultAsync(cancellationToken);
            if (concurrentWinner is null)
                throw new AdminUserIdentityLinkRequiredException();

            if (!concurrentWinner.IsActive)
                throw new UnauthorizedAccessException("The local AI-Gateway account is inactive.");

            concurrentWinner.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return new AdminUserProvisioningResult(concurrentWinner, Created: false);
        }

        var isBootstrapAdmin =
            hasBootstrapIssuer &&
            string.Equals(settings.BootstrapIssuer, issuer, StringComparison.Ordinal) &&
            string.Equals(settings.BootstrapSubject, subject, StringComparison.Ordinal);

        if (!settings.AllowSelfRegistration && !isBootstrapAdmin)
            throw new UnauthorizedAccessException(
                "AI-Gateway local self-registration is disabled.");

        // Open registration with approval (owner decision, 2026-12-13):
        // only the bootstrap administrator is approved immediately.
        var localUser = new AdminUser(
            normalizedEmail,
            string.IsNullOrWhiteSpace(displayName) ? normalizedEmail : displayName.Trim(),
            isAdmin: isBootstrapAdmin,
            approvalStatus: isBootstrapAdmin
                ? AccountApprovalStatus.Approved
                : AccountApprovalStatus.Pending);

        db.AdminUsers.Add(localUser);
        db.AdminUserIdentities.Add(new AdminUserIdentity(localUser.Id, issuer, subject));
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // A concurrent first login for the same central identity may have
            // won the insert race against the unique (Issuer, Subject) index.
            // Re-resolve with a fresh context: if the mapping now exists, this
            // call is an idempotent replay of that provisioning, not an error.
            await using var retryDb = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var winner = await (
                from identity in retryDb.AdminUserIdentities
                join user in retryDb.AdminUsers on identity.AdminUserId equals user.Id
                where identity.Issuer == issuer && identity.Subject == subject
                select user)
                .SingleOrDefaultAsync(cancellationToken);

            if (winner is null)
                throw;

            if (!winner.IsActive)
                throw new UnauthorizedAccessException("The local AI-Gateway account is inactive.");

            winner.RecordLogin(DateTimeOffset.UtcNow);
            await retryDb.SaveChangesAsync(cancellationToken);
            return new AdminUserProvisioningResult(winner, Created: false);
        }

        return new AdminUserProvisioningResult(localUser, Created: true);
    }

    private static void ValidateCentralIdentity(string issuer, string subject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        if (issuer != issuer.Trim() ||
            issuer.Length > 255 ||
            !Uri.TryCreate(issuer, UriKind.Absolute, out _))
            throw new ArgumentException("Issuer must be an exact absolute URI of at most 255 characters.", nameof(issuer));

        if (subject != subject.Trim() || subject.Length > 300)
            throw new ArgumentException("Subject must be an exact non-empty value of at most 300 characters.", nameof(subject));
    }
}
