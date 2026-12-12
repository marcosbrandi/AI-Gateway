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
        var path = ResolveSeedPath(environment);

        if (!File.Exists(path))
        {
            logger.LogWarning("Provider seed file was not found: {Path}", path);
            return;
        }

        var providers = await seedLoader.LoadAsync(path, cancellationToken);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var added = await new ProviderBootstrapper(db).SynchronizeAsync(
            providers,
            cancellationToken);

        logger.LogInformation(
            "Provider bootstrap completed. {ProviderCount} seed providers processed; {AddedCount} providers added.",
            providers.Count,
            added);
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;

    /// <summary>
    /// The seed file is copied next to the assembly at build time, but under <c>dotnet run</c>
    /// the content root is the project directory. Probe both locations.
    /// </summary>
    private static string ResolveSeedPath(IHostEnvironment environment)
    {
        var candidates = new[]
        {
            Path.Combine(environment.ContentRootPath, "providers.json"),
            Path.Combine(AppContext.BaseDirectory, "providers.json")
        };

        return candidates.FirstOrDefault(File.Exists) ?? candidates[0];
    }
}
