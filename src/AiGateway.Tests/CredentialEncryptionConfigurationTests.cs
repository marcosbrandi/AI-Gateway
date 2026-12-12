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
                    "test-production-master-key-0123456789"
            })
            .Build();

        CredentialEncryptionConfiguration.ValidateForProduction(configuration);
    }

    [Fact]
    public void Development_configuration_preserves_an_explicit_user_secret()
    {
        const string userSecret = "configured-user-secret";

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CredentialEncryptionConfiguration.ConfigurationKey] = userSecret
            })
            .Build();

        CredentialEncryptionConfiguration.ConfigureForEnvironment(
            configuration,
            isDevelopment: true);

        Assert.Equal(
            userSecret,
            configuration[CredentialEncryptionConfiguration.ConfigurationKey]);
        Assert.Null(configuration[CredentialEncryptionConfiguration.EnvironmentVariableName]);
    }

    [Fact]
    public void Development_fallback_is_stored_as_configuration_value()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        CredentialEncryptionConfiguration.ConfigureForEnvironment(
            configuration,
            isDevelopment: true);

        Assert.Equal(
            "dev-only-master-key-not-for-production",
            configuration[CredentialEncryptionConfiguration.ConfigurationKey]);
        Assert.Null(configuration[CredentialEncryptionConfiguration.EnvironmentVariableName]);
    }

    [Fact]
    public void Non_development_environment_rejects_user_secret_as_production_key_source()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [CredentialEncryptionConfiguration.ConfigurationKey] = "user-secret"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(
            () => CredentialEncryptionConfiguration.ConfigureForEnvironment(
                configuration,
                isDevelopment: false));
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
