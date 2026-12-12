namespace AiGateway.Application.Providers;

public sealed record ProviderCredentialValue(string Secret, DateTimeOffset Version);

public interface IProviderCredentialStore
{
    // Legacy callers fail closed until they propagate an authenticated user identity.
    Task<string?> GetAsync(string providerId, CancellationToken cancellationToken);

    Task<string?> GetAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);

    async Task<ProviderCredentialValue?> GetCredentialAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var secret = await GetAsync(providerId, userId, cancellationToken);
        return secret is null ? null : new ProviderCredentialValue(secret, DateTimeOffset.MinValue);
    }

    Task MarkValidAsync(string providerId, Guid userId, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    Task MarkValidAsync(
        string providerId,
        Guid userId,
        DateTimeOffset expectedVersion,
        CancellationToken cancellationToken) =>
        MarkValidAsync(providerId, userId, cancellationToken);

    Task MarkInvalidAsync(
        string providerId,
        Guid userId,
        string safeMessage,
        CancellationToken cancellationToken) =>
        Task.CompletedTask;

    Task MarkInvalidAsync(
        string providerId,
        Guid userId,
        DateTimeOffset expectedVersion,
        string safeMessage,
        CancellationToken cancellationToken) =>
        MarkInvalidAsync(providerId, userId, safeMessage, cancellationToken);
}
