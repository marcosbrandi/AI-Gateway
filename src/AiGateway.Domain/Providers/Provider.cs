using AiGateway.Domain.Models;

namespace AiGateway.Domain.Providers;

public sealed class Provider
{
    private Provider() { }

    public Provider(
        string id,
        string name,
        ProviderCategory category,
        ProviderProtocol protocol,
        Uri? baseUrl,
        string? credentialReference = null)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Provider id is required.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Provider name is required.", nameof(name));

        Id = id.Trim();
        Name = name.Trim();
        Category = category;
        Protocol = protocol;
        BaseUrl = baseUrl;
        CredentialReference = credentialReference;
        Enabled = false;
        CapabilityHints = ModelCapabilities.Chat;
        PricingClassHint = ModelPricingClass.Unknown;
        AllowanceTypeHint = ModelAllowanceType.Unknown;
        DiscoveryEnabled = true;
    }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ProviderCategory Category { get; private set; }
    public ProviderProtocol Protocol { get; private set; }
    public Uri? BaseUrl { get; private set; }
    public string? CredentialReference { get; private set; }
    public bool Enabled { get; private set; }
    public bool DiscoveryEnabled { get; private set; }
    public ModelCapabilities CapabilityHints { get; private set; }
    public ModelPricingClass PricingClassHint { get; private set; }
    public ModelAllowanceType AllowanceTypeHint { get; private set; }

    public void SetClassificationHints(
        ModelCapabilities capabilities,
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType)
    {
        CapabilityHints = capabilities;
        PricingClassHint = pricingClass;
        AllowanceTypeHint = allowanceType;
    }

    public void Enable() => Enabled = true;
    public void Disable() => Enabled = false;
    public void EnableDiscovery() => DiscoveryEnabled = true;
    public void DisableDiscovery() => DiscoveryEnabled = false;
}

public enum ProviderCategory
{
    Direct,
    HostedGateway
}

public enum ProviderProtocol
{
    OpenAiCompatible
}
