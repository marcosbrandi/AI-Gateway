using System.Net.Http.Json;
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
        client.BaseAddress = provider.BaseUrl;

        var credential = await _credentials.GetAsync(provider.Id, cancellationToken);
        if (string.IsNullOrWhiteSpace(credential))
            return Array.Empty<DiscoveredModel>();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credential);

        using var response = await client.GetAsync(modelsPath, cancellationToken);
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
            var metadata = ModelDiscoveryMetadataParser.Parse(model);

            models.Add(new DiscoveredModel(
                provider.Id,
                modelId,
                provider.VendorHint ?? provider.Id,
                modelId,
                metadata.Capabilities,
                metadata.PricingClass,
                metadata.AllowanceType));
        }

        return models;
    }

    private static class ModelDiscoveryMetadataParser
    {
        public static ModelDiscoveryMetadata Parse(JsonElement model)
        {
            var capabilities = ModelCapabilities.Chat;
            var hasCapabilityMetadata = false;

            if (model.TryGetProperty("capabilities", out var capabilityElement) &&
                capabilityElement.ValueKind == JsonValueKind.Array)
            {
                hasCapabilityMetadata = true;

                foreach (var item in capabilityElement.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.String)
                        continue;

                    capabilities |= item.GetString()?.ToLowerInvariant() switch
                    {
                        "reasoning" => ModelCapabilities.Reasoning,
                        "coding" => ModelCapabilities.Coding,
                        "vision" => ModelCapabilities.Vision,
                        "tools" or "tool_calling" or "tool-calling" => ModelCapabilities.ToolCalling,
                        "streaming" => ModelCapabilities.Streaming,
                        "json" or "structured_output" or "structured-output" => ModelCapabilities.StructuredOutput,
                        "embeddings" => ModelCapabilities.Embeddings,
                        _ => ModelCapabilities.None
                    };
                }
            }

            if (model.TryGetProperty("architecture", out var architecture) &&
                architecture.ValueKind == JsonValueKind.Object &&
                architecture.TryGetProperty("input_modalities", out var inputModalities) &&
                inputModalities.ValueKind == JsonValueKind.Array)
            {
                hasCapabilityMetadata = true;

                if (inputModalities.EnumerateArray().Any(x =>
                    x.ValueKind == JsonValueKind.String &&
                    string.Equals(x.GetString(), "image", StringComparison.OrdinalIgnoreCase)))
                {
                    capabilities |= ModelCapabilities.Vision;
                }
            }

            var pricingClass = ModelPricingClass.Unknown;
            var allowanceType = ModelAllowanceType.Unknown;

            if (model.TryGetProperty("pricing", out var pricing) &&
                pricing.ValueKind == JsonValueKind.Object)
            {
                pricingClass = ModelPricingClass.Paid;
            }

            return new ModelDiscoveryMetadata(
                capabilities,
                pricingClass,
                allowanceType,
                hasCapabilityMetadata);
        }
    }

    private sealed record ModelDiscoveryMetadata(
        ModelCapabilities Capabilities,
        ModelPricingClass PricingClass,
        ModelAllowanceType AllowanceType,
        bool HasCapabilityMetadata);
}
