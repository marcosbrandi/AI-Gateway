using AiGateway.Application.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Providers;

public sealed class PostgresUserProviderConfigurationStore(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IUserProviderConfigurationStore
{
    public async Task<bool> IsEnabledAsync(
        Guid userId,
        string providerId,
        CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(providerId))
            return false;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.UserProviderConfigurations.AsNoTracking().AnyAsync(
            item => item.UserId == userId && item.ProviderId == providerId && item.IsEnabled,
            cancellationToken);
    }
}
