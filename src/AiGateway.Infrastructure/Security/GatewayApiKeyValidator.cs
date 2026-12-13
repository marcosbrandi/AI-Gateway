using System.Security.Cryptography;
using System.Text;
using AiGateway.Application.Security;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Security;

public sealed class GatewayApiKeyValidator(IDbContextFactory<AiGatewayDbContext> dbContextFactory)
    : IGatewayApiKeyValidator
{
    public async Task<Guid?> ValidateAsync(string presentedKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(presentedKey))
            return null;

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(presentedKey.Trim())));
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var key = await db.GatewayApiKeys.SingleOrDefaultAsync(
            item => item.KeyHash == hash && item.IsActive, cancellationToken);

        if (key?.UserId is not Guid userId)
            return null;

        var isUsableOwner = await db.AdminUsers.AsNoTracking()
            .AnyAsync(
                user => user.Id == userId && user.IsActive &&
                        user.ApprovalStatus == AccountApprovalStatus.Approved,
                cancellationToken);
        if (!isUsableOwner)
            return null;

        key.RecordUse(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);
        return userId;
    }
}
