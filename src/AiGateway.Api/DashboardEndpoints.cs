using System.Security.Claims;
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
        var group = endpoints.MapGroup("/account/dashboard").RequireAuthorization();

        group.MapGet("", async (
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> factory,
            [FromServices] IModelCatalog modelCatalog,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            var data = await BuildDataAsync(userId, factory, modelCatalog, cancellationToken);
            return Results.Ok(new
            {
                publicProvidersCount = data.PublicProviders.Count,
                publicModelsCount = data.PublicModels.Count,
                operationalProvidersCount = data.OperationalProviders.Count,
                operationalModelsCount = data.OperationalModels.Count,
                invalidProviderKeysCount = data.InvalidCredentials.Count
            });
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
                "public-providers" => (object)data.PublicProviders,
                "public-models" => data.PublicModels,
                "operational-providers" => data.OperationalProviders,
                "operational-models" => data.OperationalModels,
                "invalid-credentials" => data.InvalidCredentials,
                _ => null
            };

            return items is null
                ? Results.NotFound(new { error = "Unknown dashboard metric." })
                : Results.Ok(new { items, totalCount = GetCount(data, metric) });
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

        var publicProviders = new List<object>();
        var publicModels = new List<object>();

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
                .Select(item => (object)new
                {
                    providerId = item.ExternalProviderId,
                    name = item.Name ?? item.ExternalProviderId,
                    modelCount = modelsByProvider.GetValueOrDefault(item.ExternalProviderId)?.Length ?? 0
                })
                .ToList();

            publicModels = independentNames.Keys
                .Concat(providerAssociations.Keys)
                .Distinct(StringComparer.Ordinal)
                .Select(modelId =>
                {
                    var providerIds = providerAssociations.GetValueOrDefault(modelId) ?? [];
                    return (object)new
                    {
                        modelId,
                        name = independentNames.GetValueOrDefault(modelId, modelId),
                        providerCount = providerIds.Length,
                        providers = providerIds.Select(providerId => new
                        {
                            providerId,
                            name = providerNames.GetValueOrDefault(providerId, providerId)
                        }).ToArray()
                    };
                })
                .OrderBy(item => item.ToString(), StringComparer.OrdinalIgnoreCase)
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
            configuredProviderIds, StringComparer.OrdinalIgnoreCase).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var operationalProviderRows = await db.Providers.AsNoTracking()
            .Where(provider => provider.Enabled && eligibleProviderIds.Contains(provider.Id))
            .Select(provider => new { provider.Id, provider.Name, provider.WebsiteUrl })
            .OrderBy(provider => provider.Name)
            .ToListAsync(cancellationToken);
        var activeCredentials = await db.ProviderCredentials.AsNoTracking()
            .Where(item => item.UserId == userId && item.IsActive)
            .ToDictionaryAsync(item => item.ProviderId, cancellationToken);

        var operationalProviders = operationalProviderRows.Select(provider =>
        {
            activeCredentials.TryGetValue(provider.Id, out var credential);
            return (object)new
            {
                providerId = provider.Id,
                name = provider.Name,
                enabled = true,
                credentialConfigured = credential is not null,
                credentialStatus = credential?.ValidationStatus.ToString() ?? "Missing"
            };
        }).ToList();

        var providerNameLookup = operationalProviderRows.ToDictionary(
            provider => provider.Id,
            provider => provider.Name,
            StringComparer.OrdinalIgnoreCase);
        var availableModels = await modelCatalog.GetAvailableAsync(cancellationToken);
        var operationalModelRows = availableModels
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
                    .Select(providerId => new
                    {
                        providerId,
                        name = providerNameLookup.GetValueOrDefault(providerId, providerId)
                    }).ToArray();
                return new
                {
                    modelId = group.Key,
                    providerCount = providers.Length,
                    providers
                };
            })
            .OrderBy(item => item.modelId, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var operationalModels = operationalModelRows.Cast<object>().ToList();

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
        var invalidCredentials = invalidCredentialRows.Cast<object>().ToList();

        return new DashboardData(
            publicProviders,
            publicModels,
            operationalProviders,
            operationalModels,
            invalidCredentials);
    }

    private static int GetCount(DashboardData data, string metric) =>
        metric.ToLowerInvariant() switch
        {
            "public-providers" => data.PublicProviders.Count,
            "public-models" => data.PublicModels.Count,
            "operational-providers" => data.OperationalProviders.Count,
            "operational-models" => data.OperationalModels.Count,
            "invalid-credentials" => data.InvalidCredentials.Count,
            _ => 0
        };

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private sealed record DashboardData(
        IReadOnlyList<object> PublicProviders,
        IReadOnlyList<object> PublicModels,
        IReadOnlyList<object> OperationalProviders,
        IReadOnlyList<object> OperationalModels,
        IReadOnlyList<object> InvalidCredentials);
}
