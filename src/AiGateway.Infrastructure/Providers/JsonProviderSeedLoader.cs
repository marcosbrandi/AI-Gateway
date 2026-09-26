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

        return document.Providers.Select(Map).ToArray();
    }

    private static Provider Map(ProviderSeedEntry entry)
    {
        if (!Enum.TryParse<ProviderCategory>(entry.Category, true, out var category))
            throw new InvalidOperationException(
                $"Unsupported provider category '{entry.Category}'.");

        if (!Enum.TryParse<ProviderProtocol>(entry.Protocol, true, out var protocol))
            throw new InvalidOperationException(
                $"Unsupported provider protocol '{entry.Protocol}'.");

        Uri? baseUrl = null;
        if (!string.IsNullOrWhiteSpace(entry.BaseUrl))
            baseUrl = new Uri(entry.BaseUrl, UriKind.Absolute);

        return new Provider(entry.Id, entry.Name, category, protocol, baseUrl, entry.Auth?.CredentialReference);
    }
}
