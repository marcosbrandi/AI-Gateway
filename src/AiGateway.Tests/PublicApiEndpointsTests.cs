using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Execution;
using AiGateway.Application.Models;
using AiGateway.Application.Security;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Application.Providers;
using AiGateway.Application.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

public sealed class PublicApiEndpointsTests
{
    [Fact]
    public async Task Models_WithoutAuthentication_ReturnsUnauthorized()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().GetAsync("/v1/models");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Models_WithValidAuthentication_ReturnsOpenAiCompatibleList()
    {
        await using var app = CreateApp();

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        var response = await client.GetAsync("/v1/models");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal("list", document.RootElement.GetProperty("object").GetString());

        var model = Assert.Single(document.RootElement.GetProperty("data").EnumerateArray());
        Assert.Equal("test-model", model.GetProperty("id").GetString());
        Assert.Equal("model", model.GetProperty("object").GetString());
        Assert.Equal("test-provider", model.GetProperty("owned_by").GetString());
    }

    [Fact]
    public async Task Models_ExcludesModelsFromDisabledProviders()
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "test-gateway-key");

        var response = await client.GetAsync("/v1/models");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var models = document.RootElement.GetProperty("data").EnumerateArray().ToArray();
        var model = Assert.Single(models);
        Assert.Equal("test-model", model.GetProperty("id").GetString());
    }

    [Fact]
    public async Task ChatCompletions_AtConfiguredBodyLimit_IsAccepted()
    {
        const int maxRequestBytes = 32;
        await using var app = CreateApp(maxRequestBytes: maxRequestBytes);

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new ByteArrayContent(CreateValidBody(maxRequestBytes));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ChatCompletions_AboveConfiguredBodyLimit_ReturnsPayloadTooLarge()
    {
        const int maxRequestBytes = 32;
        await using var app = CreateApp(maxRequestBytes: maxRequestBytes);

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new ByteArrayContent(CreateValidBody(maxRequestBytes + 1));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task ChatCompletions_WithoutContentLength_StillEnforcesBodyLimit()
    {
        const int maxRequestBytes = 32;
        await using var app = CreateApp(maxRequestBytes: maxRequestBytes);

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new UnknownLengthContent(CreateValidBody(maxRequestBytes + 1));
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/v1/chat/completions")
        {
            Content = content
        };

        Assert.Null(content.Headers.ContentLength);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task ChatCompletions_WithMalformedJson_ReturnsOpenAiCompatibleError()
    {
        await using var app = CreateApp();

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new StringContent(
            "{ invalid",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var error = document.RootElement.GetProperty("error");

        Assert.Equal("invalid_request_error", error.GetProperty("type").GetString());
    }

    [Theory]
    [InlineData("/v1/chat/completions", "[]")]
    [InlineData("/v1/responses", "null")]
    [InlineData("/v1/chat/completions", "\"not-an-object\"")]
    [InlineData("/v1/responses", "123")]
    public async Task ExecutionEndpoints_WithNonObjectJsonRoot_ReturnBadRequest(
        string path,
        string json)
    {
        await using var app = CreateApp();
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "test-gateway-key");

        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(path, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            "request body must be a JSON object",
            document.RootElement.GetProperty("error").GetProperty("message").GetString());
        Assert.Equal(
            "invalid_request_error",
            document.RootElement.GetProperty("error").GetProperty("type").GetString());
    }

    [Fact]
    public async Task ChatCompletions_WithoutModel_ReturnsOpenAiCompatibleError()
    {
        await using var app = CreateApp();

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new StringContent(
            """{"messages":[]}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var error = document.RootElement.GetProperty("error");

        Assert.Equal("invalid_request_error", error.GetProperty("type").GetString());
        Assert.Equal("model is required", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task ChatCompletions_WithValidAuthentication_ProxiesProviderResponse()
    {
        await using var app = CreateApp();

        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Authorization =
            new("Bearer", "test-gateway-key");

        using var content = new StringContent(
            """{"model":"auto","messages":[{"role":"user","content":"hello"}]}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("""{"id":"test-response"}""", await response.Content.ReadAsStringAsync());
        Assert.Equal(
            Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa"),
            app.Services.GetRequiredService<TestExecutionService>().LastUserId);
    }

    [Fact]
    public async Task PublicApi_WhenKeyIsNotValid_ReturnsUnauthorized()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().GetAsync("/v1/models");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static byte[] CreateValidBody(int byteLength)
    {
        const string json = """{"model":"auto"}""";
        var jsonBytes = Encoding.UTF8.GetByteCount(json);

        if (byteLength < jsonBytes)
            throw new ArgumentOutOfRangeException(nameof(byteLength));

        return Encoding.UTF8.GetBytes(
            json + new string(' ', byteLength - jsonBytes));
    }

    private static WebApplication CreateApp(
        string? gatewayKey = "test-gateway-key",
        long maxRequestBytes = 4 * 1024 * 1024)
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        if (gatewayKey is not null)
        {
            builder.Configuration["AI_GATEWAY_API_KEY"] = gatewayKey;
        }

        builder.Configuration["AI_GATEWAY_MAX_REQUEST_BYTES"] =
            maxRequestBytes.ToString(System.Globalization.CultureInfo.InvariantCulture);

        builder.Services.AddSingleton<IModelCatalog, TestModelCatalog>();
        builder.Services.AddSingleton<IProviderRegistry, TestProviderRegistry>();
        builder.Services.AddSingleton<IProviderCredentialStore, TestProviderCredentialStore>();
        builder.Services.AddSingleton<TestExecutionService>();
        builder.Services.AddSingleton<IAutoExecutionService>(sp => sp.GetRequiredService<TestExecutionService>());
        builder.Services.AddSingleton<IRoutingEligibilityService, TestRoutingEligibilityService>();
        builder.Services.AddSingleton<IGatewayApiKeyValidator>(
            new TestGatewayApiKeyValidator(gatewayKey));

        var app = builder.Build();
        app.MapPublicApi();
        app.Start();

        return app;
    }

    private sealed class UnknownLengthContent : HttpContent
    {
        private readonly byte[] _content;

        public UnknownLengthContent(byte[] content)
        {
            _content = content;
            Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        protected override Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context) =>
            stream.WriteAsync(_content, 0, _content.Length);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    private sealed class TestGatewayApiKeyValidator(string? validKey) : IGatewayApiKeyValidator
    {
        public Task<Guid?> ValidateAsync(
            string presentedKey,
            CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(
                validKey is not null &&
                string.Equals(presentedKey, validKey, StringComparison.Ordinal)
                    ? Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa")
                    : null);
    }

    private sealed class TestRoutingEligibilityService : IRoutingEligibilityService
    {
        public Guid? LastUserId { get; private set; }

        public Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
            RoutingRequirements requirements,
            CancellationToken cancellationToken)
        {
            LastUserId = requirements.UserId;
            var provider = new Provider(
                "test-provider",
                "Test Provider",
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://example.test"));
            provider.Enable();
            var model = new DiscoveredModel(
                "test-provider",
                "test-model",
                vendorId: "test-provider");
            model.MarkAvailable();

            var secondProvider = new Provider(
                "second-test-provider",
                "Second Test Provider",
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://second.example.test"));
            secondProvider.Enable();
            var samePublicModelId = new DiscoveredModel(
                "second-test-provider",
                "test-model",
                vendorId: "second-test-provider");
            samePublicModelId.MarkAvailable();

            IReadOnlyCollection<RoutingCandidateEvaluation> evaluations =
            [
                new(new RoutingCandidate(model, provider), RoutingEligibilityStatus.Eligible),
                new(new RoutingCandidate(samePublicModelId, secondProvider), RoutingEligibilityStatus.Eligible)
            ];
            return Task.FromResult(evaluations);
        }
    }

    private sealed class TestModelCatalog : IModelCatalog
    {
        public Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(
            CancellationToken cancellationToken)
        {
            IReadOnlyCollection<DiscoveredModel> models =
            new[]
            {
                new DiscoveredModel(
                    "test-provider",
                    "test-model",
                    vendorId: "test-provider"),
                new DiscoveredModel(
                    "disabled-provider",
                    "disabled-model",
                    vendorId: "disabled-provider"),
                new DiscoveredModel(
                    "missing-key-provider",
                    "missing-key-model",
                    vendorId: "missing-key-provider")
            };

            return Task.FromResult(models);
        }
    }

    private sealed class TestProviderRegistry : IProviderRegistry
    {
        private readonly IReadOnlyDictionary<string, Provider> _providers = new Dictionary<string, Provider>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["test-provider"] = CreateProvider("test-provider", enabled: true),
            ["disabled-provider"] = CreateProvider("disabled-provider", enabled: false),
            ["missing-key-provider"] = CreateProvider("missing-key-provider", enabled: true)
        };

        public IReadOnlyCollection<Provider> GetAll() => _providers.Values.ToArray();
        public Provider? Get(string providerId) => _providers.GetValueOrDefault(providerId);

        private static Provider CreateProvider(string id, bool enabled)
        {
            var provider = new Provider(
                id,
                id,
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://example.test"));
            if (enabled)
                provider.Enable();
            return provider;
        }
    }

    private sealed class TestProviderCredentialStore : IProviderCredentialStore
    {
        public Task<string?> GetAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(providerId == "test-provider" ? "configured-test-key" : null);
    }

    private sealed class TestExecutionService : IAutoExecutionService
    {
        public Guid? LastUserId { get; private set; }

        public Task<ProviderExecutionResult> ExecuteAsync(
            AiGateway.Application.Routing.AutoRoutingRequest request,
            ProviderExecutionRequest executionRequest,
            CancellationToken cancellationToken)
        {
            LastUserId = request.UserId;
            var content = new MemoryStream(
                Encoding.UTF8.GetBytes("""{"id":"test-response"}"""));

            return Task.FromResult(
                new ProviderExecutionResult(
                    StatusCodes.Status200OK,
                    "application/json",
                    content,
                    new Dictionary<string, IEnumerable<string>>()));
        }
    }
}
