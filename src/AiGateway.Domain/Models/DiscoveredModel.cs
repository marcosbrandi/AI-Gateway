namespace AiGateway.Domain.Models;

public sealed class DiscoveredModel
{
    private DiscoveredModel() { }

    public DiscoveredModel(
        string providerId,
        string modelId,
        string? vendorId = null,
        string? canonicalModelId = null,
        ModelCapabilities capabilities = ModelCapabilities.Chat,
        ModelPricingClass pricingClass = ModelPricingClass.Unknown,
        ModelAllowanceType allowanceType = ModelAllowanceType.Unknown,
        bool hasDiscoveryMetadata = false,
        ModelExecutionProtocols supportedExecutionProtocols = ModelExecutionProtocols.None,
        bool hasExecutionProtocolMetadata = false)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        if (string.IsNullOrWhiteSpace(modelId))
            throw new ArgumentException("Model id is required.", nameof(modelId));

        ProviderId = providerId.Trim();
        ModelId = modelId.Trim();
        VendorId = string.IsNullOrWhiteSpace(vendorId) ? ProviderId : vendorId.Trim();
        CanonicalModelId = string.IsNullOrWhiteSpace(canonicalModelId)
            ? ModelId
            : canonicalModelId.Trim();
        DiscoveredAt = DateTimeOffset.UtcNow;
        State = ModelDiscoveryState.Discovered;
        Capabilities = capabilities;
        PricingClass = pricingClass;
        AllowanceType = allowanceType;
        HasDiscoveryMetadata = hasDiscoveryMetadata;
        SupportedExecutionProtocols = supportedExecutionProtocols;
        HasExecutionProtocolMetadata = hasExecutionProtocolMetadata;
    }

    public string ProviderId { get; private set; } = string.Empty;
    public string ModelId { get; private set; } = string.Empty;
    public string VendorId { get; private set; } = string.Empty;
    public string CanonicalModelId { get; private set; } = string.Empty;
    public DateTimeOffset DiscoveredAt { get; private set; }
    public ModelDiscoveryState State { get; private set; }
    public ModelCapabilities Capabilities { get; private set; }
    public ModelPricingClass PricingClass { get; private set; }
    public ModelAllowanceType AllowanceType { get; private set; }
    public bool HasDiscoveryMetadata { get; private set; }
    public ModelExecutionProtocols SupportedExecutionProtocols { get; private set; }
    public bool HasExecutionProtocolMetadata { get; private set; }

    public void SetIdentity(string vendorId, string canonicalModelId)
    {
        if (string.IsNullOrWhiteSpace(vendorId))
            throw new ArgumentException("Vendor id is required.", nameof(vendorId));

        if (string.IsNullOrWhiteSpace(canonicalModelId))
            throw new ArgumentException("Canonical model id is required.", nameof(canonicalModelId));

        VendorId = vendorId.Trim();
        CanonicalModelId = canonicalModelId.Trim();
    }

    public void MarkAvailable()
    {
        State = ModelDiscoveryState.Available;
        DiscoveredAt = DateTimeOffset.UtcNow;
    }

    public void MarkUnavailable() => State = ModelDiscoveryState.Unavailable;

    public void SetExecutionProtocols(
        ModelExecutionProtocols supportedExecutionProtocols,
        bool hasExecutionProtocolMetadata)
    {
        SupportedExecutionProtocols = supportedExecutionProtocols;
        HasExecutionProtocolMetadata = hasExecutionProtocolMetadata;
    }

    public void SetClassification(
        ModelCapabilities capabilities,
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType,
        bool? hasDiscoveryMetadata = null)
    {
        Capabilities = capabilities;
        PricingClass = pricingClass;
        AllowanceType = allowanceType;
        if (hasDiscoveryMetadata.HasValue)
            HasDiscoveryMetadata = hasDiscoveryMetadata.Value;
    }
}

public enum ModelDiscoveryState
{
    Discovered,
    Available,
    Unavailable
}


[Flags]
public enum ModelExecutionProtocols
{
    None = 0,
    OpenAiChatCompletions = 1,
    OpenAiResponses = 2
}
