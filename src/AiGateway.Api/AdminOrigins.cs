namespace AiGateway.Api;

/// <summary>
/// Resolves the browser origins allowed to call the Admin API. The AppHost and README
/// use the comma-separated <c>AiGateway:AdminOrigins</c> form, while docker-compose
/// still uses the single <c>AiGateway:AdminOrigin</c> value; both are accepted.
/// </summary>
internal static class AdminOrigins
{
    public static string[] GetAll(IConfiguration configuration)
    {
        var configured = configuration
            .GetSection("AiGateway:AdminOrigins")
            .Get<string[]>();

        if (configured is { Length: > 0 })
        {
            return configured
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .Select(origin => origin.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        var single = configuration["AiGateway:AdminOrigin"];

        return string.IsNullOrWhiteSpace(single) ? [] : [single.Trim()];
    }

    public static string? GetPrimary(IConfiguration configuration) =>
        GetAll(configuration).FirstOrDefault();
}
