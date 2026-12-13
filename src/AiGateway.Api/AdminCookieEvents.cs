using System.Security.Claims;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Application.Security;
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
        // This cookie scheme is reserved for legacy local AI-Gateway sessions.
        // Auth-Gateway OIDC principals must use the BFF's separate scheme.
        if (context.Principal?.FindFirst("iss") is not null)
        {
            Reject(context);
            return;
        }

        var identity = context.Principal?.Identity as ClaimsIdentity;
        var userIdValue = identity?.FindFirst(AiGatewayClaimTypes.LocalUserId)?.Value;

        // Upgrade existing AI-Gateway cookies that predate the explicit local-user claim.
        // The NameIdentifier fallback is restricted to this legacy cookie scheme; an
        // Auth-Gateway OIDC subject is never interpreted as an AI-Gateway GUID.
        if (string.IsNullOrWhiteSpace(userIdValue) &&
            context.Principal?.FindFirst("iss") is null &&
            string.Equals(identity?.AuthenticationType, AdminAuthenticationEndpoints.CookieScheme, StringComparison.Ordinal))
            userIdValue = identity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId) || userId == Guid.Empty || identity is null)
        {
            Reject(context);
            return;
        }

        await using var db = await dbContextFactory.CreateDbContextAsync(context.HttpContext.RequestAborted);
        var account = await db.AdminUsers.AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => new { user.IsActive, user.IsAdmin, user.ApprovalStatus })
            .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

        if (account is null || !account.IsActive)
        {
            Reject(context);
            return;
        }

        var currentAdminClaim = identity.HasClaim(ClaimTypes.Role, "Admin");
        var localUserClaim = identity.FindFirst(AiGatewayClaimTypes.LocalUserId);
        var approvalClaim = identity.FindFirst(AiGatewayClaimTypes.AccountApprovalStatus);
        if (currentAdminClaim == account.IsAdmin &&
            localUserClaim?.Value == userId.ToString() &&
            approvalClaim?.Value == account.ApprovalStatus.ToString())
            return;

        if (localUserClaim is not null)
            identity.RemoveClaim(localUserClaim);
        identity.AddClaim(new System.Security.Claims.Claim(AiGatewayClaimTypes.LocalUserId, userId.ToString()));

        foreach (var claim in identity.FindAll(ClaimTypes.Role).ToArray())
            identity.RemoveClaim(claim);
        foreach (var claim in identity.FindAll(AiGatewayClaimTypes.AccountApprovalStatus).ToArray())
            identity.RemoveClaim(claim);
        identity.AddClaim(new System.Security.Claims.Claim(
            AiGatewayClaimTypes.AccountApprovalStatus,
            account.ApprovalStatus.ToString()));
        if (account.IsAdmin)
            identity.AddClaim(new System.Security.Claims.Claim(ClaimTypes.Role, "Admin"));

        context.ReplacePrincipal(new ClaimsPrincipal(identity));
        context.ShouldRenew = true;
    }

    private static void Reject(CookieValidatePrincipalContext context) => context.RejectPrincipal();
}
