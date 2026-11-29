namespace AiGateway.Application.Providers;

public interface IProviderCredentialStore
{
    // Legacy callers fail closed until they propagate an authenticated user identity.
    Task<string?> GetAsync(string providerId, CancellationToken cancellationToken);

    Task<string?> GetAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);
    Task MarkValidAsync(string providerId, Guid userId, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    Task MarkInvalidAsync(
        string providerId,
        Guid userId,
        string safeMessage,
        CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
