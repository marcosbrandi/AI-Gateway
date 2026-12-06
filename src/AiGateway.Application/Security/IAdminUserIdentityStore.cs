namespace AiGateway.Application.Security;

public interface IAdminUserIdentityStore
{
    Task<AdminUserIdentityResolution?> ResolveAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default);

    Task<Guid?> FindUserIdAsync(
        string issuer,
        string subject,
        CancellationToken cancellationToken = default);

    // Call only after the consumer has authenticated the local account and
    // independently verified control of the central OIDC identity.
    Task LinkVerifiedIdentityAsync(
        Guid adminUserId,
        string issuer,
        string subject,
        CancellationToken cancellationToken = default);
}
