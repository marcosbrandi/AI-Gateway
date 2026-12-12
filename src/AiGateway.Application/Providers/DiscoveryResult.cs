namespace AiGateway.Application.Providers;

public enum DiscoveryStatus
{
    Success,
    Empty,
    Skipped,
    Failed
}

public sealed record DiscoveryResult<T>(
    DiscoveryStatus Status,
    IReadOnlyCollection<T> Items,
    string? Error = null)
{
    public bool IsSuccessful => Status is DiscoveryStatus.Success or DiscoveryStatus.Empty;

    public static DiscoveryResult<T> Success(
        IReadOnlyCollection<T> items) =>
        items.Count == 0
            ? Empty()
            : new(DiscoveryStatus.Success, items);

    public static DiscoveryResult<T> Empty() =>
        new(DiscoveryStatus.Empty, Array.Empty<T>());

    public static DiscoveryResult<T> Skipped(string? reason = null) =>
        new(DiscoveryStatus.Skipped, Array.Empty<T>(), reason);

    public static DiscoveryResult<T> Failed(string error) =>
        new(
            DiscoveryStatus.Failed,
            Array.Empty<T>(),
            string.IsNullOrWhiteSpace(error) ? "Discovery failed." : error);
}
