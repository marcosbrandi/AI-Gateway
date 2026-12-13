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

        // Keep explicitly configured Development values (including .NET User Secrets).
        // The fallback is local-only and is never written to the environment-variable key.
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

        // The Development fallback is committed and therefore public; a
        // short passphrase is brute-forceable offline against the stored
        // ciphertext. Both fail closed outside Development.
        if (string.Equals(
                masterKey.Trim(),
                DevelopmentFallbackMasterKey,
                StringComparison.Ordinal) ||
            masterKey.Trim().Length < 32)
        {
            throw new InvalidOperationException(
                $"{EnvironmentVariableName} must be an explicit secret of at " +
                "least 32 characters outside Development; known development " +
                "defaults are rejected.");
        }
    }
}
