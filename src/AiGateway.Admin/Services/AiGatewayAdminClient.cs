using System.Net.Http.Json;
using System.Text.Json;

namespace AiGateway.Admin.Services;

public sealed class AiGatewayAdminClient(HttpClient httpClient) : IAiGatewayAdminClient
{
    public async Task<IReadOnlyList<PlaygroundModel>> GetPlaygroundModelsAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<PlaygroundModel>>("account/playground/models", cancellationToken) ?? [];

    public async Task StreamPlaygroundAsync(
        string model,
        IReadOnlyList<PlaygroundChatMessage> messages,
        Func<string, Task> onDelta,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentNullException.ThrowIfNull(messages);
        ArgumentNullException.ThrowIfNull(onDelta);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "account/playground/chat/completions")
        {
            Content = JsonContent.Create(new
            {
                model,
                messages = messages.Select(message => new
                {
                    role = message.Role,
                    content = message.Content
                }),
                stream = true
            })
        };

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Playground request failed with HTTP {(int)response.StatusCode}: {detail}",
                null,
                response.StatusCode);
        }

        var mediaType = response.Content.Headers.ContentType?.MediaType;
        if (!string.Equals(mediaType, "text/event-stream", StringComparison.OrdinalIgnoreCase))
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"The Playground expected a server-sent event stream but received '{mediaType ?? "no content type"}': {detail}");
        }

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(responseStream);
        var dataLines = new List<string>();

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (line.Length == 0)
            {
                await DispatchEventAsync(dataLines, onDelta, cancellationToken);
                dataLines.Clear();
                continue;
            }

            if (line.StartsWith("data:", StringComparison.Ordinal))
                dataLines.Add(line[5..].TrimStart());
        }

        await DispatchEventAsync(dataLines, onDelta, cancellationToken);
    }

    private static async Task DispatchEventAsync(
        IReadOnlyCollection<string> dataLines,
        Func<string, Task> onDelta,
        CancellationToken cancellationToken)
    {
        if (dataLines.Count == 0)
            return;

        cancellationToken.ThrowIfCancellationRequested();

        var payload = string.Join("\n", dataLines);
        if (string.Equals(payload, "[DONE]", StringComparison.Ordinal))
            return;

        using var document = JsonDocument.Parse(payload);
        var root = document.RootElement;

        if (root.TryGetProperty("error", out var error))
        {
            var message = error.ValueKind == JsonValueKind.Object &&
                          error.TryGetProperty("message", out var errorMessage)
                ? errorMessage.GetString()
                : error.ToString();

            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? "The upstream provider returned a streaming error."
                    : message);
        }

        if (!root.TryGetProperty("choices", out var choices) ||
            choices.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        foreach (var choice in choices.EnumerateArray())
        {
            if (!choice.TryGetProperty("delta", out var delta) ||
                delta.ValueKind != JsonValueKind.Object ||
                !delta.TryGetProperty("content", out var content) ||
                content.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var text = content.GetString();
            if (!string.IsNullOrEmpty(text))
                await onDelta(text);
        }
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

    public async Task<IReadOnlyList<AccountOfferSummary>> GetAccountOffersAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<AccountOfferSummary>>("account/offers", cancellationToken) ?? [];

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

    public async Task<IReadOnlyList<AccountUserSummary>> GetAccountUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetFromJsonAsync<AccountUsersResponse>(
            "internal/users", cancellationToken);
        return response?.Users ?? [];
    }

    public async Task ApproveAccountUserAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            $"internal/users/{userId}/approve", content: null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RejectAccountUserAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            $"internal/users/{userId}/reject", content: null, cancellationToken);
        response.EnsureSuccessStatusCode();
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
