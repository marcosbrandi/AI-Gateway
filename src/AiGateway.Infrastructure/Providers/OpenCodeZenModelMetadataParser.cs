using AiGateway.Domain.Models;

namespace AiGateway.Infrastructure.Providers;

public static class OpenCodeZenModelMetadataParser
{
    private static readonly HashSet<string> FreeChatCodingModels =
    new(StringComparer.OrdinalIgnoreCase)
    {
        "big-pickle",
        "space-bunny-free",
        "longcat-2.5-preview-free",
        "mimo-v2.6-flash-free",
        "mimo-v2.5-free",
        "ling-3.0-flash-fin-free",
        "nemotron-3-ultra-free",
        "nemotron-3.5-lightning-free"
    };

    public static OpenAiModelDiscoveryMetadata Parse(string modelId)
    {
        if (FreeChatCodingModels.Contains(modelId))
        {
            return new OpenAiModelDiscoveryMetadata(
                ModelCapabilities.Chat |
                ModelCapabilities.Coding,
                ModelPricingClass.Free,
                ModelAllowanceType.Promotional,
                true,
                ModelExecutionProtocols.OpenAiChatCompletions,
                true);
        }

        return new OpenAiModelDiscoveryMetadata(
            ModelCapabilities.Chat,
            ModelPricingClass.Unknown,
            ModelAllowanceType.Unknown,
            false,
            ModelExecutionProtocols.None,
            false);
    }
}
