using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Infrastructure.Providers;

public sealed class OpenAiCompatibleOfferDiscovery(
    IProviderRegistry registry,
    IHttpClientFactory httpClientFactory,
    IProviderCredentialStore credentials,
    ProviderEndpointSecurityOptions? endpointSecurity = null)
    : IOfferDiscovery
{
    public bool CanDiscover(string providerId)
    {
        var provider = registry.Get(providerId);

        return provider is not null &&
               provider.Enabled &&
               provider.DiscoveryEnabled &&
               provider.Protocol == ProviderProtocol.OpenAiCompatible &&
               provider.BaseUrl is not null &&
               provider.DiscoveryMode == ProviderDiscoveryMode.OpenAiModelsEndpoint;
    }

    public async Task<DiscoveryResult<ProviderOffer>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!CanDiscover(providerId))
            return DiscoveryResult<ProviderOffer>.Skipped("Offer discovery is not supported for this provider.");

        var credential = await credentials.GetAsync(providerId, cancellationToken);
        if (string.IsNullOrWhiteSpace(credential))
            return DiscoveryResult<ProviderOffer>.Skipped("Provider credential is not configured.");

        try
        {
            using var client = httpClientFactory.CreateClient("provider-discovery");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", credential);

            var modelsPath = provider.ModelsPath ?? "models";
            using var response = await client.GetAsync(
                ProviderEndpointGuard.BuildEndpointUri(
                    provider.BaseUrl!,
                    modelsPath,
                    endpointSecurity ?? new ProviderEndpointSecurityOptions()),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
                return DiscoveryResult<ProviderOffer>.Failed(
                    $"Offer discovery returned HTTP {(int)response.StatusCode}.");

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("data", out var data) ||
                data.ValueKind != JsonValueKind.Array)
                return DiscoveryResult<ProviderOffer>.Failed(
                    "Offer discovery response does not contain a valid data array.");

            var offers = new List<ProviderOffer>();

            foreach (var model in data.EnumerateArray())
            {
                if (!model.TryGetProperty("id", out var idElement) ||
                    idElement.ValueKind != JsonValueKind.String)
                    continue;

                var modelId = idElement.GetString();
                if (string.IsNullOrWhiteSpace(modelId))
                    continue;

                var pricing = ParsePricing(model);

                offers.Add(new ProviderOffer(
                    providerId,
                    modelId,
                    pricingClass: pricing.PricingClass,
                    allowanceType: ModelAllowanceType.Unknown,
                    inputPrice: pricing.InputPrice,
                    outputPrice: pricing.OutputPrice,
                    cachedInputPrice: pricing.CachedInputPrice,
                    priceUnit: pricing.HasPricing ? "token" : null));
            }

            return DiscoveryResult<ProviderOffer>.Success(offers);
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
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return DiscoveryResult<ProviderOffer>.Failed(
                "Offer discovery request timed out.");
        }
        catch (HttpRequestException)
        {
            return DiscoveryResult<ProviderOffer>.Failed(
                "Offer discovery request failed due to a transport error.");
        }
    }

    private static Pricing ParsePricing(JsonElement model)
    {
        if (!model.TryGetProperty("pricing", out var pricing) ||
            pricing.ValueKind != JsonValueKind.Object)
            return new Pricing();

        var input = ReadDecimal(pricing, "prompt");
        var output = ReadDecimal(pricing, "completion");
        var cached = ReadDecimal(pricing, "input_cache_read");

        if (input is null && output is null && cached is null)
            return new Pricing();

        var pricingClass =
            (input ?? 0m) == 0m &&
            (output ?? 0m) == 0m &&
            (cached ?? 0m) == 0m
                ? ModelPricingClass.Free
                : ModelPricingClass.Paid;

        return new Pricing(
            pricingClass,
            input,
            output,
            cached,
            true);
    }

    private static decimal? ReadDecimal(JsonElement parent, string propertyName)
    {
        if (!parent.TryGetProperty(propertyName, out var value))
            return null;

        if (value.ValueKind == JsonValueKind.Number &&
            value.TryGetDecimal(out var number))
            return number;

        if (value.ValueKind == JsonValueKind.String &&
            decimal.TryParse(
                value.GetString(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var parsed))
            return parsed;

        return null;
    }

    private readonly record struct Pricing(
        ModelPricingClass PricingClass = ModelPricingClass.Unknown,
        decimal? InputPrice = null,
        decimal? OutputPrice = null,
        decimal? CachedInputPrice = null,
        bool HasPricing = false);
}
