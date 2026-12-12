using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Providers;

public sealed class ProviderRegistryHostedService(
    PostgresProviderRegistry registry,
    ILogger<ProviderRegistryHostedService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await registry.RefreshAsync(cancellationToken);

        logger.LogInformation(
            "Provider registry loaded from PostgreSQL. {ProviderCount} providers available.",
            registry.GetAll().Count);
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
