using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Tests;

/// <summary>
/// Guards the real seed file shipped at tools/seed/providers.json.
///
/// The seed loader fails fast on any unparseable value, which means a single new
/// category in the seed file takes down the API at startup rather than degrading
/// gracefully. These tests load the actual file so that failure surfaces here first.
/// </summary>
public sealed class JsonProviderSeedLoaderTests
{
    private static string SeedFilePath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(
                directory.FullName,
                "tools",
                "seed",
                "providers.json");

            if (File.Exists(candidate))
                return candidate;

            directory = directory.Parent;
        }

        throw new FileNotFoundException(
            "Could not locate tools/seed/providers.json from " + AppContext.BaseDirectory);
    }

    [Fact]
    public async Task Loads_the_shipped_seed_file_without_error()
    {
        var loader = new JsonProviderSeedLoader();

        var providers = await loader.LoadAsync(SeedFilePath(), CancellationToken.None);

        Assert.NotEmpty(providers);
        Assert.Equal(new Uri("https://platform.minimax.io/"), providers.Single(provider => provider.Id == "minimax").WebsiteUrl);
        Assert.All(providers, provider => Assert.NotNull(provider.WebsiteUrl));
    }

    [Fact]
    public async Task Seeded_provider_ids_are_unique()
    {
        var loader = new JsonProviderSeedLoader();

        var providers = await loader.LoadAsync(SeedFilePath(), CancellationToken.None);

        var duplicates = providers
            .GroupBy(provider => provider.Id, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        Assert.Empty(duplicates);
    }

    [Theory]
    [InlineData("community-broker", ProviderCategory.HostedGateway)]
    [InlineData("hosted-agent", ProviderCategory.HostedGateway)]
    [InlineData("hosted", ProviderCategory.Direct)]
    [InlineData("hosted-gateway", ProviderCategory.HostedGateway)]
    public void Maps_every_seed_category_to_a_domain_category(
        string seedCategory,
        ProviderCategory expected)
    {
        var provider = BuildSeedProvider(seedCategory);

        Assert.Equal(expected, provider.Category);
    }

    private static Provider BuildSeedProvider(string category)
    {
        var json = $$"""
        {
          "schemaVersion": 1,
          "providers": [
            {
              "id": "sample",
              "name": "Sample",
              "category": "{{category}}",
              "protocol": "openai-compatible",
              "baseUrl": "https://example.com/v1"
            }
          ]
        }
        """;

        var file = Path.GetTempFileName();

        try
        {
            File.WriteAllText(file, json);
            return Enumerable.Single(
                new JsonProviderSeedLoader()
                    .LoadAsync(file, CancellationToken.None)
                    .GetAwaiter()
                    .GetResult());        }
        finally
        {
            File.Delete(file);
        }
    }
}
