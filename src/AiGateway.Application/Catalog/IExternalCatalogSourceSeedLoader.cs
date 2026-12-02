namespace AiGateway.Application.Catalog;

/// <summary>Loads the reviewed offline seed for one external catalog source.</summary>
public interface IExternalCatalogSourceSeedLoader
{
    string SourceId { get; }

    Task<ExternalCatalogSourceDocument> LoadAsync(CancellationToken cancellationToken);
}
