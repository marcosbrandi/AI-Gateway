using AiGateway.Domain.Security;

namespace AiGateway.Application.Security;

public sealed record AdminUserProvisioningResult(
    AdminUser User,
    bool Created);
