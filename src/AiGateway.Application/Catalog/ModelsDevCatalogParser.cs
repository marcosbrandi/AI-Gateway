using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AiGateway.Application.Catalog;

/// <summary>
/// Parses the versioned models.dev combined catalog contract into an allowlisted,
/// source-scoped snapshot projection. Operational provider configuration and
/// economics are intentionally excluded.
/// </summary>
public sealed class ModelsDevCatalogParser : IExternalCatalogSourceParser
{
    public const string SourceId = "models.dev";
    string IExternalCatalogSourceParser.SourceId => SourceId;
    public const string SupportedManifestVersion = "1.0.0";
    public const string SupportedSourceContractVersion = "1.0.0";
    public const int MaximumPayloadBytes = 32 * 1024 * 1024;
    public const int MaximumCompressedArtifactBytes = 16 * 1024 * 1024;
    public const int MaximumManifestBytes = 256 * 1024;

    private static readonly JsonDocumentOptions DocumentOptions = new()
    {
        MaxDepth = 64,
        AllowTrailingCommas = false,
        CommentHandling = JsonCommentHandling.Disallow
    };

    private static readonly HashSet<string> StringFields = new(StringComparer.Ordinal)
    {
        "type", "description", "family", "knowledge", "release_date",
        "last_updated", "status", "license"
    };

    private static readonly HashSet<string> BooleanFields = new(StringComparer.Ordinal)
    {
        "attachment", "reasoning", "tool_call", "temperature", "open_weights"
    };

    private static readonly HashSet<string> ProjectionFields = new(StringComparer.Ordinal)
    {
        "type", "description", "family", "knowledge", "release_date",
        "last_updated", "status", "license", "attachment", "reasoning",
        "tool_call", "temperature", "open_weights", "modalities", "limit", "weights"
    };

    private static readonly HashSet<string> ProviderKnownFields = new(StringComparer.Ordinal)
    {
        "id", "name", "models", "api", "env", "npm", "doc"
    };

    private static readonly HashSet<string> ModelKnownFields = new(StringComparer.Ordinal)
    {
        "id", "name", "canonical_model_id", "cost",
        "type", "description", "family", "knowledge", "release_date",
        "last_updated", "status", "license", "attachment", "reasoning",
        "tool_call", "temperature", "open_weights", "modalities", "limit", "weights"
    };

    /// <summary>
    /// Parses an uncompressed catalog JSON payload and its capture manifest.
    /// The manifest's source hash must match the exact UTF-8 payload bytes.
    /// </summary>
    public ExternalCatalogSnapshotImport Parse(
        ReadOnlyMemory<byte> catalogPayload,
        ReadOnlyMemory<byte> manifestPayload)
    {
        if (catalogPayload.IsEmpty || catalogPayload.Length > MaximumPayloadBytes)
            throw new FormatException($"Catalog payload must be between 1 and {MaximumPayloadBytes} bytes.");

        if (manifestPayload.IsEmpty || manifestPayload.Length > MaximumManifestBytes)
            throw new FormatException($"Manifest must be between 1 and {MaximumManifestBytes} bytes.");

        using var manifest = ParseJson(manifestPayload, "manifest");
        EnsureNoDuplicateProperties(manifest.RootElement, "manifest");
        var provenance = ReadManifest(manifest.RootElement, catalogPayload.Length);

        var payloadSha256 = Sha256(catalogPayload.Span);
        if (!FixedTimeHashEquals(provenance.SourceSha256, payloadSha256))
            throw new FormatException("Catalog payload SHA-256 does not match the source manifest.");

        using var catalog = ParseJson(catalogPayload, "catalog");
        EnsureNoDuplicateProperties(catalog.RootElement, "catalog");
        var projection = ProjectCatalog(catalog.RootElement, provenance, payloadSha256);
        ValidateDeclaredCounts(manifest.RootElement, projection);
        return projection;
    }

    /// <summary>
    /// Validates and bounded-decompresses the repository's gzip seed artifact,
    /// then sends the exact uncompressed source bytes through the normal parser.
    /// </summary>
    public ExternalCatalogSnapshotImport ParseGzipSeed(
        ReadOnlyMemory<byte> compressedPayload,
        ReadOnlyMemory<byte> manifestPayload)
    {
        var document = ReadGzipSeed(compressedPayload, manifestPayload);
        return Parse(document.Payload, document.Manifest);
    }

    /// <summary>
    /// Validates and bounded-decompresses the packaged gzip seed into the common
    /// source-document shape consumed by the shared synchronization service.
    /// </summary>
    public ExternalCatalogSourceDocument ReadGzipSeed(
        ReadOnlyMemory<byte> compressedPayload,
        ReadOnlyMemory<byte> manifestPayload)
    {
        if (compressedPayload.IsEmpty || compressedPayload.Length > MaximumCompressedArtifactBytes)
            throw new FormatException($"Compressed seed must be between 1 and {MaximumCompressedArtifactBytes} bytes.");
        if (manifestPayload.IsEmpty || manifestPayload.Length > MaximumManifestBytes)
            throw new FormatException($"Manifest must be between 1 and {MaximumManifestBytes} bytes.");

        using var manifest = ParseJson(manifestPayload, "manifest");
        EnsureNoDuplicateProperties(manifest.RootElement, "manifest");
        var artifact = RequiredObject(
            manifest.RootElement,
            "artifact",
            "A gzip seed manifest must contain an artifact object.");

        var format = RequiredString(artifact, "format", "Artifact format is required.");
        var compression = RequiredString(artifact, "compression", "Artifact compression is required.");
        if (!string.Equals(format, "json", StringComparison.Ordinal) ||
            !string.Equals(compression, "gzip", StringComparison.Ordinal))
            throw new FormatException("The packaged models.dev artifact must be gzip-compressed JSON.");

        var expectedCompressedLength = RequiredInt32(
            artifact,
            "byteCount",
            "Compressed artifact byte count is required.");
        if (expectedCompressedLength != compressedPayload.Length)
            throw new FormatException("Compressed artifact byte count does not match the manifest.");

        var expectedCompressedHash = RequiredString(
            artifact,
            "sha256",
            "Compressed artifact SHA-256 is required.");
        ValidateSha256(expectedCompressedHash);
        if (!FixedTimeHashEquals(expectedCompressedHash, Sha256(compressedPayload.Span)))
            throw new FormatException("Compressed artifact SHA-256 does not match the manifest.");

        var expectedUncompressedLength = RequiredInt32(
            artifact,
            "uncompressedByteCount",
            "Artifact uncompressed byte count is required.");
        if (expectedUncompressedLength <= 0 || expectedUncompressedLength > MaximumPayloadBytes)
            throw new FormatException("Declared uncompressed seed size exceeds the configured limit.");
        ReadManifest(manifest.RootElement, expectedUncompressedLength);

        var expectedUncompressedHash = RequiredString(
            artifact,
            "uncompressedSha256",
            "Artifact uncompressed SHA-256 is required.");
        ValidateSha256(expectedUncompressedHash);

        try
        {
            using var input = new MemoryStream(compressedPayload.ToArray(), writable: false);
            using var gzip = new GZipStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream(Math.Min(expectedUncompressedLength, MaximumPayloadBytes));
            var buffer = new byte[81_920];
            int read;
            while ((read = gzip.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (output.Length + read > MaximumPayloadBytes ||
                    output.Length + read > expectedUncompressedLength)
                    throw new FormatException("Decompressed seed exceeds its declared or configured size limit.");
                output.Write(buffer, 0, read);
            }

            if (output.Length != expectedUncompressedLength)
                throw new FormatException("Decompressed seed byte count does not match the manifest.");

            var uncompressed = output.ToArray();
            if (!FixedTimeHashEquals(expectedUncompressedHash, Sha256(uncompressed)))
                throw new FormatException("Decompressed seed SHA-256 does not match the manifest.");

            return new ExternalCatalogSourceDocument(uncompressed, manifestPayload);
        }
        catch (InvalidDataException exception)
        {
            throw new FormatException("Seed artifact is not a valid gzip stream.", exception);
        }
    }

    private static ExternalCatalogSnapshotImport ProjectCatalog(
        JsonElement root,
        ManifestProvenance provenance,
        string payloadSha256)
    {
        RequireKind(root, JsonValueKind.Object, "Catalog root must be a JSON object.");

        var providerMap = RequiredObject(root, "providers", "Catalog must contain a providers object.");
        var modelMap = RequiredObject(root, "models", "Catalog must contain a models object.");
        var providerEntries = ReadUniqueEntries(providerMap, "providers");
        var independentModelEntries = ReadUniqueEntries(modelMap, "models");

        var providers = new List<ExternalCatalogProviderImport>(providerEntries.Count);
        var providerModels = new List<ExternalCatalogProviderModelImport>();
        var independentModels = new List<ExternalCatalogIndependentModelImport>(independentModelEntries.Count);
        var excludedProviderFieldCount = 0;
        var excludedModelFieldCount = 0;
        var unknownOptionalFieldCount = 0;

        foreach (var providerEntry in providerEntries)
        {
            var provider = providerEntry.Value;
            RequireKind(provider, JsonValueKind.Object, $"Provider '{providerEntry.Name}' must be an object.");
            var providerId = RequiredString(provider, "id", $"Provider '{providerEntry.Name}' is missing a string id.");
            RequireMapId(providerEntry.Name, providerId, "provider");

            var providerName = OptionalString(provider, "name", $"Provider '{providerId}' name must be a string or null.");
            var modelMapForProvider = RequiredObject(
                provider,
                "models",
                $"Provider '{providerId}' must contain a models object.");
            var modelEntries = ReadUniqueEntries(modelMapForProvider, $"providers.{providerId}.models");

            excludedProviderFieldCount += CountFields(provider, new HashSet<string>(StringComparer.Ordinal)
            {
                "api", "env", "npm", "doc"
            });
            unknownOptionalFieldCount += CountUnknownFields(provider, ProviderKnownFields);

            providers.Add(new ExternalCatalogProviderImport(providerId, providerName));

            foreach (var modelEntry in modelEntries)
            {
                var model = modelEntry.Value;
                RequireKind(model, JsonValueKind.Object,
                    $"Provider model '{providerId}/{modelEntry.Name}' must be an object.");

                var modelId = RequiredString(
                    model,
                    "id",
                    $"Provider model '{providerId}/{modelEntry.Name}' is missing a string id.");
                RequireMapId(modelEntry.Name, modelId, "provider model");

                var name = OptionalString(
                    model,
                    "name",
                    $"Provider model '{providerId}/{modelId}' name must be a string or null.");
                var canonicalModelId = OptionalString(
                    model,
                    "canonical_model_id",
                    $"Provider model '{providerId}/{modelId}' canonical_model_id must be a string or null.");

                var metadata = CreateAllowlistedProjection(model);
                providerModels.Add(new ExternalCatalogProviderModelImport(
                    providerId,
                    modelId,
                    canonicalModelId,
                    metadata));

                excludedModelFieldCount += CountFields(model, new HashSet<string>(StringComparer.Ordinal) { "cost" });
                unknownOptionalFieldCount += CountUnknownFields(model, ModelKnownFields);
            }
        }

        foreach (var modelEntry in independentModelEntries)
        {
            var model = modelEntry.Value;
            RequireKind(model, JsonValueKind.Object,
                $"Independent model '{modelEntry.Name}' must be an object.");

            var modelId = RequiredString(
                model,
                "id",
                $"Independent model '{modelEntry.Name}' is missing a string id.");
            RequireMapId(modelEntry.Name, modelId, "independent model");

            var name = OptionalString(
                model,
                "name",
                $"Independent model '{modelId}' name must be a string or null.");
            independentModels.Add(new ExternalCatalogIndependentModelImport(
                modelId,
                name,
                CreateAllowlistedProjection(model)));

            excludedModelFieldCount += CountFields(model, new HashSet<string>(StringComparer.Ordinal) { "cost" });
            unknownOptionalFieldCount += CountUnknownFields(model, ModelKnownFields);
        }

        if (providers.Count == 0 || independentModels.Count == 0 || providerModels.Count == 0)
            throw new FormatException("Catalog snapshot must contain providers, independent models and provider models.");

        var independentModelIds = independentModels
            .Select(model => model.ExternalModelId)
            .ToHashSet(StringComparer.Ordinal);
        var canonicalIds = providerModels
            .Where(model => model.CanonicalModelId is not null)
            .Select(model => model.CanonicalModelId!)
            .ToHashSet(StringComparer.Ordinal);
        var canonicalIdsWithResolution = canonicalIds.Count(independentModelIds.Contains);
        var unresolvedCanonicalIds = canonicalIds.Count - canonicalIdsWithResolution;
        var unreferencedIndependentModels = independentModelIds.Count(id => !canonicalIds.Contains(id));
        var missingCanonicalModelIds = providerModels.Count(model => model.CanonicalModelId is null);

        var summary = JsonSerializer.Serialize(new
        {
            providers = providers.Count,
            independentModels = independentModels.Count,
            providerModels = providerModels.Count,
            providerModelsWithCanonicalModelId = providerModels.Count(model => model.CanonicalModelId is not null),
            providerModelsWithoutCanonicalModelId = missingCanonicalModelIds,
            distinctCanonicalIds = canonicalIds.Count,
            resolvedDistinctCanonicalIds = canonicalIdsWithResolution,
            unresolvedDistinctCanonicalIds = unresolvedCanonicalIds,
            unreferencedIndependentModels,
            excludedProviderFieldCount,
            excludedModelFieldCount,
            unknownOptionalFieldCount
        });

        return new ExternalCatalogSnapshotImport(
            provenance.ManifestVersion,
            provenance.SourceContractVersion,
            provenance.SourceRetrievedAtUtc,
            provenance.SourceSha256,
            payloadSha256,
            summary,
            providers,
            independentModels,
            providerModels);
    }

    private static ManifestProvenance ReadManifest(JsonElement root, int payloadLength)
    {
        RequireKind(root, JsonValueKind.Object, "Manifest root must be a JSON object.");

        var manifestVersion = RequiredString(root, "manifestVersion", "Manifest version is required.");
        var contractVersion = RequiredString(root, "sourceContractVersion", "Source contract version is required.");
        if (!string.Equals(manifestVersion, SupportedManifestVersion, StringComparison.Ordinal))
            throw new FormatException($"Unsupported manifest version '{manifestVersion}'.");
        if (!string.Equals(contractVersion, SupportedSourceContractVersion, StringComparison.Ordinal))
            throw new FormatException($"Unsupported models.dev contract version '{contractVersion}'.");

        var status = RequiredString(root, "status", "Manifest status is required.");
        if (!string.Equals(status, "complete", StringComparison.Ordinal))
            throw new FormatException("Only complete source captures can be imported.");

        var source = RequiredObject(root, "source", "Manifest source object is required.");
        var sourceId = RequiredString(source, "id", "Manifest source id is required.");
        if (!string.Equals(sourceId, SourceId, StringComparison.Ordinal))
            throw new FormatException($"Manifest source id must be '{SourceId}'.");

        ValidateSourceUrl(RequiredString(source, "requestedUrl", "Requested source URL is required."));
        ValidateSourceUrl(RequiredString(source, "finalUrl", "Final source URL is required."));

        var httpStatus = RequiredInt32(source, "httpStatus", "Source HTTP status is required.");
        if (httpStatus != 200)
            throw new FormatException("Only an HTTP 200 source capture can be imported.");

        var contentType = RequiredString(source, "contentType", "Source content type is required.");
        if (!contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Source content type must be application/json.");

        var byteCount = RequiredInt32(source, "byteCount", "Source byte count is required.");
        if (byteCount != payloadLength)
            throw new FormatException("Catalog payload byte count does not match the source manifest.");

        var sourceSha256 = RequiredString(source, "sha256", "Source SHA-256 is required.");
        ValidateSha256(sourceSha256);

        var retrievedAtText = RequiredString(source, "retrievedAtUtc", "Source retrieval timestamp is required.");
        if (!DateTimeOffset.TryParse(
                retrievedAtText,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var retrievedAtUtc))
            throw new FormatException("Source retrieval timestamp must be a valid ISO-8601 timestamp.");
        if (retrievedAtUtc.Offset != TimeSpan.Zero)
            throw new FormatException("Source retrieval timestamp must be expressed in UTC.");

        if (root.TryGetProperty("artifact", out var artifact))
            ValidateArtifact(artifact, payloadLength, sourceSha256);

        return new ManifestProvenance(
            manifestVersion,
            contractVersion,
            retrievedAtUtc,
            sourceSha256.ToLowerInvariant());
    }

    private static void ValidateDeclaredCounts(
        JsonElement manifest,
        ExternalCatalogSnapshotImport projection)
    {
        if (!manifest.TryGetProperty("counts", out var counts))
            return;
        RequireKind(counts, JsonValueKind.Object, "Manifest counts must be an object.");

        ValidateCount(counts, "providers", projection.Providers.Count);
        ValidateCount(counts, "independentModels", projection.IndependentModels.Count);
        ValidateCount(counts, "providerModels", projection.ProviderModels.Count);
        if (counts.TryGetProperty("providersWithModels", out _))
            ValidateCount(counts, "providersWithModels",
                projection.Providers.Count(provider => projection.ProviderModels.Any(model =>
                    string.Equals(model.ExternalProviderId, provider.ExternalProviderId, StringComparison.Ordinal))));
        if (counts.TryGetProperty("providerModelsWithCanonicalModelId", out _))
            ValidateCount(counts, "providerModelsWithCanonicalModelId",
                projection.ProviderModels.Count(model => model.CanonicalModelId is not null));
        if (counts.TryGetProperty("providerModelsWithoutCanonicalModelId", out _))
            ValidateCount(counts, "providerModelsWithoutCanonicalModelId",
                projection.ProviderModels.Count(model => model.CanonicalModelId is null));

        using var summary = JsonDocument.Parse(projection.ValidationSummaryJson!);
        foreach (var name in new[]
        {
            "distinctCanonicalIds",
            "unresolvedDistinctCanonicalIds",
            "unreferencedIndependentModels"
        })
        {
            if (counts.TryGetProperty(name, out _))
                ValidateCount(counts, name, summary.RootElement.GetProperty(name).GetInt32());
        }
    }

    private static void ValidateCount(JsonElement counts, string name, int actual)
    {
        var expected = RequiredInt32(counts, name, $"Manifest count '{name}' is required.");
        if (expected != actual)
            throw new FormatException($"Manifest count '{name}' ({expected}) does not match parsed count ({actual}).");
    }

    private static void ValidateArtifact(JsonElement artifact, int payloadLength, string sourceSha256)
    {
        RequireKind(artifact, JsonValueKind.Object, "Manifest artifact must be an object.");
        var format = RequiredString(artifact, "format", "Artifact format is required.");
        var compression = RequiredString(artifact, "compression", "Artifact compression is required.");
        if (!string.Equals(format, "json", StringComparison.Ordinal) ||
            !string.Equals(compression, "gzip", StringComparison.Ordinal))
            throw new FormatException("The packaged models.dev artifact must be gzip-compressed JSON.");

        var artifactByteCount = RequiredInt32(artifact, "byteCount", "Artifact byte count is required.");
        if (artifactByteCount <= 0)
            throw new FormatException("Artifact byte count must be positive.");
        ValidateSha256(RequiredString(artifact, "sha256", "Artifact SHA-256 is required."));

        var uncompressedByteCount = RequiredInt32(
            artifact,
            "uncompressedByteCount",
            "Artifact uncompressed byte count is required.");
        var uncompressedSha256 = RequiredString(
            artifact,
            "uncompressedSha256",
            "Artifact uncompressed SHA-256 is required.");
        ValidateSha256(uncompressedSha256);

        if (uncompressedByteCount != payloadLength ||
            !FixedTimeHashEquals(uncompressedSha256, sourceSha256))
            throw new FormatException("Uncompressed artifact provenance does not match the source payload.");
    }

    private static void ValidateSourceUrl(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(uri.Host, "models.dev", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(uri.AbsolutePath, "/catalog.json", StringComparison.Ordinal) ||
            !string.Equals(uri.Query, "?type=all", StringComparison.Ordinal))
            throw new FormatException("Source URL must be https://models.dev/catalog.json?type=all.");
    }

    private static string? CreateAllowlistedProjection(JsonElement source)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            foreach (var property in source.EnumerateObject())
            {
                if (!ProjectionFields.Contains(property.Name) || property.Value.ValueKind == JsonValueKind.Null)
                    continue;

                if (StringFields.Contains(property.Name))
                {
                    RequireKind(property.Value, JsonValueKind.String, $"Field '{property.Name}' must be a string.");
                    writer.WritePropertyName(property.Name);
                    property.Value.WriteTo(writer);
                }
                else if (BooleanFields.Contains(property.Name))
                {
                    if (property.Value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                        throw new FormatException($"Field '{property.Name}' must be boolean.");
                    writer.WritePropertyName(property.Name);
                    property.Value.WriteTo(writer);
                }
                else if (property.Name == "modalities")
                {
                    WriteModalities(writer, property.Value);
                }
                else if (property.Name == "limit")
                {
                    WriteLimit(writer, property.Value);
                }
                else if (property.Name == "weights")
                {
                    WriteWeights(writer, property.Value);
                }
            }
            writer.WriteEndObject();
        }

        if (stream.Length <= 2)
            return null;
        if (stream.Length > 65_536)
            throw new FormatException("Allowlisted metadata projection exceeds 65536 bytes.");
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static void WriteModalities(Utf8JsonWriter writer, JsonElement value)
    {
        RequireKind(value, JsonValueKind.Object, "Field 'modalities' must be an object.");
        writer.WriteStartObject("modalities");
        foreach (var name in new[] { "input", "output" })
        {
            if (!value.TryGetProperty(name, out var items) || items.ValueKind == JsonValueKind.Null)
                continue;
            RequireKind(items, JsonValueKind.Array, $"Modalities '{name}' must be an array.");
            writer.WriteStartArray(name);
            foreach (var item in items.EnumerateArray())
            {
                RequireKind(item, JsonValueKind.String, $"Modalities '{name}' entries must be strings.");
                writer.WriteStringValue(item.GetString());
            }
            writer.WriteEndArray();
        }
        writer.WriteEndObject();
    }

    private static void WriteLimit(Utf8JsonWriter writer, JsonElement value)
    {
        RequireKind(value, JsonValueKind.Object, "Field 'limit' must be an object.");
        writer.WriteStartObject("limit");
        foreach (var name in new[] { "context", "output" })
        {
            if (!value.TryGetProperty(name, out var limit) || limit.ValueKind == JsonValueKind.Null)
                continue;
            if (limit.ValueKind != JsonValueKind.Number || !limit.TryGetInt64(out var number) || number < 0)
                throw new FormatException($"Limit '{name}' must be a non-negative integer.");
            writer.WriteNumber(name, number);
        }
        writer.WriteEndObject();
    }

    private static void WriteWeights(Utf8JsonWriter writer, JsonElement value)
    {
        RequireKind(value, JsonValueKind.Array, "Field 'weights' must be an array.");
        writer.WriteStartArray("weights");
        foreach (var item in value.EnumerateArray())
        {
            RequireKind(item, JsonValueKind.Object, "Each weights entry must be an object.");
            writer.WriteStartObject();
            foreach (var name in new[] { "label", "url" })
            {
                if (!item.TryGetProperty(name, out var field) || field.ValueKind == JsonValueKind.Null)
                    continue;
                RequireKind(field, JsonValueKind.String, $"Weights '{name}' must be a string.");
                writer.WriteString(name, field.GetString());
            }
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }

    private static JsonDocument ParseJson(ReadOnlyMemory<byte> payload, string description)
    {
        try
        {
            return JsonDocument.Parse(payload, DocumentOptions);
        }
        catch (JsonException exception)
        {
            throw new FormatException($"{description} is not valid JSON.", exception);
        }
    }

    private static void EnsureNoDuplicateProperties(JsonElement element, string path)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new FormatException($"Duplicate JSON property '{property.Name}' at '{path}'.");
                EnsureNoDuplicateProperties(property.Value, $"{path}.{property.Name}");
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            var index = 0;
            foreach (var item in element.EnumerateArray())
                EnsureNoDuplicateProperties(item, $"{path}[{index++}]");
        }
    }

    private static List<JsonProperty> ReadUniqueEntries(JsonElement map, string path)
    {
        RequireKind(map, JsonValueKind.Object, $"'{path}' must be a JSON object.");
        var entries = new List<JsonProperty>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in map.EnumerateObject())
        {
            if (string.IsNullOrWhiteSpace(entry.Name) || !ids.Add(entry.Name))
                throw new FormatException($"'{path}' contains an empty or duplicate map key.");
            entries.Add(entry);
        }
        return entries;
    }

    private static JsonElement RequiredObject(JsonElement parent, string name, string error)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Object)
            throw new FormatException(error);
        return value;
    }

    private static string RequiredString(JsonElement parent, string name, string error)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
            throw new FormatException(error);
        var result = value.GetString();
        if (string.IsNullOrWhiteSpace(result))
            throw new FormatException(error);
        return result;
    }

    private static string? OptionalString(JsonElement parent, string name, string error)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
            return null;
        if (value.ValueKind != JsonValueKind.String)
            throw new FormatException(error);
        var result = value.GetString();
        if (string.IsNullOrWhiteSpace(result))
            throw new FormatException(error);
        return result;
    }

    private static int RequiredInt32(JsonElement parent, string name, string error)
    {
        if (!parent.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.Number ||
            !value.TryGetInt32(out var result))
            throw new FormatException(error);
        return result;
    }

    private static void RequireMapId(string key, string id, string kind)
    {
        if (!string.Equals(key, id, StringComparison.Ordinal))
            throw new FormatException($"The {kind} map key '{key}' does not match record id '{id}'.");
    }

    private static void RequireKind(JsonElement value, JsonValueKind kind, string error)
    {
        if (value.ValueKind != kind)
            throw new FormatException(error);
    }

    private static int CountFields(JsonElement value, HashSet<string> fields) =>
        value.EnumerateObject().Count(property => fields.Contains(property.Name));

    private static int CountUnknownFields(JsonElement value, HashSet<string> knownFields) =>
        value.EnumerateObject().Count(property => !knownFields.Contains(property.Name));

    private static void ValidateSha256(string value)
    {
        if (value.Length != 64 || !value.All(Uri.IsHexDigit))
            throw new FormatException("SHA-256 values must contain exactly 64 hexadecimal characters.");
    }

    private static string Sha256(ReadOnlySpan<byte> value) =>
        Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();

    private static bool FixedTimeHashEquals(string left, string right)
    {
        if (left.Length != right.Length)
            return false;
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(left.ToLowerInvariant()),
            Encoding.ASCII.GetBytes(right.ToLowerInvariant()));
    }

    private sealed record ManifestProvenance(
        string ManifestVersion,
        string SourceContractVersion,
        DateTimeOffset SourceRetrievedAtUtc,
        string SourceSha256);
}
