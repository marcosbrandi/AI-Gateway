using AiGateway.Application.Catalog;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Catalog;

/// <summary>
/// Loads the committed models.dev seed from an explicit configured path or a
/// stable application-relative location. It never depends on the process CWD.
/// </summary>
public sealed class ModelsDevCatalogSeedLoader(
    IConfiguration configuration,
    ModelsDevCatalogParser parser) : IExternalCatalogSourceSeedLoader
{
    public const string SeedPathConfigurationKey = "ExternalCatalog:ModelsDev:SeedPath";
    public const string ManifestPathConfigurationKey = "ExternalCatalog:ModelsDev:ManifestPath";

    public string SourceId => ModelsDevCatalogParser.SourceId;

    public async Task<ExternalCatalogSourceDocument> LoadAsync(
        CancellationToken cancellationToken)
    {
        var defaultDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "external-catalog",
            "models-dev",
            "2026-11-27");
        var seedPath = configuration[SeedPathConfigurationKey];
        if (string.IsNullOrWhiteSpace(seedPath))
            seedPath = Path.Combine(defaultDirectory, "catalog.json.gz");

        var manifestPath = configuration[ManifestPathConfigurationKey];
        if (string.IsNullOrWhiteSpace(manifestPath))
            manifestPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(seedPath))!, "manifest.json");

        if (!Path.IsPathRooted(seedPath))
            seedPath = Path.Combine(AppContext.BaseDirectory, seedPath);
        if (!Path.IsPathRooted(manifestPath))
            manifestPath = Path.Combine(AppContext.BaseDirectory, manifestPath);

        var seedInfo = new FileInfo(seedPath);
        if (!seedInfo.Exists)
            throw new FileNotFoundException("The packaged models.dev seed artifact was not found.", seedPath);
        if (seedInfo.Length <= 0 || seedInfo.Length > ModelsDevCatalogParser.MaximumCompressedArtifactBytes)
            throw new InvalidDataException("The packaged models.dev seed exceeds the compressed artifact size limit.");

        var manifestInfo = new FileInfo(manifestPath);
        if (!manifestInfo.Exists)
            throw new FileNotFoundException("The packaged models.dev seed manifest was not found.", manifestPath);
        if (manifestInfo.Length <= 0 || manifestInfo.Length > ModelsDevCatalogParser.MaximumManifestBytes)
            throw new InvalidDataException("The packaged models.dev seed manifest exceeds the size limit.");

        var compressed = await File.ReadAllBytesAsync(seedPath, cancellationToken);
        var manifest = await File.ReadAllBytesAsync(manifestPath, cancellationToken);
        return parser.ReadGzipSeed(compressed, manifest);
    }
}
