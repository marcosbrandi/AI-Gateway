using System.Net;
using System.Text;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Execution;
using AiGateway.Application.Models;
using AiGateway.Application.Security;
using AiGateway.Domain.Models;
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
    }

    [Fact]
    public async Task PublicApi_WhenKeyIsNotValid_ReturnsUnauthorized()
    {
        await using var app = CreateApp();

        var response = await app.GetTestClient().GetAsync("/v1/models");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static WebApplication CreateApp(string? gatewayKey = "test-gateway-key")
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        if (gatewayKey is not null)
        {
            builder.Configuration["AI_GATEWAY_API_KEY"] = gatewayKey;
        }

        builder.Configuration["AI_GATEWAY_MAX_REQUEST_BYTES"] = "4194304";

        builder.Services.AddSingleton<IModelCatalog, TestModelCatalog>();
        builder.Services.AddSingleton<IAutoExecutionService, TestExecutionService>();
        builder.Services.AddSingleton<IGatewayApiKeyValidator>(
            new TestGatewayApiKeyValidator(gatewayKey));

        var app = builder.Build();
        app.MapPublicApi();
        app.Start();

        return app;
    }

    private sealed class TestGatewayApiKeyValidator(string? validKey) : IGatewayApiKeyValidator
    {
        public Task<bool> ValidateAsync(
            string presentedKey,
            CancellationToken cancellationToken) =>
            Task.FromResult(
                validKey is not null &&
                string.Equals(presentedKey, validKey, StringComparison.Ordinal));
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
                    vendorId: "test-provider")
            };

            return Task.FromResult(models);
        }
    }

    private sealed class TestExecutionService : IAutoExecutionService
    {
        public Task<ProviderExecutionResult> ExecuteAsync(
            AiGateway.Application.Routing.AutoRoutingRequest request,
            ProviderExecutionRequest executionRequest,
            CancellationToken cancellationToken)
        {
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
