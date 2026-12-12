using AiGateway.Domain.Providers;

namespace AiGateway.Application.Providers;

public interface IProviderRegistry
{
    IReadOnlyCollection<Provider> GetAll();
    Provider? Get(string providerId);
}
