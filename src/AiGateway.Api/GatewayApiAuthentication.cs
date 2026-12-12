namespace AiGateway.Api;

public static class GatewayApiAuthentication
{
    public static bool IsBearerTokenValid(
        string? authorization,
        string expectedKey)
    {
        if (string.IsNullOrWhiteSpace(authorization) ||
            string.IsNullOrWhiteSpace(expectedKey))
            return false;

        const string prefix = "Bearer ";

        return authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(
                   authorization[prefix.Length..].Trim(),
                   expectedKey,
                   StringComparison.Ordinal);
    }
}
