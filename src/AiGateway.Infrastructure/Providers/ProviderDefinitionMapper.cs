using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

/// <summary>
/// Single source of truth for turning a <see cref="ProviderDefinition"/> into a
/// domain <see cref="Provider"/>. The seed loader and the create-provider
/// endpoint both route through here, so unsupported categories, protocols and
/// discovery modes fail the same way in both paths.
/// </summary>
public static class ProviderDefinitionMapper
{
    public static Provider Map(ProviderDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var category = ParseCategory(definition.Category);
        var protocol = ParseProtocol(definition.Protocol);

        Uri? baseUrl = null;
        if (!string.IsNullOrWhiteSpace(definition.BaseUrl))
        {
            // Scheme/userinfo are rejected here so a bad definition fails
            // identically from seed and endpoint. HTTPS-vs-allowlist and
            // private-address enforcement happen at request time in
            // ProviderEndpointGuard, because allowlisting is configuration
            // and a disabled local seed provider must still load.
            if (!Uri.TryCreate(
                    definition.BaseUrl.Trim(), UriKind.Absolute, out baseUrl) ||
                (baseUrl.Scheme != Uri.UriSchemeHttp &&
                 baseUrl.Scheme != Uri.UriSchemeHttps) ||
                !string.IsNullOrEmpty(baseUrl.UserInfo) ||
                string.IsNullOrWhiteSpace(baseUrl.Host))
            {
                throw new UriFormatException(
                    "baseUrl must be an absolute HTTP or HTTPS URL without user information.");
            }
        }

        var websiteUrl = ParseWebsiteUrl(definition.WebsiteUrl);

        var provider = new Provider(
            definition.Id ?? string.Empty,
            definition.Name ?? string.Empty,
            category,
            protocol,
            baseUrl,
            definition.CredentialReference,
            websiteUrl);

        provider.ConfigureEndpoints(
            definition.ModelsPath,
            definition.ChatCompletionsPath,
            definition.ResponsesPath);

        provider.SetVendorHint(definition.VendorHint);
        provider.SetDiscoveryMode(ParseDiscoveryMode(definition.DiscoveryMode));

        provider.SetClassificationHints(
            ParseCapabilities(definition.Capabilities),
            ParsePricingClass(definition.EconomicClass),
            ParseAllowanceType(definition.EconomicClass));

        provider.ConfigureInitialPolicy(
            definition.Enabled,
            definition.AutoCandidate,
            definition.AllowPaidFallback);

        if (!definition.DiscoveryEnabled)
            provider.DisableDiscovery();

        return provider;
    }

    private static Uri? ParseWebsiteUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new UriFormatException("websiteUrl must be an absolute HTTP or HTTPS URL.");
        return uri;
    }

    public static ProviderCategory ParseCategory(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "direct" or "provider" or "hosted" => ProviderCategory.Direct,
            "hosted-gateway" or "gateway" => ProviderCategory.HostedGateway,
            // Brokers and agent platforms resell or aggregate several vendors behind a
            // single OpenAI-compatible endpoint, and namespace the model IDs they
            // return. They therefore resolve identity the same way a gateway does.
            "community-broker" or "hosted-agent" => ProviderCategory.HostedGateway,
            _ => throw new InvalidOperationException(
                $"Unsupported provider category '{value}'.")
        };

    public static ProviderProtocol ParseProtocol(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "openai-compatible" or "openaicompatible" =>
                ProviderProtocol.OpenAiCompatible,
            _ => throw new InvalidOperationException(
                $"Unsupported provider protocol '{value}'.")
        };

    public static ProviderDiscoveryMode ParseDiscoveryMode(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            null or "" or "openai-models" or "openai-models-endpoint" =>
                ProviderDiscoveryMode.OpenAiModelsEndpoint,
            "runware-model-search" => ProviderDiscoveryMode.RunwareModelSearch,
            _ => throw new InvalidOperationException(
                $"Unsupported provider discovery mode '{value}'.")
        };

    private static ModelCapabilities ParseCapabilities(
        IReadOnlyList<string>? values)
    {
        var capabilities = ModelCapabilities.None;

        foreach (var value in values ?? Array.Empty<string>())
        {
            capabilities |= value.Trim().ToLowerInvariant() switch
            {
                "chat" => ModelCapabilities.Chat,
                "reasoning" => ModelCapabilities.Reasoning,
                "coding" => ModelCapabilities.Coding,
                "vision" => ModelCapabilities.Vision,
                "tools" or "toolcalling" or "tool-calling" =>
                    ModelCapabilities.ToolCalling,
                "streaming" => ModelCapabilities.Streaming,
                "structured-output" or "structuredoutput" =>
                    ModelCapabilities.StructuredOutput,
                "embeddings" => ModelCapabilities.Embeddings,
                _ => ModelCapabilities.None
            };
        }

        return capabilities;
    }

    private static ModelPricingClass ParsePricingClass(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "free" or "free-capable" or "recurring-free" or "one-time-free-allowance" =>
                ModelPricingClass.Free,
            "cheap" => ModelPricingClass.Cheap,
            "paid" or "trial-or-paid" or "promotional-credit" =>
                ModelPricingClass.Paid,
            _ => ModelPricingClass.Unknown
        };

    private static ModelAllowanceType ParseAllowanceType(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "recurring-free" => ModelAllowanceType.Recurring,
            "one-time-free-allowance" => ModelAllowanceType.OneTime,
            "trial-or-paid" => ModelAllowanceType.Trial,
            "promotional-credit" => ModelAllowanceType.Promotional,
            _ => ModelAllowanceType.Unknown
        };
}
