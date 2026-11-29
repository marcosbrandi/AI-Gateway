using AiGateway.Application.Providers;
using AiGateway.Application.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Providers;

public sealed class PostgresProviderCredentialStore(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    ICredentialEncryption encryption)
    : IProviderCredentialStore
{
    // Never fall back to an instance-wide provider credential.
    public Task<string?> GetAsync(string providerId, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);

    public async Task<string?> GetAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
            return null;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var credential = await db.ProviderCredentials.AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UserId == userId &&
                        item.ProviderId == providerId &&
                        item.IsActive,
                cancellationToken);

        return credential is null ? null : encryption.Decrypt(credential.EncryptedSecret);
    }
}
