using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Models;

namespace AiGateway.Tests;

public sealed class ModelIdentityResolverTests
{
    [Fact]
    public void HostedGatewaySlashModel_ExtractsVendor()
    {
        var provider = new Provider(
            "openrouter",
            "OpenRouter",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://openrouter.ai/api/v1"));

        var identity = ModelIdentityResolver.Resolve(
            provider,
            "google/gemini-3.1-pro");

        Assert.Equal("google", identity.VendorId);
        Assert.Equal("gemini-3.1-pro", identity.CanonicalModelId);
    }

    [Fact]
    public void HostedGatewayAirModel_ExtractsVendor()
    {
        var provider = new Provider(
            "runware",
            "Runware",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.runware.ai/v1"));

        var identity = ModelIdentityResolver.Resolve(
            provider,
            "google:gemini@3.1-pro");

        Assert.Equal("google", identity.VendorId);
        Assert.Equal("gemini@3.1-pro", identity.CanonicalModelId);
    }

    [Fact]
    public void DirectProvider_UsesProviderAsVendorByDefault()
    {
        var provider = new Provider(
            "groq",
            "Groq",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.groq.com/openai/v1"));

        var identity = ModelIdentityResolver.Resolve(provider, "llama-3.3-70b");

        Assert.Equal("groq", identity.VendorId);
        Assert.Equal("llama-3.3-70b", identity.CanonicalModelId);
    }

    [Fact]
    public void VendorHint_OverridesInference()
    {
        var provider = new Provider(
            "custom",
            "Custom",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test/v1"));

        provider.SetVendorHint("openai");

        var identity = ModelIdentityResolver.Resolve(provider, "gpt-5.6");

        Assert.Equal("openai", identity.VendorId);
        Assert.Equal("gpt-5.6", identity.CanonicalModelId);
    }
}
