using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Models;

public static class ModelIdentityResolver
{
    public static (string VendorId, string CanonicalModelId) Resolve(
        Provider provider,
        string providerModelId)
    {
        if (!string.IsNullOrWhiteSpace(provider.VendorHint))
            return (provider.VendorHint, providerModelId);

        if (provider.Category == ProviderCategory.HostedGateway)
        {
            var slash = providerModelId.IndexOf('/');
            if (slash > 0 && slash < providerModelId.Length - 1)
                return (
                    providerModelId[..slash],
                    providerModelId[(slash + 1)..]);

            var colon = providerModelId.IndexOf(':');
            if (colon > 0 && colon < providerModelId.Length - 1)
                return (
                    providerModelId[..colon],
                    providerModelId[(colon + 1)..]);
        }

        return (provider.Id, providerModelId);
    }
}
