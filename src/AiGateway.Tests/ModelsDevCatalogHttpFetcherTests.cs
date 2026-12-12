using System.Net;
using System.Net.Http.Headers;
using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Catalog;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogHttpFetcherTests
{
    private const string CatalogRelativePath = "Fixtures/ModelsDev/catalog-v1/catalog.json";

    private static string CatalogPath => Path.Combine(AppContext.BaseDirectory, CatalogRelativePath);

    [Fact]
    public async Task Fetches_official_combined_catalog_and_emits_parser_compatible_provenance()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        using var handler = new SequenceHandler(CreateSuccessResponse(payload));
        using var client = new HttpClient(handler);
        var fetcher = new ModelsDevCatalogHttpFetcher(client);

        var document = await fetcher.FetchAsync(default);
        var parsed = new ModelsDevCatalogParser().Parse(document.Payload, document.Manifest);

        Assert.Equal(ModelsDevCatalogParser.SourceId, fetcher.SourceId);
        Assert.Equal(0, document.RetryCount);
        Assert.Equal(9, parsed.ProviderModels.Count);
        Assert.Equal(ModelsDevCatalogHttpFetcher.CatalogUrl, handler.RequestUris.Single());
    }

    [Fact]
    public async Task Retries_rate_limit_response_and_records_retry_count()
    {
        var rateLimited = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        rateLimited.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
        var payload = File.ReadAllBytes(CatalogPath);
        using var handler = new SequenceHandler(rateLimited, CreateSuccessResponse(payload));
        using var client = new HttpClient(handler);
        var fetcher = new ModelsDevCatalogHttpFetcher(client);

        var document = await fetcher.FetchAsync(default);

        Assert.Equal(1, document.RetryCount);
        Assert.Equal(2, handler.RequestUris.Count);
        Assert.Equal(9, new ModelsDevCatalogParser().Parse(document.Payload, document.Manifest).ProviderModels.Count);
    }

    [Fact]
    public async Task Retries_request_timeout_response_and_records_retry_count()
    {
        var timedOut = new HttpResponseMessage(HttpStatusCode.RequestTimeout);
        timedOut.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
        var payload = File.ReadAllBytes(CatalogPath);
        using var handler = new SequenceHandler(timedOut, CreateSuccessResponse(payload));
        using var client = new HttpClient(handler);
        var fetcher = new ModelsDevCatalogHttpFetcher(client);

        var document = await fetcher.FetchAsync(default);

        Assert.Equal(1, document.RetryCount);
        Assert.Equal(2, handler.RequestUris.Count);
    }

    [Fact]
    public async Task Does_not_retry_permanent_http_errors()
    {
        using var handler = new SequenceHandler(new HttpResponseMessage(HttpStatusCode.NotFound));
        using var client = new HttpClient(handler);
        var fetcher = new ModelsDevCatalogHttpFetcher(client);

        await Assert.ThrowsAsync<HttpRequestException>(() => fetcher.FetchAsync(default));

        Assert.Single(handler.RequestUris);
    }

    [Fact]
    public async Task Rejects_non_json_content_type_and_declared_oversized_responses()
    {
        var textResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}")
        };
        using (var handler = new SequenceHandler(textResponse))
        using (var client = new HttpClient(handler))
        {
            await Assert.ThrowsAsync<FormatException>(() =>
                new ModelsDevCatalogHttpFetcher(client).FetchAsync(default));
        }

        var oversizedResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent([])
        };
        oversizedResponse.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        oversizedResponse.Content.Headers.ContentLength = ModelsDevCatalogParser.MaximumPayloadBytes + 1;
        using var oversizedHandler = new SequenceHandler(oversizedResponse);
        using var oversizedClient = new HttpClient(oversizedHandler);

        await Assert.ThrowsAsync<FormatException>(() =>
            new ModelsDevCatalogHttpFetcher(oversizedClient).FetchAsync(default));
    }

    private static HttpResponseMessage CreateSuccessResponse(byte[] payload)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(payload)
        };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        return response;
    }

    private sealed class SequenceHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> queue = new(responses);

        public List<string> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri?.AbsoluteUri ?? string.Empty);
            if (queue.Count == 0)
                throw new InvalidOperationException("No queued HTTP response remains.");

            var response = queue.Dequeue();
            response.RequestMessage = request;
            return Task.FromResult(response);
        }
    }
}
