using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Security;

public static class CredentialEncryptionConfiguration
{
    public const string EnvironmentVariableName = "AI_GATEWAY_CREDENTIAL_MASTER_KEY";
    public const string ConfigurationKey = "CredentialEncryption:MasterKey";

    private const string DevelopmentFallbackMasterKey =
        "dev-only-master-key-not-for-production";

    public static void ConfigureForEnvironment(
        IConfiguration configuration,
        bool isDevelopment)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        if (!isDevelopment)
        {
            ValidateForProduction(configuration);
            return;
        }

        // Preserve an explicitly configured environment variable or User Secret.
        // The fallback belongs only to local Development and must never populate
        // the environment-variable key used by the production validation.
        if (string.IsNullOrWhiteSpace(configuration[EnvironmentVariableName]) &&
            string.IsNullOrWhiteSpace(configuration[ConfigurationKey]))
        {
            configuration[ConfigurationKey] = DevelopmentFallbackMasterKey;
        }
    }

    public static void ValidateForProduction(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var masterKey = configuration[EnvironmentVariableName];

        if (string.IsNullOrWhiteSpace(masterKey))
        {
            throw new InvalidOperationException(
                $"Production requires the {EnvironmentVariableName} environment variable.");
        }
    }
}
