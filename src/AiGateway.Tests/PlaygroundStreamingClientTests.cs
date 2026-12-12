using System.Net;
using System.Text;
using System.Text.Json;
using AiGateway.Admin.Services;

namespace AiGateway.Tests;

public sealed class PlaygroundStreamingClientTests
{
    [Fact]
    public async Task StreamPlaygroundAsync_EmitsContentDeltasAndSendsStreamRequest()
    {
        const string eventStream = """
            data: {"choices":[
            data: {"delta":{"role":"assistant"}}]}

            data: {"choices":[{"delta":{"content":"Hello"}}]}

            data: {"choices":[{"delta":{"content":" world"}}]}

            data: {"choices":[],"usage":{"total_tokens":12}}

            data: [DONE]

            """;
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(eventStream, Encoding.UTF8, "text/event-stream")
        });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://gateway.test/")
        };
        var client = new AiGatewayAdminClient(httpClient);
        var received = new StringBuilder();

        await client.StreamPlaygroundAsync(
            "provider/model",
            [new PlaygroundChatMessage("user", "Hello?")],
            delta =>
            {
                received.Append(delta);
                return Task.CompletedTask;
            });

        Assert.Equal("Hello world", received.ToString());
        Assert.NotNull(handler.Request);
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("/account/playground/chat/completions", handler.Request.RequestUri!.AbsolutePath);

        using var requestBody = JsonDocument.Parse(handler.RequestBody!);
        Assert.True(requestBody.RootElement.GetProperty("stream").GetBoolean());
        Assert.Equal("provider/model", requestBody.RootElement.GetProperty("model").GetString());
        Assert.Equal(
            "Hello?",
            requestBody.RootElement.GetProperty("messages")[0].GetProperty("content").GetString());
    }

    [Fact]
    public async Task StreamPlaygroundAsync_ThrowsWhenProviderSendsErrorEvent()
    {
        const string eventStream = """
            data: {"error":{"message":"Provider stream failed"}}

            """;
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(eventStream, Encoding.UTF8, "text/event-stream")
        });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://gateway.test/")
        };
        var client = new AiGatewayAdminClient(httpClient);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.StreamPlaygroundAsync(
                "provider/model",
                [new PlaygroundChatMessage("user", "Hello?")],
                _ => Task.CompletedTask));

        Assert.Equal("Provider stream failed", exception.Message);
    }

    [Fact]
    public async Task StreamPlaygroundAsync_RejectsNonEventStreamResponse()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"error":"not a stream"}""", Encoding.UTF8, "application/json")
        });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://gateway.test/")
        };
        var client = new AiGatewayAdminClient(httpClient);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.StreamPlaygroundAsync(
                "provider/model",
                [new PlaygroundChatMessage("user", "Hello?")],
                _ => Task.CompletedTask));

        Assert.Contains("expected a server-sent event stream", exception.Message);
    }

    private sealed class RecordingHandler(
        Func<HttpRequestMessage, HttpResponseMessage> createResponse) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return createResponse(request);
        }
    }
}
