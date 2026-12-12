namespace AiGateway.Domain.Quota;

public sealed class QuotaObservation
{
    private QuotaObservation() { }

    public QuotaObservation(
        Guid userId,
        string providerId,
        string? modelId,
        QuotaScope scope,
        QuotaUnit unit,
        long? limit,
        long? remaining,
        long? used,
        DateTimeOffset? resetAt,
        string? window,
        QuotaConfidence confidence,
        string source,
        DateTimeOffset? observedAt = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id is required.", nameof(userId));
        ArgumentException.ThrowIfNullOrWhiteSpace(providerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);

        UserId = userId;
        ProviderId = providerId;
        ModelId = modelId;
        Scope = scope;
        Unit = unit;
        Limit = limit;
        Remaining = remaining;
        Used = used;
        ResetAt = resetAt;
        Window = window;
        Confidence = confidence;
        Source = source;
        ObservedAt = observedAt ?? DateTimeOffset.UtcNow;
    }

    public long Id { get; private set; }
    public Guid? UserId { get; private set; }
    public string ProviderId { get; private set; } = string.Empty;
    public string? ModelId { get; private set; }
    public QuotaScope Scope { get; private set; }
    public QuotaUnit Unit { get; private set; }
    public long? Limit { get; private set; }
    public long? Remaining { get; private set; }
    public long? Used { get; private set; }
    public DateTimeOffset? ResetAt { get; private set; }
    public string? Window { get; private set; }
    public DateTimeOffset ObservedAt { get; private set; }
    public QuotaConfidence Confidence { get; private set; }
    public string Source { get; private set; } = string.Empty;
}
