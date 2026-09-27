using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Models;

public sealed class ModelCatalogSynchronizer(
    IProviderRegistry providerRegistry,
    IProviderDiscovery providerDiscovery,
    IModelClassifier classifier,
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IModelCatalogSynchronizer
{
    public async Task<ModelCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken)
    {
        var providers = providerRegistry
            .GetAll()
            .Where(provider => provider.Enabled && provider.DiscoveryEnabled)
            .ToArray();

        var providersProcessed = 0;
        var modelsDiscovered = 0;
        var modelsAdded = 0;
        var modelsReactivated = 0;
        var modelsMarkedUnavailable = 0;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        foreach (var provider in providers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var discovered = await providerDiscovery.DiscoverAsync(
                provider.Id,
                cancellationToken);

            providersProcessed++;
            modelsDiscovered += discovered.Count;

            var discoveredIds = discovered
                .Select(model => model.ModelId)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var existing = await db.DiscoveredModels
                .Where(model => model.ProviderId == provider.Id)
                .ToListAsync(cancellationToken);

            foreach (var model in existing)
            {
                if (!discoveredIds.Contains(model.ModelId))
                {
                    if (model.State != ModelDiscoveryState.Unavailable)
                    {
                        model.MarkUnavailable();
                        modelsMarkedUnavailable++;
                    }

                    continue;
                }

                var identity = ModelIdentityResolver.Resolve(provider, model.ModelId);
                model.SetIdentity(identity.VendorId, identity.CanonicalModelId);

                var discoveredModel = discovered.First(discoveredModel =>
                    string.Equals(
                        discoveredModel.ModelId,
                        model.ModelId,
                        StringComparison.OrdinalIgnoreCase));

                ApplyClassification(model, provider, discoveredModel);

                if (model.State != ModelDiscoveryState.Available)
                    modelsReactivated++;

                model.MarkAvailable();
            }

            foreach (var model in discovered)
            {
                if (existing.Any(existingModel =>
                    string.Equals(
                        existingModel.ModelId,
                        model.ModelId,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                var identity = ModelIdentityResolver.Resolve(provider, model.ModelId);
                model.SetIdentity(identity.VendorId, identity.CanonicalModelId);

                ApplyClassification(model, provider, model);

                model.MarkAvailable();
                db.DiscoveredModels.Add(model);
                modelsAdded++;
            }
        }

        if (providers.Length > 0)
            await db.SaveChangesAsync(cancellationToken);

        return new ModelCatalogSyncResult(
            providersProcessed,
            modelsDiscovered,
            modelsAdded,
            modelsReactivated,
            modelsMarkedUnavailable);
    }

    private void ApplyClassification(
        DiscoveredModel target,
        Provider provider,
        DiscoveredModel discovered)
    {
        var hasDiscoveryMetadata =
            discovered.Capabilities != ModelCapabilities.Chat ||
            discovered.PricingClass != ModelPricingClass.Unknown ||
            discovered.AllowanceType != ModelAllowanceType.Unknown;

        if (hasDiscoveryMetadata)
        {
            target.SetClassification(
                discovered.Capabilities,
                discovered.PricingClass,
                discovered.AllowanceType);
            return;
        }

        var classification = classifier.Classify(provider, discovered.ModelId);
        target.SetClassification(
            classification.Capabilities,
            classification.PricingClass,
            classification.AllowanceType);
    }
}
