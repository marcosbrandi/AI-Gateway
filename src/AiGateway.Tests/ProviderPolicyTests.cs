using AiGateway.Domain.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class ProviderPolicyTests
{
    [Fact]
    public void InitialPolicy_PreservesAutoCandidateAndPaidFallback()
    {
        var provider = new Provider(
            "runanywhere-wally",
            "RunAnywhere Wally",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://inference.runanywhere.ai/v1"));

        provider.ConfigureInitialPolicy(
            enabled: false,
            autoCandidate: false,
            allowPaidFallback: false);

        Assert.False(provider.Enabled);
        Assert.False(provider.AutoCandidate);
        Assert.False(provider.AllowPaidFallback);
    }

    [Fact]
    public void AutoCandidate_CanBeEnabledIndependentlyFromProviderEnabledState()
    {
        var provider = new Provider(
            "cleanapis",
            "Clean APIs",
            ProviderCategory.HostedGateway,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://cleanapis.com/v1"));

        provider.ConfigureInitialPolicy(
            enabled: false,
            autoCandidate: true,
            allowPaidFallback: false);

        Assert.False(provider.Enabled);
        Assert.True(provider.AutoCandidate);
    }
}
