using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

/// <summary>Authenticated administrative API for the isolated external catalog.</summary>
public static class ExternalCatalogAdminEndpoints
{
    public static IEndpointRouteBuilder MapExternalCatalogAdmin(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/catalog/initialization-status", async (
            [FromServices] IExternalCatalogSourceStateReader reader,
            CancellationToken cancellationToken) =>
        {
            var state = await reader.GetAsync(
                ModelsDevCatalogParser.SourceId, cancellationToken);

            var status = state is null
                ? "unavailable"
                : state.ActiveSnapshotId is not null
                    ? "ready"
                    : !state.Enabled
                        ? "unavailable"
                        : state.LatestRunStatus is "Pending" or "Running"
                            ? "initializing"
                            : state.LatestRunStatus is "Failed" or "Cancelled"
                                ? "failed"
                                : "initializing";

            return Results.Ok(new { status });
        }).AllowAnonymous()
            .RequireRateLimiting(RateLimitingConfiguration.AuthPolicy)
            .WithName("GetCatalogInitializationStatus");

        var catalog = endpoints.MapGroup("/internal/external-catalog")
            .RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.ExpensivePolicy);
        var admin = endpoints.MapGroup("/internal/external-catalog")
            .RequireAuthorization("Admin")
            .RequireRateLimiting(RateLimitingConfiguration.ExpensivePolicy);

        admin.MapGet("", async (
            [FromServices] IExternalCatalogSourceStateReader reader,
            CancellationToken cancellationToken) =>
            Results.Ok(await reader.ListAsync(cancellationToken)));

        catalog.MapGet("/providers", async (string? q, [FromServices] IDbContextFactory<AiGatewayDbContext> factory, CancellationToken ct, int page = 1, int pageSize = 50) =>
        {
            if (!ValidPage(page, pageSize)) return Results.BadRequest(new { error = "Invalid pagination." });
            await using var db = await factory.CreateDbContextAsync(ct);
            var snapshotId = await ActiveSnapshotAsync(db, ct);
            if (snapshotId is null) return Results.Ok(new { items = Array.Empty<object>(), page, pageSize, totalCount = 0 });
            var providers = await db.ExternalCatalogProviders.AsNoTracking().Where(x => x.SnapshotId == snapshotId)
                .Select(x => new { x.ExternalProviderId, x.Name }).ToListAsync(ct);
            var counts = await db.ExternalCatalogProviderModels.AsNoTracking().Where(x => x.SnapshotId == snapshotId)
                .GroupBy(x => x.ExternalProviderId).Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count, ct);
            var filtered = providers.Where(x => string.IsNullOrWhiteSpace(q) ||
                    x.ExternalProviderId.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    (x.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                .OrderBy(x => x.Name ?? x.ExternalProviderId, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.ExternalProviderId, StringComparer.Ordinal).ToArray();
            var pageProviders = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
            var providerIds = pageProviders.Select(x => x.ExternalProviderId).ToArray();
            var providerModels = await db.ExternalCatalogProviderModels.AsNoTracking()
                .Where(x => x.SnapshotId == snapshotId && providerIds.Contains(x.ExternalProviderId))
                .Select(x => new { x.ExternalProviderId, x.ExternalModelId, x.CanonicalModelId }).ToListAsync(ct);
            var pageModelIds = providerModels
                .Select(x => x.CanonicalModelId ?? x.ExternalModelId)
                .Distinct(StringComparer.Ordinal).ToArray();
            var modelNames = await db.ExternalCatalogIndependentModels.AsNoTracking()
                .Where(x => x.SnapshotId == snapshotId &&
                            pageModelIds.Contains(x.ExternalModelId))
                .Select(x => new { x.ExternalModelId, x.Name })
                .ToDictionaryAsync(x => x.ExternalModelId, ct);
            var modelsByProvider = providerModels.GroupBy(x => x.ExternalProviderId)
                .ToDictionary(g => g.Key, g => g.Select(x =>
                {
                    var id = x.CanonicalModelId ?? x.ExternalModelId;
                    var name = modelNames.TryGetValue(id, out var model) ? model.Name ?? id : id;
                    return new { modelId = id, name };
                }).DistinctBy(x => x.modelId, StringComparer.Ordinal).OrderBy(x => x.name, StringComparer.OrdinalIgnoreCase).ToArray());
            var items = pageProviders.Select(x => new
            {
                providerId = x.ExternalProviderId,
                name = x.Name ?? x.ExternalProviderId,
                modelCount = modelsByProvider.GetValueOrDefault(x.ExternalProviderId)?.Length ?? 0,
                models = modelsByProvider.GetValueOrDefault(x.ExternalProviderId) ?? []
            });
            return Results.Ok(new { items, page, pageSize, totalCount = filtered.Length });
        }).WithName("ListModelsDevProviders");

        catalog.MapGet("/providers/{providerId}/models", async (string providerId, [FromServices] IDbContextFactory<AiGatewayDbContext> factory, CancellationToken ct) =>
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            var snapshotId = await ActiveSnapshotAsync(db, ct);
            if (snapshotId is null) return Results.Ok(Array.Empty<object>());
            if (!await db.ExternalCatalogProviders.AsNoTracking().AnyAsync(x => x.SnapshotId == snapshotId && x.ExternalProviderId == providerId, ct))
                return Results.NotFound(new { error = $"Provider '{providerId}' was not found in the active models.dev snapshot." });
            var rows = await db.ExternalCatalogProviderModels.AsNoTracking()
                .Where(x => x.SnapshotId == snapshotId && x.ExternalProviderId == providerId)
                .Select(x => new { x.ExternalModelId, x.CanonicalModelId }).ToListAsync(ct);
            var rowModelIds = rows
                .Select(x => x.CanonicalModelId ?? x.ExternalModelId)
                .Distinct(StringComparer.Ordinal).ToArray();
            var names = await db.ExternalCatalogIndependentModels.AsNoTracking()
                .Where(x => x.SnapshotId == snapshotId &&
                            rowModelIds.Contains(x.ExternalModelId))
                .Select(x => new { x.ExternalModelId, x.Name }).ToDictionaryAsync(x => x.ExternalModelId, ct);
            var items = rows.Select(x =>
                {
                    var id = x.CanonicalModelId ?? x.ExternalModelId;
                    var name = names.TryGetValue(id, out var model) ? model.Name ?? id : id;
                    return new { modelId = id, name };
                }).DistinctBy(x => x.modelId, StringComparer.Ordinal)
                .OrderBy(x => x.name, StringComparer.OrdinalIgnoreCase).ThenBy(x => x.modelId, StringComparer.Ordinal).ToArray();
            return Results.Ok(items);
        }).WithName("ListModelsDevProviderModels");

        catalog.MapGet("/models", async (string? q, [FromServices] IDbContextFactory<AiGatewayDbContext> factory, CancellationToken ct, int page = 1, int pageSize = 50) =>
        {
            if (!ValidPage(page, pageSize)) return Results.BadRequest(new { error = "Invalid pagination." });
            await using var db = await factory.CreateDbContextAsync(ct);
            var snapshotId = await ActiveSnapshotAsync(db, ct);
            if (snapshotId is null) return Results.Ok(new { items = Array.Empty<object>(), page, pageSize, totalCount = 0 });
            var independent = await db.ExternalCatalogIndependentModels.AsNoTracking().Where(x => x.SnapshotId == snapshotId)
                .Select(x => new { x.ExternalModelId, x.Name }).ToListAsync(ct);
            var providerModels = await db.ExternalCatalogProviderModels.AsNoTracking().Where(x => x.SnapshotId == snapshotId)
                .Select(x => new { x.ExternalProviderId, x.ExternalModelId, x.CanonicalModelId }).ToListAsync(ct);
            var names = independent.ToDictionary(x => x.ExternalModelId, x => x.Name ?? x.ExternalModelId, StringComparer.Ordinal);
            var providerNames = await db.ExternalCatalogProviders.AsNoTracking().Where(x => x.SnapshotId == snapshotId)
                .Select(x => new { x.ExternalProviderId, x.Name })
                .ToDictionaryAsync(x => x.ExternalProviderId, x => x.Name ?? x.ExternalProviderId, ct);
            var associations = providerModels.GroupBy(x => x.CanonicalModelId ?? x.ExternalModelId, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ExternalProviderId).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToArray(), StringComparer.Ordinal);
            var rows = names.Keys.Concat(associations.Keys).Distinct(StringComparer.Ordinal)
                .Where(id => string.IsNullOrWhiteSpace(q) || id.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    (names.TryGetValue(id, out var name) && name.Contains(q, StringComparison.OrdinalIgnoreCase)))
                .Select(id =>
                {
                    var providerIds = associations.GetValueOrDefault(id) ?? [];
                    var providers = providerIds.Select(providerId => new
                    {
                        providerId,
                        name = providerNames.GetValueOrDefault(providerId, providerId)
                    }).ToArray();
                    return new { modelId = id, name = names.GetValueOrDefault(id, id), providerCount = providers.Length, providers };
                })
                .OrderBy(x => x.name, StringComparer.OrdinalIgnoreCase).ThenBy(x => x.modelId, StringComparer.Ordinal).ToArray();
            return Results.Ok(new { items = rows.Skip((page - 1) * pageSize).Take(pageSize), page, pageSize, totalCount = rows.Length });
        }).WithName("ListModelsDevModels");

        catalog.MapGet("/models/{modelId}/providers", async (string modelId, [FromServices] IDbContextFactory<AiGatewayDbContext> factory, CancellationToken ct) =>
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            var snapshotId = await ActiveSnapshotAsync(db, ct);
            if (snapshotId is null) return Results.Ok(Array.Empty<object>());
            var rows = await (from model in db.ExternalCatalogProviderModels.AsNoTracking()
                join provider in db.ExternalCatalogProviders.AsNoTracking()
                    on new { model.SnapshotId, model.ExternalProviderId } equals new { provider.SnapshotId, provider.ExternalProviderId }
                where model.SnapshotId == snapshotId &&
                    (model.CanonicalModelId == modelId || (model.CanonicalModelId == null && model.ExternalModelId == modelId))
                orderby provider.Name, provider.ExternalProviderId
                select new { providerId = provider.ExternalProviderId, name = provider.Name ?? provider.ExternalProviderId })
                .ToListAsync(ct);
            return Results.Ok(rows.DistinctBy(x => x.providerId, StringComparer.Ordinal));
        }).WithName("ListModelsDevModelProviders");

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

    private static bool ValidPage(int page, int pageSize) => page >= 1 && pageSize is >= 1 and <= 100;

    private static async Task<Guid?> ActiveSnapshotAsync(AiGatewayDbContext db, CancellationToken ct)
    {
        var source = await db.ExternalCatalogSources.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == ModelsDevCatalogParser.SourceId, ct);
        if (source?.ActiveSnapshotId is not Guid id) return null;
        return await db.ExternalCatalogSnapshots.AsNoTracking()
            .AnyAsync(x => x.Id == id && x.SourceId == ModelsDevCatalogParser.SourceId &&
                           x.Status == ExternalCatalogSnapshotStatus.Published, ct) ? id : null;
    }

    public sealed record EnqueueExternalCatalogSynchronizationRequest(string? SourceId);
}
