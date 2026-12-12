using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public static class GatewayApiKeyEndpoints
{
    public const string GatewayUserIdItemKey = "ai-gateway.gateway-user-id";

    public static IEndpointRouteBuilder MapGatewayApiKeyEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/account/api-keys").RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.AccountPolicy);

        group.MapGet("", async (
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var keys = await db.GatewayApiKeys.AsNoTracking()
                .Where(key => key.UserId == userId)
                .OrderByDescending(key => key.CreatedAt)
                .Select(key => new
                {
                    key.Id,
                    key.Name,
                    key.KeyPrefix,
                    key.IsActive,
                    key.CreatedAt,
                    key.LastUsedAt,
                    key.RevokedAt
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(keys);
        });

        group.MapPost("", async (
            CreateGatewayApiKeyRequest request,
            ClaimsPrincipal principal,
            IConfiguration configuration,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 200)
                return Results.BadRequest(new { error = "name is required and must be at most 200 characters." });

            var secret = "agw_" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
            var prefix = secret[..Math.Min(secret.Length, 12)];
            var key = new GatewayApiKey(request.Name, prefix, hash, userId);

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            // Bound key creation per account: open registration must not
            // mean unbounded credential minting. Configurable default.
            var maxActiveKeys = AccountLimitOptions
                .FromConfiguration(configuration)
                .MaxActiveGatewayApiKeysPerUser;
            var activeKeys = await db.GatewayApiKeys.CountAsync(
                item => item.UserId == userId && item.IsActive,
                cancellationToken);
            if (activeKeys >= Math.Max(1, maxActiveKeys))
            {
                return Results.Conflict(new
                {
                    error = "Active Gateway API key limit reached for this account. " +
                            "Revoke an existing key before creating another."
                });
            }

            db.GatewayApiKeys.Add(key);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/account/api-keys/{key.Id}", new
            {
                key.Id,
                key.Name,
                key.KeyPrefix,
                apiKey = secret,
                key.CreatedAt
            });
        });

        group.MapPut("/{keyId:guid}/name", async (
            Guid keyId,
            RenameGatewayApiKeyRequest request,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 200)
                return Results.BadRequest(new { error = "name is required and must be at most 200 characters." });

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var key = await db.GatewayApiKeys.SingleOrDefaultAsync(
                item => item.Id == keyId && item.UserId == userId && item.IsActive,
                cancellationToken);
            if (key is null)
                return Results.NotFound();

            key.Rename(request.Name);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { key.Id, key.Name });
        });

        group.MapDelete("/{keyId:guid}", async (
            Guid keyId,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var key = await db.GatewayApiKeys.SingleOrDefaultAsync(
                item => item.Id == keyId && item.UserId == userId && item.IsActive,
                cancellationToken);
            if (key is null)
                return Results.NotFound();

            key.Revoke(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        });

        return endpoints;
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

public sealed record CreateGatewayApiKeyRequest(string Name);
public sealed record RenameGatewayApiKeyRequest(string Name);
