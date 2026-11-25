namespace AiGateway.Application.Execution;

public sealed class ProviderExecutionResult : IAsyncDisposable
{
    private readonly HttpResponseMessage? _response;
    private int _disposed;

    public ProviderExecutionResult(
        int statusCode,
        string? contentType,
        Stream content,
        IReadOnlyDictionary<string, IEnumerable<string>> headers)
        : this(statusCode, contentType, content, headers, response: null)
    {
    }

    public ProviderExecutionResult(
        int statusCode,
        string? contentType,
        Stream content,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        HttpResponseMessage? response)
    {
        StatusCode = statusCode;
        ContentType = contentType;
        Content = content;
        Headers = headers;
        _response = response;
    }

    public int StatusCode { get; }
    public string? ContentType { get; }
    public Stream Content { get; }
    public IReadOnlyDictionary<string, IEnumerable<string>> Headers { get; }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        if (_response is not null)
        {
            _response.Dispose();
            return;
        }

        await Content.DisposeAsync();
    }
}
