using AiGateway.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace AiGateway.Api;

/// <summary>Authenticated administrative API for the isolated external catalog.</summary>
public static class ExternalCatalogAdminEndpoints
{
    public static IEndpointRouteBuilder MapExternalCatalogAdmin(
        this IEndpointRouteBuilder endpoints)
    {
        var admin = endpoints.MapGroup("/internal/external-catalog")
            .RequireAuthorization("Admin");

        admin.MapGet("", async (
            [FromServices] IExternalCatalogSourceStateReader reader,
            CancellationToken cancellationToken) =>
            Results.Ok(await reader.ListAsync(cancellationToken)));

        admin.MapGet("/runs", async (
            [FromServices] IExternalCatalogSyncRunReader reader,
            string? sourceId,
            CancellationToken cancellationToken,
            int page = 1,
            int pageSize = 20) =>
        {
            if (page < 1 || pageSize is < 1 or > 100 ||
                (long)(page - 1) * pageSize > int.MaxValue)
                return Results.BadRequest(new
                {
                    error = "page must be >= 1, pageSize must be between 1 and 100, and the resulting offset must fit the supported range."
                });

            return Results.Ok(await reader.ListAsync(
                sourceId, page, pageSize, cancellationToken));
        }).WithName("ListExternalCatalogRuns");

        admin.MapGet("/runs/{runId:guid}", async (
            Guid runId,
            [FromServices] IExternalCatalogSyncRunReader reader,
            CancellationToken cancellationToken) =>
        {
            var run = await reader.GetAsync(runId, cancellationToken);
            return run is null
                ? Results.NotFound(new { error = $"Run '{runId}' was not found." })
                : Results.Ok(run);
        }).WithName("GetExternalCatalogRun");

        admin.MapPost("/synchronize", async (
            EnqueueExternalCatalogSynchronizationRequest request,
            [FromServices] IExternalCatalogSourceStateReader sourceReader,
            [FromServices] IExternalCatalogSyncRunStore runStore,
            [FromServices] IExternalCatalogSyncRunReader runReader,
            [FromServices] IEnumerable<IExternalCatalogSourceFetcher> fetchers,
            CancellationToken cancellationToken) =>
        {
            var sourceId = request.SourceId?.Trim();
            if (string.IsNullOrWhiteSpace(sourceId))
                return Results.BadRequest(new { error = "sourceId is required." });

            var source = await sourceReader.GetAsync(sourceId, cancellationToken);
            if (source is null)
                return Results.NotFound(new { error = $"Source '{sourceId}' was not found." });
            if (!source.Enabled)
                return Results.Conflict(new { error = $"Source '{sourceId}' is disabled." });
            if (!fetchers.Any(fetcher => string.Equals(
                    fetcher.SourceId, sourceId, StringComparison.OrdinalIgnoreCase)))
                return Results.Conflict(new
                {
                    error = $"No synchronization adapter is registered for source '{sourceId}'."
                });

            var runId = await runStore.EnqueueAsync(sourceId, cancellationToken);
            if (runId is null)
            {
                source = await sourceReader.GetAsync(sourceId, cancellationToken);
                if (source is null)
                    return Results.NotFound(new { error = $"Source '{sourceId}' was not found." });
                if (!source.Enabled)
                    return Results.Conflict(new { error = $"Source '{sourceId}' is disabled." });
                return Results.Conflict(new { error = "The synchronization request could not be queued." });
            }

            var statusUrl = $"/internal/external-catalog/runs/{runId.Value}";
            var run = await runReader.GetAsync(runId.Value, cancellationToken);
            return Results.Accepted(statusUrl, new
            {
                runId = runId.Value,
                status = run?.Status ?? "Pending",
                statusUrl
            });
        });

        return endpoints;
    }

    public sealed record EnqueueExternalCatalogSynchronizationRequest(string? SourceId);
}
