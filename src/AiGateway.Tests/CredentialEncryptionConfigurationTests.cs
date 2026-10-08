using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class CredentialEncryptionConfigurationTests
{
    [Fact]
    public void Production_configuration_requires_environment_master_key()
    {
        var configuration = new ConfigurationBuilder().Build();

        var exception = Assert.Throws<InvalidOperationException>(
            () => CredentialEncryptionConfiguration.ValidateForProduction(configuration));

        Assert.Contains(
            CredentialEncryptionConfiguration.EnvironmentVariableName,
            exception.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Production_configuration_accepts_environment_master_key()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CredentialEncryptionConfiguration.EnvironmentVariableName] =
                    "test-production-master-key"
            })
            .Build();

        CredentialEncryptionConfiguration.ValidateForProduction(configuration);
    }

    [Fact]
    public void Configuration_file_master_key_is_not_accepted_as_production_secret_source()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CredentialEncryptionConfiguration.ConfigurationKey] =
                    "appsettings-master-key"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(
            () => CredentialEncryptionConfiguration.ValidateForProduction(configuration));
    }
}
