namespace AiGateway.Application.Security;

public interface IGatewayApiKeyValidator
{
    Task<bool> ValidateAsync(
        string presentedKey,
        CancellationToken cancellationToken);
}