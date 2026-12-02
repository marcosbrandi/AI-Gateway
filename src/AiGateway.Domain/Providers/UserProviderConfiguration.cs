namespace AiGateway.Domain.Providers;

public sealed class UserProviderConfiguration
{
    private UserProviderConfiguration() { }

    public UserProviderConfiguration(
        Guid userId,
        string providerId,
        bool enabled,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id is required.", nameof(userId));
        ArgumentException.ThrowIfNullOrWhiteSpace(providerId);

        UserId = userId;
        ProviderId = providerId.Trim();
        IsEnabled = enabled;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid UserId { get; private set; }
    public string ProviderId { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void SetEnabled(bool enabled, DateTimeOffset updatedAt)
    {
        IsEnabled = enabled;
        UpdatedAt = updatedAt;
    }
}
