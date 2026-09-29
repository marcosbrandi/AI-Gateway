using System.Net;
using System.Net.Http;
using System.Text;
using AiGateway.Application.Execution;
using AiGateway.Application.Health;
using AiGateway.Application.Providers;
using AiGateway.Application.Routing;
using AiGateway.Domain.Health;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Execution;
using AiGateway.Infrastructure.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class OpenAiCompatibleProviderExecutorTests
{
    [Fact]
    public async Task ResponsesProtocol_UsesConfiguredResponsesEndpoint()
    {
        var provider = CreateProvider();
        provider.ConfigureEndpoints("models", "chat/completions", "responses");

        var handler = new CapturingHandler();
        var factory = new StubHttpClientFactory(handler);
        var executor = new OpenAiCompatibleProviderExecutor(
            new InMemoryProviderRegistry([provider]),
            new StubCredentialStore(),
            factory,
            new StubHealthTracker());

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","input":"hello"}"""),
                Protocol: ExecutionProtocol.OpenAiResponses),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(
            "https://example.test/responses",
            handler.RequestUri!.ToString());
        Assert.Contains(
            """"model":"test-model"""",
            handler.Body,
            StringComparison.Ordinal);
        Assert.Contains(
            """"input":"hello"""",
            handler.Body,
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task ResponsesProtocol_WithoutEndpoint_IsRejected()
    {
        var provider = CreateProvider();
        provider.ConfigureEndpoints("models", "chat/completions", null);

        var executor = new OpenAiCompatibleProviderExecutor(
            new InMemoryProviderRegistry([provider]),
            new StubCredentialStore(),
            new StubHttpClientFactory(new CapturingHandler()),
            new StubHealthTracker());

        await Assert.ThrowsAsync<NotSupportedException>(() =>
            executor.ExecuteAsync(
                new RouteDecision("auto", provider.Id, "test-model", "auto", false),
                new ProviderExecutionRequest(
                    Encoding.UTF8.GetBytes("""{"model":"auto","input":"hello"}"""),
                    Protocol: ExecutionProtocol.OpenAiResponses),
                CancellationToken.None));
    }

    private static Provider CreateProvider()
    {
        var provider = new Provider(
            "test-provider",
            "Test Provider",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        provider.ConfigureInitialPolicy(true, true, false);
        return provider;
    }

    private sealed class StubCredentialStore : IProviderCredentialStore
    {
        public Task<string?> GetAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult<string?>("test-key");
    }

    private sealed class StubHealthTracker : IProviderHealthTracker
    {
        public Task<ProviderHealth> GetAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderHealth(providerId));

        public Task<IReadOnlyCollection<ProviderHealth>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<ProviderHealth>>(
                Array.Empty<ProviderHealth>());

        public Task RecordSuccessAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task RecordFailureAsync(
            string providerId,
            string error,
            CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<bool> IsEligibleAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler)
        : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler);
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public string Body { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":"response-1"}""", Encoding.UTF8, "application/json")
            };
        }
    }
}
