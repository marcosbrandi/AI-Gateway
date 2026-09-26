using System.Net.Http.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class OpenAiCompatibleProviderDiscovery : IProviderDiscovery
{
    private readonly IProviderRegistry _registry;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IProviderCredentialStore _credentials;

    public OpenAiCompatibleProviderDiscovery(
        IProviderRegistry registry,
        IHttpClientFactory httpClientFactory,
        IProviderCredentialStore credentials)
    {
        _registry = registry;
        _httpClientFactory = httpClientFactory;
        _credentials = credentials;
    }

    public async Task<IReadOnlyCollection<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = _registry.Get(providerId)
            ?? throw new InvalidOperationException(
                $"Provider '{providerId}' was not found.");

        if (!provider.Enabled || !provider.DiscoveryEnabled)
            return Array.Empty<DiscoveredModel>();

        if (provider.Protocol != ProviderProtocol.OpenAiCompatible ||
            provider.BaseUrl is null)
            return Array.Empty<DiscoveredModel>();

        if (provider.DiscoveryMode != ProviderDiscoveryMode.OpenAiModelsEndpoint)
            return Array.Empty<DiscoveredModel>();

        var modelsPath = provider.ModelsPath ?? "models";

        using var client = _httpClientFactory.CreateClient("provider-discovery");
        client.BaseAddress = provider.BaseUrl;

        var credential = await _credentials.GetAsync(provider.Id, cancellationToken);
        if (string.IsNullOrWhiteSpace(credential))
            return Array.Empty<DiscoveredModel>();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credential);

        using var response = await client.GetAsync(modelsPath, cancellationToken);
        response.EnsureSuccessStatusCode();

        var document = await response.Content.ReadFromJsonAsync<OpenAiModelsResponse>(
            cancellationToken);

        return document?.Data?
            .Where(model => !string.IsNullOrWhiteSpace(model.Id))
            .Select(model => new DiscoveredModel(
                provider.Id,
                model.Id!,
                provider.VendorHint ?? provider.Id,
                model.Id!))
            .ToArray()
            ?? Array.Empty<DiscoveredModel>();
    }

    private sealed record OpenAiModelsResponse(
        IReadOnlyList<OpenAiModel>? Data);

    private sealed record OpenAiModel(
        string? Id);
}
