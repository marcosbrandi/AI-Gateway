namespace AiGateway.Domain.Models;

public sealed class DiscoveredModel
{
    private DiscoveredModel() { }

    public DiscoveredModel(string providerId, string modelId)
    {
        if (string.IsNullOrWhiteSpace(providerId))
            throw new ArgumentException("Provider id is required.", nameof(providerId));

        if (string.IsNullOrWhiteSpace(modelId))
            throw new ArgumentException("Model id is required.", nameof(modelId));

        ProviderId = providerId.Trim();
        ModelId = modelId.Trim();
        DiscoveredAt = DateTimeOffset.UtcNow;
        State = ModelDiscoveryState.Discovered;
    }

    public string ProviderId { get; private set; } = string.Empty;
    public string ModelId { get; private set; } = string.Empty;
    public DateTimeOffset DiscoveredAt { get; private set; }
    public ModelDiscoveryState State { get; private set; }

    public void MarkAvailable()
    {
        State = ModelDiscoveryState.Available;
        DiscoveredAt = DateTimeOffset.UtcNow;
    }

    public void MarkUnavailable() => State = ModelDiscoveryState.Unavailable;
}

public enum ModelDiscoveryState
{
    Discovered,
    Available,
    Unavailable
}
