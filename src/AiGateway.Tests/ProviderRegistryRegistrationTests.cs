using AiGateway.Application.Providers;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Tests;

/// <summary>
/// PostgresProviderRegistry is a startup-populated cache. If the container hands out
/// more than one instance, the hosted service populates one while consumers read the
/// other, and every lookup silently returns nothing. These tests pin the wiring.
/// </summary>
public sealed class ProviderRegistryRegistrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();

        // The registry depends on the factory; it is never exercised here because the
        // assertions are about which instance the container hands out, not its contents.
        services.AddPooledDbContextFactory<AiGatewayDbContext>(options =>
            options.UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused"));

        services.AddProviderBootstrap();

        return services.BuildServiceProvider();
    }

    [Fact]
    public void Registry_is_a_single_shared_instance()
    {
        using var provider = BuildProvider();

        var byInterface = provider.GetRequiredService<IProviderRegistry>();
        var byConcreteType = provider.GetRequiredService<PostgresProviderRegistry>();

        Assert.Same(byInterface, byConcreteType);
    }

    [Fact]
    public void Resolving_twice_returns_the_same_cache()
    {
        using var provider = BuildProvider();

        Assert.Same(
            provider.GetRequiredService<IProviderRegistry>(),
            provider.GetRequiredService<IProviderRegistry>());
    }
}
