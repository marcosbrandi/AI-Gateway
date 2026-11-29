using System.Text.Json;
using AiGateway.Application.Catalog;
using AiGateway.Application.Execution;
using AiGateway.Application.Health;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Application.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
                new { method = "POST", path = "/internal/providers", description = "Register a new provider" },
                new { method = "GET", path = "/internal/models", description = "Discovered models" },
                new { method = "GET", path = "/internal/offers", description = "Discovered offers" },
                new { method = "POST", path = "/internal/catalog/synchronize", description = "Run model and offer discovery" }
            }
        }));

        var admin = endpoints.MapGroup("/internal").RequireAuthorization("Admin");

        admin.MapGet("/providers", (IProviderRegistry registry) =>
            Results.Ok(registry.GetAll().Select(provider => new
            {
                provider.Id,
                provider.Name,
                provider.Category,
                provider.Protocol,
                provider.BaseUrl,
                provider.WebsiteUrl,
                provider.Enabled,
                provider.DiscoveryEnabled
            })));

        admin.MapPut("/providers/{providerId}/enabled", async (
            string providerId,
            ProviderEnabledRequest request,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            [FromServices] PostgresProviderRegistry registry,
            CancellationToken cancellationToken) =>
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var provider = await db.Providers.SingleOrDefaultAsync(
                item => item.Id == providerId,
                cancellationToken);

            if (provider is null)
                return Results.NotFound(new { error = $"Provider '{providerId}' was not found." });

            if (request.Enabled)
                provider.Enable();
            else
                provider.Disable();

            await db.SaveChangesAsync(cancellationToken);
            await registry.RefreshAsync(cancellationToken);

            return Results.Ok(new { provider.Id, provider.Enabled });
        });

        admin.MapPut("/providers/enabled", async (
            ProviderEnabledRequest request,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            [FromServices] PostgresProviderRegistry registry,
            CancellationToken cancellationToken) =>
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var providers = await db.Providers.ToListAsync(cancellationToken);

            foreach (var provider in providers)
            {
                if (request.Enabled)
                    provider.Enable();
                else
                    provider.Disable();
            }

            await db.SaveChangesAsync(cancellationToken);
            await registry.RefreshAsync(cancellationToken);

            return Results.Ok(new
            {
                enabled = request.Enabled,
                providersUpdated = providers.Count
            });
        });

        admin.MapPost("/providers", async (
            CreateProviderRequest request,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            [FromServices] PostgresProviderRegistry registry,
            CancellationToken cancellationToken) =>
        {
            var id = request.Id?.Trim() ?? string.Empty;
            var name = request.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(id))
                return Results.BadRequest(new { error = "id is required" });

            if (string.IsNullOrWhiteSpace(name))
                return Results.BadRequest(new { error = "name is required" });

            if (!IsValidProviderId(id))
                return Results.BadRequest(new
                {
                    error = "id must be a lowercase slug: a letter or digit followed by " +
                            "lowercase letters, digits or hyphens (for example 'my-provider')."
                });

            var definition = new ProviderDefinition(
                id,
                name,
                string.IsNullOrWhiteSpace(request.Category) ? "direct" : request.Category,
                string.IsNullOrWhiteSpace(request.Protocol) ? "openai-compatible" : request.Protocol,
                request.BaseUrl,
                request.ModelsPath,
                request.ChatCompletionsPath,
                request.ResponsesPath,
                request.VendorHint,
                request.CredentialReference,
                request.DiscoveryMode,
                request.DiscoveryEnabled ?? true,
                request.Capabilities,
                request.EconomicClass,
                request.Enabled ?? false,
                request.AutoCandidate ?? false,
                request.AllowPaidFallback ?? false,
                request.WebsiteUrl);

            Provider provider;

            try
            {
                provider = ProviderDefinitionMapper.Map(definition);
            }
            catch (UriFormatException exception)
            {
                return Results.BadRequest(new
                {
                    error = $"baseUrl must be an absolute URI: {exception.Message}"
                });
            }
            catch (InvalidOperationException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            if (await db.Providers.AnyAsync(item => item.Id == provider.Id, cancellationToken))
                return Results.Conflict(new
                {
                    error = $"Provider '{provider.Id}' already exists."
                });

            db.Providers.Add(provider);
            await db.SaveChangesAsync(cancellationToken);

            // The registry is a startup-populated cache, so refresh it before
            // returning; otherwise discovery and routing keep serving the old set.
            await registry.RefreshAsync(cancellationToken);

            return Results.Created($"/internal/providers/{provider.Id}", new
            {
                provider.Id,
                provider.Name,
                provider.Category,
                provider.Protocol,
                provider.BaseUrl,
                provider.WebsiteUrl,
                provider.Enabled,
                provider.DiscoveryEnabled
            });
        });

        admin.MapGet("/providers/credentials", async (
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            var configured = await db.ProviderCredentials
                .AsNoTracking()
                .Where(item => item.IsActive)
                .Select(item => item.ProviderId)
                .ToListAsync(cancellationToken);

            var providers = await db.Providers
                .AsNoTracking()
                .Select(provider => new
                {
                    provider.Id,
                    provider.Name,
                    provider.WebsiteUrl,
                    provider.Enabled,
                    CredentialConfigured = configured.Contains(provider.Id)
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(providers);
        });

        admin.MapPut("/providers/{providerId}/credential", async (
            string providerId,
            ProviderCredentialRequest request,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            ICredentialEncryption encryption,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(providerId))
                return Results.BadRequest(new { error = "providerId is required" });

            if (string.IsNullOrWhiteSpace(request.ApiKey))
                return Results.BadRequest(new { error = "apiKey is required" });

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            var provider = await db.Providers
                .SingleOrDefaultAsync(item => item.Id == providerId, cancellationToken);

            if (provider is null)
                return Results.NotFound(new { error = $"Provider '{providerId}' was not found." });

            var now = DateTimeOffset.UtcNow;
            var encryptedSecret = encryption.Encrypt(request.ApiKey.Trim());
            var credential = await db.ProviderCredentials
                .SingleOrDefaultAsync(item => item.ProviderId == providerId, cancellationToken);

            if (credential is null)
            {
                db.ProviderCredentials.Add(
                    new AiGateway.Domain.Providers.ProviderCredential(
                        providerId,
                        encryptedSecret,
                        now,
                        now));
            }
            else
            {
                credential.ReplaceSecret(encryptedSecret, now);
            }

            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(new
            {
                providerId,
                credentialConfigured = true
            });
        });

        admin.MapDelete("/providers/{providerId}/credential", async (
            string providerId,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            var credential = await db.ProviderCredentials
                .SingleOrDefaultAsync(item => item.ProviderId == providerId, cancellationToken);

            if (credential is null)
                return Results.NotFound(new { error = "Provider credential was not found." });

            credential.Deactivate(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(new
            {
                providerId,
                credentialConfigured = false
            });
        });

        admin.MapPost("/models/synchronize", async (
            [FromServices] IModelCatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        admin.MapPost("/catalog/synchronize", async (
            [FromServices] ICatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        admin.MapPost("/offers/synchronize", async (
            [FromServices] IOfferCatalogSynchronizer synchronizer,
            CancellationToken cancellationToken) =>
        {
            var result = await synchronizer.SynchronizeAsync(cancellationToken);
            return Results.Ok(result);
        });

        admin.MapGet("/offers", async (
            [FromServices] IOfferCatalog catalog,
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

        admin.MapGet("/models", async (
            [FromServices] IModelCatalog catalog,
            CancellationToken cancellationToken) =>
        {
            var models = await catalog.GetAvailableAsync(cancellationToken);

            return Results.Ok(models.Select(model => new
            {
                model.ProviderId,
                model.ModelId,
                model.DiscoveredAt,
                State = model.State.ToString()
            }));
        });

        admin.MapGet("/providers/readiness", async (
            [FromServices] ProviderReadinessService readiness,
            CancellationToken cancellationToken) =>
        {
            var results = await readiness.GetAllAsync(cancellationToken);
            return Results.Ok(results);
        });

        admin.MapGet("/health/providers", async (
            [FromServices] IProviderHealthTracker tracker,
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

        admin.MapGet("/routing/eligibility", async (
            [FromServices] IRoutingEligibilityService service,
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

        admin.MapGet("/quota", async (
            string providerId,
            string? modelId,
            [FromServices] IQuotaTracker tracker,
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

        admin.MapPost("/routing/execute", (
            HttpRequest request,
            [FromServices] IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteInternalAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiChatCompletions,
                cancellationToken));

        admin.MapPost("/routing/responses", (
            HttpRequest request,
            [FromServices] IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteInternalAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiResponses,
                cancellationToken));

        return endpoints;
    }

    private sealed record ProviderCredentialRequest(string ApiKey);
    private sealed record ProviderEnabledRequest(bool Enabled);

    private sealed record CreateProviderRequest(
        string? Id,
        string? Name,
        string? Category,
        string? Protocol,
        string? BaseUrl,
        string? ModelsPath,
        string? ChatCompletionsPath,
        string? ResponsesPath,
        string? VendorHint,
        string? CredentialReference,
        string? DiscoveryMode,
        bool? DiscoveryEnabled,
        IReadOnlyList<string>? Capabilities,
        string? EconomicClass,
        bool? Enabled,
        bool? AutoCandidate,
        bool? AllowPaidFallback,
        string? WebsiteUrl);

    private static bool IsValidProviderId(string id)
    {
        if (id.Length == 0 || !IsSlugCharacter(id[0]))
            return false;

        foreach (var character in id)
        {
            if (!IsSlugCharacter(character))
                return false;
        }

        return true;

        static bool IsSlugCharacter(char character) =>
            character is >= 'a' and <= 'z'
                or >= '0' and <= '9'
                or '-';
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
