using AiGateway.Domain.Providers;

namespace AiGateway.Application.Providers;

public sealed class ProviderReadinessService
{
    private readonly IProviderRegistry _registry;
    private readonly IProviderCredentialStore _credentials;

    public ProviderReadinessService(
        IProviderRegistry registry,
        IProviderCredentialStore credentials)
    {
        _registry = registry;
        _credentials = credentials;
    }

    public async Task<IReadOnlyCollection<ProviderReadinessResult>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var results = new List<ProviderReadinessResult>();

        foreach (var provider in _registry.GetAll())
        {
            if (!provider.Enabled)
            {
                results.Add(new(provider.Id, provider.Name, ProviderReadiness.Disabled));
                continue;
            }

            var credential = await _credentials.GetAsync(provider.Id, cancellationToken);

            results.Add(new(
                provider.Id,
                provider.Name,
                string.IsNullOrWhiteSpace(credential)
                    ? ProviderReadiness.NotConfigured
                    : ProviderReadiness.Ready));
        }

        return results;
    }
}

public sealed record ProviderReadinessResult(
    string ProviderId,
    string ProviderName,
    ProviderReadiness Readiness);
