using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

public sealed class OpenAiCompatibleOfferDiscoveryTests
{
    [Fact]
    public async Task Discovers_free_and_paid_offers_from_models_pricing_metadata()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", "chat/completions", null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("""
            {
              "data": [
                {
                  "id": "free-model",
                  "pricing": {
                    "prompt": "0",
                    "completion": "0",
                    "input_cache_read": "0"
                  }
                },
                {
                  "id": "paid-model",
                  "pricing": {
                    "prompt": "0.000001",
                    "completion": "0.000002",
                    "input_cache_read": "0.0000005"
                  }
                },
                {
                  "id": "unknown-model"
                }
              ]
            }
            """),
            new TestCredentialStore("test-key"));

        Assert.True(discovery.CanDiscover("test-provider"));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Success, result.Status);
        var offers = result.Items;

        Assert.Equal(3, offers.Count);

        var free = Assert.Single(offers, offer => offer.ModelId == "free-model");
        Assert.Equal(ModelPricingClass.Free, free.PricingClass);
        Assert.Equal(ModelAllowanceType.Unknown, free.AllowanceType);
        Assert.Equal(0m, free.InputPrice);
        Assert.Equal(0m, free.OutputPrice);
        Assert.Equal(0m, free.CachedInputPrice);
        Assert.Equal("token", free.PriceUnit);
        Assert.True(free.IsFree);

        var paid = Assert.Single(offers, offer => offer.ModelId == "paid-model");
        Assert.Equal(ModelPricingClass.Paid, paid.PricingClass);
        Assert.Equal(0.000001m, paid.InputPrice);
        Assert.Equal(0.000002m, paid.OutputPrice);
        Assert.Equal(0.0000005m, paid.CachedInputPrice);
        Assert.Equal("token", paid.PriceUnit);
        Assert.False(paid.IsFree);

        var unknown = Assert.Single(offers, offer => offer.ModelId == "unknown-model");
        Assert.Equal(ModelPricingClass.Unknown, unknown.PricingClass);
        Assert.Equal(ModelAllowanceType.Unknown, unknown.AllowanceType);
        Assert.Null(unknown.InputPrice);
        Assert.Null(unknown.OutputPrice);
        Assert.Null(unknown.CachedInputPrice);
        Assert.False(unknown.IsFree);
    }

    [Fact]
    public async Task Returns_skipped_when_provider_has_no_credential()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("""{"data": []}"""),
            new TestCredentialStore(null));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Skipped, result.Status);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Returns_empty_when_provider_validly_returns_no_models()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("""{"data": []}"""),
            new TestCredentialStore("test-key"));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Empty, result.Status);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Returns_failed_when_provider_response_has_invalid_shape()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("""{"models": []}"""),
            new TestCredentialStore("test-key"));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Empty(result.Items);
        Assert.Contains("data array", result.Error);
    }

    [Fact]
    public async Task Transport_failure_does_not_expose_exception_details()
    {
        const string sensitiveMarker = "provider-secret-marker";
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("{}", new HttpRequestException($"Authorization: Bearer {sensitiveMarker}")),
            new TestCredentialStore("test-key"));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Equal("Offer discovery request failed due to a transport error.", result.Error);
        Assert.DoesNotContain(sensitiveMarker, result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Invalid_json_does_not_expose_parser_details()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://provider.test/v1/"));

        provider.ConfigureEndpoints("models", null, null);
        provider.ConfigureInitialPolicy(enabled: true, autoCandidate: false, allowPaidFallback: false);

        var discovery = new OpenAiCompatibleOfferDiscovery(
            new TestProviderRegistry(provider),
            new TestHttpClientFactory("{"),
            new TestCredentialStore("test-key"));

        var result = await discovery.DiscoverAsync("test-provider", CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Failed, result.Status);
        Assert.Equal("Offer discovery returned invalid JSON.", result.Error);
    }

    private sealed class TestProviderRegistry(params Provider[] providers) : IProviderRegistry
    {
        private readonly IReadOnlyCollection<Provider> _providers = providers;

        public IReadOnlyCollection<Provider> GetAll() => _providers;

        public Provider? Get(string providerId) =>
            _providers.FirstOrDefault(provider =>
                string.Equals(provider.Id, providerId, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class TestCredentialStore(string? credential) : IProviderCredentialStore
    {
        public Task<string?> GetAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult(credential);
    }

    private sealed class TestHttpClientFactory(
        string responseBody,
        Exception? exceptionToThrow = null) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            var handler = new StubHttpMessageHandler(responseBody, exceptionToThrow);
            return new HttpClient(handler)
            {
                BaseAddress = new Uri("https://provider.test/")
            };
        }
    }

    private sealed class StubHttpMessageHandler(
        string responseBody,
        Exception? exceptionToThrow) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (exceptionToThrow is not null)
                throw exceptionToThrow;

            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(
                "Bearer",
                request.Headers.Authorization?.Scheme);
            Assert.Equal(
                "test-key",
                request.Headers.Authorization?.Parameter);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody)
            });
        }
    }
}
