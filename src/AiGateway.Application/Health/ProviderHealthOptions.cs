namespace AiGateway.Application.Health;

public sealed class ProviderHealthOptions
{
    public bool AutomaticRetirementRecovery { get; set; } = true;
    public TimeSpan CheckInterval { get; set; } = TimeSpan.FromMinutes(15);
    public TimeSpan ProbeTimeout { get; set; } = TimeSpan.FromSeconds(5);
    public int SuccessfulProbesRequired { get; set; } = 1;
    public int RetirementFailureThreshold { get; set; } = 3;
    public TimeSpan RetirementCooldown { get; set; } = TimeSpan.FromMinutes(15);
}
