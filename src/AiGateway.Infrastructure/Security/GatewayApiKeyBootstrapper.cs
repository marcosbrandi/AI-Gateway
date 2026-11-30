using System.Security.Cryptography;
using System.Text;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Security;

public sealed class GatewayApiKeyBootstrapper(
    IDbContextFactory<AiGatewayDbContext> dbContextFactory,
    IConfiguration configuration,
    ILogger<GatewayApiKeyBootstrapper> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var configuredKey = configuration["AI_GATEWAY_API_KEY"];

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            logger.LogInformation(
                "No bootstrap Gateway API key configured; persistent API keys are expected to be provisioned separately.");
            return;
        }

        var trimmedKey = configuredKey.Trim();
        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(trimmedKey)));
        var prefix = trimmedKey[..Math.Min(trimmedKey.Length, 12)];

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var masterEmail = configuration["AdminUser:Email"];
        if (string.IsNullOrWhiteSpace(masterEmail))
            masterEmail = configuration["AI_GATEWAY_ADMIN_EMAIL"];

        var master = string.IsNullOrWhiteSpace(masterEmail)
            ? null
            : await db.AdminUsers.SingleOrDefaultAsync(
                user => user.Email.ToUpper() == masterEmail.Trim().ToUpperInvariant() && user.IsAdmin,
                cancellationToken);

        if (master is null)
        {
            logger.LogInformation(
                "Bootstrap Gateway API key was not created because the configured master account does not exist yet. Create a user-owned key after signing in.");
            return;
        }

        if (await db.GatewayApiKeys.AnyAsync(item => item.KeyHash == hash, cancellationToken))
            return;

        db.GatewayApiKeys.Add(
            new GatewayApiKey(
                "Bootstrap",
                prefix,
                hash,
                master.Id));

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Bootstrap Gateway API key was persisted as a hash.");
    }

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
}