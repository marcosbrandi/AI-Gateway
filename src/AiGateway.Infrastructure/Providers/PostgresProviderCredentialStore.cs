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
        CancellationToken cancellationToken) =>
        (await GetCredentialAsync(providerId, userId, cancellationToken))?.Secret;

    public async Task<ProviderCredentialValue?> GetCredentialAsync(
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

        return credential is null
            ? null
            : new ProviderCredentialValue(
                encryption.Decrypt(credential.EncryptedSecret),
                credential.UpdatedAt);
    }

    public Task MarkValidAsync(
        string providerId,
        Guid userId,
        CancellationToken cancellationToken) =>
        MarkValidAsync(providerId, userId, DateTimeOffset.MinValue, cancellationToken);

    public async Task MarkValidAsync(
        string providerId,
        Guid userId,
        DateTimeOffset expectedVersion,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.ProviderCredentials.Where(
            item => item.UserId == userId && item.ProviderId == providerId && item.IsActive);
        if (expectedVersion != DateTimeOffset.MinValue)
            query = query.Where(item => item.UpdatedAt == expectedVersion);
        var credential = await query.SingleOrDefaultAsync(cancellationToken);
        credential?.MarkValid(DateTimeOffset.UtcNow);
        if (credential is not null)
            await db.SaveChangesAsync(cancellationToken);
    }

    public Task MarkInvalidAsync(
        string providerId,
        Guid userId,
        string safeMessage,
        CancellationToken cancellationToken) =>
        MarkInvalidAsync(providerId, userId, DateTimeOffset.MinValue, safeMessage, cancellationToken);

    public async Task MarkInvalidAsync(
        string providerId,
        Guid userId,
        DateTimeOffset expectedVersion,
        string safeMessage,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.ProviderCredentials.Where(
            item => item.UserId == userId && item.ProviderId == providerId && item.IsActive);
        if (expectedVersion != DateTimeOffset.MinValue)
            query = query.Where(item => item.UpdatedAt == expectedVersion);
        var credential = await query.SingleOrDefaultAsync(cancellationToken);
        credential?.MarkInvalid(safeMessage, DateTimeOffset.UtcNow);
        if (credential is not null)
            await db.SaveChangesAsync(cancellationToken);
    }
}
