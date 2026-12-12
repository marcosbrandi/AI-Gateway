using System.Security.Cryptography;
using System.Text.Json;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogFixtureTests
{
    private const string CatalogRelativePath =
        "Fixtures/ModelsDev/catalog-v1/catalog.json";

    private const string ManifestRelativePath =
        "Fixtures/ModelsDev/catalog-v1/manifest.json";

    private static string CatalogPath =>
        Path.Combine(AppContext.BaseDirectory, CatalogRelativePath);

    private static string ManifestPath =>
        Path.Combine(AppContext.BaseDirectory, ManifestRelativePath);

    [Fact]
    public void Catalog_ContainsExpectedRootSectionsAndManifestCounts()
    {
        using var catalog = LoadCatalog();
        var root = catalog.RootElement;

        Assert.Equal(JsonValueKind.Object, root.ValueKind);
        Assert.Equal(
            new[] { "models", "providers" },
            root.EnumerateObject().Select(property => property.Name).OrderBy(name => name));

        var providers = root.GetProperty("providers");
        var independentModels = root.GetProperty("models");

        Assert.Single(providers.EnumerateObject());
        Assert.Equal(2, independentModels.EnumerateObject().Count());

        var provider = providers.GetProperty("inference");
        var providerModelCount = provider.GetProperty("models").EnumerateObject().Count();

        using var manifest = JsonDocument.Parse(File.ReadAllBytes(ManifestPath));
        var fixtureCounts = manifest.RootElement
            .GetProperty("fixture")
            .GetProperty("counts");

        Assert.Equal(providers.EnumerateObject().Count(), fixtureCounts.GetProperty("providers").GetInt32());
        Assert.Equal(independentModels.EnumerateObject().Count(), fixtureCounts.GetProperty("independentModels").GetInt32());
        Assert.Equal(providerModelCount, fixtureCounts.GetProperty("providerModels").GetInt32());
        Assert.Equal(9, providerModelCount);
    }

    [Fact]
    public void EveryProviderAndProviderModelMapKey_MatchesItsRecordId()
    {
        using var catalog = LoadCatalog();
        var providers = catalog.RootElement.GetProperty("providers");

        foreach (var providerEntry in providers.EnumerateObject())
        {
            Assert.Equal(
                providerEntry.Name,
                providerEntry.Value.GetProperty("id").GetString());

            var providerModels = providerEntry.Value.GetProperty("models");
            foreach (var modelEntry in providerModels.EnumerateObject())
            {
                Assert.Equal(
                    modelEntry.Name,
                    modelEntry.Value.GetProperty("id").GetString());
            }
        }
    }

    [Fact]
    public void EveryIndependentModelMapKey_MatchesItsRecordId()
    {
        using var catalog = LoadCatalog();
        var independentModels = catalog.RootElement.GetProperty("models");

        foreach (var modelEntry in independentModels.EnumerateObject())
        {
            Assert.Equal(
                modelEntry.Name,
                modelEntry.Value.GetProperty("id").GetString());
        }
    }

    [Fact]
    public void CanonicalModelIdCases_PreservePresentMissingAndUnresolvedValues()
    {
        using var catalog = LoadCatalog();
        var providerModels = catalog.RootElement
            .GetProperty("providers")
            .GetProperty("inference")
            .GetProperty("models");
        var independentModels = catalog.RootElement.GetProperty("models");

        var resolved = providerModels.GetProperty("mistral/mistral-nemo-12b-instruct");
        var resolvedCanonicalId = resolved.GetProperty("canonical_model_id").GetString();
        Assert.Equal("mistral/mistral-nemo", resolvedCanonicalId);
        Assert.True(independentModels.TryGetProperty(resolvedCanonicalId!, out var resolvedIndependentModel));
        Assert.Equal(resolvedCanonicalId, resolvedIndependentModel.GetProperty("id").GetString());
        var missing = providerModels.GetProperty("qwen/qwen-2.5-7b-vision-instruct");
        Assert.False(missing.TryGetProperty("canonical_model_id", out _));

        var unresolved = providerModels.GetProperty("qwen/qwen3-embedding-4b");
        var unresolvedCanonicalId =
            unresolved.GetProperty("canonical_model_id").GetString();

        Assert.Equal("alibaba/qwen3-embedding-4b", unresolvedCanonicalId);
        Assert.False(independentModels.TryGetProperty(unresolvedCanonicalId!, out _));
    }

    [Fact]
    public void IndependentModelWithoutProviderReference_IsPreserved()
    {
        using var catalog = LoadCatalog();
        var root = catalog.RootElement;
        const string independentModelId = "google/gemma-2-2b-it";

        Assert.True(root.GetProperty("models").TryGetProperty(independentModelId, out _));

        var referencedCanonicalIds = root.GetProperty("providers")
            .EnumerateObject()
            .SelectMany(provider => provider.Value.GetProperty("models").EnumerateObject())
            .Where(model => model.Value.TryGetProperty("canonical_model_id", out _))
            .Select(model => model.Value.GetProperty("canonical_model_id").GetString());

        Assert.DoesNotContain(independentModelId, referencedCanonicalIds);
    }

    [Fact]
    public void InferenceProvider_RetainsAllNineProviderSpecificModelEntries()
    {
        using var catalog = LoadCatalog();
        var providerModels = catalog.RootElement
            .GetProperty("providers")
            .GetProperty("inference")
            .GetProperty("models");

        Assert.Equal(9, providerModels.EnumerateObject().Count());
        Assert.Contains(
            "qwen/qwen3-embedding-4b",
            providerModels.EnumerateObject().Select(model => model.Name));
        Assert.Contains(
            "mistral/mistral-nemo-12b-instruct",
            providerModels.EnumerateObject().Select(model => model.Name));
    }

    [Fact]
    public void CatalogBytes_MatchManifestByteCountAndSha256()
    {
        var catalogBytes = File.ReadAllBytes(CatalogPath);

        using var manifest = JsonDocument.Parse(File.ReadAllBytes(ManifestPath));
        var fixture = manifest.RootElement.GetProperty("fixture");

        Assert.Equal(
            fixture.GetProperty("byteCount").GetInt32(),
            catalogBytes.Length);

        var actualSha256 = Convert.ToHexString(SHA256.HashData(catalogBytes))
            .ToLowerInvariant();

        Assert.Equal(
            fixture.GetProperty("sha256").GetString(),
            actualSha256);

        Assert.Equal("complete", manifest.RootElement.GetProperty("status").GetString());
        Assert.Equal(
            "models.dev",
            manifest.RootElement.GetProperty("source").GetProperty("id").GetString());
    }

    private static JsonDocument LoadCatalog() =>
        JsonDocument.Parse(File.ReadAllBytes(CatalogPath));
}
