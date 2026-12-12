using System.Security.Claims;
using System.Text.Json;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Api;

public static class PlaygroundEndpoints
{
    private const long DefaultMaxRequestBytes = 4 * 1024 * 1024;
    private static readonly HashSet<string> SupportedMessageRoles =
        new(StringComparer.Ordinal)
        {
            "system",
            "developer",
            "user",
            "assistant"
        };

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
        }).RequireRateLimiting(RateLimitingConfiguration.ExpensivePolicy);

        group.MapPost("/chat/completions", async (
            HttpRequest request,
            HttpResponse httpResponse,
            ClaimsPrincipal principal,
            [FromServices] IAutoExecutionService executionService,
            [FromServices] IConfiguration configuration,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var maxRequestBytes = configuration.GetValue<long?>("AI_GATEWAY_MAX_REQUEST_BYTES")
                ?? DefaultMaxRequestBytes;

            if (maxRequestBytes <= 0)
            {
                return Results.Problem(
                    "Gateway request-size limit is not configured correctly.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            if (request.ContentLength > maxRequestBytes)
                return PayloadTooLarge();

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
                return PayloadTooLarge();
            }
            catch (JsonException)
            {
                return InvalidRequest("Request body must contain valid JSON.");
            }

            using var ownedDocument = document;
            var root = ownedDocument.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
                return InvalidRequest("Request body must be a JSON object.");

            if (!root.TryGetProperty("model", out var modelElement) ||
                modelElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(modelElement.GetString()))
            {
                return InvalidRequest("A non-empty model is required.");
            }

            if (!root.TryGetProperty("messages", out var messages) ||
                messages.ValueKind != JsonValueKind.Array ||
                messages.GetArrayLength() == 0)
            {
                return InvalidRequest("A non-empty messages array is required.");
            }

            var messageIndex = 0;
            foreach (var message in messages.EnumerateArray())
            {
                if (message.ValueKind != JsonValueKind.Object)
                    return InvalidRequest($"Message at index {messageIndex} must be an object.");

                if (!message.TryGetProperty("role", out var roleElement) ||
                    roleElement.ValueKind != JsonValueKind.String ||
                    !SupportedMessageRoles.Contains(roleElement.GetString() ?? string.Empty))
                {
                    return InvalidRequest(
                        $"Message at index {messageIndex} must have a supported role: system, developer, user, or assistant.");
                }

                if (!message.TryGetProperty("content", out var contentElement) ||
                    contentElement.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(contentElement.GetString()))
                {
                    return InvalidRequest(
                        $"Message at index {messageIndex} must have non-empty string content.");
                }

                messageIndex++;
            }

            if (root.TryGetProperty("stream", out var streamElement) &&
                streamElement.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            {
                return InvalidRequest("The stream property must be a boolean.");
            }

            var isStreaming = root.TryGetProperty("stream", out var requestedStream) &&
                              requestedStream.ValueKind == JsonValueKind.True;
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

            httpResponse.StatusCode = result.StatusCode;

            var hopByHopHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Connection",
                "Keep-Alive",
                "Proxy-Authenticate",
                "Proxy-Authorization",
                "TE",
                "Trailer",
                "Transfer-Encoding",
                "Upgrade",
                "Content-Length"
            };

            if (result.Headers.TryGetValue("Connection", out var connectionValues))
            {
                foreach (var connectionToken in connectionValues.SelectMany(
                             value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
                {
                    hopByHopHeaders.Add(connectionToken);
                }
            }

            foreach (var header in result.Headers)
            {
                if (hopByHopHeaders.Contains(header.Key))
                    continue;

                httpResponse.Headers[header.Key] = header.Value.ToArray();
            }

            httpResponse.ContentType = result.ContentType ?? "application/json";

            if (isStreaming)
            {
                if (string.IsNullOrWhiteSpace(httpResponse.Headers["Cache-Control"]))
                    httpResponse.Headers["Cache-Control"] = "no-cache";
                httpResponse.Headers["X-Accel-Buffering"] = "no";

                var buffer = new byte[16 * 1024];
                int bytesRead;
                while ((bytesRead = await result.Content.ReadAsync(
                            buffer.AsMemory(),
                            cancellationToken)) > 0)
                {
                    await httpResponse.Body.WriteAsync(
                        buffer.AsMemory(0, bytesRead),
                        cancellationToken);
                    await httpResponse.Body.FlushAsync(cancellationToken);
                }
            }
            else
            {
                await result.Content.CopyToAsync(httpResponse.Body, cancellationToken);
            }

            return Results.Empty;
        }).RequireRateLimiting(RateLimitingConfiguration.PlaygroundPolicy);

        return endpoints;
    }

    private static IResult InvalidRequest(string message) =>
        Results.BadRequest(new
        {
            error = new
            {
                message,
                type = "invalid_request_error"
            }
        });

    private static IResult PayloadTooLarge() =>
        Results.Problem(
            "Request body exceeds the configured gateway limit.",
            statusCode: StatusCodes.Status413PayloadTooLarge);

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId)
    {
        if (Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId) &&
            userId != Guid.Empty)
        {
            return true;
        }

        userId = Guid.Empty;
        return false;
    }
}