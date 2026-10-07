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
    public async Task<string?> GetAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var credential = await db.ProviderCredentials
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.ProviderId == providerId && item.IsActive,
                cancellationToken);

        return credential is null
            ? null
            : encryption.Decrypt(credential.EncryptedSecret);
    }
}
