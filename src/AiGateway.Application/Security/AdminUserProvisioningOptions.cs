namespace AiGateway.Application.Security;

public sealed class AdminUserProvisioningOptions
{
    public const string SectionName = "AiGateway:Authentication:Provisioning";

    // Owner decision (2026-12-13): registration is open with approval.
    // A self-registered account starts Pending until an administrator
    // approves it; disabling this closes registration entirely.
    public bool AllowSelfRegistration { get; set; } = true;

    // Owner decision (2026-12-13): a verified email is required to
    // provision a local account.
    public bool RequireVerifiedEmail { get; set; } = true;

    // Optional, exact central identity for the initial AI-Gateway administrator.
    // Both values must be configured together. Email is never used for bootstrap.
    public string? BootstrapIssuer { get; set; }
    public string? BootstrapSubject { get; set; }
}
