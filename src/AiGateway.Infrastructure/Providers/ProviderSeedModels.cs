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
    ProviderSeedDiscovery Discovery,\n    IReadOnlyList<string>? Capabilities,\n    ProviderSeedPolicy? InitialPolicy);

internal sealed record ProviderSeedAuth(
    string Type,
    string CredentialReference);

internal sealed record ProviderSeedDiscovery(
    bool Enabled);
