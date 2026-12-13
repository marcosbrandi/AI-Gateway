namespace AiGateway.Application.Security;

public static class AiGatewayClaimTypes
{
    // Consumer-local identity. This is deliberately distinct from OIDC "sub".
    public const string LocalUserId = "ai_gateway_user_id";

    // Local account approval state (Pending/Approved/Rejected). Account
    // endpoints require the Approved value; it is only ever issued from
    // the local account record, never trusted from an external token.
    public const string AccountApprovalStatus = "ai_gateway_approval_status";
}
