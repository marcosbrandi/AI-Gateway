namespace AiGateway.Domain.Security;

public sealed class AdminUser
{
    private AdminUser() { }

    public AdminUser(
        string email,
        string displayName,
        bool isAdmin = false,
        AccountApprovalStatus approvalStatus = AccountApprovalStatus.Approved)
    {
        Initialize(email, displayName, externalProvider: null, externalSubject: null, isAdmin, approvalStatus);
    }

    public AdminUser(
        string email,
        string displayName,
        string externalProvider,
        string externalSubject,
        bool isAdmin = true,
        AccountApprovalStatus approvalStatus = AccountApprovalStatus.Approved)
    {
        Initialize(email, displayName, externalProvider, externalSubject, isAdmin, approvalStatus);
    }

    private void Initialize(
        string email,
        string displayName,
        string? externalProvider,
        string? externalSubject,
        bool isAdmin,
        AccountApprovalStatus approvalStatus)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        if ((externalProvider is null) != (externalSubject is null))
            throw new ArgumentException("Legacy provider and subject must either both be supplied or both be null.");
        if (externalProvider is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(externalProvider);
            ArgumentException.ThrowIfNullOrWhiteSpace(externalSubject);
        }

        Id = Guid.NewGuid();
        Email = email.Trim();
        DisplayName = displayName.Trim();
        ExternalProvider = externalProvider?.Trim();
        ExternalSubject = externalSubject?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        LastLoginAt = CreatedAt;
        IsActive = true;
        IsAdmin = isAdmin;
        ApprovalStatus = approvalStatus;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string? ExternalProvider { get; private set; }
    public string? ExternalSubject { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsAdmin { get; private set; }
    public AccountApprovalStatus ApprovalStatus { get; private set; }
    public bool IsApproved => ApprovalStatus == AccountApprovalStatus.Approved;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastLoginAt { get; private set; }

    public void RecordLogin(DateTimeOffset now) => LastLoginAt = now;

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    public void PromoteToAdmin() => IsAdmin = true;

    public void DemoteFromAdmin() => IsAdmin = false;

    public void Approve() => ApprovalStatus = AccountApprovalStatus.Approved;

    public void Reject() => ApprovalStatus = AccountApprovalStatus.Rejected;
}
