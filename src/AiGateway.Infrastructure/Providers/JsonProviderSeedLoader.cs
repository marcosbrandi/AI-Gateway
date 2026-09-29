using System.Text.Json;
using AiGateway.Domain.Models;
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
        var category = ParseCategory(entry.Category);
        var protocol = ParseProtocol(entry.Protocol);

        Uri? baseUrl = null;
        if (!string.IsNullOrWhiteSpace(entry.BaseUrl))
            baseUrl = new Uri(entry.BaseUrl, UriKind.Absolute);

        var provider = new Provider(
            entry.Id,
            entry.Name,
            category,
            protocol,
            baseUrl,
            entry.Auth?.CredentialReference);

        provider.ConfigureEndpoints(
            entry.ModelsPath,
            entry.ChatCompletionsPath,
            entry.ResponsesPath);

        provider.SetVendorHint(entry.VendorHint);
        provider.SetDiscoveryMode(ParseDiscoveryMode(entry.DiscoveryMode));

        provider.SetClassificationHints(
            ParseCapabilities(entry.Capabilities),
            ParsePricingClass(entry.InitialPolicy?.EconomicClass),
            ParseAllowanceType(entry.InitialPolicy?.EconomicClass));

        if (entry.InitialPolicy is not null)
        {
            provider.ConfigureInitialPolicy(
                entry.InitialPolicy.Enabled,
                entry.InitialPolicy.AutoCandidate,
                entry.InitialPolicy.AllowPaidFallback);
        }

        if (entry.Discovery is { Enabled: false })
            provider.DisableDiscovery();

        return provider;
    }

    private static ProviderCategory ParseCategory(string value) =>
        value.Trim().ToLowerInvariant() switch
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

    private static ProviderProtocol ParseProtocol(string value) =>
        value.Trim().ToLowerInvariant() switch
        {
            "openai-compatible" or "openaicompatible" =>
                ProviderProtocol.OpenAiCompatible,
            _ => throw new InvalidOperationException(
                $"Unsupported provider protocol '{value}'.")
        };

    private static ProviderDiscoveryMode ParseDiscoveryMode(string? value) =>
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
