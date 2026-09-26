using System.Net.Http.Json;
using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class OpenAiCompatibleProviderDiscovery : IProviderDiscovery
{
    private readonly IProviderRegistry _registry;
    private readonly IHttpClientFactory _httpClientFactory;

    public OpenAiCompatibleProviderDiscovery(
        IProviderRegistry registry,
        IHttpClientFactory httpClientFactory)
    {
        _registry = registry;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IReadOnlyCollection<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = _registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!provider.Enabled || !provider.DiscoveryEnabled)
            return Array.Empty<DiscoveredModel>();

        if (provider.Protocol != ProviderProtocol.OpenAiCompatible || provider.BaseUrl is null)
            return Array.Empty<DiscoveredModel>();

        using var client = _httpClientFactory.CreateClient("provider-discovery");
        client.BaseAddress = provider.BaseUrl;

        using var response = await client.GetAsync("models", cancellationToken);
        response.EnsureSuccessStatusCode();

        var document = await response.Content.ReadFromJsonAsync<OpenAiModelsResponse>(
            cancellationToken);

        return document?.Data?
            .Where(model => !string.IsNullOrWhiteSpace(model.Id))
            .Select(model => new DiscoveredModel(provider.Id, model.Id!))
            .ToArray()
            ?? Array.Empty<DiscoveredModel>();
    }

    private sealed record OpenAiModelsResponse(
        IReadOnlyList<OpenAiModel>? Data);

    private sealed record OpenAiModel(
        string? Id);
}
