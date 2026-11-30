using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using AiGateway.Application.Catalog;

namespace AiGateway.Infrastructure.Catalog;

/// <summary>
/// Fetches the official combined models.dev catalog with bounded response size
/// and retry handling for transient network, rate-limit and server failures.
/// </summary>
public sealed class ModelsDevCatalogHttpFetcher(HttpClient httpClient)
    : IExternalCatalogSourceFetcher
{
    public const string CatalogUrl = "https://models.dev/catalog.json?type=all";
    private const int MaximumAttempts = 4;
    private const int MaximumPayloadBytes = ModelsDevCatalogParser.MaximumPayloadBytes;
    private static readonly TimeSpan MaximumRetryAfter = TimeSpan.FromSeconds(30);

    public string SourceId => ModelsDevCatalogParser.SourceId;

    public async Task<ExternalCatalogSourceDocument> FetchAsync(
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaximumAttempts; attempt++)
        {
            HttpResponseMessage? response = null;
            try
            {
                response = await httpClient.GetAsync(
                    CatalogUrl,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (IsTransientStatusCode(response.StatusCode))
                {
                    var statusCode = response.StatusCode;
                    var delay = GetRetryAfter(response) ?? GetBackoff(attempt);
                    if (attempt == MaximumAttempts - 1)
                        throw new HttpRequestException(
                            $"models.dev returned transient HTTP {(int)statusCode} after {MaximumAttempts} attempts.",
                            null,
                            statusCode);

                    await Task.Delay(delay, cancellationToken);
                    continue;
                }

                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException(
                        $"models.dev returned HTTP {(int)response.StatusCode}.",
                        null,
                        response.StatusCode);

                var mediaType = response.Content.Headers.ContentType?.MediaType;
                if (!string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase))
                    throw new FormatException("models.dev response content type must be application/json.");

                var payload = await ReadBoundedAsync(response, cancellationToken);
                var finalUrl = response.RequestMessage?.RequestUri?.AbsoluteUri ?? CatalogUrl;
                var manifest = CreateManifest(payload, finalUrl);

                return new ExternalCatalogSourceDocument(payload, manifest, attempt);
            }
            catch (HttpRequestException exception)
                when (exception.StatusCode is null && attempt < MaximumAttempts - 1)
            {
                await Task.Delay(GetBackoff(attempt), cancellationToken);
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested &&
                                                attempt < MaximumAttempts - 1)
            {
                await Task.Delay(GetBackoff(attempt), cancellationToken);
            }
            finally
            {
                response?.Dispose();
            }
        }

        throw new HttpRequestException($"Unable to retrieve models.dev after {MaximumAttempts} attempts.");
    }

    private static async Task<byte[]> ReadBoundedAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var declaredLength = response.Content.Headers.ContentLength;
        if (declaredLength is > MaximumPayloadBytes)
            throw new FormatException("models.dev response exceeds the configured payload size limit.");

        await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var output = new MemoryStream(
            declaredLength is > 0 and <= MaximumPayloadBytes ? (int)declaredLength.Value : 0);
        var buffer = new byte[81_920];
        int read;
        while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (output.Length + read > MaximumPayloadBytes)
                throw new FormatException("models.dev response exceeds the configured payload size limit.");
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        return output.ToArray();
    }

    private static byte[] CreateManifest(byte[] payload, string finalUrl)
    {
        var manifest = new
        {
            manifestVersion = ModelsDevCatalogParser.SupportedManifestVersion,
            sourceContractVersion = ModelsDevCatalogParser.SupportedSourceContractVersion,
            status = "complete",
            source = new
            {
                id = ModelsDevCatalogParser.SourceId,
                requestedUrl = CatalogUrl,
                finalUrl,
                retrievedAtUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
                httpStatus = 200,
                contentType = "application/json",
                byteCount = payload.Length,
                sha256 = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant()
            }
        };

        return JsonSerializer.SerializeToUtf8Bytes(manifest);
    }

    private static bool IsTransientStatusCode(HttpStatusCode statusCode) =>
        statusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests ||
        (int)statusCode >= 500;

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        var retryAfter = response.Headers.RetryAfter;
        if (retryAfter?.Delta is { } delta)
            return ClampRetryAfter(delta);
        if (retryAfter?.Date is { } date)
            return ClampRetryAfter(date - DateTimeOffset.UtcNow);
        return null;
    }

    private static TimeSpan ClampRetryAfter(TimeSpan delay)
    {
        if (delay < TimeSpan.Zero)
            return TimeSpan.Zero;
        return delay > MaximumRetryAfter ? MaximumRetryAfter : delay;
    }

    private static TimeSpan GetBackoff(int attempt)
    {
        var exponentialMilliseconds = Math.Min(8_000, 500 * (1 << attempt));
        var jitterMilliseconds = Random.Shared.Next(0, 251);
        return TimeSpan.FromMilliseconds(exponentialMilliseconds + jitterMilliseconds);
    }
}
