using System.Net.Http.Json;

namespace AiGateway.Admin.Services;

public sealed class AiGatewayAdminClient(HttpClient httpClient) : IAiGatewayAdminClient
{
    public async Task<CatalogSyncResult> SynchronizeCatalogAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "internal/catalog/synchronize",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CatalogSyncResult>(
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The catalog synchronization returned no result.");
    }

    public async Task<IReadOnlyList<ProviderCredentialStatus>> GetProviderCredentialsAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ProviderCredentialStatus>>(
                   "internal/providers/credentials",
                   cancellationToken)
               ?? [];
    }

    public async Task<IReadOnlyList<DiscoveredModelStatus>> GetDiscoveredModelsAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<DiscoveredModelStatus>>(
                   "internal/models",
                   cancellationToken)
               ?? [];
    }

    public async Task SetProviderEnabledAsync(
        string providerId,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"internal/providers/{Uri.EscapeDataString(providerId)}/enabled",
            new { enabled },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SetAllProvidersEnabledAsync(
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            "internal/providers/enabled",
            new { enabled },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SetProviderCredentialAsync(
        string providerId,
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"internal/providers/{Uri.EscapeDataString(providerId)}/credential",
            new { apiKey },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveProviderCredentialAsync(
        string providerId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"internal/providers/{Uri.EscapeDataString(providerId)}/credential",
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<OfferSyncResult> SynchronizeOffersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "internal/offers/synchronize",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OfferSyncResult>(
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The offer synchronization returned no result.");
    }

    public async Task<IReadOnlyList<ExternalCatalogSourceStatus>> GetExternalCatalogSourcesAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ExternalCatalogSourceStatus>>(
                   "internal/external-catalog",
                   cancellationToken)
               ?? [];
    }

    public async Task<ExternalCatalogSyncRunPage> GetExternalCatalogRunsAsync(
        string? sourceId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = $"?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(sourceId))
            query += $"&sourceId={Uri.EscapeDataString(sourceId)}";

        return await httpClient.GetFromJsonAsync<ExternalCatalogSyncRunPage>(
                   $"internal/external-catalog/runs{query}",
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The external catalog run history returned no result.");
    }

    public async Task<ExternalCatalogSyncRunDetails?> GetExternalCatalogRunAsync(
        Guid runId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"internal/external-catalog/runs/{runId}",
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ExternalCatalogSyncRunDetails>(
            cancellationToken);
    }

    public async Task<ExternalCatalogEnqueueResponse> EnqueueExternalCatalogSynchronizationAsync(
        string sourceId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "internal/external-catalog/synchronize",
            new { sourceId },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"External catalog synchronization could not be queued: {detail}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<ExternalCatalogEnqueueResponse>(
                   cancellationToken)
               ?? throw new InvalidOperationException(
                   "The external catalog enqueue endpoint returned no result.");
    }
}
