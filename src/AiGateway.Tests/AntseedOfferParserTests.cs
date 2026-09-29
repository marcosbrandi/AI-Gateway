using System.Text.Json;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

public sealed class AntseedOfferParserTests
{
    [Fact]
    public void Parses_peer_level_economics_and_reputation()
    {
        using var document = JsonDocument.Parse("""
        {
          "data": [
            {
              "id": "deepseek-v4-flash",
              "type": "text",
              "peers": [
                {
                  "peerId": "peer-123",
                  "serviceId": "deepseek-v4-flash",
                  "reputationScore": 82,
                  "pricing": {
                    "inputUsdPerMillion": 0,
                    "cachedInputUsdPerMillion": 0,
                    "outputUsdPerMillion": 0
                  }
                }
              ]
            }
          ]
        }
        """);

        var offers = AntseedOfferParser.Parse(document.RootElement);

        var offer = Assert.Single(offers);
        Assert.Equal("antseed", offer.ProviderId);
        Assert.Equal("deepseek-v4-flash", offer.ModelId);
        Assert.Equal("peer-123", offer.PeerId);
        Assert.Equal(82, offer.TrustScore);
        Assert.Equal(ModelPricingClass.Free, offer.PricingClass);
        Assert.Equal(ModelAllowanceType.Promotional, offer.AllowanceType);
        Assert.True(offer.IsFree);
    }

    [Fact]
    public void Preserves_paid_token_prices()
    {
        using var document = JsonDocument.Parse("""
        {
          "data": [
            {
              "id": "model",
              "peers": [
                {
                  "peerId": "peer-456",
                  "serviceId": "model",
                  "reputationScore": 91,
                  "pricing": {
                    "inputUsdPerMillion": 0.25,
                    "cachedInputUsdPerMillion": 0.025,
                    "outputUsdPerMillion": 1
                  }
                }
              ]
            }
          ]
        }
        """);

        var offer = Assert.Single(AntseedOfferParser.Parse(document.RootElement));

        Assert.Equal(0.25m, offer.InputPrice);
        Assert.Equal(0.025m, offer.CachedInputPrice);
        Assert.Equal(1m, offer.OutputPrice);
        Assert.Equal(ModelPricingClass.Unknown, offer.PricingClass);
        Assert.False(offer.IsFree);
    }

    [Fact]
    public void Ignores_models_without_peer_offers()
    {
        using var document = JsonDocument.Parse("""
        {
          "data": [
            {
              "id": "model",
              "peers": []
            }
          ]
        }
        """);

        Assert.Empty(AntseedOfferParser.Parse(document.RootElement));
    }
}
