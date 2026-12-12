using System.Security.Claims;
using AiGateway.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public sealed class AdminCookieEvents(IDbContextFactory<AiGatewayDbContext> dbContextFactory)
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

        await using var db = await dbContextFactory.CreateDbContextAsync(context.HttpContext.RequestAborted);
        var account = await db.AdminUsers.AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => new { user.IsActive, user.IsAdmin })
            .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

        if (account is null || !account.IsActive ||
            context.Principal?.Identity is not ClaimsIdentity identity)
        {
            Reject(context);
            return;
        }

        var currentAdminClaim = identity.HasClaim(ClaimTypes.Role, "Admin");
        if (currentAdminClaim == account.IsAdmin)
            return;

        foreach (var claim in identity.FindAll(ClaimTypes.Role).ToArray())
            identity.RemoveClaim(claim);
        if (account.IsAdmin)
            identity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));

        context.ReplacePrincipal(new ClaimsPrincipal(identity));
        context.ShouldRenew = true;
    }

    private static void Reject(CookieValidatePrincipalContext context) => context.RejectPrincipal();
}
