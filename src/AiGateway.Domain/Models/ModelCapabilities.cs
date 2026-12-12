namespace AiGateway.Domain.Models;

[Flags]
public enum ModelCapabilities
{
    None = 0,
    Chat = 1,
    Reasoning = 2,
    Coding = 4,
    Vision = 8,
    ToolCalling = 16,
    Streaming = 32,
    StructuredOutput = 64,
    Embeddings = 128
}
