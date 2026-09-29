using AiGateway.Api;
using AiGateway.Application.Providers;
using AiGateway.Application.Execution;
using System.Text.Json;
using AiGateway.Application.Quota;
using AiGateway.Infrastructure.Routing;
using AiGateway.Infrastructure.Execution;
using AiGateway.Application.Health;
using AiGateway.Infrastructure.Health;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Quota;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHostedService<DatabaseInitializationHostedService>();

// AddProviderBootstrap registers the shared PostgresProviderRegistry singleton along
// with the IProviderRegistry mapping and the bootstrap hosted service. Registering
// IProviderRegistry again here would create a second, unpopulated cache.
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

app.MapPublicApi();

// A plain service index so the root URL is useful instead of a bare 404. This is
// descriptive only and deliberately exposes no provider, credential, or quota data.
app.MapGet("/", () => Results.Ok(new
{
    service = "ai-gateway",
    routes = new object[]
    {
        new { method = "GET", path = "/health", description = "Liveness probe" },
        new { method = "GET", path = "/v1/models", description = "List available models (bearer auth required)" },
        new { method = "POST", path = "/v1/chat/completions", description = "OpenAI Chat Completions (bearer auth required)" },
        new { method = "POST", path = "/v1/responses", description = "OpenAI Responses API (bearer auth required)" },
        new { method = "GET", path = "/internal/providers", description = "Registered providers" },
        new { method = "GET", path = "/internal/models", description = "Discovered models" },
        new { method = "GET", path = "/internal/offers", description = "Discovered offers" },
        new { method = "POST", path = "/internal/catalog/synchronize", description = "Run model and offer discovery" }
    }
}));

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

app.MapPost("/internal/catalog/synchronize", async (
    AiGateway.Application.Catalog.ICatalogSynchronizer synchronizer,
    CancellationToken cancellationToken) =>
{
    var result = await synchronizer.SynchronizeAsync(cancellationToken);
    return Results.Ok(result);
});

app.MapPost("/internal/offers/synchronize", async (
    AiGateway.Application.Providers.IOfferCatalogSynchronizer synchronizer,
    CancellationToken cancellationToken) =>
{
    var result = await synchronizer.SynchronizeAsync(cancellationToken);
    return Results.Ok(result);
});

app.MapGet("/internal/offers", async (
    AiGateway.Application.Providers.IOfferCatalog catalog,
    CancellationToken cancellationToken) =>
{
    var offers = await catalog.GetAvailableAsync(cancellationToken);

    return Results.Ok(offers.Select(offer => new
    {
        offer.Id,
        offer.ProviderId,
        offer.ModelId,
        offer.PeerId,
        offer.NetworkId,
        offer.PricingClass,
        offer.AllowanceType,
        offer.Price,
        offer.PriceCurrency,
        offer.PriceUnit,
        offer.InputPrice,
        offer.OutputPrice,
        offer.CachedInputPrice,
        offer.TrustScore,
        offer.DiscoveredAt,
        offer.LastObservedAt,
        offer.State
    }));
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

app.MapGet("/internal/health/providers", async (
    IProviderHealthTracker tracker,
    CancellationToken cancellationToken) =>
{
    var health = await tracker.GetAllAsync(cancellationToken);
    return Results.Ok(health.Select(item => new
    {
        item.ProviderId,
        item.Status,
        item.ConsecutiveFailures,
        item.LastFailureAt,
        item.LastSuccessAt,
        item.CooldownUntil,
        item.LastError
    }));
});

app.MapGet("/internal/routing/eligibility", async (
    AiGateway.Application.Routing.IRoutingEligibilityService service,
    AiGateway.Domain.Models.ModelCapabilities? requiredCapabilities,
    bool freeOnly,
    CancellationToken cancellationToken) =>
{
    var requirements = new AiGateway.Application.Routing.RoutingRequirements(
        requiredCapabilities ?? AiGateway.Domain.Models.ModelCapabilities.Chat,
        freeOnly);

    var evaluations = await service.EvaluateAsync(requirements, cancellationToken);

    return Results.Ok(evaluations.Select(item => new
    {
        item.Candidate.Provider.Id,
        item.Candidate.Provider.Name,
        item.Candidate.Model.ModelId,
        item.Candidate.Model.VendorId,
        item.Candidate.Model.CanonicalModelId,
        item.Status,
        item.Reason,
        item.IsEligible
    }));
});

app.MapGet("/internal/quota", async (
    string providerId,
    string? modelId,
    IQuotaTracker tracker,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(providerId))
        return Results.BadRequest(new { error = "providerId is required" });

    var observations = await tracker.GetAsync(
        providerId,
        modelId,
        cancellationToken);

    return Results.Ok(observations.Select(observation => new
    {
        observation.ProviderId,
        observation.ModelId,
        observation.Scope,
        observation.Unit,
        observation.Limit,
        observation.Remaining,
        observation.Used,
        observation.ResetAt,
        observation.Window,
        observation.ObservedAt,
        observation.Confidence,
        observation.Source
    }));
});

app.MapPost("/internal/routing/execute", async (
    HttpRequest httpRequest,
    IAutoExecutionService executionService,
    CancellationToken cancellationToken) =>
{
    using var document = await JsonDocument.ParseAsync(
        httpRequest.Body,
        cancellationToken: cancellationToken);

    if (!document.RootElement.TryGetProperty("model", out var modelElement) ||
        modelElement.ValueKind != JsonValueKind.String ||
        string.IsNullOrWhiteSpace(modelElement.GetString()))
    {
        return Results.BadRequest(new { error = "model is required" });
    }

    var requestedModel = modelElement.GetString()!;
    if (!requestedModel.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
        return Results.BadRequest(new { error = "This internal endpoint currently supports only AUTO models." });

    var body = JsonSerializer.SerializeToUtf8Bytes(document.RootElement);

    await using var result = await executionService.ExecuteAsync(
        new AiGateway.Application.Routing.AutoRoutingRequest(
            requestedModel,
            RoutingProfile: requestedModel),
        new ProviderExecutionRequest(
            body,
            httpRequest.ContentType ?? "application/json"),
        cancellationToken);

    foreach (var header in result.Headers)
        httpRequest.HttpContext.Response.Headers[header.Key] = header.Value.ToArray();

    httpRequest.HttpContext.Response.ContentType =
        result.ContentType ?? "application/octet-stream";

    httpRequest.HttpContext.Response.StatusCode = result.StatusCode;

    await result.Content.CopyToAsync(
        httpRequest.HttpContext.Response.Body,
        cancellationToken);

    return Results.Empty;
});


app.MapPost("/internal/routing/responses", async (
    HttpRequest httpRequest,
    IAutoExecutionService executionService,
    CancellationToken cancellationToken) =>
{
    using var document = await JsonDocument.ParseAsync(
        httpRequest.Body,
        cancellationToken: cancellationToken);

    if (!document.RootElement.TryGetProperty("model", out var modelElement) ||
        modelElement.ValueKind != JsonValueKind.String ||
        string.IsNullOrWhiteSpace(modelElement.GetString()))
    {
        return Results.BadRequest(new { error = "model is required" });
    }

    var requestedModel = modelElement.GetString()!;
    if (!requestedModel.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
        return Results.BadRequest(new { error = "This internal endpoint currently supports only AUTO models." });

    var body = JsonSerializer.SerializeToUtf8Bytes(document.RootElement);

    await using var result = await executionService.ExecuteAsync(
        new AiGateway.Application.Routing.AutoRoutingRequest(
            requestedModel,
            RoutingProfile: requestedModel,
            ExecutionProtocol: ExecutionProtocol.OpenAiResponses),
        new ProviderExecutionRequest(
            body,
            httpRequest.ContentType ?? "application/json",
            ExecutionProtocol.OpenAiResponses),
        cancellationToken);

    foreach (var header in result.Headers)
        httpRequest.HttpContext.Response.Headers[header.Key] = header.Value.ToArray();

    httpRequest.HttpContext.Response.ContentType =
        result.ContentType ?? "application/octet-stream";

    httpRequest.HttpContext.Response.StatusCode = result.StatusCode;

    await result.Content.CopyToAsync(
        httpRequest.HttpContext.Response.Body,
        cancellationToken);

    return Results.Empty;
});

app.Run();
