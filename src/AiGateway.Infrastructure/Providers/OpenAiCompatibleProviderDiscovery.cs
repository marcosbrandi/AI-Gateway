using System.Text.Json;
using AiGateway.Application.Providers;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Infrastructure.Providers;

public sealed class OpenAiCompatibleProviderDiscovery : IProviderDiscovery
{
    private readonly IProviderRegistry _registry;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IProviderCredentialStore _credentials;
    private readonly ProviderEndpointSecurityOptions _endpointSecurity;

    public OpenAiCompatibleProviderDiscovery(
        IProviderRegistry registry,
        IHttpClientFactory httpClientFactory,
        IProviderCredentialStore credentials,
        ProviderEndpointSecurityOptions? endpointSecurity = null)
    {
        _registry = registry;
        _httpClientFactory = httpClientFactory;
        _credentials = credentials;
        _endpointSecurity = endpointSecurity ?? new ProviderEndpointSecurityOptions();
    }

    public async Task<DiscoveryResult<DiscoveredModel>> DiscoverAsync(
        string providerId,
        CancellationToken cancellationToken)
    {
        var provider = _registry.Get(providerId)
            ?? throw new InvalidOperationException($"Provider '{providerId}' was not found.");

        if (!provider.Enabled || !provider.DiscoveryEnabled)
            return DiscoveryResult<DiscoveredModel>.Skipped("Provider discovery is disabled.");

        if (provider.Protocol != ProviderProtocol.OpenAiCompatible ||
            provider.BaseUrl is null ||
            provider.DiscoveryMode != ProviderDiscoveryMode.OpenAiModelsEndpoint)
            return DiscoveryResult<DiscoveredModel>.Skipped("Provider discovery mode is not supported.");

        var credential = await _credentials.GetAsync(provider.Id, cancellationToken);
        if (string.IsNullOrWhiteSpace(credential))
            return DiscoveryResult<DiscoveredModel>.Skipped("Provider credential is not configured.");

        try
        {
            var modelsPath = provider.ModelsPath ?? "models";
            using var client = _httpClientFactory.CreateClient("provider-discovery");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credential);

            using var response = await client.GetAsync(
                ProviderEndpointGuard.BuildEndpointUri(
                    provider.BaseUrl, modelsPath, _endpointSecurity),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
                return DiscoveryResult<DiscoveredModel>.Failed(
                    $"Provider discovery returned HTTP {(int)response.StatusCode}.");

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("data", out var data) ||
                data.ValueKind != JsonValueKind.Array)
                return DiscoveryResult<DiscoveredModel>.Failed(
                    "Provider discovery response does not contain a valid data array.");

            var models = new List<DiscoveredModel>();

            foreach (var model in data.EnumerateArray())
            {
                if (!model.TryGetProperty("id", out var idElement) ||
                    idElement.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(idElement.GetString()))
                    continue;

                var modelId = idElement.GetString()!;
                var metadata = string.Equals(provider.Id, "opencode-zen", StringComparison.OrdinalIgnoreCase)
                    ? OpenCodeZenModelMetadataParser.Parse(modelId)
                    : string.Equals(provider.Id, "command-code", StringComparison.OrdinalIgnoreCase)
                        ? CommandCodeModelMetadataParser.Parse(model)
                        : OpenAiModelMetadataParser.Parse(model);

                models.Add(new DiscoveredModel(
                    provider.Id,
                    modelId,
                    provider.VendorHint ?? provider.Id,
                    modelId,
                    metadata.Capabilities,
                    metadata.PricingClass,
                    metadata.AllowanceType,
                    metadata.HasMetadata,
                    metadata.SupportedExecutionProtocols,
                    metadata.HasExecutionProtocolMetadata));
            }

            return DiscoveryResult<DiscoveredModel>.Success(models);
        }
        catch (InvalidOperationException)
        {
            return DiscoveryResult<DiscoveredModel>.Failed(
                "Provider endpoint URL is blocked by the outbound endpoint policy.");
        }
        catch (JsonException)
        {
            return DiscoveryResult<DiscoveredModel>.Failed(
                "Provider discovery returned invalid JSON.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return DiscoveryResult<DiscoveredModel>.Failed(
                "Provider discovery request timed out.");
        }
        catch (HttpRequestException)
        {
            return DiscoveryResult<DiscoveredModel>.Failed(
                "Provider discovery request failed due to a transport error.");
        }
    }
}
