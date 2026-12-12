using AiGateway.Domain.Models;

namespace AiGateway.Application.Models;

public interface IModelCatalog
{
    Task<IReadOnlyCollection<DiscoveredModel>> GetAvailableAsync(
        CancellationToken cancellationToken);
}
