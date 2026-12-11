using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Text.Encodings.Web;

namespace AiGateway.Tests;

public sealed class PlaygroundEndpointsTests
{
    private static readonly Guid UserId =
        Guid.Parse("018e7c6a-2d4a-7b51-8d7c-6a2d4a7b51aa");

    [Fact]
    public async Task ChatCompletions_AtConfiguredBodyLimit_IsAccepted()
    {
        var body = Encoding.UTF8.GetBytes("""{"model":"test-model","messages":[]}""");
        await using var app = CreateApp(body.Length);

        using var client = CreateAuthenticatedClient(app);
        using var content = new ByteArrayContent(body);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        using var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, app.Services.GetRequiredService<TestExecutionService>().CallCount);
        Assert.Equal(UserId, app.Services.GetRequiredService<TestExecutionService>().LastUserId);
    }

    [Fact]
    public async Task ChatCompletions_AboveConfiguredBodyLimit_ReturnsPayloadTooLarge()
    {
        var body = Encoding.UTF8.GetBytes(
            """{"model":"test-model","messages":[]} """ + " ");
        var limit = body.Length - 1;
        await using var app = CreateApp(limit);

        using var client = CreateAuthenticatedClient(app);
        using var content = new ByteArrayContent(body);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        using var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal(0, app.Services.GetRequiredService<TestExecutionService>().CallCount);
    }

    [Fact]
    public async Task ChatCompletions_WithoutContentLength_StillEnforcesBodyLimit()
    {
        var body = Encoding.UTF8.GetBytes(
            """{"model":"test-model","messages":[]} """ + " ");
        var limit = body.Length - 1;
        await using var app = CreateApp(limit);

        using var client = CreateAuthenticatedClient(app);
        using var content = new UnknownLengthContent(body);
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/account/playground/chat/completions")
        {
            Content = content
        };

        Assert.Null(content.Headers.ContentLength);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal(0, app.Services.GetRequiredService<TestExecutionService>().CallCount);
    }

    [Fact]
    public async Task ChatCompletions_WithMalformedJson_ReturnsBadRequest()
    {
        await using var app = CreateApp();

        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            "{ invalid",
            Encoding.UTF8,
            "application/json");

        using var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            "invalid_request_error",
            document.RootElement.GetProperty("error").GetProperty("type").GetString());
        Assert.Equal(0, app.Services.GetRequiredService<TestExecutionService>().CallCount);
    }

    [Fact]
    public async Task ChatCompletions_WithNonObjectJson_ReturnsBadRequest()
    {
        await using var app = CreateApp();

        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            "[]",
            Encoding.UTF8,
            "application/json");

        using var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, app.Services.GetRequiredService<TestExecutionService>().CallCount);
    }

    [Fact]
    public async Task ChatCompletions_WithInvalidBodyLimitConfiguration_ReturnsServiceUnavailable()
    {
        await using var app = CreateApp(maxRequestBytes: 0);

        using var client = CreateAuthenticatedClient(app);
        using var content = new StringContent(
            """{"model":"test-model","messages":[]}""",
            Encoding.UTF8,
            "application/json");

        using var response = await client.PostAsync(
            "/account/playground/chat/completions",
            content);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(0, app.Services.GetRequiredService<TestExecutionService>().CallCount);
    }

    private static HttpClient CreateAuthenticatedClient(WebApplication app)
    {
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Test-UserId", UserId.ToString());
        return client;
    }

    private static WebApplication CreateApp(long maxRequestBytes = 4 * 1024 * 1024)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration["AI_GATEWAY_MAX_REQUEST_BYTES"] =
            maxRequestBytes.ToString(System.Globalization.CultureInfo.InvariantCulture);

        builder.Services
            .AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                "Test",
                _ => { });
        builder.Services.AddAuthorization();

        builder.Services.AddSingleton<TestExecutionService>();
        builder.Services.AddSingleton<IAutoExecutionService>(
            services => services.GetRequiredService<TestExecutionService>());

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapPlaygroundEndpoints();
        app.StartAsync().GetAwaiter().GetResult();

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
            if (!Request.Headers.TryGetValue("X-Test-UserId", out StringValues userId) ||
                !Guid.TryParse(userId, out var parsedUserId))
                return Task.FromResult(AuthenticateResult.NoResult());

            var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, parsedUserId.ToString())
                ],
                Scheme.Name);
            var principal = new ClaimsPrincipal(identity);

            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(principal, Scheme.Name)));
        }
    }

    private sealed class TestExecutionService : IAutoExecutionService
    {
        public int CallCount { get; private set; }
        public Guid? LastUserId { get; private set; }

        public Task<ProviderExecutionResult> ExecuteAsync(
            AutoRoutingRequest request,
            ProviderExecutionRequest executionRequest,
            CancellationToken cancellationToken)
        {
            CallCount++;
            LastUserId = request.UserId;

            var content = new MemoryStream(
                Encoding.UTF8.GetBytes("""{"id":"playground-test-response"}"""));

            return Task.FromResult(new ProviderExecutionResult(
                StatusCodes.Status200OK,
                "application/json",
                content,
                new Dictionary<string, IEnumerable<string>>()));
        }
    }

    private sealed class UnknownLengthContent(byte[] content) : HttpContent
    {
        protected override Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context) =>
            stream.WriteAsync(content, 0, content.Length);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
