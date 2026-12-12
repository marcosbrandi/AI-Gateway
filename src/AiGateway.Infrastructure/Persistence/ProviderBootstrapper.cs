using AiGateway.Domain.Providers;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence;

public sealed class ProviderBootstrapper(
    AiGatewayDbContext dbContext)
{
    public async Task<int> SynchronizeAsync(
        IEnumerable<Provider> seedProviders,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.Providers
            .ToDictionaryAsync(x => x.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var added = 0;
        var websiteUrlsBackfilled = 0;

        foreach (var seed in seedProviders)
        {
            if (existing.TryGetValue(seed.Id, out var current))
            {
                if (current.SetWebsiteUrlIfMissing(seed.WebsiteUrl))
                    websiteUrlsBackfilled++;
                continue;
            }

            dbContext.Providers.Add(seed);
            added++;
        }

        if (added > 0 || websiteUrlsBackfilled > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        return added;
    }
}
