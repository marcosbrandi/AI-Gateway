using System.Text.Json;

namespace AiGateway.Infrastructure.ExternalCatalog.ModelsDev;

public sealed class ModelsDevCatalogParser
{
    private static readonly HashSet<string> ProviderFields =
        new(["id", "name", "doc"], StringComparer.Ordinal);

    private static readonly HashSet<string> IndependentModelFields =
        new([
            "id", "name", "description", "family", "attachment", "reasoning",
            "tool_call", "temperature", "knowledge", "release_date", "last_updated",
            "modalities", "open_weights", "limit", "weights"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> ProviderModelFields =
        new([
            "id", "type", "name", "description", "family", "attachment", "reasoning",
            "tool_call", "temperature", "knowledge", "release_date", "last_updated",
            "modalities", "open_weights", "limit", "status", "cost",
            "canonical_model_id"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> StringFields =
        new([
            "id", "type", "name", "description", "family", "knowledge",
            "release_date", "last_updated", "status", "canonical_model_id"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> BooleanFields =
        new(["attachment", "reasoning", "tool_call", "temperature", "open_weights"],
            StringComparer.Ordinal);

    private static readonly HashSet<string> CostScalarFields =
        new([
            "input", "output", "reasoning", "cache_read", "cache_write",
            "input_audio", "output_audio"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> Modalities =
        new(["text", "audio", "image", "video", "pdf"], StringComparer.Ordinal);

    private static readonly HashSet<string> EffortValues =
        new(["none", "minimal", "low", "medium", "high", "xhigh", "max", "default"],
            StringComparer.Ordinal);

    public ModelsDevCatalogParseResult Parse(ReadOnlyMemory<byte> utf8Json)
    {
        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(utf8Json);
        }
        catch (JsonException exception)
        {
            throw Invalid("$", $"Invalid JSON: {exception.Message}");
        }

        using (document)
        {
            var diagnostics = new List<string>();
            var root = document.RootElement;
            RequireKind(root, JsonValueKind.Object, "$");
            EnsureUniqueProperties(root, "$");

            var rootProperties = PropertyMap(root);
            RequireProperty(rootProperties, "providers", JsonValueKind.Object, "$");
            RequireProperty(rootProperties, "models", JsonValueKind.Object, "$");
            ReportUnknown(root, new HashSet<string>(["providers", "models"], StringComparer.Ordinal),
                "$", diagnostics);

            var providersElement = root.GetProperty("providers");
            var modelsElement = root.GetProperty("models");
            EnsureUniqueProperties(providersElement, "$.providers");
            EnsureUniqueProperties(modelsElement, "$.models");
            if (!providersElement.EnumerateObject().Any())
                throw Invalid("$.providers", "The provider map must not be empty.");
            if (!modelsElement.EnumerateObject().Any())
                throw Invalid("$.models", "The independent model map must not be empty.");

            var independentModels = new List<ModelsDevIndependentModel>();
            foreach (var entry in modelsElement.EnumerateObject())
            {
                var path = $"$.models.{entry.Name}";
                var metadata = ParseModelMetadata(
                    entry.Name, entry.Value, path, IndependentModelFields,
                    isProviderModel: false, diagnostics);
                independentModels.Add(new ModelsDevIndependentModel(entry.Name, metadata));
            }

            var independentIds = independentModels
                .Select(model => model.ExternalId)
                .ToHashSet(StringComparer.Ordinal);

            var providers = new List<ModelsDevProvider>();
            foreach (var entry in providersElement.EnumerateObject())
            {
                var path = $"$.providers.{entry.Name}";
                var provider = entry.Value;
                RequireKind(provider, JsonValueKind.Object, path);
                EnsureUniqueProperties(provider, path);

                var providerProperties = PropertyMap(provider);
                var id = RequiredString(providerProperties, "id", path);
                if (!string.Equals(id, entry.Name, StringComparison.Ordinal))
                    throw Invalid($"{path}.id", "The record id must exactly match its provider map key.");

                var metadata = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
                {
                    ["id"] = provider.GetProperty("id").Clone()
                };
                CopyOptionalString(provider, providerProperties, "name", path, metadata);
                CopyOptionalString(provider, providerProperties, "doc", path, metadata);

                ReportUnknown(provider,
                    new HashSet<string>(
                        ["id", "name", "doc", "env", "npm", "api", "models"],
                        StringComparer.Ordinal),
                    path, diagnostics);

                RequireProperty(providerProperties, "models", JsonValueKind.Object, path);
                var providerModelsElement = provider.GetProperty("models");
                EnsureUniqueProperties(providerModelsElement, $"{path}.models");
                var providerModels = new List<ModelsDevProviderModel>();

                foreach (var modelEntry in providerModelsElement.EnumerateObject())
                {
                    var modelPath = $"{path}.models.{modelEntry.Name}";
                    var modelMetadata = ParseModelMetadata(
                        modelEntry.Name, modelEntry.Value, modelPath,
                        ProviderModelFields, isProviderModel: true, diagnostics);

                    var canonicalId = modelMetadata.TryGetValue("canonical_model_id", out var canonical)
                        ? canonical.GetString()
                        : null;
                    var hasCanonicalId = canonicalId is not null;
                    providerModels.Add(new ModelsDevProviderModel(
                        modelEntry.Name,
                        modelMetadata,
                        hasCanonicalId,
                        canonicalId,
                        hasCanonicalId && independentIds.Contains(canonicalId!)));
                }

                providers.Add(new ModelsDevProvider(entry.Name, metadata, providerModels));
            }

            return new ModelsDevCatalogParseResult(
                "models.dev",
                "1.0.0",
                providers,
                independentModels,
                diagnostics);
        }
    }

    private static Dictionary<string, JsonElement> ParseModelMetadata(
        string mapKey,
        JsonElement record,
        string path,
        HashSet<string> allowedFields,
        bool isProviderModel,
        List<string> diagnostics)
    {
        RequireKind(record, JsonValueKind.Object, path);
        EnsureUniqueProperties(record, path);
        var properties = PropertyMap(record);

        var id = RequiredString(properties, "id", path);
        if (!string.Equals(id, mapKey, StringComparison.Ordinal))
            throw Invalid($"{path}.id", "The record id must exactly match its map key.");

        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["id"] = record.GetProperty("id").Clone()
        };

        foreach (var field in StringFields.Where(field => field != "id" && allowedFields.Contains(field)))
            CopyOptionalString(record, properties, field, path, result);

        foreach (var field in BooleanFields.Where(allowedFields.Contains))
            CopyOptionalBoolean(record, properties, field, path, result);

        if (properties.ContainsKey("modalities"))
        {
            ValidateModalities(properties["modalities"], $"{path}.modalities", diagnostics);
            result["modalities"] = ProjectObject(properties["modalities"], ["input", "output"]);
        }
        else if (isProviderModel)
        {
            throw Invalid($"{path}.modalities", "Provider-model records require modalities.");
        }

        if (properties.ContainsKey("limit"))
        {
            ValidateLimit(properties["limit"], $"{path}.limit", isProviderModel, diagnostics);
            result["limit"] = ProjectObject(properties["limit"], ["context", "input", "output"]);
        }

        if (properties.ContainsKey("weights") && allowedFields.Contains("weights"))
        {
            ValidateWeights(properties["weights"], $"{path}.weights", diagnostics);
            result["weights"] = ProjectWeights(properties["weights"]);
        }

        if (properties.ContainsKey("cost") && isProviderModel)
        {
            ValidateCost(properties["cost"], $"{path}.cost", diagnostics);
            result["cost"] = ProjectCost(properties["cost"]);
        }

        if (properties.ContainsKey("reasoning_options") && isProviderModel)
            ValidateReasoningOptions(properties["reasoning_options"], $"{path}.reasoning_options");

        if (isProviderModel && properties.TryGetValue("reasoning", out var reasoning))
        {
            var isReasoning = reasoning.GetBoolean();
            var hasOptions = properties.ContainsKey("reasoning_options");
            if (isReasoning != hasOptions)
                throw Invalid($"{path}.reasoning_options",
                    isReasoning
                        ? "reasoning_options is required when reasoning is true."
                        : "reasoning_options must be absent when reasoning is false.");

            if (!isReasoning && properties.TryGetValue("cost", out var cost) &&
                cost.ValueKind == JsonValueKind.Object &&
                cost.TryGetProperty("reasoning", out _))
            {
                throw Invalid($"{path}.cost.reasoning",
                    "Reasoning cost is invalid when reasoning is false.");
            }
        }
        else if (isProviderModel && properties.ContainsKey("reasoning_options"))
        {
            throw Invalid($"{path}.reasoning_options",
                "reasoning_options requires an explicit reasoning boolean.");
        }

        ReportUnknown(record, allowedFields, path, diagnostics,
            isProviderModel ? ["reasoning_options"] : null);

        return result;
    }

    private static void ValidateModalities(
        JsonElement value, string path, List<string> diagnostics)
    {
        RequireKind(value, JsonValueKind.Object, path);
        EnsureUniqueProperties(value, path);
        var properties = PropertyMap(value);
        RequireProperty(properties, "input", JsonValueKind.Array, path);
        RequireProperty(properties, "output", JsonValueKind.Array, path);

        foreach (var name in new[] { "input", "output" })
        {
            var array = properties[name];
            var index = 0;
            foreach (var item in array.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String ||
                    !Modalities.Contains(item.GetString()!))
                    throw Invalid($"{path}.{name}[{index}]",
                        "Unsupported modality; expected text, audio, image, video, or pdf.");
                index++;
            }
        }

        ReportUnknown(value, new HashSet<string>(["input", "output"], StringComparer.Ordinal),
            path, diagnostics);
    }

    private static void ValidateLimit(JsonElement value, string path, bool providerModel, List<string> diagnostics)
    {
        RequireKind(value, JsonValueKind.Object, path);
        EnsureUniqueProperties(value, path);
        var properties = PropertyMap(value);
        RequireNonNegativeNumber(properties, "context", path);
        if (properties.ContainsKey("input"))
            RequireNonNegativeNumber(properties, "input", path);
        if (properties.ContainsKey("output"))
            RequireNonNegativeNumber(properties, "output", path);
        else if (providerModel)
            throw Invalid($"{path}.output", "Provider-model limits require output.");

        ReportUnknown(value, new HashSet<string>(["context", "input", "output"], StringComparer.Ordinal),
            path, diagnostics);
    }

    private static void ValidateWeights(
        JsonElement value, string path, List<string> diagnostics)
    {
        RequireKind(value, JsonValueKind.Array, path);
        var index = 0;
        foreach (var item in value.EnumerateArray())
        {
            var itemPath = $"{path}[{index}]";
            RequireKind(item, JsonValueKind.Object, itemPath);
            EnsureUniqueProperties(item, itemPath);
            var properties = PropertyMap(item);
            var url = RequiredString(properties, "url", itemPath);
            if (!Uri.TryCreate(url, UriKind.Absolute, out _))
                throw Invalid($"{itemPath}.url", "weights.url must be an absolute URL.");

            foreach (var field in new[] { "label", "format", "quantization" })
            {
                if (properties.ContainsKey(field))
                {
                    var text = RequireString(properties[field], $"{itemPath}.{field}");
                    if (string.IsNullOrWhiteSpace(text))
                        throw Invalid($"{itemPath}.{field}", "The value must not be empty.");
                }
            }

            ReportUnknown(item, new HashSet<string>(
                ["url", "label", "format", "quantization"], StringComparer.Ordinal),
                itemPath, diagnostics);
            index++;
        }
    }

    private static void ValidateCost(JsonElement value, string path, List<string> diagnostics)
    {
        ValidateCostObject(value, path, allowContextOver200k: true, allowTiers: true, diagnostics: diagnostics);
    }

    private static void ValidateCostObject(
        JsonElement value, string path, bool allowContextOver200k, bool allowTiers, List<string> diagnostics)
    {
        RequireKind(value, JsonValueKind.Object, path);
        EnsureUniqueProperties(value, path);
        var properties = PropertyMap(value);
        RequireNonNegativeNumber(properties, "input", path);
        RequireNonNegativeNumber(properties, "output", path);

        foreach (var field in CostScalarFields.Where(field => field is not "input" and not "output"))
        {
            if (properties.ContainsKey(field))
                RequireNonNegativeNumber(properties, field, path);
        }

        if (properties.ContainsKey("context_over_200k"))
        {
            if (!allowContextOver200k)
                throw Invalid($"{path}.context_over_200k",
                    "Nested context_over_200k is not supported.");
            ValidateCostObject(properties["context_over_200k"],
                $"{path}.context_over_200k", allowContextOver200k: false, allowTiers: false, diagnostics: diagnostics);
        }

        if (properties.ContainsKey("tiers"))
        {
            if (!allowTiers)
                throw Invalid($"{path}.tiers", "Nested cost tiers are not supported.");
            var tiers = properties["tiers"];
            RequireKind(tiers, JsonValueKind.Array, $"{path}.tiers");
            var sizes = new HashSet<long>();
            var index = 0;
            foreach (var tierEntry in tiers.EnumerateArray())
            {
                var tierPath = $"{path}.tiers[{index}]";
                RequireKind(tierEntry, JsonValueKind.Object, tierPath);
                EnsureUniqueProperties(tierEntry, tierPath);
                var tierProperties = PropertyMap(tierEntry);
                RequireProperty(tierProperties, "tier", JsonValueKind.Object, tierPath);
                var tier = tierProperties["tier"];
                EnsureUniqueProperties(tier, $"{tierPath}.tier");
                var tierMembers = PropertyMap(tier);
                var size = RequiredNonNegativeInteger(tierMembers, "size", $"{tierPath}.tier");
                if (!sizes.Add(size))
                    throw Invalid($"{tierPath}.tier.size", "Cost tier sizes must be unique.");
                if (tierMembers.ContainsKey("type") &&
                    RequireString(tierMembers["type"], $"{tierPath}.tier.type") != "context")
                    throw Invalid($"{tierPath}.tier.type", "Only the context tier type is supported.");
                ReportUnknown(tier, new HashSet<string>(["type", "size"], StringComparer.Ordinal),
                    $"{tierPath}.tier", diagnostics);

                var tierCost = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                foreach (var scalar in CostScalarFields)
                    if (tierProperties.ContainsKey(scalar))
                        tierCost[scalar] = tierProperties[scalar];
                RequireNonNegativeNumber(tierCost, "input", tierPath);
                RequireNonNegativeNumber(tierCost, "output", tierPath);
                foreach (var scalar in CostScalarFields.Where(field => field is not "input" and not "output"))
                    if (tierCost.ContainsKey(scalar))
                        RequireNonNegativeNumber(tierCost, scalar, tierPath);

                ReportUnknown(tierEntry,
                    new HashSet<string>(CostScalarFields.Append("tier"), StringComparer.Ordinal),
                    tierPath, diagnostics);
                index++;
            }
        }

        var allowed = new HashSet<string>(CostScalarFields, StringComparer.Ordinal);
        if (allowContextOver200k) allowed.Add("context_over_200k");
        if (allowTiers) allowed.Add("tiers");
        ReportUnknown(value, allowed, path, diagnostics);
    }

    private static void ValidateReasoningOptions(JsonElement value, string path)
    {
        RequireKind(value, JsonValueKind.Array, path);
        var index = 0;
        foreach (var option in value.EnumerateArray())
        {
            var optionPath = $"{path}[{index}]";
            RequireKind(option, JsonValueKind.Object, optionPath);
            EnsureUniqueProperties(option, optionPath);
            var properties = PropertyMap(option);
            var type = RequiredString(properties, "type", optionPath);
            switch (type)
            {
                case "toggle":
                    if (properties.Count != 1)
                        throw Invalid(optionPath, "toggle reasoning option accepts only the type member.");
                    break;
                case "effort":
                    RequireProperty(properties, "values", JsonValueKind.Array, optionPath);
                    foreach (var item in properties["values"].EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.Null) continue;
                        if (item.ValueKind != JsonValueKind.String)
                            throw Invalid($"{optionPath}.values", "Effort values must be strings or null.");
                        var effort = item.GetString();
                        if (effort == "null") continue;
                        if (!EffortValues.Contains(effort!))
                            throw Invalid($"{optionPath}.values", "Unsupported reasoning effort value.");
                    }
                    if (properties.Count != 2)
                        throw Invalid(optionPath, "effort reasoning option accepts only type and values.");
                    break;
                case "budget_tokens":
                    if (properties.ContainsKey("min"))
                        RequireNumber(properties["min"], $"{optionPath}.min", -1);
                    if (properties.ContainsKey("max"))
                        RequireNumber(properties["max"], $"{optionPath}.max", 0);
                    if (properties.ContainsKey("min") && properties.ContainsKey("max") &&
                        properties["min"].GetDouble() > properties["max"].GetDouble())
                        throw Invalid(optionPath, "budget_tokens min must not exceed max.");
                    if (properties.Keys.Any(key => key is not "type" and not "min" and not "max"))
                        throw Invalid(optionPath, "Unknown budget_tokens reasoning option member.");
                    break;
                default:
                    throw Invalid($"{optionPath}.type", "Unsupported reasoning option discriminator.");
            }
            index++;
        }
    }

    private static JsonElement ProjectObject(JsonElement source, IEnumerable<string> allowedFields)
    {
        var allowed = allowedFields.ToHashSet(StringComparer.Ordinal);
        var values = source.EnumerateObject()
            .Where(property => allowed.Contains(property.Name))
            .ToDictionary(property => property.Name, property => property.Value.Clone(),
                StringComparer.Ordinal);
        return JsonSerializer.SerializeToElement(values);
    }

    private static JsonElement ProjectWeights(JsonElement source)
    {
        var projected = source.EnumerateArray()
            .Select(item => ProjectObject(item, ["url", "label", "format", "quantization"]))
            .ToArray();
        return JsonSerializer.SerializeToElement(projected);
    }

    private static JsonElement ProjectCost(JsonElement source)
    {
        var values = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var property in source.EnumerateObject())
        {
            if (CostScalarFields.Contains(property.Name))
            {
                values[property.Name] = property.Value.Clone();
            }
            else if (property.Name == "context_over_200k")
            {
                values[property.Name] = ProjectObject(property.Value, CostScalarFields);
            }
            else if (property.Name == "tiers")
            {
                var tiers = property.Value.EnumerateArray().Select(tier =>
                {
                    var tierValues = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                    foreach (var member in tier.EnumerateObject())
                    {
                        if (CostScalarFields.Contains(member.Name))
                            tierValues[member.Name] = member.Value.Clone();
                        else if (member.Name == "tier")
                            tierValues[member.Name] = ProjectObject(member.Value, ["type", "size"]);
                    }
                    return JsonSerializer.SerializeToElement(tierValues);
                }).ToArray();
                values[property.Name] = JsonSerializer.SerializeToElement(tiers);
            }
        }
        return JsonSerializer.SerializeToElement(values);
    }

    private static void CopyOptionalString(
        JsonElement record,
        Dictionary<string, JsonElement> properties,
        string field,
        string path,
        Dictionary<string, JsonElement> destination)
    {
        if (!properties.ContainsKey(field)) return;
        RequireString(properties[field], $"{path}.{field}");
        destination[field] = record.GetProperty(field).Clone();
    }

    private static void CopyOptionalBoolean(
        JsonElement record,
        Dictionary<string, JsonElement> properties,
        string field,
        string path,
        Dictionary<string, JsonElement> destination)
    {
        if (!properties.ContainsKey(field)) return;
        RequireKind(properties[field], JsonValueKind.True, $"{path}.{field}",
            allowFalse: true);
        destination[field] = record.GetProperty(field).Clone();
    }

    private static string RequiredString(
        Dictionary<string, JsonElement> properties, string name, string path)
    {
        RequireProperty(properties, name, JsonValueKind.String, path);
        var value = properties[name].GetString();
        if (string.IsNullOrWhiteSpace(value))
            throw Invalid($"{path}.{name}", "A non-empty string is required.");
        return value;
    }

    private static string RequireString(JsonElement value, string path)
    {
        RequireKind(value, JsonValueKind.String, path);
        return value.GetString()!;
    }

    private static void RequireNonNegativeNumber(
        Dictionary<string, JsonElement> properties, string name, string path)
    {
        RequireProperty(properties, name, JsonValueKind.Number, path);
        RequireNumber(properties[name], $"{path}.{name}", 0);
    }

    private static void RequireNumber(JsonElement value, string path, double minimum)
    {
        if (value.ValueKind != JsonValueKind.Number ||
            !value.TryGetDouble(out var number) ||
            !double.IsFinite(number) || number < minimum)
            throw Invalid(path, $"A finite JSON number greater than or equal to {minimum} is required.");
    }

    private static long RequiredNonNegativeInteger(
        Dictionary<string, JsonElement> properties, string name, string path)
    {
        RequireProperty(properties, name, JsonValueKind.Number, path);
        if (!properties[name].TryGetInt64(out var value) || value < 0)
            throw Invalid($"{path}.{name}", "A non-negative integer is required.");
        return value;
    }

    private static void RequireProperty(
        Dictionary<string, JsonElement> properties,
        string name,
        JsonValueKind kind,
        string path)
    {
        if (!properties.TryGetValue(name, out var value))
            throw Invalid($"{path}.{name}", "Required property is missing.");
        RequireKind(value, kind, $"{path}.{name}");
    }

    private static void RequireKind(
        JsonElement value, JsonValueKind kind, string path, bool allowFalse = false)
    {
        if (allowFalse && kind == JsonValueKind.True)
        {
            if (value.ValueKind is JsonValueKind.True or JsonValueKind.False) return;
        }
        else if (value.ValueKind == kind)
        {
            return;
        }
        throw Invalid(path, $"Expected JSON {kind}, received {value.ValueKind}.");
    }

    private static Dictionary<string, JsonElement> PropertyMap(JsonElement value) =>
        value.EnumerateObject().ToDictionary(
            property => property.Name,
            property => property.Value,
            StringComparer.Ordinal);

    private static void EnsureUniqueProperties(JsonElement value, string path)
    {
        if (value.ValueKind != JsonValueKind.Object) return;
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject())
            if (!names.Add(property.Name))
                throw Invalid($"{path}.{property.Name}", "Duplicate JSON object member.");
    }

    private static void ReportUnknown(
        JsonElement value,
        HashSet<string> allowed,
        string path,
        List<string>? diagnostics,
        IEnumerable<string>? validationOnly = null)
    {
        var recognized = validationOnly is null
            ? allowed
            : new HashSet<string>(allowed.Concat(validationOnly), StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject())
        {
            if (!recognized.Contains(property.Name))
                diagnostics?.Add($"Ignored unknown field: {path}.{property.Name}");
        }
    }

    private static ModelsDevCatalogValidationException Invalid(string path, string message) =>
        new($"{path}: {message}");

}

public sealed record ModelsDevCatalogParseResult(
    string SourceId,
    string ContractVersion,
    IReadOnlyList<ModelsDevProvider> Providers,
    IReadOnlyList<ModelsDevIndependentModel> IndependentModels,
    IReadOnlyList<string> Diagnostics);

public sealed record ModelsDevProvider(
    string ExternalId,
    IReadOnlyDictionary<string, JsonElement> Metadata,
    IReadOnlyList<ModelsDevProviderModel> Models);

public sealed record ModelsDevIndependentModel(
    string ExternalId,
    IReadOnlyDictionary<string, JsonElement> Metadata);

public sealed record ModelsDevProviderModel(
    string ExternalId,
    IReadOnlyDictionary<string, JsonElement> Metadata,
    bool HasCanonicalModelId,
    string? CanonicalModelId,
    bool CanonicalModelResolved);

public sealed class ModelsDevCatalogValidationException(string message)
    : Exception(message);
