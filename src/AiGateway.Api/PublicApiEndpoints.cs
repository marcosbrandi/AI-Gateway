using System.Text.Json;
using AiGateway.Application.Execution;
using AiGateway.Application.Models;
using AiGateway.Application.Routing;

namespace AiGateway.Api;

public static class PublicApiEndpoints
{
    public static IEndpointRouteBuilder MapPublicApi(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/v1");

        group.AddEndpointFilter(async (context, next) =>
        {
            var configuration = context.HttpContext.RequestServices
                .GetRequiredService<IConfiguration>();

            var expectedKey = configuration["AI_GATEWAY_API_KEY"];

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                return Results.Problem(
                    "Gateway API key is not configured.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            var authorization = context.HttpContext.Request.Headers.Authorization.ToString();

            if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(
                    authorization["Bearer ".Length..].Trim(),
                    expectedKey,
                    StringComparison.Ordinal))
            {
                return Results.Unauthorized();
            }

            return await next(context);
        });

        group.MapGet("/models", async (
            IModelCatalog catalog,
            CancellationToken cancellationToken) =>
        {
            var models = await catalog.GetAvailableAsync(cancellationToken);

            return Results.Ok(new
            {
                @object = "list",
                data = models.Select(model => new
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
        using var document = await JsonDocument.ParseAsync(
            request.Body,
            cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("model", out var modelElement) ||
            modelElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(modelElement.GetString()))
        {
            return Results.BadRequest(new { error = new { message = "model is required", type = "invalid_request_error" } });
        }

        var requestedModel = modelElement.GetString()!;
        var body = JsonSerializer.SerializeToUtf8Bytes(document.RootElement);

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
