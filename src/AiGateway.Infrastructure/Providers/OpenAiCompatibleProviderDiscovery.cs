using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class OpenAiCompatibleProviderDiscovery : IProviderDiscovery
{
    private readonly IProviderRegistry _registry;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IProviderCredentialStore _credentials;

    public OpenAiCompatibleProviderDiscovery(
        IProviderRegistry registry,
        IHttpClientFactory httpClientFactory,
        IProviderCredentialStore credentials)
    {
        _registry = registry;
        _httpClientFactory = httpClientFactory;
        _credentials = credentials;
    }

    public async Task<IReadOnlyCollection<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = _registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!provider.Enabled || !provider.DiscoveryEnabled)
            return Array.Empty<DiscoveredModel>();

        if (provider.Protocol != ProviderProtocol.OpenAiCompatible ||
            provider.BaseUrl is null ||
            provider.DiscoveryMode != ProviderDiscoveryMode.OpenAiModelsEndpoint)
            return Array.Empty<DiscoveredModel>();
        var modelsPath = provider.ModelsPath ?? "models";

        using var client = _httpClientFactory.CreateClient("provider-discovery");

        var credential = await _credentials.GetAsync(provider.Id, cancellationToken);
        if (string.IsNullOrWhiteSpace(credential))
            return Array.Empty<DiscoveredModel>();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credential);
        using var response = await client.GetAsync(
            BuildEndpointUri(provider.BaseUrl, modelsPath),
            cancellationToken);
        response.EnsureSuccessStatusCode();

        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array)
            return Array.Empty<DiscoveredModel>();

        var models = new List<DiscoveredModel>();

        foreach (var model in data.EnumerateArray())
        {
            if (!model.TryGetProperty("id", out var idElement) ||
                idElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(idElement.GetString()))
                continue;

            var modelId = idElement.GetString()!;
            var metadata = string.Equals(provider.Id, "opencode-zen", StringComparison.OrdinalIgnoreCase)
                ? OpenCodeZenModelMetadataParser.Parse(modelId)
                : string.Equals(provider.Id, "command-code", StringComparison.OrdinalIgnoreCase)
                    ? CommandCodeModelMetadataParser.Parse(model)
                    : OpenAiModelMetadataParser.Parse(model);

            models.Add(new DiscoveredModel(
                provider.Id,
                modelId,
                provider.VendorHint ?? provider.Id,
                modelId,
                metadata.Capabilities,
                metadata.PricingClass,
                metadata.AllowanceType,
                metadata.HasMetadata,
                metadata.SupportedExecutionProtocols,
                metadata.HasExecutionProtocolMetadata));
        }

        return models;
    }

    private static Uri BuildEndpointUri(Uri baseUrl, string path) =>
        new($"{baseUrl.AbsoluteUri.TrimEnd('/')}/{path.TrimStart('/')}");
}
