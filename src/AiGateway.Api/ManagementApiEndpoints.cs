using System.Text.Json;
using AiGateway.Application.Catalog;
using AiGateway.Application.Execution;
using AiGateway.Application.Health;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Api;

public static class ManagementApiEndpoints
{
    public static IEndpointRouteBuilder MapManagementApi(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => Results.Ok(new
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

        endpoints.MapGet("/health", () => Results.Ok(new
        {
            status = "ok",
            service = "ai-gateway"
        }));

        endpoints.MapGet("/internal/providers", (IProviderRegistry registry) =>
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

        endpoints.MapPost("/internal/models/synchronize", async (
            IModelCatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        endpoints.MapPost("/internal/catalog/synchronize", async (
            ICatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        endpoints.MapPost("/internal/offers/synchronize", async (
            IOfferCatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        endpoints.MapGet("/internal/offers", async (
            IOfferCatalog catalog,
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

        endpoints.MapGet("/internal/models", async (
            IModelCatalog catalog,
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

        endpoints.MapGet("/internal/providers/readiness", async (
            ProviderReadinessService readiness,
            CancellationToken cancellationToken) =>
        {
            var results = await readiness.GetAllAsync(cancellationToken);
            return Results.Ok(results);
        });

        endpoints.MapGet("/internal/health/providers", async (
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

        endpoints.MapGet("/internal/routing/eligibility", async (
            IRoutingEligibilityService service,
            ModelCapabilities? requiredCapabilities,
            bool freeOnly,
            CancellationToken cancellationToken) =>
        {
            var requirements = new RoutingRequirements(
                requiredCapabilities ?? ModelCapabilities.Chat,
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

        endpoints.MapGet("/internal/quota", async (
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

        endpoints.MapPost("/internal/routing/execute", (
            HttpRequest request,
            IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteInternalAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiChatCompletions,
                cancellationToken));

        endpoints.MapPost("/internal/routing/responses", (
            HttpRequest request,
            IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteInternalAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiResponses,
                cancellationToken));

        return endpoints;
    }

    private static async Task<IResult> ExecuteInternalAsync(
        HttpRequest request,
        IAutoExecutionService executionService,
        ExecutionProtocol protocol,
        CancellationToken cancellationToken)
    {
        JsonDocument document;

        try
        {
            document = await JsonDocument.ParseAsync(
                request.Body,
                cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            return Results.BadRequest(new { error = "Request body must contain valid JSON." });
        }

        using var ownedDocument = document;

        if (!ownedDocument.RootElement.TryGetProperty("model", out var modelElement) ||
            modelElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(modelElement.GetString()))
        {
            return Results.BadRequest(new { error = "model is required" });
        }

        var requestedModel = modelElement.GetString()!;

        if (!requestedModel.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest(new
            {
                error = "This internal endpoint currently supports only AUTO models."
            });
        }

        var body = JsonSerializer.SerializeToUtf8Bytes(ownedDocument.RootElement);

        var result = await executionService.ExecuteAsync(
            new AutoRoutingRequest(
                requestedModel,
                RoutingProfile: requestedModel,
                ExecutionProtocol: protocol),
            new ProviderExecutionRequest(
                body,
                request.ContentType ?? "application/json",
                protocol),
            cancellationToken);

        return new ProviderProxyResult(result);
    }

    private sealed class ProviderProxyResult(
        ProviderExecutionResult result) : IResult
    {
        public async Task ExecuteAsync(HttpContext httpContext)
        {
            await using var response = result;

            foreach (var header in response.Headers)
            {
                if (string.Equals(header.Key, "Content-Length", StringComparison.OrdinalIgnoreCase))
                    continue;

                httpContext.Response.Headers[header.Key] = header.Value.ToArray();
            }

            httpContext.Response.ContentType =
                response.ContentType ?? "application/octet-stream";
            httpContext.Response.StatusCode = response.StatusCode;

            await response.Content.CopyToAsync(
                httpContext.Response.Body,
                httpContext.RequestAborted);
        }
    }
}
