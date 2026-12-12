using AiGateway.Application.Health;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AiGateway.Api;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health/live", () =>
                Results.Ok(new { status = "ok" }))
            .AllowAnonymous();

        endpoints.MapGet("/health/ready", GetReadinessAsync)
            .AllowAnonymous();

        // Keep the original route as a compatibility alias for readiness.
        endpoints.MapGet("/health", GetReadinessAsync)
            .AllowAnonymous();

        return endpoints;
    }

    private static async Task<IResult> GetReadinessAsync(
        IDatabaseReadiness databaseReadiness,
        CancellationToken cancellationToken)
    {
        var isReady = await databaseReadiness.IsReadyAsync(cancellationToken);

        return isReady
            ? Results.Ok(new
            {
                status = "ready",
                dependencies = new { database = "ok" }
            })
            : Results.Json(
                new
                {
                    status = "not_ready",
                    dependencies = new { database = "unavailable" }
                },
                statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}
