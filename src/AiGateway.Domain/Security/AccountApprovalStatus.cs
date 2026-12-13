namespace AiGateway.Domain.Security;

/// <summary>
/// Owner decision (2026-12-13): registration is open, but a new local
/// account starts <see cref="Pending"/> and cannot use the gateway,
/// provider credentials, Gateway API keys or the Playground until an
/// administrator approves it. Accounts that existed before this decision
/// are grandfathered as <see cref="Approved"/> by the migration default.
/// </summary>
public enum AccountApprovalStatus
{
    Pending,
    Approved,
    Rejected
}
