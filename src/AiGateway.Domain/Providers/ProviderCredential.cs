namespace AiGateway.Domain.Providers;

public sealed class ProviderCredential
{
    private ProviderCredential() { }

    public ProviderCredential(
        string providerId,
        string encryptedSecret,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        if (string.IsNullOrWhiteSpace(encryptedSecret))
            throw new ArgumentException("Encrypted secret is required.", nameof(encryptedSecret));

        ProviderId = providerId.Trim();
        EncryptedSecret = encryptedSecret;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        IsActive = true;
    }

    public string ProviderId { get; private set; } = string.Empty;
    public string EncryptedSecret { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void ReplaceSecret(string encryptedSecret, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(encryptedSecret))
            throw new ArgumentException("Encrypted secret is required.", nameof(encryptedSecret));

        EncryptedSecret = encryptedSecret;
        UpdatedAt = updatedAt;
        IsActive = true;
    }

    public void Deactivate(DateTimeOffset updatedAt)
    {
        IsActive = false;
        UpdatedAt = updatedAt;
    }
}
