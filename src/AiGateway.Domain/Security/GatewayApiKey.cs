namespace AiGateway.Domain.Security;

public sealed class GatewayApiKey
{
    private GatewayApiKey() { }

    public GatewayApiKey(
        string name,
        string keyPrefix,
        string keyHash,
        Guid? userId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(keyPrefix);
        ArgumentException.ThrowIfNullOrWhiteSpace(keyHash);

        if (userId == Guid.Empty)
            throw new ArgumentException("User id cannot be empty.", nameof(userId));

        Id = Guid.NewGuid();
        UserId = userId;
        Name = name.Trim();
        KeyPrefix = keyPrefix.Trim();
        KeyHash = keyHash.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string KeyPrefix { get; private set; } = string.Empty;
    public string KeyHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? LastUsedAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    public void AssignToUser(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        if (UserId is not null)
            throw new InvalidOperationException("A Gateway API key owner cannot be replaced.");

        UserId = userId;
    }

    public void RecordUse(DateTimeOffset now) => LastUsedAt = now;

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public void Revoke(DateTimeOffset now)
    {
        IsActive = false;
        RevokedAt = now;
    }
}
