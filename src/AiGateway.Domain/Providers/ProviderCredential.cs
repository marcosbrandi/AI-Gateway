namespace AiGateway.Domain.Providers;

public sealed class ProviderCredential
{
    private ProviderCredential() { }

    public ProviderCredential(string providerId, string reference)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        if (string.IsNullOrWhiteSpace(reference))
            throw new ArgumentException("Credential reference is required.", nameof(reference));

        ProviderId = providerId.Trim();
        Reference = reference.Trim();
    }

    public string ProviderId { get; private set; } = string.Empty;
    public string Reference { get; private set; } = string.Empty;
}
