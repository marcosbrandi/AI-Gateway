using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class PlaygroundEndpointsTests
{
    private static readonly Guid TestUserId =
        Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa");

    [Fact]
    public async Task Models_WithoutAuthentication_ReturnsUnauthorized()
    {
        await using var app = await CreateApp();

        var response = await app.GetTestClient().GetAsync("/account/playground/models");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Models_WithAuthentication_EvaluatesForCurrentUser()
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);

        var response = await client.GetAsync("/account/playground/models");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            TestUserId,
            app.Services.GetRequiredService<TestRoutingEligibilityService>()
                .LastRequirements?.UserId);
    }

    [Fact]
    public async Task ChatCompletions_WithoutAuthentication_ReturnsUnauthorized()
    {
        await using var app = await CreateApp();

        using var content = new StringContent(
            ValidRequest,
            Encoding.UTF8,
            "application/json");

        var response = await app.GetTestClient().PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("{ invalid")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("""{"model":"" ,"messages":[]}""")]
    [InlineData("""{"model":42,"messages":[{"role":"user","content":"hello"}]}""")]
    [InlineData("""{"model":null,"messages":[{"role":"user","content":"hello"}]}""")]
    [InlineData("""{"model":"test-model"}""")]
    [InlineData("""{"model":"test-model","messages":"hello"}""")]
    [InlineData("""{"model":"test-model","messages":[]}""")]
    [InlineData("""{"model":"test-model","messages":[null]}""")]
    [InlineData("""{"model":"test-model","messages":[{"content":"hello"}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"tool","content":"hello"}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user"}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":""}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":"   "}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":42}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":null}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":"hello"}],"stream":"false"}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":"hello"}],"stream":null}""")]
    public async Task ChatCompletions_WithInvalidRequest_ReturnsBadRequest(string json)
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            0,
            app.Services.GetRequiredService<TestExecutionService>().ExecutionCount);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            "invalid_request_error",
            document.RootElement.GetProperty("error").GetProperty("type").GetString());
    }

    [Theory]
    [InlineData("system")]
    [InlineData("developer")]
    [InlineData("user")]
    [InlineData("assistant")]
    public async Task ChatCompletions_AcceptsSupportedMessageRoles(string role)
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            $$"""{"model":"test-model","messages":[{"role":"{{role}}","content":"hello"}]}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":"hello"}]}""")]
    [InlineData("""{"model":"test-model","messages":[{"role":"user","content":"hello"}],"stream":false}""")]
    public async Task ChatCompletions_AcceptsStreamingDisabledOrOmitted(string json)
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ChatCompletions_WithStreamingEnabled_ProxiesServerSentEvents()
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            """{"model":"test-model","messages":[{"role":"user","content":"hello"}],"stream":true}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/event-stream", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("test-request-123", response.Headers.GetValues("X-Request-Id").Single());
        Assert.False(response.Headers.Contains("X-Hop-By-Hop"));
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.StartsWith("data: {\"choices\":[", responseBody);
        Assert.Contains("\"content\":\"Hello\"", responseBody);
        Assert.Contains("data: [DONE]", responseBody);
        Assert.EndsWith("\n", responseBody);

        var execution = app.Services.GetRequiredService<TestExecutionService>();
        Assert.Equal(1, execution.ExecutionCount);
        using var forwarded = JsonDocument.Parse(execution.LastExecutionRequest!.Body);
        Assert.True(forwarded.RootElement.GetProperty("stream").GetBoolean());
        Assert.Equal(TestUserId, execution.LastRoutingRequest?.UserId);
        Assert.Equal(TestUserId, execution.LastExecutionRequest.UserId);
    }

    [Fact]
    public async Task ChatCompletions_PreservesConversationAndUserScope()
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        const string json = """
            {
              "model": "test-model",
              "messages": [
                { "role": "system", "content": "Be concise." },
                { "role": "user", "content": "Explain APIs." },
                { "role": "assistant", "content": "An API is an interface." },
                { "role": "user", "content": "Give a C# example." }
              ],
              "temperature": 0.2,
              "stream": false
            }
            """;
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("""{"id":"test-response"}""", await response.Content.ReadAsStringAsync());

        var execution = app.Services.GetRequiredService<TestExecutionService>();
        Assert.Equal(TestUserId, execution.LastRoutingRequest?.UserId);
        Assert.Equal(TestUserId, execution.LastExecutionRequest?.UserId);
        Assert.Equal(
            ExecutionProtocol.OpenAiChatCompletions,
            execution.LastExecutionRequest?.Protocol);

        using var forwarded = JsonDocument.Parse(execution.LastExecutionRequest!.Body);
        var forwardedRoot = forwarded.RootElement;
        Assert.Equal("test-model", forwardedRoot.GetProperty("model").GetString());
        Assert.Equal(0.2, forwardedRoot.GetProperty("temperature").GetDouble());

        var messages = forwardedRoot.GetProperty("messages").EnumerateArray().ToArray();
        Assert.Equal(4, messages.Length);
        Assert.Equal(
            new[] { "system", "user", "assistant", "user" },
            messages.Select(message => message.GetProperty("role").GetString()).ToArray());
        Assert.Equal(
            new[] { "Be concise.", "Explain APIs.", "An API is an interface.", "Give a C# example." },
            messages.Select(message => message.GetProperty("content").GetString()).ToArray());
    }

    [Fact]
    public async Task ChatCompletions_AtConfiguredBodyLimit_IsAccepted()
    {
        const int maxRequestBytes = 256;
        await using var app = await CreateApp(maxRequestBytes);
        using var client = CreateAuthenticatedClient(app);
        using var content = new ByteArrayContent(CreateBodyAtLength(maxRequestBytes));
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ChatCompletions_AboveConfiguredBodyLimit_ReturnsPayloadTooLarge()
    {
        const int maxRequestBytes = 256;
        await using var app = await CreateApp(maxRequestBytes);
        using var client = CreateAuthenticatedClient(app);
        using var content = new ByteArrayContent(CreateBodyAtLength(maxRequestBytes + 1));
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal(
            0,
            app.Services.GetRequiredService<TestExecutionService>().ExecutionCount);
    }

    [Fact]
    public async Task ChatCompletions_WithoutContentLength_StillEnforcesBodyLimit()
    {
        const int maxRequestBytes = 256;
        await using var app = await CreateApp(maxRequestBytes);
        using var client = CreateAuthenticatedClient(app);
        using var content = new UnknownLengthContent(CreateBodyAtLength(maxRequestBytes + 1));
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/account/playground/chat/completions")
        {
            Content = content
        };

        Assert.Null(content.Headers.ContentLength);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal(
            0,
            app.Services.GetRequiredService<TestExecutionService>().ExecutionCount);
    }

    [Fact]
    public async Task ChatCompletions_WithInvalidBodyLimitConfiguration_ReturnsServiceUnavailable()
    {
        await using var app = await CreateApp(maxRequestBytes: 0);
        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            ValidRequest,
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(
            0,
            app.Services.GetRequiredService<TestExecutionService>().ExecutionCount);
    }

    [Fact]
    public async Task ChatCompletions_PreservesProviderStatusCode()
    {
        await using var app = await CreateApp();
        using var client = CreateAuthenticatedClient(app);
        app.Services.GetRequiredService<TestExecutionService>().ResponseStatusCode =
            (int)HttpStatusCode.TooManyRequests;
        using var content = new StringContent(
            ValidRequest,
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    private const string ValidRequest =
        """{"model":"test-model","messages":[{"role":"user","content":"hello"}]}""";

    private static HttpClient CreateAuthenticatedClient(WebApplication app)
    {
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Test-Authenticated", "true");
        return client;
    }

    private static byte[] CreateBodyAtLength(int byteLength)
    {
        var body = Encoding.UTF8.GetBytes(ValidRequest);
        if (byteLength < body.Length)
            throw new ArgumentOutOfRangeException(nameof(byteLength));

        return Encoding.UTF8.GetBytes(
            ValidRequest + new string(' ', byteLength - body.Length));
    }

    private static async Task<WebApplication> CreateApp(
        long maxRequestBytes = 4 * 1024 * 1024)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["AI_GATEWAY_MAX_REQUEST_BYTES"] =
            maxRequestBytes.ToString(System.Globalization.CultureInfo.InvariantCulture);

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                "Test",
                _ => { });
        builder.Services.AddAiGatewayAuthorization();
        builder.Services.AddSingleton<TestExecutionService>();
        builder.Services.AddSingleton<IAutoExecutionService>(
            serviceProvider => serviceProvider.GetRequiredService<TestExecutionService>());
        builder.Services.AddSingleton<TestRoutingEligibilityService>();
        builder.Services.AddSingleton<IRoutingEligibilityService>(
            serviceProvider => serviceProvider.GetRequiredService<TestRoutingEligibilityService>());

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapPlaygroundEndpoints();
        await app.StartAsync();

        return app;
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!string.Equals(
                    Request.Headers["X-Test-Authenticated"],
                    "true",
                    StringComparison.Ordinal))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, TestUserId.ToString()), new Claim(AiGatewayClaimTypes.LocalUserId, TestUserId.ToString()), new Claim(AiGatewayClaimTypes.AccountApprovalStatus, nameof(AccountApprovalStatus.Approved))],
                Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    private sealed class TestRoutingEligibilityService : IRoutingEligibilityService
    {
        public RoutingRequirements? LastRequirements { get; private set; }

        public Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
            RoutingRequirements requirements,
            CancellationToken cancellationToken)
        {
            LastRequirements = requirements;
            return Task.FromResult<IReadOnlyCollection<RoutingCandidateEvaluation>>([]);
        }
    }

    private sealed class TestExecutionService : IAutoExecutionService
    {
        public AutoRoutingRequest? LastRoutingRequest { get; private set; }
        public ProviderExecutionRequest? LastExecutionRequest { get; private set; }
        public int ResponseStatusCode { get; set; } = StatusCodes.Status200OK;
        public int ExecutionCount { get; private set; }

        public Task<ProviderExecutionResult> ExecuteAsync(
            AutoRoutingRequest request,
            ProviderExecutionRequest executionRequest,
            CancellationToken cancellationToken)
        {
            ExecutionCount++;
            LastRoutingRequest = request;
            LastExecutionRequest = executionRequest;

            using var document = JsonDocument.Parse(executionRequest.Body);
            var isStreaming = document.RootElement.TryGetProperty("stream", out var stream) &&
                              stream.ValueKind == JsonValueKind.True;
            var responseContent = isStreaming
                ? """
                  data: {"choices":[{"delta":{"content":"Hello"}}]}

                  data: [DONE]

                  """
                : """{"id":"test-response"}""";
            var content = new MemoryStream(Encoding.UTF8.GetBytes(responseContent));

            return Task.FromResult(
                new ProviderExecutionResult(
                    ResponseStatusCode,
                    isStreaming ? "text/event-stream" : "application/json",
                    content,
                    isStreaming
                        ? new Dictionary<string, IEnumerable<string>>
                        {
                            ["X-Request-Id"] = ["test-request-123"],
                            ["Connection"] = ["X-Hop-By-Hop"],
                            ["X-Hop-By-Hop"] = ["must-not-be-forwarded"]
                        }
                        : new Dictionary<string, IEnumerable<string>>()));
        }
    }

    private sealed class UnknownLengthContent(byte[] content) : HttpContent
    {
        protected override Task SerializeToStreamAsync(
            Stream stream,
            System.Net.TransportContext? context) =>
            stream.WriteAsync(content, 0, content.Length);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}