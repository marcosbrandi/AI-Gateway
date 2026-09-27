using System.Text.Json;
using AiGateway.Domain.Models;

namespace AiGateway.Infrastructure.Providers;

public sealed record OpenAiModelDiscoveryMetadata(
    ModelCapabilities Capabilities,
    ModelPricingClass PricingClass,
    ModelAllowanceType AllowanceType,
    bool HasMetadata);

public static class OpenAiModelMetadataParser
{
    public static OpenAiModelDiscoveryMetadata Parse(JsonElement model)
    {
        var capabilities = ModelCapabilities.Chat;
        var hasMetadata = false;

        if (model.TryGetProperty("capabilities", out var capabilityElement) &&
            capabilityElement.ValueKind == JsonValueKind.Array)
        {
            hasMetadata = true;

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
            hasMetadata = true;

            if (inputModalities.EnumerateArray().Any(x =>
                x.ValueKind == JsonValueKind.String &&
                string.Equals(x.GetString(), "image", StringComparison.OrdinalIgnoreCase)))
            {
                capabilities |= ModelCapabilities.Vision;
            }
        }

        return new OpenAiModelDiscoveryMetadata(
            capabilities,
            ModelPricingClass.Unknown,
            ModelAllowanceType.Unknown,
            hasMetadata);
    }
}
