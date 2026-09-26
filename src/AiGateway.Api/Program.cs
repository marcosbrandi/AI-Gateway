using AiGateway.Application.Providers;
using AiGateway.Infrastructure.Providers;

var builder = WebApplication.CreateBuilder(args);

var seedPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "tools",
    "seed",
    "providers.json");

var providers = File.Exists(seedPath)
    ? await new JsonProviderSeedLoader().LoadAsync(
        seedPath,
        builder.Environment.ApplicationStopping)
    : Array.Empty<AiGateway.Domain.Providers.Provider>();

builder.Services.AddSingleton<IProviderRegistry>(
    new InMemoryProviderRegistry(providers));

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

app.Run();
