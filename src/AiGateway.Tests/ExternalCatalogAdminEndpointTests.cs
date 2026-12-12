using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using AiGateway.Api;
using AiGateway.Application.Catalog;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests;

public sealed class ExternalCatalogAdminEndpointTests
{
    private static readonly Guid RunId = Guid.Parse("00000000-0000-0000-0000-000000000123");

    [Theory]
    [InlineData("GET", "/internal/external-catalog")]
    [InlineData("GET", "/internal/external-catalog/runs")]
    [InlineData("GET", "/internal/external-catalog/runs/00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "/internal/external-catalog/synchronize")]
    public async Task Admin_routes_reject_anonymous_requests(string method, string path)
    {
        await using var app = CreateApp();
        using var client = app.GetTestClient();
        using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("ready", true, null, true)]
    [InlineData("initializing", false, "Running", true)]
    [InlineData("failed", false, "Failed", true)]
    [InlineData("unavailable", false, null, false)]
    [InlineData("ready", true, null, false)]
    public async Task Initialization_status_is_public_and_reports_only_safe_state(
        string expectedStatus,
        bool hasActiveSnapshot,
        string? latestRunStatus,
        bool enabled)
    {
        var source = SourceState(
            enabled,
            hasActiveSnapshot ? Guid.NewGuid() : null,
            latestRunStatus);
        await using var app = CreateApp(sourceReader: new FakeSourceStateReader(source));
        using var client = app.GetTestClient();

        using var response = await client.GetAsync("/catalog/initialization-status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedStatus, json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Admin_routes_reject_authenticated_non_admin_users()
    {
        await using var app = CreateApp();
        using var client = app.GetTestClient();
        using var request = AdminRequest(HttpMethod.Get, "/internal/external-catalog", "Operator");
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Synchronize_enqueues_run_and_returns_accepted_status_resource()
    {
        var store = new FakeRunStore();
        var reader = new FakeRunReader
        {
            Details = new ExternalCatalogSyncRunDetails(
                RunId, "models.dev", "Pending", 7, DateTimeOffset.UtcNow,
                null, null, null, null, null, 0, 0, 0, 0, null, null)
        };
        await using var app = CreateApp(runStore: store, runReader: reader);
        using var client = app.GetTestClient();
        using var request = AdminRequest(
            HttpMethod.Post, "/internal/external-catalog/synchronize", "Admin",
            new { sourceId = " models.dev " });

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal($"/internal/external-catalog/runs/{RunId}",
            response.Headers.Location?.OriginalString);
        Assert.Equal("models.dev", store.EnqueuedSourceId);
        Assert.Equal(1, store.EnqueueCalls);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(RunId, json.RootElement.GetProperty("runId").GetGuid());
        Assert.Equal("Pending", json.RootElement.GetProperty("status").GetString());
        Assert.Equal($"/internal/external-catalog/runs/{RunId}",
            json.RootElement.GetProperty("statusUrl").GetString());
    }

    [Fact]
    public async Task Synchronize_fails_closed_for_missing_disabled_or_unsupported_sources()
    {
        foreach (var scenario in new[]
        {
            (State: (ExternalCatalogSourceState?)null, RegisterFetcher: true, Expected: HttpStatusCode.NotFound),
            (State: SourceState(enabled: false), RegisterFetcher: true, Expected: HttpStatusCode.Conflict),
            (State: SourceState(), RegisterFetcher: false, Expected: HttpStatusCode.Conflict)
        })
        {
            var store = new FakeRunStore();
            await using var app = CreateApp(
                sourceReader: new FakeSourceStateReader(scenario.State),
                runStore: store,
                registerFetcher: scenario.RegisterFetcher);
            using var client = app.GetTestClient();
            using var request = AdminRequest(
                HttpMethod.Post, "/internal/external-catalog/synchronize", "Admin",
                new { sourceId = "models.dev" });

            using var response = await client.SendAsync(request);

            Assert.Equal(scenario.Expected, response.StatusCode);
            Assert.Equal(0, store.EnqueueCalls);
        }
    }

    [Fact]
    public async Task Run_history_endpoint_passes_filter_and_pagination_to_reader()
    {
        var expected = new ExternalCatalogSyncRunPage(
            [new ExternalCatalogSyncRunSummary(
                RunId, "models.dev", "Succeeded", 7, DateTimeOffset.UtcNow,
                DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, Guid.NewGuid(),
                328, 661, 10162, 1, null)],
            2, 10, 21);
        var reader = new FakeRunReader { Page = expected };
        await using var app = CreateApp(runReader: reader);
        using var client = app.GetTestClient();
        using var request = AdminRequest(
            HttpMethod.Get, "/internal/external-catalog/runs?sourceId=models.dev&page=2&pageSize=10", "Admin");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("models.dev", reader.RequestedSourceId);
        Assert.Equal(2, reader.RequestedPage);
        Assert.Equal(10, reader.RequestedPageSize);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(21, json.RootElement.GetProperty("totalCount").GetInt32());
        Assert.Equal("Succeeded", json.RootElement.GetProperty("items")[0]
            .GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("page=0&pageSize=20")]
    [InlineData("page=1&pageSize=0")]
    [InlineData("page=1&pageSize=101")]
    [InlineData("page=2147483647&pageSize=100")]
    public async Task Run_history_rejects_invalid_or_overflowing_pagination(string query)
    {
        await using var app = CreateApp();
        using var client = app.GetTestClient();
        using var request = AdminRequest(
            HttpMethod.Get, $"/internal/external-catalog/runs?{query}", "Admin");
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static HttpRequestMessage AdminRequest(
        HttpMethod method, string path, string role, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add("X-Test-Role", role);
        if (body is not null)
            request.Content = JsonContent.Create(body);
        return request;
    }

    private static WebApplication CreateApp(
        FakeSourceStateReader? sourceReader = null,
        FakeRunStore? runStore = null,
        FakeRunReader? runReader = null,
        bool registerFetcher = true)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddAuthentication("Test")
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy => policy.RequireAuthenticatedUser().RequireRole("Admin"));
        builder.Services.AddSingleton<IExternalCatalogSourceStateReader>(
            sourceReader ?? new FakeSourceStateReader(SourceState()));
        builder.Services.AddSingleton<IExternalCatalogSyncRunStore>(runStore ?? new FakeRunStore());
        builder.Services.AddSingleton<IExternalCatalogSyncRunReader>(runReader ?? new FakeRunReader());
        if (registerFetcher)
            builder.Services.AddSingleton<IExternalCatalogSourceFetcher, FakeFetcher>();

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapExternalCatalogAdmin();
        app.StartAsync().GetAwaiter().GetResult();
        return app;
    }

    private static ExternalCatalogSourceState SourceState(
        bool enabled = true,
        Guid? activeSnapshotId = null,
        string? latestRunStatus = null) => new(
        "models.dev", enabled, activeSnapshotId, null, null, null, null, null,
        null, null, null, null, latestRunStatus, null, null, null, null, null, null);

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Test-Role", out var role))
                return Task.FromResult(AuthenticateResult.NoResult());
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "test-user"),
                new Claim(ClaimTypes.Role, role.ToString())
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(principal, Scheme.Name)));
        }
    }

    private sealed class FakeSourceStateReader(ExternalCatalogSourceState? state)
        : IExternalCatalogSourceStateReader
    {
        public Task<ExternalCatalogSourceState?> GetAsync(string sourceId, CancellationToken cancellationToken) =>
            Task.FromResult(state is not null && state.SourceId == sourceId ? state : null);

        public Task<IReadOnlyList<ExternalCatalogSourceState>> ListAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ExternalCatalogSourceState>>(state is null ? [] : [state]);
    }

    private sealed class FakeRunStore : IExternalCatalogSyncRunStore
    {
        public Guid? EnqueuedRunId { get; init; } = RunId;
        public string? EnqueuedSourceId { get; private set; }
        public int EnqueueCalls { get; private set; }

        public Task<Guid?> EnqueueAsync(string sourceId, CancellationToken cancellationToken)
        {
            EnqueueCalls++;
            EnqueuedSourceId = sourceId;
            return Task.FromResult(EnqueuedRunId);
        }

        public Task<bool> HasPendingAsync(string sourceId, CancellationToken cancellationToken) =>
            Task.FromResult(false);
        public Task<Guid?> TryClaimPendingAsync(ExternalCatalogLease lease, CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(null);
        public Task<Guid?> TryStartAsync(ExternalCatalogLease lease, CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(null);
        public Task<bool> TryCompleteAsync(ExternalCatalogLease lease, Guid runId,
            ExternalCatalogRunOutcome outcome, string? sourceSha256, int providerCount,
            int independentModelCount, int providerModelCount, int retryCount,
            string? failureCode, string? failureMessage, CancellationToken cancellationToken) =>
            Task.FromResult(false);
        public Task<int> RecoverInterruptedAsync(TimeSpan minimumAge, CancellationToken cancellationToken) =>
            Task.FromResult(0);
    }

    private sealed class FakeRunReader : IExternalCatalogSyncRunReader
    {
        public ExternalCatalogSyncRunPage Page { get; init; } = new([], 1, 20, 0);
        public ExternalCatalogSyncRunDetails? Details { get; init; }
        public string? RequestedSourceId { get; private set; }
        public int RequestedPage { get; private set; }
        public int RequestedPageSize { get; private set; }

        public Task<ExternalCatalogSyncRunPage> ListAsync(
            string? sourceId, int page, int pageSize, CancellationToken cancellationToken)
        {
            RequestedSourceId = sourceId;
            RequestedPage = page;
            RequestedPageSize = pageSize;
            return Task.FromResult(Page);
        }

        public Task<ExternalCatalogSyncRunDetails?> GetAsync(Guid runId, CancellationToken cancellationToken) =>
            Task.FromResult(Details is not null && Details.Id == runId ? Details : null);
    }

    private sealed class FakeFetcher : IExternalCatalogSourceFetcher
    {
        public string SourceId => "models.dev";
        public Task<ExternalCatalogSourceDocument> FetchAsync(CancellationToken cancellationToken) =>
            throw new NotSupportedException("This endpoint only checks adapter registration.");
    }
}
