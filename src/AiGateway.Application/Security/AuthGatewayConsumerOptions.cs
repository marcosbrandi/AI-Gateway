namespace AiGateway.Application.Security;

public sealed class AuthGatewayConsumerOptions
{
    public const string SectionName = "AuthGateway";

    public string Authority { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;

    // Stable Auth-Gateway provider-instance keys selected for this consumer.
    // This list narrows the client allowlist; it never grants provider access.
    public string[] Providers { get; set; } = [];
}
