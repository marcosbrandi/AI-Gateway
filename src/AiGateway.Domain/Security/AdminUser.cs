namespace AiGateway.Domain.Security;

public sealed class AdminUser
{
    private AdminUser() { }

    public AdminUser(
        string email,
        string displayName,
        string externalProvider,
        string externalSubject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(externalProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(externalSubject);

        Id = Guid.NewGuid();
        Email = email.Trim();
        DisplayName = displayName.Trim();
        ExternalProvider = externalProvider.Trim();
        ExternalSubject = externalSubject.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        LastLoginAt = CreatedAt;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string ExternalProvider { get; private set; } = string.Empty;
    public string ExternalSubject { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastLoginAt { get; private set; }

    public void RecordLogin(DateTimeOffset now) => LastLoginAt = now;

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
