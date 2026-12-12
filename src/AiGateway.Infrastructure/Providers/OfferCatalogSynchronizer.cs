using AiGateway.Application.Catalog;
using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Providers;

public sealed class OfferCatalogSynchronizer(
    IProviderRegistry providerRegistry,
    IEnumerable<IOfferDiscovery> discoveries,
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    ICatalogSynchronizationGate synchronizationGate)
    : IOfferCatalogSynchronizer
{
    public Task<OfferCatalogSyncResult> SynchronizeAsync(
        CancellationToken cancellationToken) =>
        synchronizationGate.ExecuteAsync(
            SynchronizeCoreAsync,
            cancellationToken);

    private async Task<OfferCatalogSyncResult> SynchronizeCoreAsync(
        CancellationToken cancellationToken)
    {
        var providers = providerRegistry
            .GetAll()
            .Where(provider => provider.Enabled && provider.DiscoveryEnabled)
            .ToArray();

        var providersProcessed = 0;
        var providersFailed = 0;
        var providersSkipped = 0;
        var offersDiscovered = 0;
        var offersAdded = 0;
        var offersUpdated = 0;
        var offersMarkedUnavailable = 0;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        foreach (var provider in providers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var providerDiscoveries = discoveries
                .Where(discovery => discovery.CanDiscover(provider.Id))
                .ToArray();

            if (providerDiscoveries.Length == 0)
                continue;

            providersProcessed++;

            var results = await Task.WhenAll(
                providerDiscoveries.Select(discovery =>
                    discovery.DiscoverAsync(provider.Id, cancellationToken)));

            if (results.Any(result => result.Status == DiscoveryStatus.Failed))
            {
                providersFailed++;
                continue;
            }

            if (results.All(result => result.Status == DiscoveryStatus.Skipped))
            {
                providersSkipped++;
                continue;
            }

            var discovered = results
                .Where(result =>
                    result.Status is DiscoveryStatus.Success or DiscoveryStatus.Empty)
                .SelectMany(result => result.Items)
                .ToArray();

            // Multiple discovery adapters can report the same logical offer.
            // Conflicting duplicate identities make the snapshot ambiguous, so
            // reject the provider result and preserve the last-known-good catalog.
            var identities = new HashSet<ProviderOffer>(ProviderOfferIdentityComparer.Instance);
            if (discovered.Any(offer => !identities.Add(offer)))
            {
                providersFailed++;
                continue;
            }

            offersDiscovered += discovered.Length;

            var existing = await db.ProviderOffers
                .Where(offer => offer.ProviderId == provider.Id)
                .ToListAsync(cancellationToken);

            foreach (var offer in existing)
            {
                if (!discovered.Any(item => SameIdentity(item, offer)))
                {
                    if (offer.State != ProviderOfferState.Unavailable)
                    {
                        offer.MarkUnavailable();
                        offersMarkedUnavailable++;
                    }

                    continue;
                }

                var current = discovered.First(item => SameIdentity(item, offer));
                Apply(offer, current);
                offersUpdated++;
            }

            foreach (var offer in discovered)
            {
                if (existing.Any(item => SameIdentity(item, offer)))
                    continue;

                db.ProviderOffers.Add(offer);
                offersAdded++;
            }
        }

        if (providersProcessed > 0)
            await db.SaveChangesAsync(cancellationToken);

        return new OfferCatalogSyncResult(
            providersProcessed,
            providersFailed,
            providersSkipped,
            offersDiscovered,
            offersAdded,
            offersUpdated,
            offersMarkedUnavailable);
    }

    private static bool SameIdentity(ProviderOffer left, ProviderOffer right) =>
        string.Equals(left.ProviderId, right.ProviderId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.ModelId, right.ModelId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.PeerId, right.PeerId, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(left.NetworkId, right.NetworkId, StringComparison.OrdinalIgnoreCase);

    private sealed class ProviderOfferIdentityComparer : IEqualityComparer<ProviderOffer>
    {
        public static ProviderOfferIdentityComparer Instance { get; } = new();

        public bool Equals(ProviderOffer? left, ProviderOffer? right) =>
            left is not null &&
            right is not null &&
            SameIdentity(left, right);

        public int GetHashCode(ProviderOffer offer)
        {
            var hash = new HashCode();
            hash.Add(offer.ProviderId, StringComparer.OrdinalIgnoreCase);
            hash.Add(offer.ModelId, StringComparer.OrdinalIgnoreCase);
            hash.Add(offer.PeerId, StringComparer.OrdinalIgnoreCase);
            hash.Add(offer.NetworkId, StringComparer.OrdinalIgnoreCase);
            return hash.ToHashCode();
        }
    }

    private static void Apply(ProviderOffer target, ProviderOffer source)
    {
        target.UpdatePricing(
            source.PricingClass,
            source.AllowanceType,
            source.Price,
            source.PriceCurrency,
            source.PriceUnit,
            source.InputPrice,
            source.OutputPrice,
            source.CachedInputPrice);

        target.UpdateTrustScore(source.TrustScore);
        target.MarkAvailable();
    }
}
