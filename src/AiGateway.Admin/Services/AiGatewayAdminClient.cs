using System.Net.Http.Json;

namespace AiGateway.Admin.Services;

public sealed class AiGatewayAdminClient(HttpClient httpClient) : IAiGatewayAdminClient
{
    public async Task<CatalogSyncResult> SynchronizeCatalogAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "/internal/catalog/synchronize",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CatalogSyncResult>(
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The catalog synchronization returned no result.");
    }

    public async Task<OfferSyncResult> SynchronizeOffersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "/internal/offers/synchronize",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OfferSyncResult>(
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The offer synchronization returned no result.");
    }
}
