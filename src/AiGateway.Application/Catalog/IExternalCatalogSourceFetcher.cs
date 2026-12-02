namespace AiGateway.Application.Catalog;

/// <summary>Loads a source document for an online external-catalog refresh.</summary>
public interface IExternalCatalogSourceFetcher
{
    string SourceId { get; }

    Task<ExternalCatalogSourceDocument> FetchAsync(CancellationToken cancellationToken);
}
