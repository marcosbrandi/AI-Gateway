using System.Security.Claims;
using System.Text;
using System.Text.Json;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace AiGateway.Api;

public static class PlaygroundEndpoints
{
    public static IEndpointRouteBuilder MapPlaygroundEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/account/playground").RequireAuthorization();

        group.MapGet("/models", async (
            ClaimsPrincipal principal,
            [FromServices] IRoutingEligibilityService eligibilityService,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var evaluations = await eligibilityService.EvaluateAsync(
                new RoutingRequirements(ModelCapabilities.Chat, UserId: userId),
                cancellationToken);
            var models = evaluations
                .Where(evaluation => evaluation.IsEligible)
                .Select(evaluation => evaluation.Candidate.Model)
                .GroupBy(model => model.ModelId, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderBy(model => model.ModelId, StringComparer.OrdinalIgnoreCase)
                .Select(model => new
                {
                    id = model.ModelId,
                    owned_by = model.VendorId
                });

            return Results.Ok(models);
        });

        group.MapPost("/chat/completions", async (
            HttpRequest request,
            ClaimsPrincipal principal,
            [FromServices] IAutoExecutionService executionService,
            [FromServices] IConfiguration configuration,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var maxRequestBytes = configuration
                .GetValue<long?>("AI_GATEWAY_MAX_REQUEST_BYTES") ?? 4 * 1024 * 1024;

            if (maxRequestBytes <= 0)
                return Results.Problem(
                    "Gateway request-size limit is not configured correctly.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);

            if (request.ContentLength > maxRequestBytes)
                return Results.Problem(
                    "Request body exceeds the configured gateway limit.",
                    statusCode: StatusCodes.Status413PayloadTooLarge);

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
            var root = ownedDocument.RootElement;

            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("model", out var modelElement) ||
                modelElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(modelElement.GetString()) ||
                !root.TryGetProperty("messages", out var messages) ||
                messages.ValueKind != JsonValueKind.Array)
                return Results.BadRequest(new { error = "A model and messages array are required." });

            if (root.TryGetProperty("stream", out var streamElement) &&
                streamElement.ValueKind == JsonValueKind.True)
                return Results.BadRequest(new { error = "Streaming is not supported by the browser Playground yet." });

            var model = modelElement.GetString()!;
            var body = JsonSerializer.SerializeToUtf8Bytes(root);
            await using var result = await executionService.ExecuteAsync(
                new AutoRoutingRequest(
                    model,
                    RoutingProfile: model,
                    ExecutionProtocol: ExecutionProtocol.OpenAiChatCompletions,
                    UserId: userId),
                new ProviderExecutionRequest(
                    body,
                    Protocol: ExecutionProtocol.OpenAiChatCompletions,
                    UserId: userId),
                cancellationToken);

            await using var response = new MemoryStream();
            await result.Content.CopyToAsync(response, cancellationToken);
            var content = Encoding.UTF8.GetString(response.ToArray());
            return Results.Content(
                content,
                result.ContentType ?? "application/json",
                statusCode: result.StatusCode);
        });

        return endpoints;
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}
