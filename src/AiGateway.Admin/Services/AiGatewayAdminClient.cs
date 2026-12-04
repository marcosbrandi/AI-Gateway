using System.Net.Http.Json;

namespace AiGateway.Admin.Services;

public sealed class AiGatewayAdminClient(HttpClient httpClient) : IAiGatewayAdminClient
{
    public async Task<IReadOnlyList<PlaygroundModel>> GetPlaygroundModelsAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<PlaygroundModel>>("account/playground/models", cancellationToken) ?? [];

    public async Task<string> ExecutePlaygroundAsync(
        string model,
        IReadOnlyList<PlaygroundChatMessage> messages,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentNullException.ThrowIfNull(messages);

        using var response = await httpClient.PostAsJsonAsync(
            "account/playground/chat/completions",
            new
            {
                model,
                messages = messages.Select(message => new
                {
                    role = message.Role,
                    content = message.Content
                }),
                stream = false
            },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Playground request failed with HTTP {(int)response.StatusCode}: {detail}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task<DashboardMetrics> GetDashboardMetricsAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<DashboardMetrics>("account/dashboard", cancellationToken)
        ?? throw new InvalidOperationException("The Dashboard endpoint returned no result.");

    public async Task<DashboardDetailsResponse> GetDashboardDetailsAsync(string metric, CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<DashboardDetailsResponse>(
            $"account/dashboard/details/{Uri.EscapeDataString(metric)}", cancellationToken)
        ?? throw new InvalidOperationException("The Dashboard detail endpoint returned no result.");

    public async Task<IReadOnlyList<GatewayApiKeySummary>> GetGatewayApiKeysAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<GatewayApiKeySummary>>("account/api-keys", cancellationToken) ?? [];

    public async Task<GatewayApiKeyCreated> CreateGatewayApiKeyAsync(string name, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("account/api-keys", new { name }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GatewayApiKeyCreated>(cancellationToken)
            ?? throw new InvalidOperationException("The Gateway API key endpoint returned no result.");
    }

    public async Task RenameGatewayApiKeyAsync(Guid keyId, string name, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"account/api-keys/{keyId}/name", new { name }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RevokeGatewayApiKeyAsync(Guid keyId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"account/api-keys/{keyId}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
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
                   "account/providers",
                   cancellationToken)
               ?? [];
    }

    public async Task<ModelsDevProviderPage> GetModelsDevProvidersAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var url = $"internal/external-catalog/providers?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(query)) url += $"&q={Uri.EscapeDataString(query)}";
        return await httpClient.GetFromJsonAsync<ModelsDevProviderPage>(url, cancellationToken)
            ?? throw new InvalidOperationException("The models.dev provider catalog returned no result.");
    }

    public async Task<IReadOnlyList<ModelsDevProviderModel>> GetModelsDevProviderModelsAsync(string providerId, CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<ModelsDevProviderModel>>(
            $"internal/external-catalog/providers/{Uri.EscapeDataString(providerId)}/models", cancellationToken) ?? [];

    public async Task<ModelsDevModelPage> GetModelsDevModelsAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var url = $"internal/external-catalog/models?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(query)) url += $"&q={Uri.EscapeDataString(query)}";
        return await httpClient.GetFromJsonAsync<ModelsDevModelPage>(url, cancellationToken)
            ?? throw new InvalidOperationException("The models.dev model catalog returned no result.");
    }

    public async Task<IReadOnlyList<ModelsDevProviderReference>> GetModelsDevModelProvidersAsync(string modelId, CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<ModelsDevProviderReference>>(
            $"internal/external-catalog/models/{Uri.EscapeDataString(modelId)}/providers", cancellationToken) ?? [];

    public async Task SetProviderEnabledAsync(
        string providerId,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"account/providers/{Uri.EscapeDataString(providerId)}/enabled",
            new { enabled },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SetAllProvidersEnabledAsync(
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            "account/providers/enabled",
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
            $"account/providers/{Uri.EscapeDataString(providerId)}/credential",
            new { apiKey },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveProviderCredentialAsync(
        string providerId,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"account/providers/{Uri.EscapeDataString(providerId)}/credential",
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

    public async Task<CatalogInitializationStatus> GetCatalogInitializationStatusAsync(
        CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<CatalogInitializationStatus>(
            "catalog/initialization-status", cancellationToken)
        ?? new CatalogInitializationStatus("unavailable");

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
