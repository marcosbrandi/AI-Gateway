namespace AiGateway.Application.Security;

public interface IGatewayApiKeyValidator
{
    Task<Guid?> ValidateAsync(
        string presentedKey,
        CancellationToken cancellationToken);
}
