using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Api;

public sealed class ProviderBootstrapHostedService(
    IServiceScopeFactory scopeFactory,
    IWebHostEnvironment environment,
    ILogger<ProviderBootstrapHostedService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var seedPath = Path.Combine(environment.ContentRootPath, "providers.json");

        if (!File.Exists(seedPath))
        {
            logger.LogWarning("Provider seed file not found at {SeedPath}.", seedPath);
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();

        var loader = scope.ServiceProvider.GetRequiredService<JsonProviderSeedLoader>();
        var bootstrapper = scope.ServiceProvider.GetRequiredService<ProviderBootstrapper>();

        var providers = await loader.LoadAsync(seedPath, cancellationToken);
        var added = await bootstrapper.SynchronizeAsync(providers, cancellationToken);

        logger.LogInformation(
            "Provider bootstrap completed. {AddedCount} providers added.",
            added);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
