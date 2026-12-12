using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AiGateway.Application.Catalog;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogApplicationParserTests
{
    private const string CatalogRelativePath = "Fixtures/ModelsDev/catalog-v1/catalog.json";
    private const string SeedRelativePath = "Fixtures/ModelsDev/Seed/catalog.json.gz";
    private const string SeedManifestRelativePath = "Fixtures/ModelsDev/Seed/manifest.json";

    private static string CatalogPath => Path.Combine(AppContext.BaseDirectory, CatalogRelativePath);
    private static string SeedPath => Path.Combine(AppContext.BaseDirectory, SeedRelativePath);
    private static string SeedManifestPath => Path.Combine(AppContext.BaseDirectory, SeedManifestRelativePath);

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
    public void Parses_the_approved_synthetic_nested_shape_fixture()
    {
        var payload = File.ReadAllBytes(Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures/ModelsDev/catalog-v1/nested-shapes-v1.json"));

        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        var providerModel = Assert.Single(result.ProviderModels);
        Assert.Equal("synthetic/provider-model", providerModel.ExternalModelId);
        Assert.Equal("synthetic/lab-model", providerModel.CanonicalModelId);

        using var providerMetadata = JsonDocument.Parse(providerModel.MetadataJson!);
        var cost = providerMetadata.RootElement.GetProperty("cost");
        Assert.Equal(2, cost.GetProperty("tiers").GetArrayLength());
        Assert.False(providerMetadata.RootElement.TryGetProperty("reasoning_options", out _));

        var independentModel = Assert.Single(result.IndependentModels);
        using var independentMetadata = JsonDocument.Parse(independentModel.MetadataJson!);
        Assert.Equal(2, independentMetadata.RootElement.GetProperty("weights").GetArrayLength());
        Assert.Equal(
            "safetensors",
            independentMetadata.RootElement.GetProperty("weights")[0].GetProperty("format").GetString());
    }

    [Fact]
    public void Parses_the_committed_full_gzip_seed_against_its_provenance_manifest()
    {
        var result = new ModelsDevCatalogParser().ParseGzipSeed(
            File.ReadAllBytes(SeedPath),
            File.ReadAllBytes(SeedManifestPath));

        Assert.Equal(328, result.Providers.Count);
        Assert.Equal(661, result.IndependentModels.Count);
        Assert.Equal(10_162, result.ProviderModels.Count);

        using var summary = JsonDocument.Parse(result.ValidationSummaryJson!);
        Assert.Equal(8_830, summary.RootElement.GetProperty("providerModelsWithCanonicalModelId").GetInt32());
        Assert.Equal(69, summary.RootElement.GetProperty("unresolvedDistinctCanonicalIds").GetInt32());
        Assert.Equal(51, summary.RootElement.GetProperty("unreferencedIndependentModels").GetInt32());
    }

    [Fact]
    public void Metadata_projection_keeps_reference_cost_and_excludes_operational_provider_configuration()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        var provider = Assert.Single(result.Providers);
        using var providerMetadata = JsonDocument.Parse(provider.MetadataJson!);
        Assert.Equal("https://inference.net/models", providerMetadata.RootElement.GetProperty("doc").GetString());

        var mistral = result.ProviderModels.Single(model =>
            model.ExternalModelId == "mistral/mistral-nemo-12b-instruct");
        using var metadata = JsonDocument.Parse(mistral.MetadataJson!);

        Assert.Equal("mistral-nemo", metadata.RootElement.GetProperty("family").GetString());
        Assert.Contains(
            metadata.RootElement.GetProperty("modalities").GetProperty("input").EnumerateArray(),
            value => value.GetString() == "text");
        Assert.Equal(0.038, metadata.RootElement.GetProperty("cost").GetProperty("input").GetDouble());
        Assert.Equal(0.1, metadata.RootElement.GetProperty("cost").GetProperty("output").GetDouble());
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
                  "doc": "https://provider.example/docs",
                  "futureProviderField": "ignored",
                  "api": "https://not-imported.example/v1",
                  "env": ["NOT_IMPORTED"],
                  "models": {
                    "m": {
                      "id": "m",
                      "name": "Model",
                      "family": "family-a",
                      "modalities": {
                        "input": ["text"],
                        "output": ["text"],
                        "future_modality_group": true
                      },
                      "weights": [{ "url": "https://example.test/model.safetensors" }],
                      "futureModelField": { "nested": true },
                      "cost": { "input": 0, "output": 0 }
                    }
                  }
                }
              },
              "models": {
                "m": {
                  "id": "m",
                  "name": "Model",
                  "family": "family-a",
                  "cost": { "input": 0.25, "output": 0.5 }
                }
              }
            }
            """;
        var payload = Encoding.UTF8.GetBytes(payloadText);

        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        var importedProvider = Assert.Single(result.Providers);
        using var providerMetadata = JsonDocument.Parse(importedProvider.MetadataJson!);
        Assert.Equal("https://provider.example/docs", providerMetadata.RootElement.GetProperty("doc").GetString());
        Assert.Single(result.ProviderModels);
        using var providerModelMetadata = JsonDocument.Parse(result.ProviderModels.Single().MetadataJson!);
        Assert.Equal("family-a", providerModelMetadata.RootElement.GetProperty("family").GetString());
        Assert.False(providerModelMetadata.RootElement.TryGetProperty("futureModelField", out _));
        Assert.Equal(0, providerModelMetadata.RootElement.GetProperty("cost").GetProperty("input").GetDouble());
        Assert.False(providerModelMetadata.RootElement.GetProperty("modalities").TryGetProperty("future_modality_group", out _));
        Assert.False(providerModelMetadata.RootElement.TryGetProperty("weights", out _));
        using var summary = JsonDocument.Parse(result.ValidationSummaryJson!);
        Assert.True(summary.RootElement.GetProperty("unknownOptionalFieldCount").GetInt32() >= 3);
        var ignoredFields = summary.RootElement.GetProperty("unknownOptionalFieldNames")
            .EnumerateArray().Select(value => value.GetString()).ToArray();
        Assert.Contains("providers.p.models.m.modalities.future_modality_group", ignoredFields);
        Assert.True(summary.RootElement.GetProperty("excludedProviderFieldCount").GetInt32() >= 2);
        Assert.True(summary.RootElement.GetProperty("excludedModelFieldCount").GetInt32() >= 2);
        using var independentModelMetadata = JsonDocument.Parse(result.IndependentModels.Single().MetadataJson!);
        Assert.False(independentModelMetadata.RootElement.TryGetProperty("cost", out _));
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
    public void Strict_nested_projection_preserves_contract_fields_without_persisting_validation_only_members()
    {
        var payload = Encoding.UTF8.GetBytes(NestedContractPayload);
        var result = new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload));

        using var providerMetadata = JsonDocument.Parse(result.ProviderModels.Single().MetadataJson!);
        var provider = providerMetadata.RootElement;
        Assert.Equal(128000.5, provider.GetProperty("limit").GetProperty("context").GetDouble());
        Assert.Equal(64000.25, provider.GetProperty("limit").GetProperty("input").GetDouble());
        Assert.Equal(0.3, provider.GetProperty("cost").GetProperty("reasoning").GetDouble());
        Assert.Equal(0.5, provider.GetProperty("cost").GetProperty("context_over_200k").GetProperty("input").GetDouble());
        Assert.Equal(400000, provider.GetProperty("cost").GetProperty("tiers")[1].GetProperty("tier").GetProperty("size").GetInt32());
        Assert.False(provider.TryGetProperty("reasoning_options", out _));

        using var independentMetadata = JsonDocument.Parse(result.IndependentModels.Single().MetadataJson!);
        var independent = independentMetadata.RootElement;
        var weight = Assert.Single(independent.GetProperty("weights").EnumerateArray());
        Assert.Equal("Main", weight.GetProperty("label").GetString());
        Assert.Equal("safetensors", weight.GetProperty("format").GetString());
        Assert.Equal("Q4_K_M", weight.GetProperty("quantization").GetString());
        Assert.Equal(8192.5, independent.GetProperty("limit").GetProperty("context").GetDouble());
    }

    [Theory]
    [InlineData("wrong-limit-type")]
    [InlineData("missing-modalities-member")]
    [InlineData("unsupported-modality")]
    [InlineData("negative-cost")]
    [InlineData("malformed-weight-url")]
    [InlineData("duplicate-tier-size")]
    [InlineData("reasoning-cost-when-disabled")]
    [InlineData("reasoning-options-required")]
    [InlineData("invalid-reasoning-budget")]
    [InlineData("missing-provider-output-limit")]
    public void Rejects_invalid_models_dev_nested_contract_shapes(string mutation)
    {
        var root = JsonNode.Parse(NestedContractPayload)!.AsObject();
        var providerModel = root["providers"]!["p"]!["models"]!["m"]!;
        switch (mutation)
        {
            case "wrong-limit-type":
                providerModel["limit"]!["context"] = "128000";
                break;
            case "missing-modalities-member":
                providerModel["modalities"]!.AsObject().Remove("output");
                break;
            case "unsupported-modality":
                providerModel["modalities"]!["input"]![0] = "spatial";
                break;
            case "negative-cost":
                providerModel["cost"]!["input"] = -0.01;
                break;
            case "malformed-weight-url":
                root["models"]!["i"]!["weights"]![0]!["url"] = "not a URL";
                break;
            case "duplicate-tier-size":
                providerModel["cost"]!["tiers"]![1]!["tier"]!["size"] = 200000;
                break;
            case "reasoning-cost-when-disabled":
                providerModel["reasoning"] = false;
                break;
            case "reasoning-options-required":
                providerModel.AsObject().Remove("reasoning_options");
                break;
            case "invalid-reasoning-budget":
                providerModel["reasoning_options"]![2]!["min"] = 5000;
                break;
            case "missing-provider-output-limit":
                providerModel["limit"]!.AsObject().Remove("output");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mutation));
        }

        var payload = Encoding.UTF8.GetBytes(root.ToJsonString());
        Assert.Throws<FormatException>(() =>
            new ModelsDevCatalogParser().Parse(payload, CreateManifest(payload)));
    }

    private const string NestedContractPayload = """
        {
          "providers": {
            "p": {
              "id": "p",
              "models": {
                "m": {
                  "id": "m",
                  "reasoning": true,
                  "reasoning_options": [
                    { "type": "toggle" },
                    { "type": "effort", "values": ["low", null] },
                    { "type": "budget_tokens", "min": -1, "max": 4096 }
                  ],
                  "modalities": { "input": ["text", "image"], "output": ["text"] },
                  "limit": { "context": 128000.5, "input": 64000.25, "output": 8192.5 },
                  "cost": {
                    "input": 0.1,
                    "output": 0.2,
                    "reasoning": 0.3,
                    "context_over_200k": { "input": 0.5, "output": 0.6 },
                    "tiers": [
                      { "input": 0.7, "output": 0.8, "tier": { "type": "context", "size": 200000 } },
                      { "input": 0.9, "output": 1.0, "tier": { "size": 400000 } }
                    ]
                  }
                }
              }
            }
          },
          "models": {
            "i": {
              "id": "i",
              "modalities": { "input": ["text"], "output": ["text"] },
              "limit": { "context": 8192.5, "input": 4096.25 },
              "weights": [
                {
                  "url": "https://example.test/model.safetensors",
                  "label": "Main",
                  "format": "safetensors",
                  "quantization": "Q4_K_M"
                }
              ]
            }
          }
        }
        """;

    [Fact]
    public void Gzip_seed_parser_verifies_compressed_artifact_and_bounds_decompression()
    {
        var payload = File.ReadAllBytes(CatalogPath);
        using var compressedStream = new MemoryStream();
        using (var gzip = new GZipStream(compressedStream, CompressionLevel.Optimal, leaveOpen: true))
            gzip.Write(payload);
        var compressed = compressedStream.ToArray();

        var parser = new ModelsDevCatalogParser();
        var parsed = parser.ParseGzipSeed(compressed, CreateGzipManifest(payload, compressed));
        Assert.Equal(9, parsed.ProviderModels.Count);

        var corrupted = compressed.ToArray();
        corrupted[0] ^= 0x01;
        Assert.Throws<FormatException>(() =>
            parser.ParseGzipSeed(corrupted, CreateGzipManifest(payload, compressed)));

        Assert.Throws<FormatException>(() =>
            parser.ParseGzipSeed(
                compressed,
                CreateGzipManifest(payload, compressed, ModelsDevCatalogParser.MaximumPayloadBytes + 1)));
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

    private static byte[] CreateGzipManifest(
        byte[] uncompressed,
        byte[] compressed,
        int? declaredUncompressedLength = null)
    {
        var sourceSha256 = Convert.ToHexString(SHA256.HashData(uncompressed)).ToLowerInvariant();
        var artifactSha256 = Convert.ToHexString(SHA256.HashData(compressed)).ToLowerInvariant();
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
                retrievedAtUtc = "2026-11-27T14:56:15.094950+00:00",
                httpStatus = 200,
                contentType = "application/json",
                byteCount = uncompressed.Length,
                sha256 = sourceSha256
            },
            artifact = new
            {
                path = "catalog.json.gz",
                format = "json",
                compression = "gzip",
                byteCount = compressed.Length,
                sha256 = artifactSha256,
                uncompressedByteCount = declaredUncompressedLength ?? uncompressed.Length,
                uncompressedSha256 = sourceSha256
            }
        };

        return JsonSerializer.SerializeToUtf8Bytes(manifest);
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
