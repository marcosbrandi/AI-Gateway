namespace AiGateway.Application.Execution;

public sealed record ProviderExecutionRequest(
    ReadOnlyMemory<byte> Body,
    string ContentType = "application/json",
    ExecutionProtocol Protocol = ExecutionProtocol.OpenAiChatCompletions,
    Guid? UserId = null);
