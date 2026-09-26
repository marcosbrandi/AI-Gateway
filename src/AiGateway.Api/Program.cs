using AiGateway.Application.Providers;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);\nbuilder.Services.AddHostedService<DatabaseInitializationHostedService>();
builder.Services.AddProviderBootstrap();
builder.Services.AddSingleton<JsonProviderSeedLoader>();
builder.Services.AddHostedService<ProviderBootstrapHostedService>();


builder.Services.AddSingleton<IProviderRegistry, PostgresProviderRegistry>();
builder.Services.AddHostedService<ProviderRegistryHostedService>();

builder.Services.AddProviderDiscovery();
builder.Services.AddModelCatalog();\nbuilder.Services.AddModelDiscovery(builder.Configuration);
builder.Services.AddProviderReadiness();
builder.Services.AddQuotaTracking();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "ai-gateway"
}));

app.MapGet("/internal/providers", (IProviderRegistry registry) =>
    Results.Ok(registry.GetAll().Select(provider => new
    {
        provider.Id,
        provider.Name,
        provider.Category,
        provider.Protocol,
        provider.BaseUrl,
        provider.Enabled,
        provider.DiscoveryEnabled
    })));


app.MapPost("/internal/models/synchronize", async (
    AiGateway.Application.Models.IModelCatalogSynchronizer synchronizer,
    CancellationToken cancellationToken) =>
{
    var result = await synchronizer.SynchronizeAsync(cancellationToken);
    return Results.Ok(result);
});


app.MapGet("/internal/models", async (
    AiGateway.Application.Models.IModelCatalog catalog,
    CancellationToken cancellationToken) =>
{
    var models = await catalog.GetAvailableAsync(cancellationToken);

    return Results.Ok(models.Select(model => new
    {
        model.ProviderId,
        model.ModelId,
        model.DiscoveredAt,
        model.State
    }));
});


app.MapGet("/internal/providers/readiness", async (
    AiGateway.Application.Providers.ProviderReadinessService readiness,
    CancellationToken cancellationToken) =>
{
    var results = await readiness.GetAllAsync(cancellationToken);
    return Results.Ok(results);
});

app.Run();
