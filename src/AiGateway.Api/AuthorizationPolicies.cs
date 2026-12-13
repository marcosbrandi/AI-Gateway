using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using Microsoft.AspNetCore.Authorization;

namespace AiGateway.Api;

public static class AuthorizationPolicies
{
    public const string ApprovedAccount = "ApprovedAccount";
    public const string Admin = "Admin";

    // Open registration with approval (owner decision, 2026-12-13): a
    // Pending/Rejected account may sign in and see its status, but every
    // account surface (gateway keys, provider credentials, dashboard,
    // Playground) and the Admin surface require an approved account.
    public static IServiceCollection AddAiGatewayAuthorization(
        this IServiceCollection services) =>
        services.AddAuthorizationBuilder()
            .AddPolicy(ApprovedAccount, policy =>
                policy.RequireAuthenticatedUser().RequireClaim(
                    AiGatewayClaimTypes.AccountApprovalStatus,
                    nameof(AccountApprovalStatus.Approved)))
            .AddPolicy(Admin, policy =>
                policy.RequireAuthenticatedUser().RequireRole("Admin").RequireClaim(
                    AiGatewayClaimTypes.AccountApprovalStatus,
                    nameof(AccountApprovalStatus.Approved)))
            .Services;
}
