namespace AiGateway.Application.Security;

public static class AiGatewayClaimTypes
{
    // Consumer-local identity. This is deliberately distinct from OIDC "sub".
    public const string LocalUserId = "ai_gateway_user_id";
}
