using AiGateway.Api;
using AiGateway.Infrastructure.Execution;
using AiGateway.Infrastructure.Health;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Quota;
using AiGateway.Infrastructure.Routing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHostedService<DatabaseInitializationHostedService>();
builder.Services.AddHostedService<GatewayApiKeyBootstrapper>();

// AddProviderBootstrap owns the shared provider registry singleton.
builder.Services.AddProviderBootstrap();
builder.Services.AddHostedService<ProviderRegistryHostedService>();

builder.Services.AddProviderDiscovery();
builder.Services.AddModelCatalog();
builder.Services.AddOfferCatalog(builder.Configuration);
builder.Services.AddModelDiscovery(builder.Configuration);
builder.Services.AddProviderReadiness();
builder.Services.AddQuotaTracking();
builder.Services.AddProviderHealth();
builder.Services.AddRoutingFoundation();
builder.Services.AddProviderExecution();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .AllowAnonymous();

app.MapPublicApi();
app.MapManagementApi();

app.Run();
