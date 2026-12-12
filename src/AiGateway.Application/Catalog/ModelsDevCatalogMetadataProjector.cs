using System.Text.Json;

namespace AiGateway.Application.Catalog;

/// <summary>
/// Validates and projects the models.dev v1 nested metadata contract.
/// This is source-reference metadata only; it does not configure operational providers,
/// offers, pricing, quota, enablement, or routing.
/// </summary>
internal static class ModelsDevCatalogMetadataProjector
{
    private const int MaximumDiagnosticFieldPathLength = 512;
    private const int MaximumMetadataJsonLength = 65_536;

    private static readonly HashSet<string> Modalities =
        new(["text", "audio", "image", "video", "pdf"], StringComparer.Ordinal);

    private static readonly HashSet<string> EffortValues =
        new(["none", "minimal", "low", "medium", "high", "xhigh", "max", "default"],
            StringComparer.Ordinal);

    private static readonly string[] CostScalarFields =
    [
        "input", "output", "reasoning", "cache_read", "cache_write",
        "input_audio", "output_audio"
    ];

    private static readonly HashSet<string> IndependentFields =
        new([
            "description", "family", "knowledge", "release_date", "last_updated",
            "attachment", "reasoning", "tool_call", "temperature", "open_weights",
            "modalities", "limit", "weights"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> ProviderFields =
        new([
            "type", "description", "family", "knowledge", "release_date", "last_updated",
            "status", "attachment", "reasoning", "tool_call", "temperature", "open_weights",
            "modalities", "limit", "cost"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> StringFields =
        new([
            "type", "description", "family", "knowledge", "release_date", "last_updated", "status"
        ], StringComparer.Ordinal);

    private static readonly HashSet<string> BooleanFields =
        new(["attachment", "reasoning", "tool_call", "temperature", "open_weights"],
            StringComparer.Ordinal);

    public static string? Project(
        JsonElement source,
        bool providerModel,
        string path,
        out IReadOnlyCollection<string> ignoredUnknownFieldNames)
    {
        var ignoredUnknownFieldNamesList = new List<string>();
        var allowed = providerModel ? ProviderFields : IndependentFields;
        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var properties = PropertyMap(source);

        foreach (var property in source.EnumerateObject())
        {
            var name = property.Name;
            var value = property.Value;
            if (!allowed.Contains(name))
                continue;

            if (StringFields.Contains(name))
            {
                result[name] = RequireString(value, $"{path}.{name}").Clone();
            }
            else if (BooleanFields.Contains(name))
            {
                RequireBoolean(value, $"{path}.{name}");
                result[name] = value.Clone();
            }
            else if (name == "modalities")
            {
                result[name] = ProjectModalities(value, $"{path}.modalities", ref ignoredUnknownFieldNamesList);
            }
            else if (name == "limit")
            {
                result[name] = ProjectLimit(
                    value, $"{path}.limit", providerModel, ref ignoredUnknownFieldNamesList);
            }
            else if (name == "weights" && !providerModel)
            {
                result[name] = ProjectWeights(value, $"{path}.weights", ref ignoredUnknownFieldNamesList);
            }
            else if (name == "cost" && providerModel)
            {
                result[name] = ProjectCost(value, $"{path}.cost", ref ignoredUnknownFieldNamesList);
            }
        }

        if (providerModel && !properties.ContainsKey("modalities"))
            throw Invalid($"{path}.modalities", "Provider-model records require modalities.");

        if (providerModel && properties.TryGetValue("reasoning", out var reasoning))
        {
            RequireBoolean(reasoning, $"{path}.reasoning");
            var enabled = reasoning.GetBoolean();
            var hasOptions = properties.ContainsKey("reasoning_options");
            if (enabled != hasOptions)
                throw Invalid($"{path}.reasoning_options",
                    enabled
                        ? "reasoning_options is required when reasoning is true."
                        : "reasoning_options must be absent when reasoning is false.");

            if (hasOptions)
                ValidateReasoningOptions(properties["reasoning_options"], $"{path}.reasoning_options");

            if (!enabled && properties.TryGetValue("cost", out var cost) &&
                cost.ValueKind == JsonValueKind.Object && cost.TryGetProperty("reasoning", out _))
                throw Invalid($"{path}.cost.reasoning", "Reasoning cost is invalid when reasoning is false.");
        }
        else if (providerModel && properties.ContainsKey("reasoning_options"))
        {
            throw Invalid($"{path}.reasoning_options",
                "reasoning_options requires an explicit reasoning boolean.");
        }


        ignoredUnknownFieldNames = ignoredUnknownFieldNamesList;
        if (result.Count == 0)
            return null;

        var json = JsonSerializer.Serialize(result);
        if (json.Length > MaximumMetadataJsonLength)
            throw Invalid(path, $"Allowlisted metadata projection exceeds {MaximumMetadataJsonLength} characters.");
        return json;
    }

    private static JsonElement ProjectModalities(
        JsonElement value, string path, ref List<string> ignored)
    {
        RequireKind(value, JsonValueKind.Object, path);
        var properties = PropertyMap(value);
        var projected = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var name in new[] { "input", "output" })
        {
            if (!properties.TryGetValue(name, out var array))
                throw Invalid($"{path}.{name}", "Required property is missing.");
            RequireKind(array, JsonValueKind.Array, $"{path}.{name}");
            var index = 0;
            foreach (var item in array.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String || !Modalities.Contains(item.GetString()!))
                    throw Invalid($"{path}.{name}[{index}]",
                        "Unsupported modality; expected text, audio, image, video, or pdf.");
                index++;
            }
            projected[name] = array.Clone();
        }
        ignored.AddRange(properties.Keys
            .Where(name => name is not "input" and not "output")
            .Select(name => LimitFieldPath($"{path}.{name}")));
        return JsonSerializer.SerializeToElement(projected);
    }

    private static JsonElement ProjectLimit(
        JsonElement value, string path, bool providerModel, ref List<string> ignored)
    {
        RequireKind(value, JsonValueKind.Object, path);
        var properties = PropertyMap(value);
        var projected = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        RequireNonNegativeNumber(properties, "context", path);
        projected["context"] = properties["context"].Clone();

        foreach (var name in new[] { "input", "output" })
        {
            if (properties.TryGetValue(name, out var number))
            {
                RequireNonNegativeNumber(number, $"{path}.{name}");
                projected[name] = number.Clone();
            }
            else if (name == "output" && providerModel)
            {
                throw Invalid($"{path}.output", "Provider-model limits require output.");
            }
        }
        ignored.AddRange(properties.Keys
            .Where(name => name is not "context" and not "input" and not "output")
            .Select(name => LimitFieldPath($"{path}.{name}")));
        return JsonSerializer.SerializeToElement(projected);
    }

    private static JsonElement ProjectWeights(
        JsonElement value, string path, ref List<string> ignored)
    {
        RequireKind(value, JsonValueKind.Array, path);
        var projected = new List<Dictionary<string, JsonElement>>();
        var index = 0;
        foreach (var item in value.EnumerateArray())
        {
            var itemPath = $"{path}[{index++}]";
            RequireKind(item, JsonValueKind.Object, itemPath);
            var properties = PropertyMap(item);
            var url = RequiredString(properties, "url", itemPath);
            if (!Uri.TryCreate(url, UriKind.Absolute, out _))
                throw Invalid($"{itemPath}.url", "weights.url must be an absolute URL.");

            var record = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["url"] = properties["url"].Clone()
            };
            foreach (var name in new[] { "label", "format", "quantization" })
            {
                if (!properties.TryGetValue(name, out var optional))
                    continue;
                var text = RequireString(optional, $"{itemPath}.{name}").GetString();
                if (string.IsNullOrWhiteSpace(text))
                    throw Invalid($"{itemPath}.{name}", "The value must not be empty.");
                record[name] = optional.Clone();
            }
            ignored.AddRange(properties.Keys
                .Where(name => name is not "url" and not "label" and not "format" and not "quantization")
                .Select(name => LimitFieldPath($"{itemPath}.{name}")));
            projected.Add(record);
        }
        return JsonSerializer.SerializeToElement(projected);
    }

    private static JsonElement ProjectCost(
        JsonElement value, string path, ref List<string> ignored)
    {
        return ProjectCostObject(value, path, true, true, ref ignored);
    }

    private static JsonElement ProjectCostObject(
        JsonElement value,
        string path,
        bool allowContextOver200k,
        bool allowTiers,
        ref List<string> ignored)
    {
        RequireKind(value, JsonValueKind.Object, path);
        var properties = PropertyMap(value);
        var projected = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        RequireNonNegativeNumber(properties, "input", path);
        RequireNonNegativeNumber(properties, "output", path);
        projected["input"] = properties["input"].Clone();
        projected["output"] = properties["output"].Clone();

        foreach (var field in CostScalarFields.Where(field => field is not "input" and not "output"))
        {
            if (!properties.TryGetValue(field, out var scalar))
                continue;
            RequireNonNegativeNumber(scalar, $"{path}.{field}");
            projected[field] = scalar.Clone();
        }

        if (properties.TryGetValue("context_over_200k", out var contextOver))
        {
            if (!allowContextOver200k)
                throw Invalid($"{path}.context_over_200k", "Nested context_over_200k is not supported.");
            projected["context_over_200k"] = ProjectCostObject(
                contextOver, $"{path}.context_over_200k", false, false, ref ignored);
        }

        if (properties.TryGetValue("tiers", out var tiers))
        {
            if (!allowTiers)
                throw Invalid($"{path}.tiers", "Nested cost tiers are not supported.");
            RequireKind(tiers, JsonValueKind.Array, $"{path}.tiers");
            var sizes = new HashSet<long>();
            var projectedTiers = new List<Dictionary<string, JsonElement>>();
            var index = 0;
            foreach (var tierEntry in tiers.EnumerateArray())
            {
                var tierPath = $"{path}.tiers[{index++}]";
                RequireKind(tierEntry, JsonValueKind.Object, tierPath);
                var tierProperties = PropertyMap(tierEntry);
                var tierCost = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                RequireNonNegativeNumber(tierProperties, "input", tierPath);
                RequireNonNegativeNumber(tierProperties, "output", tierPath);
                tierCost["input"] = tierProperties["input"].Clone();
                tierCost["output"] = tierProperties["output"].Clone();
                foreach (var field in CostScalarFields.Where(field => field is not "input" and not "output"))
                {
                    if (!tierProperties.TryGetValue(field, out var scalar))
                        continue;
                    RequireNonNegativeNumber(scalar, $"{tierPath}.{field}");
                    tierCost[field] = scalar.Clone();
                }

                if (!tierProperties.TryGetValue("tier", out var tier))
                    throw Invalid($"{tierPath}.tier", "Required property is missing.");
                RequireKind(tier, JsonValueKind.Object, $"{tierPath}.tier");
                var tierMembers = PropertyMap(tier);
                if (!tierMembers.TryGetValue("size", out var sizeElement) ||
                    sizeElement.ValueKind != JsonValueKind.Number ||
                    !sizeElement.TryGetInt64(out var size) || size < 0)
                    throw Invalid($"{tierPath}.tier.size", "A non-negative integer is required.");
                if (!sizes.Add(size))
                    throw Invalid($"{tierPath}.tier.size", "Cost tier sizes must be unique.");
                var projectedTier = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
                {
                    ["size"] = sizeElement.Clone()
                };
                if (tierMembers.TryGetValue("type", out var type))
                {
                    if (RequireString(type, $"{tierPath}.tier.type").GetString() != "context")
                        throw Invalid($"{tierPath}.tier.type", "Only the context tier type is supported.");
                    projectedTier["type"] = type.Clone();
                }
                ignored.AddRange(tierMembers.Keys
                    .Where(name => name is not "size" and not "type")
                    .Select(name => LimitFieldPath($"{tierPath}.tier.{name}")));
                tierCost["tier"] = JsonSerializer.SerializeToElement(projectedTier);
                ignored.AddRange(tierProperties.Keys
                    .Where(name => !CostScalarFields.Contains(name) && name != "tier")
                    .Select(name => LimitFieldPath($"{tierPath}.{name}")));
                projectedTiers.Add(tierCost);
            }
            projected["tiers"] = JsonSerializer.SerializeToElement(projectedTiers);
        }

        var recognized = new HashSet<string>(CostScalarFields, StringComparer.Ordinal);
        if (allowContextOver200k) recognized.Add("context_over_200k");
        if (allowTiers) recognized.Add("tiers");
        ignored.AddRange(properties.Keys
            .Where(name => !recognized.Contains(name))
            .Select(name => LimitFieldPath($"{path}.{name}")));
        return JsonSerializer.SerializeToElement(projected);
    }

    private static void ValidateReasoningOptions(JsonElement value, string path)
    {
        RequireKind(value, JsonValueKind.Array, path);
        var index = 0;
        foreach (var option in value.EnumerateArray())
        {
            var optionPath = $"{path}[{index++}]";
            RequireKind(option, JsonValueKind.Object, optionPath);
            var properties = PropertyMap(option);
            var type = RequiredString(properties, "type", optionPath);
            switch (type)
            {
                case "toggle":
                    if (properties.Count != 1)
                        throw Invalid(optionPath, "toggle reasoning option accepts only the type member.");
                    break;
                case "effort":
                    if (!properties.TryGetValue("values", out var values))
                        throw Invalid($"{optionPath}.values", "Required property is missing.");
                    RequireKind(values, JsonValueKind.Array, $"{optionPath}.values");
                    foreach (var item in values.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.Null)
                            continue;
                        if (item.ValueKind != JsonValueKind.String)
                            throw Invalid($"{optionPath}.values", "Effort values must be strings or null.");
                        var effort = item.GetString();
                        if (effort != "null" && !EffortValues.Contains(effort!))
                            throw Invalid($"{optionPath}.values", "Unsupported reasoning effort value.");
                    }
                    if (properties.Count != 2)
                        throw Invalid(optionPath, "effort reasoning option accepts only type and values.");
                    break;
                case "budget_tokens":
                    var hasMin = properties.TryGetValue("min", out var min);
                    var hasMax = properties.TryGetValue("max", out var max);
                    if (hasMin)
                        RequireNumber(min, $"{optionPath}.min", -1);
                    if (hasMax)
                        RequireNumber(max, $"{optionPath}.max", 0);
                    if (hasMin && hasMax && min.GetDouble() > max.GetDouble())
                        throw Invalid(optionPath, "budget_tokens min must not exceed max.");
                    if (properties.Keys.Any(name => name is not "type" and not "min" and not "max"))
                        throw Invalid(optionPath, "Unknown budget_tokens reasoning option member.");
                    break;
                default:
                    throw Invalid($"{optionPath}.type", "Unsupported reasoning option discriminator.");
            }
        }
    }

    private static string LimitFieldPath(string path) =>
        path.Length <= MaximumDiagnosticFieldPathLength
            ? path
            : path[..MaximumDiagnosticFieldPathLength];

    private static Dictionary<string, JsonElement> PropertyMap(JsonElement value)
    {
        RequireKind(value, JsonValueKind.Object, "Expected a JSON object.");
        return value.EnumerateObject().ToDictionary(
            property => property.Name, property => property.Value, StringComparer.Ordinal);
    }

    private static string RequiredString(
        Dictionary<string, JsonElement> properties, string name, string path)
    {
        if (!properties.TryGetValue(name, out var value))
            throw Invalid($"{path}.{name}", "Required property is missing.");
        var text = RequireString(value, $"{path}.{name}").GetString();
        if (string.IsNullOrWhiteSpace(text))
            throw Invalid($"{path}.{name}", "A non-empty string is required.");
        return text!;
    }

    private static JsonElement RequireString(JsonElement value, string path)
    {
        RequireKind(value, JsonValueKind.String, path);
        return value;
    }

    private static void RequireBoolean(JsonElement value, string path)
    {
        if (value.ValueKind is not JsonValueKind.True and not JsonValueKind.False)
            throw Invalid(path, "A boolean value is required.");
    }

    private static void RequireNonNegativeNumber(
        Dictionary<string, JsonElement> properties, string name, string path)
    {
        if (!properties.TryGetValue(name, out var value))
            throw Invalid($"{path}.{name}", "Required property is missing.");
        RequireNonNegativeNumber(value, $"{path}.{name}");
    }

    private static void RequireNonNegativeNumber(JsonElement value, string path) =>
        RequireNumber(value, path, 0);

    private static void RequireNumber(JsonElement value, string path, double minimum)
    {
        if (value.ValueKind != JsonValueKind.Number ||
            !value.TryGetDouble(out var number) ||
            !double.IsFinite(number) ||
            number < minimum)
            throw Invalid(path, $"A finite JSON number greater than or equal to {minimum} is required.");
    }

    private static void RequireKind(JsonElement value, JsonValueKind kind, string path)
    {
        if (value.ValueKind != kind)
            throw Invalid(path, $"Expected JSON {kind}, received {value.ValueKind}.");
    }

    private static FormatException Invalid(string path, string message) =>
        new($"{path}: {message}");
}
