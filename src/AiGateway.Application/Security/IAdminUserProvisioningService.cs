namespace AiGateway.Application.Security;

public interface IAdminUserProvisioningService
{
    Task<AdminUserProvisioningResult> ResolveOrProvisionAsync(
        string issuer,
        string subject,
        string? email,
        bool emailVerified,
        string? displayName,
        CancellationToken cancellationToken = default);
}
