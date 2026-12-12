namespace AiGateway.Infrastructure.Providers;

internal sealed record ProviderSeedDocument(
    int SchemaVersion,
    string CatalogVersion,
    string Description,
    IReadOnlyList<string> Rules,
    IReadOnlyList<ProviderSeedEntry> Providers);

internal sealed record ProviderSeedEntry(
    string Id,
    string Name,
    string Category,
    string Protocol,
    string? BaseUrl,
    string? WebsiteUrl,
    string? ModelsPath,
    string? ChatCompletionsPath,
    string? ResponsesPath,
    string? VendorHint,
    string? DiscoveryMode,
    ProviderSeedAuth Auth,
    ProviderSeedDiscovery Discovery,
    IReadOnlyList<string>? Capabilities,
    ProviderSeedPolicy? InitialPolicy);

internal sealed record ProviderSeedAuth(
    string Type,
    string CredentialReference);

internal sealed record ProviderSeedDiscovery(
    bool Enabled,
    bool DynamicModels);

internal sealed record ProviderSeedPolicy(
    bool Enabled,
    bool AutoCandidate,
    string EconomicClass,
    bool AllowPaidFallback);
