using System.Security.Claims;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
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

        var user = await db.AdminUsers
            .SingleOrDefaultAsync(
                item => item.Email == bypassEmail.Trim(),
                cancellationToken);

        if (user is not null)
        {
            if (!user.IsActive)
                return null;

            user.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return user;
        }

        user = new AdminUser(
            bypassEmail.Trim(),
            "Development Administrator",
            "Development",
            bypassEmail.Trim());

        db.AdminUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<AdminUser?> AuthenticateExternalAsync(
        string provider,
        ClaimsPrincipal externalPrincipal,
        CancellationToken cancellationToken)
    {
        var subject = externalPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(subject))
            return null;

        var email = externalPrincipal.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrWhiteSpace(email))
            return null;

        var displayName =
            externalPrincipal.Identity?.Name ??
            externalPrincipal.FindFirst(ClaimTypes.GivenName)?.Value ??
            email;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var user = await db.AdminUsers
            .SingleOrDefaultAsync(
                item => item.ExternalProvider == provider &&
                        item.ExternalSubject == subject,
                cancellationToken);

        if (user is not null)
        {
            if (!user.IsActive)
                return null;

            user.RecordLogin(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return user;
        }

        var bootstrapEmail = configuration["AI_GATEWAY_ADMIN_EMAIL"];

        if (string.IsNullOrWhiteSpace(bootstrapEmail) ||
            !string.Equals(
                bootstrapEmail.Trim(),
                email.Trim(),
                StringComparison.OrdinalIgnoreCase))
            return null;

        if (await db.AdminUsers.AnyAsync(cancellationToken))
            return null;

        user = new AdminUser(
            email,
            displayName,
            provider,
            subject);

        db.AdminUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user;
    }
}
