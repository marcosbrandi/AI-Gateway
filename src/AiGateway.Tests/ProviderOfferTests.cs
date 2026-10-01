using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Tests;

public sealed class ProviderOfferTests
{
    [Fact]
    public void Offer_can_represent_a_peer_level_free_model()
    {
        var offer = new ProviderOffer(
            providerId: "antseed",
            modelId: "deepseek-v4-flash",
            peerId: "peer-123",
            networkId: "antseed-network",
            pricingClass: ModelPricingClass.Free,
            allowanceType: ModelAllowanceType.Promotional,
            trustScore: 82);

        Assert.True(offer.IsFree);
        Assert.NotEqual(Guid.Empty, offer.Id);
        Assert.Equal("peer-123", offer.PeerId);
        Assert.Equal("antseed-network", offer.NetworkId);
        Assert.Equal(82, offer.TrustScore);
        Assert.Equal(ProviderOfferState.Available, offer.State);
    }

    [Fact]
    public void Updating_economics_changes_the_observed_offer_without_replacing_identity()
    {
        var offer = new ProviderOffer(
            providerId: "antseed",
            modelId: "deepseek-v4-flash",
            peerId: "peer-123",
            pricingClass: ModelPricingClass.Free,
            allowanceType: ModelAllowanceType.Promotional);

        offer.UpdateEconomics(
            ModelPricingClass.Paid,
            ModelAllowanceType.None,
            0.42m,
            "USD",
            "1M tokens");

        Assert.False(offer.IsFree);
        Assert.Equal("antseed", offer.ProviderId);
        Assert.Equal("deepseek-v4-flash", offer.ModelId);
        Assert.Equal("peer-123", offer.PeerId);
        Assert.Equal(0.42m, offer.Price);
        Assert.Equal("USD", offer.PriceCurrency);
    }

    [Fact]
    public void UpdatePricing_updates_all_economic_fields_together()
    {
        var offer = new ProviderOffer("provider", "model");

        offer.UpdatePricing(
            ModelPricingClass.Paid,
            ModelAllowanceType.None,
            0.42m,
            "USD",
            "1M tokens",
            0.10m,
            0.20m,
            0.05m);

        Assert.Equal(ModelPricingClass.Paid, offer.PricingClass);
        Assert.Equal(ModelAllowanceType.None, offer.AllowanceType);
        Assert.Equal(0.42m, offer.Price);
        Assert.Equal("USD", offer.PriceCurrency);
        Assert.Equal("1M tokens", offer.PriceUnit);
        Assert.Equal(0.10m, offer.InputPrice);
        Assert.Equal(0.20m, offer.OutputPrice);
        Assert.Equal(0.05m, offer.CachedInputPrice);
    }

    [Fact]
    public void Trust_score_must_be_between_zero_and_one_hundred()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ProviderOffer("antseed", "model", trustScore: 101));
    }

    [Fact]
    public void Negative_price_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ProviderOffer("provider", "model", price: -0.01m));
    }

    [Fact]
    public void Offer_can_be_marked_unavailable()
    {
        var offer = new ProviderOffer("provider", "model");

        offer.MarkUnavailable();

        Assert.Equal(ProviderOfferState.Unavailable, offer.State);
    }
}
