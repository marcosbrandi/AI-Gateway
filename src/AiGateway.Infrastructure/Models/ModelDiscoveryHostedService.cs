using AiGateway.Application.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Models;

public sealed class ModelDiscoveryHostedService(
    IModelCatalogSynchronizer synchronizer,
    IOptions<ModelDiscoveryOptions> options,
    ILogger<ModelDiscoveryHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = options.Value.Interval <= TimeSpan.Zero
            ? TimeSpan.FromMinutes(15)
            : options.Value.Interval;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = await synchronizer.SynchronizeAsync(stoppingToken);

                logger.LogInformation(
                    "Model discovery completed. Providers={ProvidersProcessed}, Failed={ProvidersFailed}, Skipped={ProvidersSkipped}, Discovered={ModelsDiscovered}, Added={ModelsAdded}, Reactivated={ModelsReactivated}, Unavailable={ModelsMarkedUnavailable}.",
                    result.ProvidersProcessed,
                    result.ProvidersFailed,
                    result.ProvidersSkipped,
                    result.ModelsDiscovered,
                    result.ModelsAdded,
                    result.ModelsReactivated,
                    result.ModelsMarkedUnavailable);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Model discovery cycle failed.");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }
}

public sealed class ModelDiscoveryOptions
{
    public TimeSpan Interval { get; set; } = TimeSpan.FromMinutes(15);
}
