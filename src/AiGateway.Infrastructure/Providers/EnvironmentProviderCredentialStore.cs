using AiGateway.Application.Providers;

namespace AiGateway.Infrastructure.Providers;

// Environment variables are instance-wide and cannot represent user-owned
// provider credentials. Runtime credential resolution therefore fails closed.
public sealed class EnvironmentProviderCredentialStore : IProviderCredentialStore
{
    public Task<string?> GetAsync(string providerId, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);
}
