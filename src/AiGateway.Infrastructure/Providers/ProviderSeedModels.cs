namespace AiGateway.Infrastructure.Providers;

internal sealed record ProviderSeedDocument(
    int SchemaVersion,
    string CatalogVersion,
    string Description,
    ProviderSeedRules Rules,
    IReadOnlyList<ProviderSeedEntry> Providers);

internal sealed record ProviderSeedRules(
    bool SecretsExcluded,
    bool RuntimeDiscoveryAuthoritative,
    bool ManualModelRegistrationDisabled,
    bool ProvidersDisabledByDefault);

internal sealed record ProviderSeedEntry(
    string Id,
    string Name,
    string Category,
    string Protocol,
    string? BaseUrl,
    string? ModelsPath,
    string? ChatCompletionsPath,
    string? ResponsesPath,
    ProviderSeedAuth Auth,
    ProviderSeedDiscovery Discovery,
    IReadOnlyList<string>? Capabilities,
    ProviderSeedPolicy? InitialPolicy);

internal sealed record ProviderSeedAuth(
    string Type,
    string CredentialReference);

internal sealed record ProviderSeedDiscovery(
    bool Enabled);

internal sealed record ProviderSeedPolicy(
    bool Enabled,
    bool AutoCandidate,
    string EconomicClass,
    bool AllowPaidFallback);
