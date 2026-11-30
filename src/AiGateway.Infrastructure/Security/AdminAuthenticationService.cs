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
        var identity = ExternalIdentityNormalizer.Normalize(
            provider,
            externalPrincipal);

        if (identity is null)
            return null;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var user = await db.AdminUsers
            .SingleOrDefaultAsync(
                item => item.ExternalProvider == identity.Provider &&
                        item.ExternalSubject == identity.Subject,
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
                identity.Email,
                StringComparison.OrdinalIgnoreCase))
            return null;

        if (await db.AdminUsers.AnyAsync(cancellationToken))
            return null;

        user = new AdminUser(
            identity.Email,
            identity.DisplayName,
            identity.Provider,
            identity.Subject);

        db.AdminUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user;
    }
}
