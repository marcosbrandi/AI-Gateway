using AiGateway.Application.Catalog;
using AiGateway.Application.Models;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Models;

public sealed class ModelCatalogSynchronizer(
    IProviderRegistry providerRegistry,
    IProviderDiscovery providerDiscovery,
    IModelClassifier classifier,
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    ICatalogSynchronizationGate synchronizationGate)
    : IModelCatalogSynchronizer
{
    public Task<ModelCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken) =>
        synchronizationGate.ExecuteAsync(
            SynchronizeCoreAsync,
            cancellationToken);

    private async Task<ModelCatalogSyncResult> SynchronizeCoreAsync(
        CancellationToken cancellationToken)
    {
        var providers = providerRegistry
            .GetAll()
            .Where(provider => provider.Enabled && provider.DiscoveryEnabled)
            .ToArray();

        var providersProcessed = 0;
        var providersFailed = 0;
        var providersSkipped = 0;
        var modelsDiscovered = 0;
        var modelsAdded = 0;
        var modelsReactivated = 0;
        var modelsMarkedUnavailable = 0;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        foreach (var provider in providers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = await providerDiscovery.DiscoverAsync(
                provider.Id,
                cancellationToken);

            providersProcessed++;

            if (result.Status == DiscoveryStatus.Failed)
            {
                providersFailed++;
                continue;
            }

            if (result.Status == DiscoveryStatus.Skipped)
            {
                providersSkipped++;
                continue;
            }

            var discovered = result.Items;
            var discoveredIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // A successful HTTP response is not a valid catalog snapshot if it
            // contains duplicate provider-scoped model identities. Reject the
            // provider result before mutating persisted state.
            if (discovered.Any(model => !discoveredIds.Add(model.ModelId)))
            {
                providersFailed++;
                continue;
            }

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
            providersFailed,
            providersSkipped,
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
        if (discovered.HasDiscoveryMetadata)
        {
            target.SetClassification(
                discovered.Capabilities,
                discovered.PricingClass,
                discovered.AllowanceType,
                true);
            return;
        }

        var classification = classifier.Classify(provider, discovered.ModelId);
        target.SetClassification(
            classification.Capabilities,
            classification.PricingClass,
            classification.AllowanceType);
    }
}
