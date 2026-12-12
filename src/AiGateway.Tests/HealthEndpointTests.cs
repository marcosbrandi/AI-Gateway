using System.Net;
using AiGateway.Api;
using AiGateway.Application.Health;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Tests;

public sealed class HealthEndpointTests
{
    [Fact]
    public async Task Live_RemainsHealthy_WhenDatabaseIsUnavailable()
    {
        await using var app = CreateApp(databaseReady: false);

        var response = await app.GetTestClient().GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Ready_ReturnsOk_WhenDatabaseIsAvailable()
    {
        await using var app = CreateApp(databaseReady: true);

        var response = await app.GetTestClient().GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Ready_ReturnsServiceUnavailable_WhenDatabaseIsUnavailable()
    {
        await using var app = CreateApp(databaseReady: false);

        var response = await app.GetTestClient().GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task LegacyHealthRoute_RemainsReadinessAlias()
    {
        await using var app = CreateApp(databaseReady: false);

        var response = await app.GetTestClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    private static WebApplication CreateApp(bool databaseReady)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IDatabaseReadiness>(
            new StubDatabaseReadiness(databaseReady));

        var app = builder.Build();
        app.MapHealthEndpoints();
        app.Start();

        return app;
    }

    private sealed class StubDatabaseReadiness(bool isReady) : IDatabaseReadiness
    {
        public Task<bool> IsReadyAsync(CancellationToken cancellationToken) =>
            Task.FromResult(isReady);
    }
}
