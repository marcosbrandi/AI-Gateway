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
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            using var document = await JsonDocument.ParseAsync(
                request.Body,
                cancellationToken: cancellationToken);
            var root = document.RootElement;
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
