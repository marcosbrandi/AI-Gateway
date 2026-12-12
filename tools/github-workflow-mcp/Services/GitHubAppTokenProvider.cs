using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AiGateway.GitHubWorkflowMcp.Configuration;
using Microsoft.Extensions.Options;

namespace AiGateway.GitHubWorkflowMcp.Services;

public sealed class GitHubAppTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<GitHubAppOptions> options)
{
    private readonly GitHubAppOptions _options = options.Value;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string? _installationToken;
    private DateTimeOffset _tokenExpiresAt;

    public async Task<string> GetInstallationTokenAsync(CancellationToken cancellationToken)
    {
        if (_installationToken is not null && _tokenExpiresAt > DateTimeOffset.UtcNow.AddMinutes(5))
        {
            return _installationToken;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_installationToken is not null && _tokenExpiresAt > DateTimeOffset.UtcNow.AddMinutes(5))
            {
                return _installationToken;
            }

            var jwt = CreateAppJwt();
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"app/installations/{Uri.EscapeDataString(_options.InstallationId)}/access_tokens");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

            var client = httpClientFactory.CreateClient("GitHubApi");
            using var response = await client.SendAsync(request, cancellationToken);
            var payload = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"GitHub App installation-token request failed with HTTP {(int)response.StatusCode}: {payload}");
            }

            using var document = JsonDocument.Parse(payload);
            _installationToken = document.RootElement.GetProperty("token").GetString()
                ?? throw new InvalidOperationException("GitHub did not return an installation token.");
            _tokenExpiresAt = document.RootElement.GetProperty("expires_at").GetDateTimeOffset();
            return _installationToken;
        }
        finally
        {
            _gate.Release();
        }
    }

    private string CreateAppJwt()
    {
        var now = DateTimeOffset.UtcNow;
        var header = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new { alg = "RS256", typ = "JWT" }));
        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iat = now.AddSeconds(-60).ToUnixTimeSeconds(),
            exp = now.AddMinutes(9).ToUnixTimeSeconds(),
            iss = _options.AppId
        }));

        var unsignedToken = $"{header}.{payload}";
        using var rsa = RSA.Create();
        rsa.ImportFromPem(_options.PrivateKeyPem.Replace("\\n", "\n", StringComparison.Ordinal));
        var signature = rsa.SignData(
            Encoding.ASCII.GetBytes(unsignedToken),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        return $"{unsignedToken}.{Base64UrlEncode(signature)}";
    }

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
