namespace AiGateway.Application.Security;

public sealed record ExternalAuthenticationProviderDescriptor(
    string Id,
    string Scheme,
    IReadOnlyCollection<string> RequiredConfigurationKeys);

public interface IExternalAuthenticationProviderRegistry
{
    bool TryGet(
        string provider,
        out ExternalAuthenticationProviderDescriptor descriptor);
}
