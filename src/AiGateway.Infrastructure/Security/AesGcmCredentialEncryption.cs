using System.Security.Cryptography;
using System.Text;
using AiGateway.Application.Security;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Security;

public sealed class AesGcmCredentialEncryption(IConfiguration configuration) : ICredentialEncryption
{
    private const string Version = "v1";
    private const int NonceSize = 12;
    private const int TagSize = 16;

    public string Encrypt(string plaintext)
    {
        ArgumentNullException.ThrowIfNull(plaintext);

        var key = GetKey();
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

        return $"{Version}.{Convert.ToBase64String(nonce)}.{Convert.ToBase64String(tag)}.{Convert.ToBase64String(ciphertext)}";
    }

    public string Decrypt(string ciphertext)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ciphertext);

        var parts = ciphertext.Split('.');
        if (parts.Length != 4 || !string.Equals(parts[0], Version, StringComparison.Ordinal))
            throw new InvalidOperationException("The provider credential has an unsupported encryption format.");

        try
        {
            var nonce = Convert.FromBase64String(parts[1]);
            var tag = Convert.FromBase64String(parts[2]);
            var encryptedBytes = Convert.FromBase64String(parts[3]);

            if (nonce.Length != NonceSize || tag.Length != TagSize)
                throw new InvalidOperationException("The provider credential encryption payload is invalid.");

            var plaintext = new byte[encryptedBytes.Length];

            using var aes = new AesGcm(GetKey(), TagSize);
            aes.Decrypt(nonce, encryptedBytes, tag, plaintext);

            return Encoding.UTF8.GetString(plaintext);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("The provider credential encryption payload is invalid.", exception);
        }
        catch (CryptographicException exception)
        {
            throw new InvalidOperationException("The provider credential could not be decrypted.", exception);
        }
    }

    private byte[] GetKey()
    {
        var masterKey = configuration["AI_GATEWAY_CREDENTIAL_MASTER_KEY"];

        if (string.IsNullOrWhiteSpace(masterKey))
            masterKey = configuration["CredentialEncryption:MasterKey"];

        if (string.IsNullOrWhiteSpace(masterKey))
            throw new InvalidOperationException(
                "Credential encryption master key is not configured.");

        return SHA256.HashData(Encoding.UTF8.GetBytes(masterKey));
    }
}
