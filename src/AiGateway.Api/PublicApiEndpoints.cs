using System.Text.Json;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Application.Security;
using AiGateway.Domain.Models;

namespace AiGateway.Api;

public static class PublicApiEndpoints
{
    public static IEndpointRouteBuilder MapPublicApi(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1")
            .RequireRateLimiting(RateLimitingConfiguration.GatewayPolicy);

        group.AddEndpointFilter(async (context, next) =>
        {
            var authorization = context.HttpContext.Request.Headers.Authorization.ToString();
            const string prefix = "Bearer ";

            if (!authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return Results.Unauthorized();

            var presentedKey = authorization[prefix.Length..].Trim();
            var validator = context.HttpContext.RequestServices
                .GetRequiredService<IGatewayApiKeyValidator>();

            var userId = await validator.ValidateAsync(
                presentedKey,
                context.HttpContext.RequestAborted);

            if (!userId.HasValue)
                return Results.Unauthorized();

            context.HttpContext.Items[GatewayApiKeyEndpoints.GatewayUserIdItemKey] = userId.Value;

            var configuration = context.HttpContext.RequestServices
                .GetRequiredService<IConfiguration>();

            var maxRequestBytes = configuration.GetValue<long?>("AI_GATEWAY_MAX_REQUEST_BYTES") ?? 4 * 1024 * 1024;

            if (maxRequestBytes <= 0)
                return Results.Problem(
                    "Gateway request-size limit is not configured correctly.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);

            if (context.HttpContext.Request.ContentLength > maxRequestBytes)
                return Results.Problem(
                    "Request body exceeds the configured gateway limit.",
                    statusCode: StatusCodes.Status413PayloadTooLarge);

            return await next(context);
        });

        group.MapGet("/models", async (
            HttpContext httpContext,
            IRoutingEligibilityService eligibilityService,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetGatewayUserId(httpContext, out var userId))
                return Results.Unauthorized();

            var evaluations = await eligibilityService.EvaluateAsync(
                new RoutingRequirements(ModelCapabilities.Chat, UserId: userId),
                cancellationToken);

            var eligibleModels = evaluations
                .Where(evaluation => evaluation.IsEligible)
                .Select(evaluation => evaluation.Candidate.Model)
                // The OpenAI-compatible model ID is the public identifier. A model
                // discovered from multiple providers must appear once, matching the
                // browser Playground list; execution can still route across all eligible
                // provider candidates for that identifier.
                .GroupBy(model => model.ModelId, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First());

            return Results.Ok(new
            {
                @object = "list",
                data = eligibleModels.Select(model => new
                {
                    id = model.ModelId,
                    @object = "model",
                    created = model.DiscoveredAt.ToUnixTimeSeconds(),
                    owned_by = model.VendorId
                })
            });
        });

        group.MapPost("/chat/completions", (
            HttpRequest request,
            IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiChatCompletions,
                cancellationToken));

        group.MapPost("/responses", (
            HttpRequest request,
            IAutoExecutionService executionService,
            CancellationToken cancellationToken) =>
            ExecuteAsync(
                request,
                executionService,
                ExecutionProtocol.OpenAiResponses,
                cancellationToken));

        return endpoints;
    }

    private static async Task<IResult> ExecuteAsync(
        HttpRequest request,
        IAutoExecutionService executionService,
        ExecutionProtocol protocol,
        CancellationToken cancellationToken)
    {
        var maxRequestBytes = request.HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetValue<long?>("AI_GATEWAY_MAX_REQUEST_BYTES") ?? 4 * 1024 * 1024;

        JsonDocument document;

        try
        {
            await using var limitedBody = new LimitedReadStream(
                request.Body,
                maxRequestBytes);

            document = await JsonDocument.ParseAsync(
                limitedBody,
                cancellationToken: cancellationToken);
        }
        catch (RequestBodyTooLargeException)
        {
            return Results.Problem(
                "Request body exceeds the configured gateway limit.",
                statusCode: StatusCodes.Status413PayloadTooLarge);
        }
        catch (JsonException)
        {
            return Results.BadRequest(new
            {
                error = new
                {
                    message = "Request body must contain valid JSON.",
                    type = "invalid_request_error"
                }
            });
        }

        using var ownedDocument = document;

        if (ownedDocument.RootElement.ValueKind != JsonValueKind.Object)
        {
            return Results.BadRequest(new
            {
                error = new
                {
                    message = "request body must be a JSON object",
                    type = "invalid_request_error"
                }
            });
        }

        if (!ownedDocument.RootElement.TryGetProperty("model", out var modelElement) ||
            modelElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(modelElement.GetString()))
        {
            return Results.BadRequest(new { error = new { message = "model is required", type = "invalid_request_error" } });
        }

        if (!TryGetGatewayUserId(request.HttpContext, out var userId))
            return Results.Unauthorized();

        var requestedModel = modelElement.GetString()!;
        var body = JsonSerializer.SerializeToUtf8Bytes(ownedDocument.RootElement);

        var result = await executionService.ExecuteAsync(
            new AutoRoutingRequest(
                requestedModel,
                RoutingProfile: requestedModel,
                ExecutionProtocol: protocol,
                UserId: userId),
            new ProviderExecutionRequest(
                body,
                request.ContentType ?? "application/json",
                protocol),
            cancellationToken);

        return new ProviderProxyResult(result);
    }

    private static bool TryGetGatewayUserId(HttpContext httpContext, out Guid userId)
    {
        if (httpContext.Items.TryGetValue(
                GatewayApiKeyEndpoints.GatewayUserIdItemKey,
                out var value) && value is Guid id && id != Guid.Empty)
        {
            userId = id;
            return true;
        }

        userId = Guid.Empty;
        return false;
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
