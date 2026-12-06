namespace AiGateway.Application.Security;

public sealed class AdminUserProvisioningOptions
{
    public const string SectionName = "AiGateway:Authentication:Provisioning";

    // Preserves the current AI-Gateway first-login registration behavior.
    public bool AllowSelfRegistration { get; set; } = true;

    // The current external-login path requires verified email; keep that policy by default.
    public bool RequireVerifiedEmail { get; set; } = true;

    // Optional, exact central identity for the initial AI-Gateway administrator.
    // Both values must be configured together. Email is never used for bootstrap.
    public string? BootstrapIssuer { get; set; }
    public string? BootstrapSubject { get; set; }
}
