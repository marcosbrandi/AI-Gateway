using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AiGateway.Application.Catalog;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogParserTests
{
    private const string CatalogRelativePath = "Fixtures/ModelsDev/catalog-v1/catalog.json";

    private static string CatalogPath => Path.Combine(AppContext.BaseDirectory, CatalogRelativePath);

    [Fact]
    public void Parses_versioned_fixture_and_preserves_source_identity_cases()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        var parser = new ModelsDevCatalogParser();

        var result = parser.Parse(payload, CreateManifest(payload));

        Assert.Single(result.Providers);
        Assert.Equal("inference", result.Providers.Single().ExternalProviderId);
        Assert.Equal(2, result.IndependentModels.Count);
        Assert.Equal(9, result.ProviderModels.Count);

        Assert.Equal(
            "mistral/mistral-nemo",
            result.ProviderModels.Single(model =>
                model.ExternalModelId == "mistral/mistral-nemo-12b-instruct").CanonicalModelId);
        Assert.Null(result.ProviderModels.Single(model =>
            model.ExternalModelId == "qwen/qwen-2.5-7b-vision-instruct").CanonicalModelId);
        Assert.Equal(
            "alibaba/qwen3-embedding-4b",
            result.ProviderModels.Single(model =>
                model.ExternalModelId == "qwen/qwen3-embedding-4b").CanonicalModelId);
        Assert.Contains(result.IndependentModels, model =>
            model.ExternalModelId == "google/gemma-2-2b-it");

        using var summary = JsonDocument.Parse(result.ValidationSummaryJson!);
        Assert.Equal(1, summary.RootElement.GetProperty("providers").GetInt32());
        Assert.Equal(2, summary.RootElement.GetProperty("independentModels").GetInt32());
        Assert.Equal(9, summary.RootElement.GetProperty("providerModels").GetInt32());
        Assert.Equal(4, summary.RootElement.GetProperty("providerModelsWithoutCanonicalModelId").GetInt32());
        Assert.Equal(4, summary.RootElement.GetProperty("unresolvedDistinctCanonicalIds").GetInt32());
        Assert.Equal(1, summary.RootElement.GetProperty("unreferencedIndependentModels").GetInt32());
    }

    [Fact]
    public void Metadata_projection_keeps_allowlisted_facts_and_excludes_cost_and_provider_configuration()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        Assert.Null(result.Providers.Single().MetadataJson);

        var mistral = result.ProviderModels.Single(model =>
            model.ExternalModelId == "mistral/mistral-nemo-12b-instruct");
        using var metadata = JsonDocument.Parse(mistral.MetadataJson!);

        Assert.Equal("mistral-nemo", metadata.RootElement.GetProperty("family").GetString());
        Assert.True(metadata.RootElement.GetProperty("modalities").GetProperty("input").EnumerateArray()
            .Any(value => value.GetString() == "text"));
        Assert.False(metadata.RootElement.TryGetProperty("cost", out _));
        Assert.False(metadata.RootElement.TryGetProperty("id", out _));
        Assert.False(metadata.RootElement.TryGetProperty("name", out _));
    }

    [Fact]
    public void Unknown_optional_fields_are_ignored_without_losing_known_projection()
    {
        const string payloadText = """
            {
              "futureRoot": { "newShape": true },
              "providers": {
                "p": {
                  "id": "p",
                  "name": "Provider",
                  "futureProviderField": "ignored",
                  "api": "https://not-imported.example/v1",
                  "env": ["NOT_IMPORTED"],
                  "models": {
                    "m": {
                      "id": "m",
                      "name": "Model",
                      "family": "family-a",
                      "futureModelField": { "nested": true },
                      "cost": { "input": 0, "output": 0 }
                    }
                  }
                }
              },
              "models": {
                "m": { "id": "m", "name": "Model", "family": "family-a" }
              }
            }
            """;
        var payload = Encoding.UTF8.GetBytes(payloadText);

        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        Assert.Single(result.Providers);
        Assert.Single(result.ProviderModels);
        using var providerModelMetadata = JsonDocument.Parse(result.ProviderModels.Single().MetadataJson!);
        Assert.Equal("family-a", providerModelMetadata.RootElement.GetProperty("family").GetString());
        Assert.False(providerModelMetadata.RootElement.TryGetProperty("futureModelField", out _));
        Assert.False(providerModelMetadata.RootElement.TryGetProperty("cost", out _));
        using var summary = JsonDocument.Parse(result.ValidationSummaryJson!);
        Assert.True(summary.RootElement.GetProperty("unknownOptionalFieldCount").GetInt32() >= 2);
        Assert.True(summary.RootElement.GetProperty("excludedProviderFieldCount").GetInt32() >= 2);
        Assert.True(summary.RootElement.GetProperty("excludedModelFieldCount").GetInt32() >= 1);
    }

    [Theory]
    [InlineData("""{"providers":{},"providers":{},"models":{}}""")]
    [InlineData("""{"providers":{} }""")]
    [InlineData("""{"providers":[],"models":{}}""")]
    [InlineData("""{"providers":{"p":{"id":"wrong","models":{}}},"models":{"m":{"id":"m"}}}""")]
    [InlineData("""{"providers":{"p":{"id":"p","models":{"m":{"id":"m","reasoning":"yes"}}}},"models":{"m":{"id":"m"}}}""")]
    [InlineData("""{"providers":{"p":{"id":"p","models":{"m":{"id":"m","canonical_model_id":42}}}},"models":{"m":{"id":"m"}}}""")]
    [InlineData("""{"providers":{"p":{"id":"p","models":{}}},"models":{"m":{"id":"m"}}}""")]
    public void Rejects_invalid_or_empty_catalog_contracts(string payloadText)
    {
        var payload = Encoding.UTF8.GetBytes(payloadText);

        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload)));
    }

    [Fact]
    public void Rejects_malformed_json_and_manifest_hash_mismatch()
    {
        var malformed = Encoding.UTF8.GetBytes("{");
        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(malformed, CreateManifest(malformed)));

        var payload = File.ReadAllBytes(CatalogPath);
        var manifest = CreateManifest(payload).ToArray();
        var manifestText = Encoding.UTF8.GetString(manifest)
            .Replace(Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant(), new string('0', 64));

        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(payload, Encoding.UTF8.GetBytes(manifestText)));
    }

    [Fact]
    public void Rejects_unsupported_contract_version_and_inconsistent_manifest_counts()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        var manifest = Encoding.UTF8.GetString(CreateManifest(payload));

        var unsupported = manifest.Replace(
            "\"sourceContractVersion\":\"" + ModelsDevCatalogParser.SupportedSourceContractVersion + "\"",
            "\"sourceContractVersion\":\"99.0.0\"");
        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(payload, Encoding.UTF8.GetBytes(unsupported)));

        var inconsistentCounts = manifest.Replace(
            "\"source\":{",
            "\"counts\":{\"providers\":2,\"independentModels\":2,\"providerModels\":9},\"source\":{");
        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(payload, Encoding.UTF8.GetBytes(inconsistentCounts)));
    }

    private static byte[] CreateManifest(byte[] payload)
    {
        var sha256 = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
        var manifest = new
        {
            manifestVersion = ModelsDevCatalogParser.SupportedManifestVersion,
            sourceContractVersion = ModelsDevCatalogParser.SupportedSourceContractVersion,
            status = "complete",
            source = new
            {
                id = ModelsDevCatalogParser.SourceId,
                requestedUrl = "https://models.dev/catalog.json?type=all",
                finalUrl = "https://models.dev/catalog.json?type=all",
                retrievedAtUtc = "2026-11-17T15:58:58.1541221+00:00",
                httpStatus = 200,
                contentType = "application/json",
                byteCount = payload.Length,
                sha256
            }
        };

        return JsonSerializer.SerializeToUtf8Bytes(manifest);
    }
}
