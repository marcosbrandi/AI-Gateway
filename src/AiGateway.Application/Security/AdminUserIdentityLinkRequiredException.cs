namespace AiGateway.Application.Security;

public sealed class AdminUserIdentityLinkRequiredException : Exception
{
    public AdminUserIdentityLinkRequiredException()
        : base("An existing local AI-Gateway account must be explicitly linked. Email is never used to link identities.")
    {
    }
}
