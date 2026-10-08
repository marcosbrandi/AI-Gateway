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
    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            Reject(context);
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
            Reject(context);
    }

    private static void Reject(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
    }
}
