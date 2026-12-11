namespace AiGateway.Domain.Security;

public sealed class AdminUserIdentity
{
    private AdminUserIdentity() { }

    public AdminUserIdentity(
        Guid adminUserId,
        string issuer,
        string subject)
    {
        if (adminUserId == Guid.Empty)
            throw new ArgumentException("A local AdminUser ID is required.", nameof(adminUserId));
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        var normalizedIssuer = issuer.Trim();
        if (!Uri.TryCreate(normalizedIssuer, UriKind.Absolute, out _))
            throw new ArgumentException("Issuer must be an absolute URI.", nameof(issuer));
        if (normalizedIssuer.Length > 255)
            throw new ArgumentException("Issuer cannot exceed 255 characters.", nameof(issuer));
        if (normalizedIssuer != issuer)
            throw new ArgumentException("Issuer must not contain leading or trailing whitespace.", nameof(issuer));
        if (subject != subject.Trim() || subject.Length > 300)
            throw new ArgumentException("Subject must be non-empty, unpadded and at most 300 characters.", nameof(subject));

        Id = Guid.NewGuid();
        AdminUserId = adminUserId;
        Issuer = issuer;
        Subject = subject;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid AdminUserId { get; private set; }
    public string Issuer { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
}
