using AiGateway.Domain.Models;

namespace AiGateway.Domain.Providers;

/// <summary>
/// Represents a concrete runtime offer for a provider-hosted model or service.
/// An offer may come from a distributed network peer and can therefore have
/// economics and health that differ from the provider itself.
/// </summary>
public sealed class ProviderOffer
{
    private ProviderOffer() { }

    public ProviderOffer(
        string providerId,
        string modelId,
        string? peerId = null,
        string? networkId = null,
        ModelPricingClass pricingClass = ModelPricingClass.Unknown,
        ModelAllowanceType allowanceType = ModelAllowanceType.Unknown,
        decimal? price = null,
        string? priceCurrency = null,
        string? priceUnit = null,
        int? trustScore = null,
        decimal? inputPrice = null,
        decimal? outputPrice = null,
        decimal? cachedInputPrice = null)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        if (string.IsNullOrWhiteSpace(modelId))
            throw new ArgumentException("Model id is required.", nameof(modelId));

        if (price is < 0 || inputPrice is < 0 || outputPrice is < 0 || cachedInputPrice is < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        ValidateTrustScore(trustScore);

        Id = Guid.NewGuid();
        ProviderId = providerId.Trim();
        ModelId = modelId.Trim();
        PeerId = Normalize(peerId);
        NetworkId = Normalize(networkId);
        PricingClass = pricingClass;
        AllowanceType = allowanceType;
        Price = price;
        PriceCurrency = Normalize(priceCurrency);
        PriceUnit = Normalize(priceUnit);
        TrustScore = trustScore;
        InputPrice = inputPrice;
        OutputPrice = outputPrice;
        CachedInputPrice = cachedInputPrice;
        DiscoveredAt = DateTimeOffset.UtcNow;
        LastObservedAt = DiscoveredAt;
        State = ProviderOfferState.Available;
    }

    public Guid Id { get; private set; }
    public string ProviderId { get; } = string.Empty;
    public string ModelId { get; } = string.Empty;
    public string? PeerId { get; private set; }
    public string? NetworkId { get; private set; }
    public ModelPricingClass PricingClass { get; private set; }
    public ModelAllowanceType AllowanceType { get; private set; }
    public decimal? Price { get; private set; }
    public string? PriceCurrency { get; private set; }
    public string? PriceUnit { get; private set; }
    public int? TrustScore { get; private set; }
    public decimal? InputPrice { get; private set; }
    public decimal? OutputPrice { get; private set; }
    public decimal? CachedInputPrice { get; private set; }
    public DateTimeOffset DiscoveredAt { get; private set; }
    public DateTimeOffset LastObservedAt { get; private set; }
    public ProviderOfferState State { get; private set; }

    public bool IsFree =>
        PricingClass == ModelPricingClass.Free &&
        (Price is null or 0) &&
        (InputPrice is null or 0) &&
        (OutputPrice is null or 0) &&
        (CachedInputPrice is null or 0);

    public void UpdateEconomics(
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType,
        decimal? price,
        string? priceCurrency,
        string? priceUnit)
    {
        if (price is < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        PricingClass = pricingClass;
        AllowanceType = allowanceType;
        Price = price;
        PriceCurrency = Normalize(priceCurrency);
        PriceUnit = Normalize(priceUnit);
        Touch();
    }


    public void UpdateTokenPricing(
        decimal? inputPrice,
        decimal? outputPrice,
        decimal? cachedInputPrice)
    {
        ValidateTokenPricing(inputPrice, outputPrice, cachedInputPrice);

        InputPrice = inputPrice;
        OutputPrice = outputPrice;
        CachedInputPrice = cachedInputPrice;
        Touch();
    }

    public void UpdatePricing(
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType,
        decimal? price,
        string? priceCurrency,
        string? priceUnit,
        decimal? inputPrice,
        decimal? outputPrice,
        decimal? cachedInputPrice)
    {
        if (price is < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        ValidateTokenPricing(inputPrice, outputPrice, cachedInputPrice);

        PricingClass = pricingClass;
        AllowanceType = allowanceType;
        Price = price;
        PriceCurrency = Normalize(priceCurrency);
        PriceUnit = Normalize(priceUnit);
        InputPrice = inputPrice;
        OutputPrice = outputPrice;
        CachedInputPrice = cachedInputPrice;
        Touch();
    }

    public void UpdateTrustScore(int? trustScore)
    {
        ValidateTrustScore(trustScore);
        TrustScore = trustScore;
        Touch();
    }

    public void MarkAvailable()
    {
        State = ProviderOfferState.Available;
        Touch();
    }

    public void MarkUnavailable()
    {
        State = ProviderOfferState.Unavailable;
        Touch();
    }

    private void Touch() => LastObservedAt = DateTimeOffset.UtcNow;

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void ValidateTokenPricing(
        decimal? inputPrice,
        decimal? outputPrice,
        decimal? cachedInputPrice)
    {
        if (inputPrice is < 0 || outputPrice is < 0 || cachedInputPrice is < 0)
            throw new ArgumentOutOfRangeException(nameof(inputPrice), "Price cannot be negative.");
    }

    private static void ValidateTrustScore(int? trustScore)
    {
        if (trustScore is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(trustScore), "Trust score must be between 0 and 100.");
    }
}

public enum ProviderOfferState
{
    Available,
    Unavailable
}
