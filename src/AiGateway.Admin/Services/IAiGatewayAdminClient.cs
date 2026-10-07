namespace AiGateway.Admin.Services;

public interface IAiGatewayAdminClient
{
    Task<CatalogSyncResult> SynchronizeCatalogAsync(CancellationToken cancellationToken = default);

    Task<OfferSyncResult> SynchronizeOffersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProviderCredentialStatus>> GetProviderCredentialsAsync(CancellationToken cancellationToken = default);

    Task SetProviderCredentialAsync(string providerId, string apiKey, CancellationToken cancellationToken = default);

    Task RemoveProviderCredentialAsync(string providerId, CancellationToken cancellationToken = default);
}

public sealed record ModelSyncResult(
    int ProvidersProcessed,
    int ModelsDiscovered,
    int ModelsAdded,
    int ModelsReactivated,
    int ModelsMarkedUnavailable);

public sealed record CatalogSyncResult(
    ModelSyncResult Models,
    OfferSyncResult Offers);

public sealed record OfferSyncResult(
    int ProvidersProcessed,
    int OffersDiscovered,
    int OffersAdded,
    int OffersUpdated,
    int OffersMarkedUnavailable);

public sealed record ProviderCredentialStatus(
    string Id,
    string Name,
    bool CredentialConfigured);
