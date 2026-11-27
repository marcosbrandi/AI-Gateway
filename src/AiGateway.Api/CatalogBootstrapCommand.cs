using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiGateway.Api;

public static class CatalogBootstrapCommand
{
    public static async Task<int> RunAsync()
    {
        try
        {
            var builder = Host.CreateApplicationBuilder(Array.Empty<string>());
            builder.Services.AddPersistence(builder.Configuration);
            using var host = builder.Build();

            var stateReader = host.Services.GetRequiredService<IExternalCatalogSourceStateReader>();
            var seedLoader = host.Services.GetRequiredService<IExternalCatalogSourceSeedLoader>();
            var synchronization = host.Services.GetRequiredService<IExternalCatalogSynchronizationService>();
            var sourceId = seedLoader.SourceId;
            var state = await stateReader.GetAsync(sourceId, CancellationToken.None);

            if (state is null)
                throw new InvalidOperationException($"External catalog source '{sourceId}' is not registered. API initialization must complete first.");
            if (!state.Enabled)
                throw new InvalidOperationException($"External catalog source '{sourceId}' is disabled; bootstrap will not override that decision.");
            if (state.ActiveSnapshotId is not null)
            {
                Console.WriteLine($"External catalog '{sourceId}' already has active snapshot {state.ActiveSnapshotId}; bootstrap skipped.");
                return 0;
            }

            var ownerId = $"bootstrap-{Environment.MachineName}-{Guid.NewGuid():N}";
            var result = await synchronization.SynchronizeAsync(sourceId, ownerId, seedLoader.LoadAsync, CancellationToken.None);
            if (result.Status == ExternalCatalogSynchronizationStatus.Succeeded)
            {
                Console.WriteLine($"External catalog '{sourceId}' initialized with snapshot {result.SnapshotId} (run {result.RunId}).");
                return 0;
            }
            if (result.Status == ExternalCatalogSynchronizationStatus.AlreadyRunning)
            {
                Console.WriteLine($"External catalog '{sourceId}' is already being initialized by another executor; no duplicate work started.");
                return 0;
            }

            Console.Error.WriteLine($"External catalog bootstrap failed: {result.FailureCode ?? result.Status.ToString()}: {result.FailureMessage ?? "No failure details were recorded."}");
            return 1;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"External catalog bootstrap failed: {exception.Message}");
            return 1;
        }
    }
}
