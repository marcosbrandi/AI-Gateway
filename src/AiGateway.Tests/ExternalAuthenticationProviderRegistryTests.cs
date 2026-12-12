using AiGateway.Application.Security;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Tests;

public sealed class ExternalAuthenticationProviderRegistryTests
{
    [Fact]
    public void Registry_resolves_provider_case_insensitively()
    {
        var registry = new ExternalAuthenticationProviderRegistry(
        [
            new ExternalAuthenticationProviderDescriptor(
                "google",
                "Google",
                ["Authentication:Google:ClientId"])
        ]);

        var found = registry.TryGet(" GOOGLE ", out var provider);

        Assert.True(found);
        Assert.Equal("google", provider.Id);
        Assert.Equal("Google", provider.Scheme);
    }

    [Fact]
    public void Registry_does_not_require_code_changes_for_new_provider_ids()
    {
        var registry = new ExternalAuthenticationProviderRegistry(
        [
            new ExternalAuthenticationProviderDescriptor(
                "microsoft",
                "Microsoft",
                ["Authentication:Microsoft:ClientId"])
        ]);

        var found = registry.TryGet("Microsoft", out var provider);

        Assert.True(found);
        Assert.Equal("microsoft", provider.Id);
        Assert.Equal("Microsoft", provider.Scheme);
    }

    [Fact]
    public void Registry_rejects_unknown_provider()
    {
        var registry = new ExternalAuthenticationProviderRegistry(
        [
            new ExternalAuthenticationProviderDescriptor(
                "google",
                "Google",
                [])
        ]);

        Assert.False(registry.TryGet("github", out _));
    }
}
