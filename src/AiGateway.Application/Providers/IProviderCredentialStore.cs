namespace AiGateway.Application.Providers;

public interface IProviderCredentialStore
{
    Task<string?> GetAsync(
        string providerId,
        CancellationToken cancellationToken);
}
