using System.Net;
using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

public sealed class AntseedOfferDiscoveryTests
{
    [Fact]
    public async Task Transport_failure_does_not_expose_exception_details()
    {
        const string sensitiveMarker = "provider-secret-marker";
        var discovery = CreateDiscovery(
            new StubHttpClientFactory(new StubHttpMessageHandler(
                exceptionToThrow: new HttpRequestException($"Authorization: Bearer {sensitiveMarker}"))));

        var result = await discovery.DiscoverAsync("antseed", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Equal("Offer discovery request failed due to a transport error.", result.Error);
        Assert.DoesNotContain(sensitiveMarker, result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Invalid_json_does_not_expose_parser_details()
    {
        var discovery = CreateDiscovery(
            new StubHttpClientFactory(new StubHttpMessageHandler(responseBody: "{")));

        var result = await discovery.DiscoverAsync("antseed", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Equal("Offer discovery returned invalid JSON.", result.Error);
    }

    [Fact]
    public async Task Invalid_response_shape_is_failed_not_a_valid_empty_catalog()
    {
        var discovery = CreateDiscovery(
            new StubHttpClientFactory(new StubHttpMessageHandler(responseBody: """{"models": []}""")));

        var result = await discovery.DiscoverAsync("antseed", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Empty(result.Items);
        Assert.Equal(
            "Offer discovery response does not contain a valid data array.",
            result.Error);
    }

    [Fact]
    public async Task Valid_empty_data_array_is_reported_as_empty_catalog()
    {
        var discovery = CreateDiscovery(
            new StubHttpClientFactory(new StubHttpMessageHandler(responseBody: """{"data": []}""")));

        var result = await discovery.DiscoverAsync("antseed", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Empty, result.Status);
        Assert.Empty(result.Items);
    }

    private static AntseedOfferDiscovery CreateDiscovery(IHttpClientFactory httpClientFactory)
    {
        var provider = new Provider(
            "antseed",
            "Antseed",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));
        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        return new AntseedOfferDiscovery(
            new StubProviderRegistry(provider),
            httpClientFactory);
    }

    private sealed class StubProviderRegistry(Provider provider) : IProviderRegistry
    {
        public IReadOnlyCollection<Provider> GetAll() => [provider];

        public Provider? Get(string providerId) =>
            string.Equals(provider.Id, providerId, StringComparison.OrdinalIgnoreCase)
                ? provider
                : null;
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler);
    }

    private sealed class StubHttpMessageHandler(
        string? responseBody = null,
        Exception? exceptionToThrow = null) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (exceptionToThrow is not null)
                throw exceptionToThrow;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody ?? "{}")
            });
        }
    }
}
