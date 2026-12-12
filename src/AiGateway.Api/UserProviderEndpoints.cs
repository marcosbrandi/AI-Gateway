using System.Security.Claims;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Api;

public static class UserProviderEndpoints
{
    public static IEndpointRouteBuilder MapUserProviderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/account/providers").RequireAuthorization()
            .RequireRateLimiting(RateLimitingConfiguration.AccountPolicy);

        group.MapGet("", async (
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var providers = await db.Providers.AsNoTracking().OrderBy(provider => provider.Name)
                .ToListAsync(cancellationToken);
            var settings = await db.UserProviderConfigurations.AsNoTracking()
                .Where(item => item.UserId == userId)
                .ToDictionaryAsync(item => item.ProviderId, cancellationToken);
            var credentials = await db.ProviderCredentials.AsNoTracking()
                .Where(item => item.UserId == userId)
                .ToDictionaryAsync(item => item.ProviderId, cancellationToken);

            return Results.Ok(providers.Select(provider =>
            {
                settings.TryGetValue(provider.Id, out var setting);
                credentials.TryGetValue(provider.Id, out var credential);
                return new
                {
                    provider.Id,
                    provider.Name,
                    provider.WebsiteUrl,
                    Enabled = setting?.IsEnabled ?? false,
                    CredentialConfigured = credential?.IsActive ?? false,
                    CredentialStatus = credential?.ValidationStatus.ToString() ?? "Missing",
                    ValidationMessage = credential?.ValidationMessage,
                    LastValidatedAt = credential?.LastValidatedAt
                };
            }));
        });

        group.MapPut("/{providerId}/enabled", async (
            string providerId,
            ProviderEnabledRequest request,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            if (!await db.Providers.AnyAsync(item => item.Id == providerId, cancellationToken))
                return Results.NotFound(new { error = $"Provider '{providerId}' was not found." });

            var now = DateTimeOffset.UtcNow;
            var setting = await db.UserProviderConfigurations.SingleOrDefaultAsync(
                item => item.UserId == userId && item.ProviderId == providerId, cancellationToken);
            if (setting is null)
                db.UserProviderConfigurations.Add(new UserProviderConfiguration(
                    userId, providerId, request.Enabled, now, now));
            else
                setting.SetEnabled(request.Enabled, now);

            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { providerId, enabled = request.Enabled });
        });

        group.MapPut("/enabled", async (
            ProviderEnabledRequest request,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var providerIds = await db.Providers.AsNoTracking()
                .Select(provider => provider.Id).ToListAsync(cancellationToken);
            var settings = await db.UserProviderConfigurations
                .Where(item => item.UserId == userId)
                .ToDictionaryAsync(item => item.ProviderId, cancellationToken);
            var now = DateTimeOffset.UtcNow;
            foreach (var providerId in providerIds)
            {
                if (settings.TryGetValue(providerId, out var setting))
                    setting.SetEnabled(request.Enabled, now);
                else
                    db.UserProviderConfigurations.Add(new UserProviderConfiguration(
                        userId, providerId, request.Enabled, now, now));
            }

            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { enabled = request.Enabled, providersUpdated = providerIds.Count });
        });

        group.MapPut("/{providerId}/credential", async (
            string providerId,
            ProviderCredentialRequest request,
            ClaimsPrincipal principal,
            IConfiguration configuration,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            [FromServices] AiGateway.Application.Security.ICredentialEncryption encryption,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();
            if (string.IsNullOrWhiteSpace(request.ApiKey))
                return Results.BadRequest(new { error = "apiKey is required" });

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            if (!await db.Providers.AnyAsync(item => item.Id == providerId, cancellationToken))
                return Results.NotFound(new { error = $"Provider '{providerId}' was not found." });

            var now = DateTimeOffset.UtcNow;
            var encryptedSecret = encryption.Encrypt(request.ApiKey.Trim());
            var credential = await db.ProviderCredentials.SingleOrDefaultAsync(
                item => item.UserId == userId && item.ProviderId == providerId, cancellationToken);

            // Replacing an existing credential is always allowed; creating
            // a new one is bounded per account (configurable default).
            if (credential is null)
            {
                var maxCredentials = AccountLimitOptions
                    .FromConfiguration(configuration)
                    .MaxProviderCredentialsPerUser;
                var credentialCount = await db.ProviderCredentials.CountAsync(
                    item => item.UserId == userId && item.IsActive,
                    cancellationToken);
                if (credentialCount >= Math.Max(1, maxCredentials))
                {
                    return Results.Conflict(new
                    {
                        error = "Provider credential limit reached for this account."
                    });
                }
            }

            if (credential is null)
                db.ProviderCredentials.Add(new ProviderCredential(
                    userId, providerId, encryptedSecret, now, now));
            else
                credential.ReplaceSecret(encryptedSecret, now);

            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { providerId, credentialConfigured = true, validationStatus = "Unknown" });
        });

        group.MapDelete("/{providerId}/credential", async (
            string providerId,
            ClaimsPrincipal principal,
            [FromServices] IDbContextFactory<AiGatewayDbContext> dbContextFactory,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(principal, out var userId))
                return Results.Unauthorized();

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var credential = await db.ProviderCredentials.SingleOrDefaultAsync(
                item => item.UserId == userId && item.ProviderId == providerId, cancellationToken);
            if (credential is null)
                return Results.NotFound(new { error = "Provider credential was not found." });

            credential.Deactivate(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { providerId, credentialConfigured = false });
        });

        return endpoints;
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

public sealed record ProviderEnabledRequest(bool Enabled);
public sealed record ProviderCredentialRequest(string ApiKey);
