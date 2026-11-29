namespace AiGateway.Application.Providers;

public interface IProviderCredentialStore
{
    Task<string?> GetAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken);
}
