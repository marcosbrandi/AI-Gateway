using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Infrastructure.Providers;

public sealed class AntseedOfferDiscovery(
    IProviderRegistry registry,
    IHttpClientFactory httpClientFactory,
    ProviderEndpointSecurityOptions? endpointSecurity = null) : IOfferDiscovery
{
    public bool CanDiscover(string providerId) =>
        string.Equals(providerId, "antseed", StringComparison.OrdinalIgnoreCase);

    public async Task<DiscoveryResult<ProviderOffer>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(providerId, "antseed", StringComparison.OrdinalIgnoreCase))
            return DiscoveryResult<ProviderOffer>.Skipped("Provider discovery is not supported.");

        var provider = registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!provider.Enabled ||
            !provider.DiscoveryEnabled ||
            provider.BaseUrl is null)
            return DiscoveryResult<ProviderOffer>.Skipped("Provider discovery is disabled or not configured.");

        try
        {
            using var client = httpClientFactory.CreateClient("provider-discovery");
            // Antseed is a local proxy by design: it only works when the
            // operator explicitly allowlists its host:port (Development).
            using var response = await client.GetAsync(
                ProviderEndpointGuard.BuildEndpointUri(
                    provider.BaseUrl,
                    provider.ModelsPath ?? "models",
                    endpointSecurity ?? new ProviderEndpointSecurityOptions()),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
                return DiscoveryResult<ProviderOffer>.Failed(
                    $"Offer discovery returned HTTP {(int)response.StatusCode}.");

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStreamAsync(cancellationToken));

            if (!document.RootElement.TryGetProperty("data", out var data) ||
                data.ValueKind != JsonValueKind.Array)
                return DiscoveryResult<ProviderOffer>.Failed(
                    "Offer discovery response does not contain a valid data array.");

            return DiscoveryResult<ProviderOffer>.Success(
                AntseedOfferParser.Parse(document.RootElement).ToArray());
        }
        catch (InvalidOperationException)
        {
            return DiscoveryResult<ProviderOffer>.Failed(
                "Provider endpoint URL is blocked by the outbound endpoint policy.");
        }
        catch (JsonException)
        {
            return DiscoveryResult<ProviderOffer>.Failed(
                "Offer discovery returned invalid JSON.");
        }
        catch (HttpRequestException)
        {
            return DiscoveryResult<ProviderOffer>.Failed(
                "Offer discovery request failed due to a transport error.");
        }
    }
}
