using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Providers;

public sealed class ProviderBootstrapHostedService(
    JsonProviderSeedLoader seedLoader,
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    IHostEnvironment environment,
    ILogger<ProviderBootstrapHostedService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "tools",
            "seed",
            "providers.json");

        if (!File.Exists(path))
        {
            logger.LogWarning("Provider seed file was not found: {Path}", path);
            return;
        }

        var providers = await seedLoader.LoadAsync(path, cancellationToken);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        foreach (var provider in providers)
        {
            var exists = await db.Providers
                .AnyAsync(x => x.Id == provider.Id, cancellationToken);

            if (!exists)
                db.Providers.Add(provider);
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Provider bootstrap completed. {ProviderCount} seed providers processed.",
            providers.Count);
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
