using System.Net;
using System.Net.Http;
using System.Text;
using AiGateway.Application.Execution;
using AiGateway.Application.Health;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Application.Routing;
using AiGateway.Domain.Health;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Quota;
using AiGateway.Infrastructure.Execution;
using AiGateway.Infrastructure.Providers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AiGateway.Tests;

public sealed class OpenAiCompatibleProviderExecutorTests
{
    private static readonly Guid TestUserId = Guid.NewGuid();
    [Fact]
    public async Task ResponsesProtocol_UsesConfiguredResponsesEndpoint()
    {
        var provider = CreateProvider();
        provider.ConfigureEndpoints("models", "chat/completions", "responses");

        var handler = new CapturingHandler();
        var factory = new StubHttpClientFactory(handler);
        var quotaObserver = new StubQuotaResponseObserver();
        var executor = CreateExecutor(provider, handler, quotaObserver);

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","input":"hello"}"""),
                Protocol: ExecutionProtocol.OpenAiResponses, UserId: TestUserId),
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
        Assert.Equal(provider.Id, quotaObserver.ProviderId);
        Assert.Equal("test-model", quotaObserver.ModelId);
        Assert.Equal(TestUserId, quotaObserver.UserId);
    }

    [Fact]
    public async Task UnauthorizedProviderResponse_marks_only_the_request_users_key_invalid()
    {
        var provider = CreateProvider();
        var credentialStore = new StubCredentialStore();
        var handler = new CapturingHandler(responseStatusCode: HttpStatusCode.Unauthorized);
        var executor = CreateExecutor(
            provider, handler, new StubQuotaResponseObserver(), credentialStore: credentialStore);

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""),
                UserId: TestUserId),
            CancellationToken.None);

        Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        Assert.Equal(TestUserId, credentialStore.LastInvalidUserId);
        Assert.Equal("Provider rejected the API key (HTTP 401).", credentialStore.LastInvalidMessage);
    }

    [Fact]
    public async Task RateLimitedResponse_DoesNotMarkSharedProviderHealthUnhealthy()
    {
        var provider = CreateProvider();
        var healthTracker = new StubHealthTracker();
        var quotaObserver = new StubQuotaResponseObserver();
        var handler = new CapturingHandler(responseStatusCode: HttpStatusCode.TooManyRequests);
        var executor = CreateExecutor(provider, handler, quotaObserver, healthTracker);

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""),
                UserId: TestUserId),
            CancellationToken.None);

        Assert.Equal((int)HttpStatusCode.TooManyRequests, result.StatusCode);
        Assert.True(quotaObserver.Observed);
        Assert.Equal(TestUserId, quotaObserver.UserId);
        Assert.Null(healthTracker.LastError);
    }

    [Fact]
    public async Task ProviderResponse_RecordsQuotaHeaders()
    {
        var provider = CreateProvider();
        var quotaObserver = new StubQuotaResponseObserver();
        var handler = new CapturingHandler(response =>
        {
            response.Headers.TryAddWithoutValidation("x-ratelimit-limit-requests", "100");
            response.Headers.TryAddWithoutValidation("x-ratelimit-remaining-requests", "42");
            response.Headers.TryAddWithoutValidation("x-ratelimit-reset-requests", "60");
        });

        var executor = CreateExecutor(provider, handler, quotaObserver);

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""), UserId: TestUserId),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.True(quotaObserver.Observed);
        Assert.Equal(HttpStatusCode.OK, quotaObserver.StatusCode);
    }

    [Fact]
    public async Task ProviderResponse_QuotaObservationFailure_DoesNotBreakRequestOrLogExceptionDetails()
    {
        const string secret = "quota-observer-secret";
        var provider = CreateProvider();
        var handler = new CapturingHandler();
        var quotaObserver = new StubQuotaResponseObserver
        {
            Exception = new InvalidOperationException($"Authorization: Bearer {secret}")
        };
        var logger = new CapturingLogger<OpenAiCompatibleProviderExecutor>();
        var executor = CreateExecutor(
            provider,
            handler,
            quotaObserver,
            logger: logger);

        await using var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""), UserId: TestUserId),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.True(quotaObserver.Observed);
        Assert.NotEmpty(logger.Messages);
        Assert.All(logger.Messages, message => Assert.DoesNotContain(secret, message));
        Assert.DoesNotContain(secret, string.Join(Environment.NewLine, logger.Messages));
    }

    [Fact]
    public async Task TransportFailure_DoesNotExposeExceptionDetailsInHealthStateOrThrownMessage()
    {
        const string secret = "super-secret-provider-key";
        var provider = CreateProvider();
        var handler = new CapturingHandler(
            exceptionToThrow: new HttpRequestException($"Authorization: Bearer {secret}"));
        var healthTracker = new StubHealthTracker();
        var executor = CreateExecutor(
            provider,
            handler,
            new StubQuotaResponseObserver(),
            healthTracker);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            executor.ExecuteAsync(
                new RouteDecision("auto", provider.Id, "test-model", "auto", false),
                new ProviderExecutionRequest(
                    Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""), UserId: TestUserId),
                CancellationToken.None));

        const string safeMessage = "Provider request failed due to a transport error.";
        Assert.Equal(safeMessage, exception.Message);
        Assert.Equal(safeMessage, healthTracker.LastError);
        Assert.DoesNotContain(secret, exception.Message);
        Assert.DoesNotContain(secret, healthTracker.LastError);
    }

    [Fact]
    public async Task ProviderResponse_DisposesHttpResponseWhenResultIsDisposed()
    {
        var provider = CreateProvider();
        var handler = new CapturingHandler();
        var executor = CreateExecutor(provider, handler, new StubQuotaResponseObserver());

        var result = await executor.ExecuteAsync(
            new RouteDecision("auto", provider.Id, "test-model", "auto", false),
            new ProviderExecutionRequest(
                Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""), UserId: TestUserId),
            CancellationToken.None);

        var content = Assert.IsType<TrackingContent>(handler.Response!.Content);
        Assert.False(content.IsDisposed);

        await result.DisposeAsync();

        Assert.True(content.IsDisposed);
        await result.DisposeAsync();
        Assert.True(content.IsDisposed);
    }

    [Fact]
    public async Task QuotaObserverCancellation_DisposesHttpResponseBeforeRethrowing()
    {
        var provider = CreateProvider();
        var handler = new CapturingHandler();
        using var cancellation = new CancellationTokenSource();
        var quotaObserver = new StubQuotaResponseObserver
        {
            Exception = new OperationCanceledException(cancellation.Token),
            BeforeThrow = cancellation.Cancel
        };
        var executor = CreateExecutor(provider, handler, quotaObserver);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            executor.ExecuteAsync(
                new RouteDecision("auto", provider.Id, "test-model", "auto", false),
                new ProviderExecutionRequest(
                    Encoding.UTF8.GetBytes("""{"model":"auto","messages":[]}"""), UserId: TestUserId),
                cancellation.Token));

        Assert.True(Assert.IsType<TrackingContent>(handler.Response!.Content).IsDisposed);
    }

    [Fact]
    public async Task ResponsesProtocol_WithoutEndpoint_IsRejected()
    {
        var provider = CreateProvider();
        provider.ConfigureEndpoints("models", "chat/completions", null);

        var executor = CreateExecutor(provider, new CapturingHandler(), new StubQuotaResponseObserver());

        await Assert.ThrowsAsync<NotSupportedException>(() =>
            executor.ExecuteAsync(
                new RouteDecision("auto", provider.Id, "test-model", "auto", false),
                new ProviderExecutionRequest(
                    Encoding.UTF8.GetBytes("""{"model":"auto","input":"hello"}"""),
                    Protocol: ExecutionProtocol.OpenAiResponses, UserId: TestUserId),
                CancellationToken.None));
    }

    private static OpenAiCompatibleProviderExecutor CreateExecutor(
        Provider provider,
        HttpMessageHandler handler,
        StubQuotaResponseObserver quotaObserver,
        StubHealthTracker? healthTracker = null,
        ILogger<OpenAiCompatibleProviderExecutor>? logger = null,
        StubCredentialStore? credentialStore = null) =>
        new(
            new InMemoryProviderRegistry([provider]),
            credentialStore ?? new StubCredentialStore(),
            new StubHttpClientFactory(handler),
            healthTracker ?? new StubHealthTracker(),
            quotaObserver,
            logger ?? NullLogger<OpenAiCompatibleProviderExecutor>.Instance);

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

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        void ILogger.Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));
            if (exception is not null)
                Messages.Add(exception.ToString());
        }
    }

    private sealed class StubCredentialStore : IProviderCredentialStore
    {
        public Guid? LastInvalidUserId { get; private set; }
        public string? LastInvalidMessage { get; private set; }

        public Task<string?> GetAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult<string?>("test-key");

        public Task<string?> GetAsync(
            string providerId,
            Guid userId,
            CancellationToken cancellationToken) =>
            Task.FromResult<string?>("test-key");

        public Task MarkValidAsync(string providerId, Guid userId, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task MarkInvalidAsync(
            string providerId,
            Guid userId,
            string safeMessage,
            CancellationToken cancellationToken)
        {
            LastInvalidUserId = userId;
            LastInvalidMessage = safeMessage;
            return Task.CompletedTask;
        }
    }

    private sealed class StubHealthTracker : IProviderHealthTracker
    {
        public string? LastError { get; private set; }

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
            CancellationToken cancellationToken)
        {
            LastError = error;
            return Task.CompletedTask;
        }

        public Task<bool> IsEligibleAsync(
            string providerId,
            CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }

    private sealed class StubQuotaResponseObserver : IQuotaResponseObserver
    {
        public bool Observed { get; private set; }
        public string? ProviderId { get; private set; }
        public string? ModelId { get; private set; }
        public Guid? UserId { get; private set; }
        public HttpStatusCode StatusCode { get; private set; }
        public Exception? Exception { get; init; }
        public Action? BeforeThrow { get; init; }

        public Task ObserveAsync(
            string providerId,
            string? modelId,
            Guid userId,
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            Observed = true;
            ProviderId = providerId;
            ModelId = modelId;
            UserId = userId;
            StatusCode = response.StatusCode;

            if (Exception is not null)
            {
                BeforeThrow?.Invoke();
                throw Exception;
            }

            return Task.CompletedTask;
        }
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler);
    }

    private sealed class TrackingContent(byte[] content) : ByteArrayContent(content)
    {
        public bool IsDisposed { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                IsDisposed = true;

            base.Dispose(disposing);
        }
    }

    private sealed class CapturingHandler(
        Action<HttpResponseMessage>? configureResponse = null,
        Exception? exceptionToThrow = null,
        HttpStatusCode responseStatusCode = HttpStatusCode.OK) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public string Body { get; private set; } = string.Empty;
        public HttpResponseMessage? Response { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (exceptionToThrow is not null)
                throw exceptionToThrow;

            RequestUri = request.RequestUri;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);

            var response = new HttpResponseMessage(responseStatusCode)
            {
                Content = new TrackingContent(Encoding.UTF8.GetBytes("""{"id":"response-1"}"""))
            };
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            configureResponse?.Invoke(response);
            Response = response;
            return response;
        }
    }
}
