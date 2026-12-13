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
        string? credentialReference = null,
        Uri? websiteUrl = null)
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
        WebsiteUrl = websiteUrl;
        CredentialReference = credentialReference;
        Enabled = false;
        CapabilityHints = ModelCapabilities.Chat;
        PricingClassHint = ModelPricingClass.Unknown;
        AllowanceTypeHint = ModelAllowanceType.Unknown;
        DiscoveryEnabled = true;
        DiscoveryMode = ProviderDiscoveryMode.OpenAiModelsEndpoint;
    }

    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ProviderCategory Category { get; private set; }
    public ProviderProtocol Protocol { get; private set; }
    public Uri? BaseUrl { get; private set; }
    public Uri? WebsiteUrl { get; private set; }
    public string? CredentialReference { get; private set; }
    public string? ModelsPath { get; private set; }
    public string? ChatCompletionsPath { get; private set; }
    public string? ResponsesPath { get; private set; }
    public string? VendorHint { get; private set; }
    public bool Enabled { get; private set; }
    public bool AutoCandidate { get; private set; }
    public bool AllowPaidFallback { get; private set; }
    public bool DiscoveryEnabled { get; private set; }
    public ProviderDiscoveryMode DiscoveryMode { get; private set; }
    public ModelCapabilities CapabilityHints { get; private set; }
    public ModelPricingClass PricingClassHint { get; private set; }
    public ModelAllowanceType AllowanceTypeHint { get; private set; }

    public void ConfigureEndpoints(
        string? modelsPath,
        string? chatCompletionsPath,
        string? responsesPath)
    {
        ModelsPath = NormalizePath(modelsPath);
        ChatCompletionsPath = NormalizePath(chatCompletionsPath);
        ResponsesPath = NormalizePath(responsesPath);
    }

    public void SetDiscoveryMode(ProviderDiscoveryMode mode) => DiscoveryMode = mode;

    public void SetVendorHint(string? vendorHint) =>
        VendorHint = string.IsNullOrWhiteSpace(vendorHint) ? null : vendorHint.Trim();

    public void SetClassificationHints(
        ModelCapabilities capabilities,
        ModelPricingClass pricingClass,
        ModelAllowanceType allowanceType)
    {
        CapabilityHints = capabilities;
        PricingClassHint = pricingClass;
        AllowanceTypeHint = allowanceType;
    }

    public void ConfigureInitialPolicy(
        bool enabled,
        bool autoCandidate,
        bool allowPaidFallback)
    {
        Enabled = enabled;
        AutoCandidate = autoCandidate;
        AllowPaidFallback = allowPaidFallback;
    }

    public bool SetWebsiteUrlIfMissing(Uri? websiteUrl)
    {
        if (WebsiteUrl is not null || websiteUrl is null)
            return false;

        WebsiteUrl = websiteUrl;
        return true;
    }

    public void Enable() => Enabled = true;
    public void Disable() => Enabled = false;
    public void EnableDiscovery() => DiscoveryEnabled = true;
    public void DisableDiscovery() => DiscoveryEnabled = false;

    private static string? NormalizePath(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var path = value.Trim().TrimStart('/');

        // Endpoint paths are joined onto the provider base URL at request
        // time; traversal, absolute URLs and query/fragment smuggling must
        // never reach that join.
        if (path.Length == 0 ||
            path.Contains('\\') ||
            path.Contains('?') ||
            path.Contains('#') ||
            path.Split('/').Any(segment =>
                Uri.UnescapeDataString(segment) is ".." or "."))
        {
            throw new ArgumentException(
                "Provider endpoint path must be a relative path without " +
                "'.' or '..' segments, query or fragment.",
                nameof(value));
        }

        return path;
    }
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

public enum ProviderDiscoveryMode
{
    OpenAiModelsEndpoint,
    RunwareModelSearch
}
