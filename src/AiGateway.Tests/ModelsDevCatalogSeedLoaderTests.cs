using AiGateway.Infrastructure.Catalog;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogSeedLoaderTests
{
    [Fact]
    public async Task Loads_seed_and_manifest_relative_to_application_base_directory()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [ModelsDevCatalogSeedLoader.SeedPathConfigurationKey] =
                    "Fixtures/ModelsDev/Seed/catalog.json.gz",
                [ModelsDevCatalogSeedLoader.ManifestPathConfigurationKey] =
                    "Fixtures/ModelsDev/Seed/manifest.json"
            })
            .Build();
        var loader = new ModelsDevCatalogSeedLoader(configuration, new ModelsDevCatalogParser());

        var document = await loader.LoadAsync(default);
        var parsed = new ModelsDevCatalogParser().Parse(document.Payload, document.Manifest);

        Assert.Equal(328, parsed.Providers.Count);
        Assert.Equal(661, parsed.IndependentModels.Count);
        Assert.Equal(10_162, parsed.ProviderModels.Count);
    }
}
