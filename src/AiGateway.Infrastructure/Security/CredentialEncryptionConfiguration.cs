using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Security;

public static class CredentialEncryptionConfiguration
{
    public const string EnvironmentVariableName = "AI_GATEWAY_CREDENTIAL_MASTER_KEY";
    public const string ConfigurationKey = "CredentialEncryption:MasterKey";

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
