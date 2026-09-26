using AiGateway.Application.Providers;

namespace AiGateway.Infrastructure.Providers;

public sealed class EnvironmentProviderCredentialStore : IProviderCredentialStore
{
    private readonly IProviderRegistry _registry;

    public EnvironmentProviderCredentialStore(IProviderRegistry registry)
    {
        _registry = registry;
    }

    public Task<string?> GetAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = _registry.Get(providerId);

        if (provider is null || string.IsNullOrWhiteSpace(provider.CredentialReference))
            return Task.FromResult<string?>(null);

        return Task.FromResult(
            Environment.GetEnvironmentVariable(provider.CredentialReference));
    }
}
