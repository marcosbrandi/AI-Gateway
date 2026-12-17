using System.Security.Claims;
using AiGateway.Domain.Health;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public static class AccountOffersEndpoints
{
    public static IEndpointRouteBuilder MapAccountOffersEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/account/offers", async (
            ClaimsPrincipal principal,
            IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!CurrentUserClaims.TryGetLocalUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            var providers = await db.Providers.AsNoTracking().ToDictionaryAsync(
                item => item.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var models = await db.DiscoveredModels.AsNoTracking().ToDictionaryAsync(
                item => $"{item.ProviderId}\u001f{item.ModelId}",
                StringComparer.OrdinalIgnoreCase,
                cancellationToken);
            var settings = await db.UserProviderConfigurations.AsNoTracking()
                .Where(item => item.UserId == userId)
                .ToDictionaryAsync(item => item.ProviderId, cancellationToken);
            var credentials = await db.ProviderCredentials.AsNoTracking()
                .Where(item => item.UserId == userId)
                .ToDictionaryAsync(item => item.ProviderId, cancellationToken);
            var health = await db.ProviderHealth.AsNoTracking().ToDictionaryAsync(
                item => item.ProviderId, StringComparer.OrdinalIgnoreCase, cancellationToken);
            var offers = await db.ProviderOffers.AsNoTracking()
                .OrderBy(item => item.ProviderId)
                .ThenBy(item => item.ModelId)
                .ThenBy(item => item.PeerId)
                .ToListAsync(cancellationToken);

            var result = offers.Select(offer =>
            {
                providers.TryGetValue(offer.ProviderId, out var provider);
                models.TryGetValue($"{offer.ProviderId}\u001f{offer.ModelId}", out var model);
                settings.TryGetValue(offer.ProviderId, out var setting);
                credentials.TryGetValue(offer.ProviderId, out var credential);
                health.TryGetValue(offer.ProviderId, out var providerHealth);

                var providerEnabled = provider?.Enabled ?? false;
                var accountEnabled = setting?.IsEnabled ?? false;
                var credentialConfigured = credential?.IsActive ?? false;
                var modelAvailable = model?.State == ModelDiscoveryState.Available;
                var healthStatus = providerHealth?.Status.ToString() ?? "Unknown";

                return new AccountOfferItem(
                    offer.Id,
                    offer.ProviderId,
                    provider?.Name ?? offer.ProviderId,
                    offer.ModelId,
                    model?.CanonicalModelId ?? offer.ModelId,
                    model?.State.ToString() ?? "Not discovered",
                    model?.Capabilities.ToString() ?? "Unknown",
                    offer.PricingClass.ToString(),
                    offer.AllowanceType.ToString(),
                    offer.Price,
                    offer.PriceCurrency,
                    offer.PriceUnit,
                    offer.InputPrice,
                    offer.OutputPrice,
                    offer.CachedInputPrice,
                    offer.TrustScore,
                    offer.PeerId,
                    offer.NetworkId,
                    offer.State.ToString(),
                    offer.DiscoveredAt,
                    offer.LastObservedAt,
                    providerEnabled,
                    accountEnabled,
                    credentialConfigured,
                    credential?.ValidationStatus.ToString() ?? "Missing",
                    healthStatus,
                    providerEnabled && accountEnabled && credentialConfigured && modelAvailable &&
                    offer.State == ProviderOfferState.Available &&
                    providerHealth?.Status is not (ProviderHealthStatus.Unhealthy or ProviderHealthStatus.Retired));
            }).ToArray();

            return Results.Ok(result);
        })
        .RequireAuthorization("ApprovedAccount")
        .RequireRateLimiting(RateLimitingConfiguration.AccountPolicy);

        return endpoints;
    }
}

public sealed record AccountOfferItem(
    Guid Id,
    string ProviderId,
    string ProviderName,
    string ModelId,
    string CanonicalModelId,
    string ModelState,
    string Capabilities,
    string PricingClass,
    string AllowanceType,
    decimal? Price,
    string? PriceCurrency,
    string? PriceUnit,
    decimal? InputPrice,
    decimal? OutputPrice,
    decimal? CachedInputPrice,
    int? TrustScore,
    string? PeerId,
    string? NetworkId,
    string OfferState,
    DateTimeOffset DiscoveredAt,
    DateTimeOffset LastObservedAt,
    bool ProviderEnabled,
    bool AccountProviderEnabled,
    bool CredentialConfigured,
    string CredentialStatus,
    string HealthStatus,
    bool SetupReady);
