namespace AiGateway.Application.Execution;

public sealed class ProviderExecutionResult : IAsyncDisposable
{
    public ProviderExecutionResult(
        int statusCode,
        string? contentType,
        Stream content,
        IReadOnlyDictionary<string, IEnumerable<string>> headers)
    {
        StatusCode = statusCode;
        ContentType = contentType;
        Content = content;
        Headers = headers;
    }

    public int StatusCode { get; }
    public string? ContentType { get; }
    public Stream Content { get; }
    public IReadOnlyDictionary<string, IEnumerable<string>> Headers { get; }

    public ValueTask DisposeAsync() => Content.DisposeAsync();
}
