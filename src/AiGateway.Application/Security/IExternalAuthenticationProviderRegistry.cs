namespace AiGateway.Application.Security;

public sealed record ExternalAuthenticationProviderDescriptor(
    string Id,
    string Scheme,
    IReadOnlyCollection<string> RequiredConfigurationKeys);

public interface IExternalAuthenticationProviderRegistry
{
    IReadOnlyCollection<ExternalAuthenticationProviderDescriptor> All { get; }

    bool TryGet(
        string provider,
        out ExternalAuthenticationProviderDescriptor descriptor);
}
