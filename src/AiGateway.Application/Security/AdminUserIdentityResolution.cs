using AiGateway.Domain.Security;

namespace AiGateway.Application.Security;

public sealed record AdminUserIdentityResolution(
    Guid UserId,
    bool IsActive,
    bool IsAdmin,
    AccountApprovalStatus ApprovalStatus = AccountApprovalStatus.Approved);
