namespace AiGateway.Application.Security;

public interface ICredentialEncryption
{
    string Encrypt(string plaintext);
    string Decrypt(string ciphertext);
}
