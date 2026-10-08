using AiGateway.Application.Security;

namespace AiGateway.Infrastructure.Security;

public sealed class ExternalAuthenticationProviderRegistry(
    IEnumerable<ExternalAuthenticationProviderDescriptor> providers)
    : IExternalAuthenticationProviderRegistry
{
    private readonly IReadOnlyDictionary<string, ExternalAuthenticationProviderDescriptor> providers =
        providers.ToDictionary(
            item => ExternalIdentityNormalizer.NormalizeProvider(item.Id)!,
            StringComparer.Ordinal);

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

        return providers.TryGetValue(canonicalProvider, out descriptor!);
    }
}
