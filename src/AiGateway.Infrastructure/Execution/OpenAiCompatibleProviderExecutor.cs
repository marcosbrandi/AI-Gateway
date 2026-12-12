using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using AiGateway.Application.Execution;
using AiGateway.Application.Health;
using AiGateway.Application.Providers;
using AiGateway.Application.Quota;
using AiGateway.Application.Routing;
using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.Logging;

namespace AiGateway.Infrastructure.Execution;

public sealed class OpenAiCompatibleProviderExecutor(
    IProviderRegistry registry,
    IProviderCredentialStore credentials,
    IHttpClientFactory httpClientFactory,
    IProviderHealthTracker healthTracker,
    IQuotaResponseObserver quotaObserver,
    ILogger<OpenAiCompatibleProviderExecutor> logger,
    ProviderEndpointSecurityOptions? endpointSecurity = null)
    : IProviderExecutor
{
    public async Task<ProviderExecutionResult> ExecuteAsync(
        RouteDecision decision,
        ProviderExecutionRequest request,
        CancellationToken cancellationToken)
    {
        var provider = registry.Get(decision.Provider)
            ?? throw new InvalidOperationException($"Provider '{decision.Provider}' was not found.");

        if (!provider.Enabled)
            throw new InvalidOperationException($"Provider '{provider.Id}' is disabled.");

        if (provider.Protocol != Domain.Providers.ProviderProtocol.OpenAiCompatible)
            throw new NotSupportedException($"Provider protocol '{provider.Protocol}' is not supported.");

        if (provider.BaseUrl is null)
            throw new InvalidOperationException($"Provider '{provider.Id}' has no base URL.");

        if (request.UserId is not Guid userId || userId == Guid.Empty)
            throw new InvalidOperationException("Authenticated user context is required for provider execution.");

        var credential = await credentials.GetCredentialAsync(provider.Id, userId, cancellationToken);

        if (credential is null || string.IsNullOrWhiteSpace(credential.Secret))
            throw new InvalidOperationException($"Credential for provider '{provider.Id}' is not configured.");

        var path = request.Protocol switch
        {
            ExecutionProtocol.OpenAiChatCompletions =>
                provider.ChatCompletionsPath ?? "chat/completions",
            ExecutionProtocol.OpenAiResponses =>
                provider.ResponsesPath
                ?? throw new NotSupportedException(
                    $"Provider '{provider.Id}' does not expose an OpenAI Responses endpoint."),
            _ => throw new NotSupportedException(
                $"Execution protocol '{request.Protocol}' is not supported.")
        };

        // SSRF guard: HTTPS (or an explicitly allowlisted local host), no
        // private/reserved target, and no path escape from the base URL.
        // Throws before any credential is attached or sent.
        var endpoint = ProviderEndpointGuard.BuildEndpointUri(
            provider.BaseUrl,
            path,
            endpointSecurity ?? new ProviderEndpointSecurityOptions());

        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint);
        message.Content = new ByteArrayContent(BuildRequestBody(request.Body, decision.ActualModel));
        message.Content.Headers.ContentType = new MediaTypeHeaderValue(request.ContentType);
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", credential.Secret);

        HttpResponseMessage? response = null;
        var responseOwnershipTransferred = false;

        try
        {
            var client = httpClientFactory.CreateClient("provider-execution");
            response = await client.SendAsync(
                message,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            await ObserveQuotaAsync(
                provider.Id,
                decision.ActualModel,
                userId,
                response,
                cancellationToken);

            // Redirects are not followed (handler policy); a 3xx is an
            // upstream failure, never a success.
            if ((int)response.StatusCode is >= 200 and < 300)
            {
                await healthTracker.RecordSuccessAsync(provider.Id, cancellationToken);
                await RecordCredentialOutcomeAsync(provider.Id, request.UserId, credential.Version, true, cancellationToken);
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await RecordCredentialOutcomeAsync(provider.Id, request.UserId, credential.Version, false, cancellationToken);
            }
            else if (IsProviderHealthFailure((int)response.StatusCode))
            {
                await healthTracker.RecordFailureAsync(
                    provider.Id,
                    $"HTTP {(int)response.StatusCode} from provider.",
                    cancellationToken);
            }

            var headers = response.Headers
                .Concat(response.Content.Headers)
                .GroupBy(header => header.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group.SelectMany(header => header.Value),
                    StringComparer.OrdinalIgnoreCase);

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            var result = new ProviderExecutionResult(
                (int)response.StatusCode,
                response.Content.Headers.ContentType?.ToString(),
                stream,
                headers,
                response);

            responseOwnershipTransferred = true;
            return result;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            await healthTracker.RecordFailureAsync(
                provider.Id,
                "Provider request timed out.",
                CancellationToken.None);
            throw;
        }
        catch (HttpRequestException)
        {
            await healthTracker.RecordFailureAsync(
                provider.Id,
                "Provider request failed due to a transport error.",
                CancellationToken.None);

            // Do not propagate upstream exception details: they can contain request metadata.
            throw new HttpRequestException("Provider request failed due to a transport error.");
        }
        finally
        {
            if (!responseOwnershipTransferred)
                response?.Dispose();
        }
    }

    private async Task RecordCredentialOutcomeAsync(
        string providerId,
        Guid? userId,
        DateTimeOffset expectedCredentialVersion,
        bool isValid,
        CancellationToken cancellationToken)
    {
        if (userId is not Guid ownerId || ownerId == Guid.Empty)
            return;

        try
        {
            if (isValid)
                await credentials.MarkValidAsync(providerId, ownerId, expectedCredentialVersion, cancellationToken);
            else
                await credentials.MarkInvalidAsync(
                    providerId, ownerId, expectedCredentialVersion, "Provider rejected the API key (HTTP 401).", cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                "Provider credential status update failed for '{ProviderId}' ({ExceptionType}).",
                providerId,
                exception.GetType().Name);
        }
    }

    private async Task ObserveQuotaAsync(
        string providerId,
        string modelId,
        Guid userId,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            await quotaObserver.ObserveAsync(
                providerId,
                modelId,
                userId,
                response,
                cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                "Quota observation failed for provider '{ProviderId}' and model '{ModelId}' ({ExceptionType}).",
                providerId,
                modelId,
                exception.GetType().Name);
        }
    }

    private static byte[] BuildRequestBody(
        ReadOnlyMemory<byte> body,
        string actualModel)
    {
        try
        {
            var node = JsonNode.Parse(body.Span);
            if (node is JsonObject requestObject)
            {
                requestObject["model"] = actualModel;
                return JsonSerializer.SerializeToUtf8Bytes(requestObject);
            }
        }
        catch (JsonException)
        {
        }

        return body.ToArray();
    }

    private static bool IsProviderHealthFailure(int statusCode) =>
        statusCode is 408 or >= 500;
}
