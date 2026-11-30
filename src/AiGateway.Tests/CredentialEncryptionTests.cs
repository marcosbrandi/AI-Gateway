using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Tests;

public sealed class CredentialEncryptionTests
{
    [Fact]
    public void Encrypt_and_decrypt_round_trip()
    {
        var configuration = BuildConfiguration("test-master-key");
        var encryption = new AesGcmCredentialEncryption(configuration);

        const string secret = "provider-api-key-123";

        var encrypted = encryption.Encrypt(secret);

        Assert.NotEqual(secret, encrypted);
        Assert.StartsWith("v1.", encrypted);
        Assert.Equal(secret, encryption.Decrypt(encrypted));
    }

    [Fact]
    public void Encrypting_the_same_secret_produces_different_ciphertexts()
    {
        var configuration = BuildConfiguration("test-master-key");
        var encryption = new AesGcmCredentialEncryption(configuration);

        var first = encryption.Encrypt("same-secret");
        var second = encryption.Encrypt("same-secret");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Decrypt_with_a_different_master_key_fails()
    {
        var encrypted = new AesGcmCredentialEncryption(
                BuildConfiguration("master-key-a"))
            .Encrypt("secret");

        var encryption = new AesGcmCredentialEncryption(
            BuildConfiguration("master-key-b"));

        Assert.Throws<InvalidOperationException>(() => encryption.Decrypt(encrypted));
    }

    [Fact]
    public void Environment_master_key_takes_precedence_over_appsettings()
    {
        const string environmentKey = "environment-master-key";
        var configuration = BuildConfiguration("appsettings-master-key");
        configuration["AI_GATEWAY_CREDENTIAL_MASTER_KEY"] = environmentKey;

        var encryption = new AesGcmCredentialEncryption(configuration);
        var encrypted = encryption.Encrypt("secret");

        Assert.Equal(
            "secret",
            new AesGcmCredentialEncryption(
                    BuildConfiguration(environmentKey))
                .Decrypt(encrypted));
    }

    [Fact]
    public void Blank_environment_master_key_falls_back_to_user_secrets()
    {
        const string userSecret = "configured-user-secret";
        var configuration = BuildConfiguration(userSecret);
        configuration["AI_GATEWAY_CREDENTIAL_MASTER_KEY"] = " ";

        var encrypted = new AesGcmCredentialEncryption(configuration)
            .Encrypt("secret");

        Assert.Equal(
            "secret",
            new AesGcmCredentialEncryption(BuildConfiguration(userSecret))
                .Decrypt(encrypted));
    }

    private static IConfiguration BuildConfiguration(string masterKey) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["CredentialEncryption:MasterKey"] = masterKey
            })
            .Build();
}
