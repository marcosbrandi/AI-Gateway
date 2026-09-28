using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

public sealed class OpenCodeZenModelMetadataParserTests
{
    [Fact]
    public void BigPickle_is_free_coding_chat_model()
    {
        var result = OpenCodeZenModelMetadataParser.Parse("big-pickle");

        Assert.True(result.HasMetadata);
        Assert.Equal(ModelPricingClass.Free, result.PricingClass);
        Assert.Equal(ModelAllowanceType.Promotional, result.AllowanceType);
        Assert.True(result.Capabilities.HasFlag(ModelCapabilities.Chat));
        Assert.True(result.Capabilities.HasFlag(ModelCapabilities.Coding));
        Assert.True(result.Capabilities.HasFlag(ModelCapabilities.ToolCalling));
    }

    [Fact]
    public void Non_chat_free_model_is_not_auto_classified()
    {
        var result = OpenCodeZenModelMetadataParser.Parse("jev-1.13-free");

        Assert.False(result.HasMetadata);
        Assert.Equal(ModelPricingClass.Unknown, result.PricingClass);
        Assert.Equal(ModelAllowanceType.Unknown, result.AllowanceType);
    }

    [Fact]
    public void Unknown_model_is_not_assumed_to_be_free_or_coding()
    {
        var result = OpenCodeZenModelMetadataParser.Parse("new-model-free");

        Assert.False(result.HasMetadata);
        Assert.Equal(ModelPricingClass.Unknown, result.PricingClass);
        Assert.Equal(ModelCapabilities.Chat, result.Capabilities);
    }
}
