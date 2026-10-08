using AiGateway.Application.Providers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Providers;

public sealed class OfferCatalogHostedService(
    IOfferCatalogSynchronizer synchronizer,
    IOptions<OfferCatalogOptions> options,
    ILogger<OfferCatalogHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            logger.LogInformation("Automatic offer discovery is disabled. Use the administrative synchronization action.");
            return;
        }

        var interval = options.Value.Interval <= TimeSpan.Zero
            ? TimeSpan.FromMinutes(15)
            : options.Value.Interval;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = await synchronizer.SynchronizeAsync(stoppingToken);

                logger.LogInformation(
                    "Offer discovery completed. Providers={ProvidersProcessed}, Failed={ProvidersFailed}, Skipped={ProvidersSkipped}, Discovered={OffersDiscovered}, Added={OffersAdded}, Updated={OffersUpdated}, Unavailable={OffersMarkedUnavailable}.",
                    result.ProvidersProcessed,
                    result.ProvidersFailed,
                    result.ProvidersSkipped,
                    result.OffersDiscovered,
                    result.OffersAdded,
                    result.OffersUpdated,
                    result.OffersMarkedUnavailable);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Offer discovery cycle failed.");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }
}

public sealed class OfferCatalogOptions
{
    public bool Enabled { get; set; }
    public TimeSpan Interval { get; set; } = TimeSpan.FromMinutes(15);
}
