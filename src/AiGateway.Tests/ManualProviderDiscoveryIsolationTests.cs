using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

/// <summary>
/// Proves that manual provider registration/discovery is independent of the
/// external models.dev reference catalog. The existing provider-create endpoint
/// tests cover persistence and registry refresh; this test covers the discovery
/// adapter using a provider absent from the external fixture.
/// </summary>
public sealed class ManualProviderDiscoveryIsolationTests
{
    private const string ExternalCatalogFixture =
        "Fixtures/ModelsDev/catalog-v1/catalog.json";

    [Fact]
    public async Task Provider_absent_from_external_catalog_can_be_manually_registered_and_discovered()
    {
        using var externalCatalog = JsonDocument.Parse(
            await File.ReadAllBytesAsync(
                Path.Combine(AppContext.BaseDirectory, ExternalCatalogFixture)));

        var externalProviderIds = externalCatalog.RootElement
            .GetProperty("providers")
            .EnumerateObject()
            .Select(provider => provider.Name);

        const string manualProviderId = "manual-only-provider";
        Assert.DoesNotContain(manualProviderId, externalProviderIds);

        // This is the shared mapping path used by the manual Admin endpoint and
        // the JSON seed loader. It does not consult models.dev.
        var provider = ProviderDefinitionMapper.Map(new ProviderDefinition(
            manualProviderId,
            "Manual Only Provider",
            "direct",
            "openai-compatible",
            "https://manual.example/v1",
            "models",
            null,
            null,
            null,
            null,
            "openai-models",
            true,
            ["chat"],
            null,
            true,
            false,
            false));

        var registry = new InMemoryProviderRegistry([provider]);
        var handler = new StubHttpMessageHandler();
        var discovery = new OpenAiCompatibleProviderDiscovery(
            registry,
            new StubHttpClientFactory(handler),
            new StubCredentialStore());

        var result = await discovery.DiscoverAsync(
            manualProviderId,
            CancellationToken.None);

        Assert.Equal(DiscoveryStatus.Success, result.Status);
        var discovered = Assert.Single(result.Items);
        Assert.Equal(manualProviderId, discovered.ProviderId);
        Assert.Equal("manual-model", discovered.ModelId);
        Assert.Equal(new Uri("https://manual.example/v1/models"), handler.RequestUri);
        Assert.Equal("Bearer", handler.Authorization?.Scheme);
        Assert.Equal("test-credential", handler.Authorization?.Parameter);
    }

    private sealed class StubCredentialStore : IProviderCredentialStore
    {
        public Task<string?> GetAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult<string?>("test-credential");
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler)
        : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) =>
            new(handler, disposeHandler: false);
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public AuthenticationHeaderValue? Authorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            Authorization = request.Headers.Authorization;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"data":[{"id":"manual-model"}]}""",
                    Encoding.UTF8,
                    "application/json")
            });
        }
    }
}
