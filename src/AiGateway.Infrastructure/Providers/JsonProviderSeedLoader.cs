using System.Text.Json;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class JsonProviderSeedLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyCollection<Provider>> LoadAsync(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);

        var document = await JsonSerializer.DeserializeAsync<ProviderSeedDocument>(
            stream,
            Options,
            cancellationToken)
            ?? throw new InvalidOperationException("Provider seed is empty.");

        if (document.SchemaVersion != 1)
            throw new InvalidOperationException(
                $"Unsupported provider seed schema version: {document.SchemaVersion}.");

        return document.Providers.Select(entry => ProviderDefinitionMapper.Map(ToDefinition(entry)))
            .ToArray();
    }

    /// <summary>
    /// Flattens a seed entry into the shared <see cref="ProviderDefinition"/> shape.
    /// The seed's nested <c>discovery.enabled</c> flag disables discovery, while the
    /// discovery <em>mode</em> is read from the top-level <c>discoveryMode</c> field
    /// (the nested <c>discovery.mode</c> property is not part of the seed contract).
    /// </summary>
    private static ProviderDefinition ToDefinition(ProviderSeedEntry entry) =>
        new(
            entry.Id,
            entry.Name,
            entry.Category,
            entry.Protocol,
            entry.BaseUrl,
            entry.ModelsPath,
            entry.ChatCompletionsPath,
            entry.ResponsesPath,
            entry.VendorHint,
            entry.Auth?.CredentialReference,
            entry.DiscoveryMode,
            entry.Discovery is not { Enabled: false },
            entry.Capabilities,
            entry.InitialPolicy?.EconomicClass,
            entry.InitialPolicy?.Enabled ?? false,
            entry.InitialPolicy?.AutoCandidate ?? false,
            entry.InitialPolicy?.AllowPaidFallback ?? false,
            entry.WebsiteUrl);
}
