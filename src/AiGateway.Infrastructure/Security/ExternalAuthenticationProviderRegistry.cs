using AiGateway.Application.Security;

namespace AiGateway.Infrastructure.Security;

public sealed class ExternalAuthenticationProviderRegistry
    : IExternalAuthenticationProviderRegistry
{
    private readonly IReadOnlyList<ExternalAuthenticationProviderDescriptor> all;
    private readonly IReadOnlyDictionary<string, ExternalAuthenticationProviderDescriptor> byId;

    public ExternalAuthenticationProviderRegistry(
        IEnumerable<ExternalAuthenticationProviderDescriptor> providers)
    {
        all = providers.ToArray();

        byId = all.ToDictionary(
            provider => ExternalIdentityNormalizer.NormalizeProvider(provider.Id)!,
            StringComparer.Ordinal);
    }

    public IReadOnlyCollection<ExternalAuthenticationProviderDescriptor> All => all;

    public bool TryGet(
        string provider,
        out ExternalAuthenticationProviderDescriptor descriptor)
    {
        var canonicalProvider = ExternalIdentityNormalizer.NormalizeProvider(provider);

        if (canonicalProvider is null)
        {
            descriptor = null!;
            return false;
        }

        return byId.TryGetValue(canonicalProvider, out descriptor!);
    }
}
