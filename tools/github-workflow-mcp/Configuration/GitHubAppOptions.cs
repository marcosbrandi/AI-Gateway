namespace AiGateway.GitHubWorkflowMcp.Configuration;

public sealed class GitHubAppOptions
{
    public const string SectionName = "GitHubApp";

    public string AppId { get; init; } = string.Empty;
    public string InstallationId { get; init; } = string.Empty;
    public string PrivateKeyPem { get; init; } = string.Empty;
    public string Owner { get; init; } = "marcosbrandi";
    public string Repository { get; init; } = "AI-Gateway";
}

public sealed class McpAuthOptions
{
    public const string SectionName = "McpAuth";

    public string Authority { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string ResourceUri { get; init; } = string.Empty;
    public string RequiredScope { get; init; } = "workflow:manage";
}
