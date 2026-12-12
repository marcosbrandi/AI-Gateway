using System.Text.Json;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests.Providers;

public sealed class CommandCodeModelMetadataParserTests
{
    [Fact]
    public void Parse_PreservesSupportedEndpoints()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "gpt-5",
          "supported_endpoints": ["chat/completions", "responses"]
        }
        """);

        var metadata = CommandCodeModelMetadataParser.Parse(document.RootElement);

        Assert.True(metadata.HasExecutionProtocolMetadata);
        Assert.True(metadata.SupportedExecutionProtocols.HasFlag(
            ModelExecutionProtocols.OpenAiChatCompletions));
        Assert.True(metadata.SupportedExecutionProtocols.HasFlag(
            ModelExecutionProtocols.OpenAiResponses));
    }

    [Fact]
    public void Parse_RejectsResponsesWhenModelDoesNotAdvertiseIt()
    {
        using var document = JsonDocument.Parse("""
        {
          "id": "claude-sonnet",
          "supported_endpoints": ["messages"]
        }
        """);

        var metadata = CommandCodeModelMetadataParser.Parse(document.RootElement);

        Assert.True(metadata.HasExecutionProtocolMetadata);
        Assert.False(metadata.SupportedExecutionProtocols.HasFlag(
            ModelExecutionProtocols.OpenAiResponses));
        Assert.False(metadata.SupportedExecutionProtocols.HasFlag(
            ModelExecutionProtocols.OpenAiChatCompletions));
    }
}
