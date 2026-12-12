namespace AiGateway.Application.Catalog;

/// <summary>
/// Source-specific parser contract consumed by the shared external-catalog
/// synchronization pipeline. Each adapter owns its manifest and payload contract.
/// </summary>
public interface IExternalCatalogSourceParser
{
    string SourceId { get; }

    ExternalCatalogSnapshotImport Parse(
        ReadOnlyMemory<byte> catalogPayload,
        ReadOnlyMemory<byte> manifestPayload);
}
