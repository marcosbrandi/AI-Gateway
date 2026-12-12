using System.Text.Json;
using AiGateway.Domain.Models;

namespace AiGateway.Infrastructure.Providers;

public static class CommandCodeModelMetadataParser
{
    public static OpenAiModelDiscoveryMetadata Parse(JsonElement model)
    {
        var baseMetadata = OpenAiModelMetadataParser.Parse(model);

        if (!model.TryGetProperty("supported_endpoints", out var endpoints) ||
            endpoints.ValueKind != JsonValueKind.Array)
        {
            return baseMetadata;
        }

        var supportedProtocols = ModelExecutionProtocols.None;

        foreach (var endpoint in endpoints.EnumerateArray())
        {
            if (endpoint.ValueKind != JsonValueKind.String)
                continue;

            supportedProtocols |= endpoint.GetString()?.ToLowerInvariant() switch
            {
                "chat/completions" or "chat_completions" =>
                    ModelExecutionProtocols.OpenAiChatCompletions,
                "responses" =>
                    ModelExecutionProtocols.OpenAiResponses,
                _ => ModelExecutionProtocols.None
            };
        }

        return baseMetadata with
        {
            SupportedExecutionProtocols = supportedProtocols,
            HasExecutionProtocolMetadata = true
        };
    }
}
