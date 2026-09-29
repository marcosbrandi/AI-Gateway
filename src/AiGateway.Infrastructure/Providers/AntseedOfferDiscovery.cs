using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class AntseedOfferDiscovery(
    IProviderRegistry registry,
    IHttpClientFactory httpClientFactory) : IOfferDiscovery
{
    public bool CanDiscover(string providerId) =>
        string.Equals(providerId, "antseed", StringComparison.OrdinalIgnoreCase);

    public async Task<IReadOnlyCollection<ProviderOffer>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(providerId, "antseed", StringComparison.OrdinalIgnoreCase))
            return Array.Empty<ProviderOffer>();

        var provider = registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!provider.Enabled ||
            !provider.DiscoveryEnabled ||
            provider.BaseUrl is null)
            return Array.Empty<ProviderOffer>();

        using var client = httpClientFactory.CreateClient("provider-discovery");
        using var response = await client.GetAsync(
            BuildEndpointUri(provider.BaseUrl, provider.ModelsPath ?? "models"),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStreamAsync(cancellationToken));

        return AntseedOfferParser.Parse(document.RootElement);
    }

    private static Uri BuildEndpointUri(Uri baseUrl, string path) =>
        new($"{baseUrl.AbsoluteUri.TrimEnd('/')}/{path.TrimStart('/')}");
}
