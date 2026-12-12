using System.Security.Claims;
using AiGateway.Application.Catalog;
using AiGateway.Application.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/account/dashboard").RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.ExpensivePolicy);

        group.MapGet("", async (
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> factory,
            [FromServices] IModelCatalog modelCatalog,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var data = await BuildDataAsync(userId, factory, modelCatalog, cancellationToken);
            return Results.Ok(new DashboardMetricsResponse(
                data.PublicProviders.Count,
                data.PublicModels.Count,
                data.OperationalProviders.Count,
                data.OperationalModels.Count,
                data.InvalidCredentials.Count));
        });

        group.MapGet("/details/{metric}", async (
            string metric,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> factory,
            [FromServices] IModelCatalog modelCatalog,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var data = await BuildDataAsync(userId, factory, modelCatalog, cancellationToken);
            var items = metric.ToLowerInvariant() switch
            {
                "public-providers" => data.PublicProviders,
                "public-models" => data.PublicModels,
                "operational-providers" => data.OperationalProviders,
                "operational-models" => data.OperationalModels,
                "invalid-credentials" => data.InvalidCredentials,
                _ => null
            };

            return items is null
                ? Results.NotFound(new { error = "Unknown dashboard metric." })
                : Results.Ok(new DashboardDetailsResponse(items, items.Count));
        });

        return endpoints;
    }

    private static async Task<DashboardData> BuildDataAsync(
        Guid userId,
        IDbContextFactory<AiGatewayDbContext> factory,
        IModelCatalog modelCatalog,
        CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);

        var source = await db.ExternalCatalogSources.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == ModelsDevCatalogParser.SourceId, cancellationToken);
        var snapshotId = source?.ActiveSnapshotId;
        if (snapshotId is not Guid activeId ||
            !await db.ExternalCatalogSnapshots.AsNoTracking().AnyAsync(
                item => item.Id == activeId &&
                        item.SourceId == ModelsDevCatalogParser.SourceId &&
                        item.Status == ExternalCatalogSnapshotStatus.Published,
                cancellationToken))
            snapshotId = null;

        var publicProviders = new List<DashboardDetailItem>();
        var publicModels = new List<DashboardDetailItem>();

        if (snapshotId is Guid publishedId)
        {
            var providerRows = await db.ExternalCatalogProviders.AsNoTracking()
                .Where(item => item.SnapshotId == publishedId)
                .Select(item => new { item.ExternalProviderId, item.Name })
                .ToListAsync(cancellationToken);
            var providerModelRows = await db.ExternalCatalogProviderModels.AsNoTracking()
                .Where(item => item.SnapshotId == publishedId)
                .Select(item => new
                {
                    item.ExternalProviderId,
                    item.ExternalModelId,
                    item.CanonicalModelId
                })
                .ToListAsync(cancellationToken);
            var independentRows = await db.ExternalCatalogIndependentModels.AsNoTracking()
                .Where(item => item.SnapshotId == publishedId)
                .Select(item => new { item.ExternalModelId, item.Name })
                .ToListAsync(cancellationToken);

            var independentNames = independentRows.ToDictionary(
                item => item.ExternalModelId,
                item => item.Name ?? item.ExternalModelId,
                StringComparer.Ordinal);
            var providerNames = providerRows.ToDictionary(
                item => item.ExternalProviderId,
                item => item.Name ?? item.ExternalProviderId,
                StringComparer.Ordinal);
            var providerAssociations = providerModelRows
                .GroupBy(item => item.CanonicalModelId ?? item.ExternalModelId, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(item => item.ExternalProviderId)
                        .Distinct(StringComparer.Ordinal)
                        .OrderBy(id => id, StringComparer.Ordinal)
                        .ToArray(),
                    StringComparer.Ordinal);
            var modelsByProvider = providerModelRows
                .GroupBy(item => item.ExternalProviderId, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(item => item.CanonicalModelId ?? item.ExternalModelId)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray(),
                    StringComparer.Ordinal);

            publicProviders = providerRows
                .OrderBy(item => item.Name ?? item.ExternalProviderId, StringComparer.OrdinalIgnoreCase)
                .Select(item => new DashboardDetailItem(
                    item.Name ?? item.ExternalProviderId,
                    item.ExternalProviderId,
                    "Public catalog",
                    $"{modelsByProvider.GetValueOrDefault(item.ExternalProviderId)?.Length ?? 0} model identities"))
                .ToList();

            publicModels = independentNames.Keys
                .Concat(providerAssociations.Keys)
                .Distinct(StringComparer.Ordinal)
                .Select(modelId =>
                {
                    var providerIds = providerAssociations.GetValueOrDefault(modelId) ?? [];
                    var providerLabels = providerIds.Select(providerId =>
                        providerNames.GetValueOrDefault(providerId, providerId)).ToArray();
                    return new DashboardDetailItem(
                        independentNames.GetValueOrDefault(modelId, modelId),
                        modelId,
                        $"{providerIds.Length} providers",
                        providerLabels.Length == 0 ? "No provider association in the active snapshot." : string.Join(", ", providerLabels));
                })
                .OrderBy(item => item.Title, StringComparer.OrdinalIgnoreCase)
                .ThenBy(item => item.Subtitle, StringComparer.Ordinal)
                .ToList();
        }

        var enabledProviderIds = await db.UserProviderConfigurations.AsNoTracking()
            .Where(item => item.UserId == userId && item.IsEnabled)
            .Select(item => item.ProviderId)
            .ToListAsync(cancellationToken);
        var configuredProviderIds = await db.ProviderCredentials.AsNoTracking()
            .Where(item => item.UserId == userId && item.IsActive)
            .Select(item => item.ProviderId)
            .ToListAsync(cancellationToken);
        var eligibleProviderIds = enabledProviderIds.Intersect(
            configuredProviderIds, StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var operationalProviderRows = await db.Providers.AsNoTracking()
            .Where(provider => provider.Enabled && eligibleProviderIds.Contains(provider.Id))
            .Select(provider => new { provider.Id, provider.Name })
            .OrderBy(provider => provider.Name)
            .ToListAsync(cancellationToken);
        var activeCredentials = await db.ProviderCredentials.AsNoTracking()
            .Where(item => item.UserId == userId && item.IsActive)
            .ToDictionaryAsync(item => item.ProviderId, cancellationToken);

        var operationalProviders = operationalProviderRows.Select(provider =>
        {
            activeCredentials.TryGetValue(provider.Id, out var credential);
            var status = credential?.ValidationStatus.ToString() ?? "Missing";
            return new DashboardDetailItem(
                provider.Name,
                provider.Id,
                status,
                "Enabled for this user and has this user's own configured API key.");
        }).ToList();

        var providerNameLookup = operationalProviderRows.ToDictionary(
            provider => provider.Id,
            provider => provider.Name,
            StringComparer.OrdinalIgnoreCase);
        var availableModels = await modelCatalog.GetAvailableAsync(cancellationToken);
        var operationalModels = availableModels
            .Where(model => eligibleProviderIds.Contains(model.ProviderId) &&
                            providerNameLookup.ContainsKey(model.ProviderId))
            .GroupBy(model => string.IsNullOrWhiteSpace(model.CanonicalModelId)
                ? model.ModelId
                : model.CanonicalModelId, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var providers = group.Select(model => model.ProviderId)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(providerId => providerId, StringComparer.OrdinalIgnoreCase)
                    .Select(providerId => providerNameLookup.GetValueOrDefault(providerId, providerId))
                    .ToArray();
                return new DashboardDetailItem(
                    group.Key,
                    $"{providers.Length} providers",
                    "Operational",
                    string.Join(", ", providers));
            })
            .OrderBy(item => item.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var invalidCredentialRows = await db.ProviderCredentials.AsNoTracking()
            .Where(item => item.UserId == userId &&
                           item.IsActive &&
                           item.ValidationStatus == ProviderCredentialValidationStatus.Invalid)
            .Join(
                db.Providers.AsNoTracking(),
                credential => credential.ProviderId,
                provider => provider.Id,
                (credential, provider) => new
                {
                    providerId = provider.Id,
                    providerName = provider.Name,
                    credential.ValidationMessage,
                    credential.LastValidatedAt
                })
            .OrderBy(item => item.providerName)
            .ToListAsync(cancellationToken);
        var invalidCredentials = invalidCredentialRows.Select(item => new DashboardDetailItem(
            item.providerName,
            item.providerId,
            "Invalid",
            item.ValidationMessage ?? $"Last rejected at {item.LastValidatedAt:O}"))
            .ToList();

        return new DashboardData(
            publicProviders,
            publicModels,
            operationalProviders,
            operationalModels,
            invalidCredentials);
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private sealed record DashboardData(
        IReadOnlyList<DashboardDetailItem> PublicProviders,
        IReadOnlyList<DashboardDetailItem> PublicModels,
        IReadOnlyList<DashboardDetailItem> OperationalProviders,
        IReadOnlyList<DashboardDetailItem> OperationalModels,
        IReadOnlyList<DashboardDetailItem> InvalidCredentials);
}

public sealed record DashboardMetricsResponse(
    int PublicProvidersCount,
    int PublicModelsCount,
    int OperationalProvidersCount,
    int OperationalModelsCount,
    int InvalidProviderKeysCount);

public sealed record DashboardDetailItem(
    string Title,
    string? Subtitle,
    string? Status,
    string? Description);

public sealed record DashboardDetailsResponse(
    IReadOnlyList<DashboardDetailItem> Items,
    int TotalCount);
