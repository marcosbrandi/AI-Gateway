using AiGateway.Application.Providers;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddProviderBootstrap();
builder.Services.AddSingleton<JsonProviderSeedLoader>();
builder.Services.AddHostedService<ProviderBootstrapHostedService>();

var seedPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "providers.json");

var providers = File.Exists(seedPath)
    ? await new JsonProviderSeedLoader().LoadAsync(
        seedPath,
        builder.Environment.ApplicationStopping)
    : Array.Empty<AiGateway.Domain.Providers.Provider>();

builder.Services.AddSingleton<IProviderRegistry>(
    new InMemoryProviderRegistry(providers));

builder.Services.AddProviderDiscovery();
builder.Services.AddModelCatalog();
builder.Services.AddProviderReadiness();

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
