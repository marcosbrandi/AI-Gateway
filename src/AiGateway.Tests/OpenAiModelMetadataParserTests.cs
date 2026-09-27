using System.Text.Json;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

public sealed class OpenAiModelMetadataParserTests
{
    [Fact]
    public void Capabilities_are_mapped_to_model_capabilities()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "test-model",
          "capabilities": ["reasoning", "coding", "vision", "tools", "streaming", "json", "embeddings"]
        }
        """);

        var result = OpenAiModelMetadataParser.Parse(document.RootElement);

        Assert.True(result.HasMetadata);
        Assert.Equal(
            ModelCapabilities.Chat |
            ModelCapabilities.Reasoning |
            ModelCapabilities.Coding |
            ModelCapabilities.Vision |
            ModelCapabilities.ToolCalling |
            ModelCapabilities.Streaming |
            ModelCapabilities.StructuredOutput |
            ModelCapabilities.Embeddings,
            result.Capabilities);
    }

    [Fact]
    public void Architecture_image_input_enables_vision()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "vision-model",
          "architecture": {
            "input_modalities": ["text", "image"]
          }
        }
        """);

        var result = OpenAiModelMetadataParser.Parse(document.RootElement);

        Assert.True(result.HasMetadata);
        Assert.True(result.Capabilities.HasFlag(ModelCapabilities.Chat));
        Assert.True(result.Capabilities.HasFlag(ModelCapabilities.Vision));
    }

    [Fact]
    public void Pricing_metadata_does_not_classify_economics_as_paid()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "priced-model",
          "pricing": {
            "prompt": "0.000001",
            "completion": "0.000002"
          }
        }
        """);

        var result = OpenAiModelMetadataParser.Parse(document.RootElement);

        Assert.False(result.HasMetadata);
        Assert.Equal(ModelPricingClass.Unknown, result.PricingClass);
        Assert.Equal(ModelAllowanceType.Unknown, result.AllowanceType);
    }

    [Fact]
    public void Missing_metadata_allows_provider_classifier_fallback()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "basic-model"
        }
        """);

        var result = OpenAiModelMetadataParser.Parse(document.RootElement);

        Assert.False(result.HasMetadata);
        Assert.Equal(ModelCapabilities.Chat, result.Capabilities);
        Assert.Equal(ModelPricingClass.Unknown, result.PricingClass);
        Assert.Equal(ModelAllowanceType.Unknown, result.AllowanceType);
    }

    [Fact]
    public void Explicit_chat_only_capabilities_are_still_authoritative()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "chat-model",
          "capabilities": ["chat"]
        }
        """);

        var result = OpenAiModelMetadataParser.Parse(document.RootElement);

        Assert.True(result.HasMetadata);
        Assert.Equal(ModelCapabilities.Chat, result.Capabilities);
    }
}
