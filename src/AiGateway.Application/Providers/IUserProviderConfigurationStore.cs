namespace AiGateway.Application.Providers;

public interface IUserProviderConfigurationStore
{
    Task<bool> IsEnabledAsync(
        Guid userId,
        string providerId,
        CancellationToken cancellationToken);
}
