using System.Security.Claims;
using AiGateway.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public sealed class AdminCookieEvents(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            await RejectAsync(context);
            return;
        }

        await using var db = await dbContextFactory.CreateDbContextAsync(
            context.HttpContext.RequestAborted);

        var isActive = await db.AdminUsers
            .AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => user.IsActive)
            .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

        if (!isActive)
            await RejectAsync(context);
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();

        await context.HttpContext.SignOutAsync(
            AdminAuthenticationEndpoints.CookieScheme);
    }
}
