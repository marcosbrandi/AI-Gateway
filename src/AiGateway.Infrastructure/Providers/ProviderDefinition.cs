namespace AiGateway.Infrastructure.Providers;

/// <summary>
/// A provider definition expressed in the same vocabulary as
/// <c>tools/seed/providers.json</c>. Both the seed loader and the runtime
/// create-provider endpoint map through this type so the catalog and the API
/// cannot drift apart.
/// </summary>
public sealed record ProviderDefinition(
    string? Id,
    string? Name,
    string? Category,
    string? Protocol,
    string? BaseUrl,
    string? ModelsPath,
    string? ChatCompletionsPath,
    string? ResponsesPath,
    string? VendorHint,
    string? CredentialReference,
    string? DiscoveryMode,
    bool DiscoveryEnabled,
    IReadOnlyList<string>? Capabilities,
    string? EconomicClass,
    bool Enabled,
    bool AutoCandidate,
    bool AllowPaidFallback,
    string? WebsiteUrl = null);
