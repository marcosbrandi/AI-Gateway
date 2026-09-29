using System.Text.Json;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Providers;

public static class AntseedOfferParser
{
    public static IReadOnlyCollection<ProviderOffer> Parse(JsonElement root)
    {
        if (!root.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array)
            return Array.Empty<ProviderOffer>();

        var offers = new List<ProviderOffer>();

        foreach (var model in data.EnumerateArray())
        {
            if (!model.TryGetProperty("id", out var idElement) ||
                idElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(idElement.GetString()))
                continue;

            var modelId = idElement.GetString()!;

            if (!model.TryGetProperty("peers", out var peers) ||
                peers.ValueKind != JsonValueKind.Array)
                continue;

            foreach (var peer in peers.EnumerateArray())
            {
                var peerId = GetString(peer, "peerId");
                if (string.IsNullOrWhiteSpace(peerId))
                    continue;

                var serviceId = GetString(peer, "serviceId") ?? modelId;
                var reputation = GetInt(peer, "reputationScore");
                var pricing = peer.TryGetProperty("pricing", out var pricingElement)
                    ? pricingElement
                    : peer;

                var inputPrice = GetDecimal(pricing, "inputUsdPerMillion");
                var cachedInputPrice = GetDecimal(pricing, "cachedInputUsdPerMillion");
                var outputPrice = GetDecimal(pricing, "outputUsdPerMillion");

                var isFree =
                    inputPrice is 0 &&
                    outputPrice is 0 &&
                    (cachedInputPrice is null or 0);

                offers.Add(new ProviderOffer(
                    providerId: "antseed",
                    modelId: serviceId,
                    peerId: peerId,
                    networkId: "antseed",
                    pricingClass: isFree ? ModelPricingClass.Free : ModelPricingClass.Unknown,
                    allowanceType: isFree
                        ? ModelAllowanceType.Promotional
                        : ModelAllowanceType.Unknown,
                    trustScore: reputation,
                    inputPrice: inputPrice,
                    outputPrice: outputPrice,
                    cachedInputPrice: cachedInputPrice));
            }
        }

        return offers;
    }

    private static string? GetString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static int? GetInt(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out var result)
            ? result
            : null;

    private static decimal? GetDecimal(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.Number &&
        value.TryGetDecimal(out var result)
            ? result
            : null;
}
