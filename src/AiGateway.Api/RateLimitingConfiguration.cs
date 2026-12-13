using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace AiGateway.Api;

/// <summary>
/// Configurable abuse limits. Registration is open with administrator
/// approval (owner decision, 2026-12-13) and these decided default values
/// bound what any single
/// anonymous address, account or Gateway API key can make the service do.
/// All values are per-minute fixed windows and can be tuned under
/// <c>AiGateway:RateLimiting</c> / <c>AiGateway:AccountLimits</c> without a
/// code change. Defaults are conservative for a small deployment.
/// </summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "AiGateway:RateLimiting";

    /// <summary>Anonymous auth surface, partitioned by remote IP.</summary>
    public int AuthPermitLimit { get; set; } = 20;

    /// <summary>Authenticated account endpoints, partitioned by user.</summary>
    public int AccountPermitLimit { get; set; } = 120;

    /// <summary>
    /// Data-plane inference: <c>/v1/*</c> partitioned by remote IP plus
    /// Gateway API key hash, Playground chat partitioned by authenticated
    /// user. The Playground authenticates by cookie and ignores the
    /// Authorization header, so keying it by that header would let a user
    /// rotate fake values to escape the limit.
    /// </summary>
    public int GatewayPermitLimit { get; set; } = 60;

    /// <summary>
    /// Expensive reads (dashboard, catalog, playground model list) and
    /// management synchronization, partitioned by user.
    /// </summary>
    public int ExpensivePermitLimit { get; set; } = 30;
}

public sealed class AccountLimitOptions
{
    public const string SectionName = "AiGateway:AccountLimits";

    public int MaxActiveGatewayApiKeysPerUser { get; set; } = 20;

    public int MaxProviderCredentialsPerUser { get; set; } = 100;

    public static AccountLimitOptions FromConfiguration(
        IConfiguration configuration)
    {
        var options = new AccountLimitOptions();
        configuration.GetSection(SectionName).Bind(options);
        return options;
    }
}

public static class RateLimitingConfiguration
{
    public const string AuthPolicy = "auth";
    public const string AccountPolicy = "account";
    public const string GatewayPolicy = "gateway";
    public const string PlaygroundPolicy = "playground";
    public const string ExpensivePolicy = "expensive";

    public static IServiceCollection AddAiGatewayRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = new RateLimitingOptions();
        configuration.GetSection(RateLimitingOptions.SectionName).Bind(options);

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(
                        MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                }

                context.HttpContext.Response.ContentType = "application/json";
                await context.HttpContext.Response.WriteAsync(
                    """{"error":"rate limit exceeded"}""",
                    cancellationToken);
            };

            limiter.AddPolicy(AuthPolicy, httpContext =>
                FixedWindow(
                    $"auth:{RemoteIp(httpContext)}",
                    options.AuthPermitLimit));

            limiter.AddPolicy(AccountPolicy, httpContext =>
                FixedWindow(
                    $"account:{PartitionByUserOrIp(httpContext)}",
                    options.AccountPermitLimit));

            limiter.AddPolicy(ExpensivePolicy, httpContext =>
                FixedWindow(
                    $"expensive:{PartitionByUserOrIp(httpContext)}",
                    options.ExpensivePermitLimit));

            limiter.AddPolicy(GatewayPolicy, httpContext =>
                FixedWindow(
                    $"gateway:{PartitionByIpAndApiKey(httpContext)}",
                    options.GatewayPermitLimit));

            // Same permit limit as the data plane, but partitioned by the
            // authenticated user: Playground requests carry a session
            // cookie, not a Gateway API key, so an Authorization-based
            // partition could be rotated at will.
            limiter.AddPolicy(PlaygroundPolicy, httpContext =>
                FixedWindow(
                    $"playground:{PartitionByUserOrIp(httpContext)}",
                    options.GatewayPermitLimit));
        });

        return services;
    }

    private static RateLimitPartition<string> FixedWindow(
        string partitionKey,
        int permitLimit) =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = Math.Max(1, permitLimit),
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });

    private static string RemoteIp(HttpContext httpContext) =>
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static string PartitionByUserOrIp(HttpContext httpContext)
    {
        var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrWhiteSpace(userId)
            ? $"ip:{RemoteIp(httpContext)}"
            : $"user:{userId}";
    }

    private static string PartitionByIpAndApiKey(HttpContext httpContext)
    {
        // Partition by remote IP plus a hash of the presented key, never
        // the key itself: partition keys can surface in diagnostics and
        // must not become a second copy of the secret. Including the IP
        // keeps one presented key from multiplying its allowance across
        // source addresses.
        var authorization = httpContext.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorization))
            return $"ip:{RemoteIp(httpContext)}";

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(authorization));
        return $"ip:{RemoteIp(httpContext)}:key:{Convert.ToHexString(hash)[..16]}";
    }
}
