using System.Text.Json.Nodes;
using AiGateway.Infrastructure.ExternalCatalog.ModelsDev;

namespace AiGateway.Tests;

public sealed class ModelsDevCatalogParserTests
{
    private const string FixtureDirectory = "Fixtures/ModelsDev/catalog-v1";

    private static string FixturePath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, FixtureDirectory, fileName);

    [Fact]
    public void Parse_SourceFixture_PreservesSourceScopedIdentityAndCanonicalStates()
    {
        var result = new ModelsDevCatalogParser().Parse(
            File.ReadAllBytes(FixturePath("catalog.json")));

        var provider = Assert.Single(result.Providers);
        Assert.Equal("models.dev", result.SourceId);
        Assert.Equal("inference", provider.ExternalId);
        Assert.Equal(9, provider.Models.Count);
        Assert.Equal(2, result.IndependentModels.Count);

        Assert.DoesNotContain("env", provider.Metadata.Keys);
        Assert.DoesNotContain("npm", provider.Metadata.Keys);
        Assert.DoesNotContain("api", provider.Metadata.Keys);

        var resolved = Assert.Single(provider.Models.Where(
            model => model.ExternalId == "mistral/mistral-nemo-12b-instruct"));
        Assert.True(resolved.HasCanonicalModelId);
        Assert.True(resolved.CanonicalModelResolved);
        Assert.Equal("mistral/mistral-nemo", resolved.CanonicalModelId);

        var missing = Assert.Single(provider.Models.Where(
            model => model.ExternalId == "qwen/qwen-2.5-7b-vision-instruct"));
        Assert.False(missing.HasCanonicalModelId);
        Assert.Null(missing.CanonicalModelId);
        Assert.False(missing.CanonicalModelResolved);

        var unresolved = Assert.Single(provider.Models.Where(
            model => model.ExternalId == "qwen/qwen3-embedding-4b"));
        Assert.True(unresolved.HasCanonicalModelId);
        Assert.False(unresolved.CanonicalModelResolved);
        Assert.Equal("alibaba/qwen3-embedding-4b", unresolved.CanonicalModelId);

        Assert.Contains(result.Diagnostics, diagnostic =>
            diagnostic.Contains("$.models.google/gemma-2-2b-it.license", StringComparison.Ordinal));
    }

    [Fact]
    public void Parse_SyntheticFixture_ValidatesNestedShapesAndKeepsOnlyAllowlistedMembers()
    {
        var result = new ModelsDevCatalogParser().Parse(
            File.ReadAllBytes(FixturePath("nested-shapes-v1.json")));

        var providerModel = Assert.Single(Assert.Single(result.Providers).Models);
        var independentModel = Assert.Single(result.IndependentModels);

        var modalities = providerModel.Metadata["modalities"];
        Assert.Equal("pdf", modalities.GetProperty("input")[2].GetString());

        var cost = providerModel.Metadata["cost"];
        Assert.Equal(2, cost.GetProperty("tiers").GetArrayLength());
        Assert.False(cost.GetProperty("tiers")[1].GetProperty("tier").TryGetProperty("type", out _));
        Assert.False(providerModel.Metadata.ContainsKey("reasoning_options"));

        Assert.Equal(2, independentModel.Metadata["weights"].GetArrayLength());
        Assert.True(providerModel.CanonicalModelResolved);
    }

    [Fact]
    public void Parse_UnknownNestedMembers_AreDiagnosedAndNeverProjected()
    {
        var root = LoadSyntheticFixture();
        root["providers"]!["synthetic-provider"]!["models"]!["synthetic/provider-model"]!
            ["modalities"]!["future_modality_group"] = true;
        root["providers"]!["synthetic-provider"]!["models"]!["synthetic/provider-model"]!
            ["cost"]!["future_cost_field"] = 12.5;
        root["models"]!["synthetic/lab-model"]!["weights"]![0]!["future_weight_field"] = "ignore";

        var result = Parse(root);
        var providerModel = Assert.Single(Assert.Single(result.Providers).Models);
        var independentModel = Assert.Single(result.IndependentModels);

        Assert.False(providerModel.Metadata["modalities"].TryGetProperty(
            "future_modality_group", out _));
        Assert.False(providerModel.Metadata["cost"].TryGetProperty(
            "future_cost_field", out _));
        Assert.False(independentModel.Metadata["weights"][0].TryGetProperty(
            "future_weight_field", out _));

        Assert.Contains(result.Diagnostics, value => value.Contains("future_modality_group", StringComparison.Ordinal));
        Assert.Contains(result.Diagnostics, value => value.Contains("future_cost_field", StringComparison.Ordinal));
        Assert.Contains(result.Diagnostics, value => value.Contains("future_weight_field", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("wrong-limit-type")]
    [InlineData("missing-modalities-member")]
    [InlineData("unsupported-modality")]
    [InlineData("negative-cost")]
    [InlineData("malformed-weight-url")]
    [InlineData("duplicate-tier-size")]
    [InlineData("reasoning-cost-when-disabled")]
    public void Parse_InvalidNestedShape_RejectsTheEntireCandidate(string mutation)
    {
        var root = LoadSyntheticFixture();
        var providerModel = root["providers"]!["synthetic-provider"]!["models"]!["synthetic/provider-model"]!;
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
                root["models"]!["synthetic/lab-model"]!["weights"]![0]!["url"] = "not a URL";
                break;
            case "duplicate-tier-size":
                providerModel["cost"]!["tiers"]![1]!["tier"]!["size"] = 128000;
                break;
            case "reasoning-cost-when-disabled":
                providerModel["reasoning"] = false;
                providerModel["cost"]!["reasoning"] = 2;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mutation));
        }

        var exception = Assert.Throws<ModelsDevCatalogValidationException>(() => Parse(root));
        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
    }

    [Fact]
    public void Parse_RejectsDuplicateJsonObjectMembers()
    {
        const string json = """{"providers":{},"models":{},"models":{}}""";
        var exception = Assert.Throws<ModelsDevCatalogValidationException>(
            () => new ModelsDevCatalogParser().Parse(System.Text.Encoding.UTF8.GetBytes(json)));
        Assert.Contains("Duplicate JSON object member", exception.Message, StringComparison.Ordinal);
    }

    private static JsonObject LoadSyntheticFixture() =>
        JsonNode.Parse(File.ReadAllText(FixturePath("nested-shapes-v1.json")))!.AsObject();

    private static ModelsDevCatalogParseResult Parse(JsonObject root) =>
        new ModelsDevCatalogParser().Parse(
            System.Text.Encoding.UTF8.GetBytes(root.ToJsonString()));
}
