namespace AiGateway.Domain.Health;

public sealed class ProviderHealth
{
    private ProviderHealth() { }

    public ProviderHealth(string providerId)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        ProviderId = providerId.Trim();
        Status = ProviderHealthStatus.Healthy;
    }

    public string ProviderId { get; private set; } = string.Empty;
    public ProviderHealthStatus Status { get; private set; }
    public int ConsecutiveFailures { get; private set; }
    public DateTimeOffset? LastFailureAt { get; private set; }
    public DateTimeOffset? LastSuccessAt { get; private set; }
    public DateTimeOffset? CooldownUntil { get; private set; }
    public string? LastError { get; private set; }

    public void RecordSuccess(DateTimeOffset now)
    {
        Status = ProviderHealthStatus.Healthy;
        ConsecutiveFailures = 0;
        LastSuccessAt = now;
        CooldownUntil = null;
        LastError = null;
    }

    public void RecordFailure(
        DateTimeOffset now,
        string error,
        int retirementThreshold,
        TimeSpan cooldown)
    {
        ConsecutiveFailures++;
        LastFailureAt = now;
        LastError = string.IsNullOrWhiteSpace(error) ? null : error.Trim();

        Status = ConsecutiveFailures >= retirementThreshold
            ? ProviderHealthStatus.Retired
            : ConsecutiveFailures == retirementThreshold - 1
                ? ProviderHealthStatus.Unhealthy
                : ProviderHealthStatus.Degraded;

        CooldownUntil = Status == ProviderHealthStatus.Retired
            ? now.Add(cooldown)
            : null;
    }

    public bool IsEligible(DateTimeOffset now) =>
        Status != ProviderHealthStatus.Retired ||
        !CooldownUntil.HasValue ||
        CooldownUntil.Value <= now;
}

public enum ProviderHealthStatus
{
    Healthy,
    Degraded,
    Unhealthy,
    Retired
}
