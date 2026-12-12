namespace AiGateway.Domain.Providers;

public sealed class ProviderCredential
{
    private ProviderCredential() { }

    public ProviderCredential(
        Guid userId,
        string providerId,
        string encryptedSecret,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));
        if (string.IsNullOrWhiteSpace(encryptedSecret))
            throw new ArgumentException("Encrypted secret is required.", nameof(encryptedSecret));

        UserId = userId;
        ProviderId = providerId.Trim();
        EncryptedSecret = encryptedSecret;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        IsActive = true;
        ValidationStatus = ProviderCredentialValidationStatus.Unknown;
    }

    public Guid UserId { get; private set; }
    public string ProviderId { get; private set; } = string.Empty;
    public string EncryptedSecret { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public ProviderCredentialValidationStatus ValidationStatus { get; private set; }
    public string? ValidationMessage { get; private set; }
    public DateTimeOffset? LastValidatedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void ReplaceSecret(string encryptedSecret, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(encryptedSecret))
            throw new ArgumentException("Encrypted secret is required.", nameof(encryptedSecret));

        EncryptedSecret = encryptedSecret;
        UpdatedAt = updatedAt;
        IsActive = true;
        ValidationStatus = ProviderCredentialValidationStatus.Unknown;
        ValidationMessage = null;
        LastValidatedAt = null;
    }

    public void MarkValid(DateTimeOffset validatedAt)
    {
        ValidationStatus = ProviderCredentialValidationStatus.Valid;
        ValidationMessage = null;
        LastValidatedAt = validatedAt;
        UpdatedAt = validatedAt;
    }

    public void MarkInvalid(string? safeMessage, DateTimeOffset validatedAt)
    {
        ValidationStatus = ProviderCredentialValidationStatus.Invalid;
        ValidationMessage = string.IsNullOrWhiteSpace(safeMessage)
            ? null
            : safeMessage.Trim()[..Math.Min(safeMessage.Trim().Length, 500)];
        LastValidatedAt = validatedAt;
        UpdatedAt = validatedAt;
    }

    public void Deactivate(DateTimeOffset updatedAt)
    {
        IsActive = false;
        UpdatedAt = updatedAt;
    }
}

public enum ProviderCredentialValidationStatus
{
    Unknown,
    Valid,
    Invalid
}
