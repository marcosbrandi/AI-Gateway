using System.Security.Cryptography;
using System.Text;
using AiGateway.Application.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Security;

public sealed class GatewayApiKeyValidator(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IGatewayApiKeyValidator
{
    public async Task<bool> ValidateAsync(
        string presentedKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(presentedKey))
            return false;

        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(presentedKey.Trim())));

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var key = await db.GatewayApiKeys
            .SingleOrDefaultAsync(
                item => item.KeyHash == hash && item.IsActive,
                cancellationToken);

        if (key is null)
            return false;

        key.RecordUse(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }
}