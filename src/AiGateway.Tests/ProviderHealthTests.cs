using AiGateway.Domain.Health;

namespace AiGateway.Tests;

public sealed class ProviderHealthTests
{
    [Fact]
    public void New_provider_is_healthy()
    {
        var health = new ProviderHealth("groq");

        Assert.Equal(ProviderHealthStatus.Healthy, health.Status);
        Assert.True(health.IsEligible(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Second_failure_marks_provider_unhealthy()
    {
        var health = new ProviderHealth("groq");
        var now = DateTimeOffset.UtcNow;

        health.RecordFailure(now, "timeout", 3, TimeSpan.FromMinutes(15));
        health.RecordFailure(now.AddSeconds(1), "timeout", 3, TimeSpan.FromMinutes(15));

        Assert.Equal(ProviderHealthStatus.Unhealthy, health.Status);
    }

    [Fact]
    public void Three_failures_retire_provider()
    {
        var health = new ProviderHealth("groq");
        var now = DateTimeOffset.UtcNow;

        health.RecordFailure(now, "429", 3, TimeSpan.FromMinutes(15));
        health.RecordFailure(now.AddSeconds(1), "429", 3, TimeSpan.FromMinutes(15));
        health.RecordFailure(now.AddSeconds(2), "429", 3, TimeSpan.FromMinutes(15));

        Assert.Equal(ProviderHealthStatus.Retired, health.Status);
        Assert.False(health.IsEligible(now.AddSeconds(3)));
        Assert.True(health.IsEligible(now.AddMinutes(16)));
    }

    [Fact]
    public void Success_recovers_provider_and_clears_failures()
    {
        var health = new ProviderHealth("groq");
        var now = DateTimeOffset.UtcNow;

        health.RecordFailure(now, "timeout", 3, TimeSpan.FromMinutes(15));
        health.RecordSuccess(now.AddSeconds(1));

        Assert.Equal(ProviderHealthStatus.Healthy, health.Status);
        Assert.Equal(0, health.ConsecutiveFailures);
        Assert.Null(health.LastError);
        Assert.True(health.IsEligible(now.AddSeconds(2)));
    }
}
