using AiGateway.Application.Execution;
using AiGateway.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AiGateway.Infrastructure.Execution;

public static class ExecutionRegistration
{
    public static IServiceCollection AddProviderExecution(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var endpointSecurity =
            ProviderEndpointSecurityOptions.FromConfiguration(configuration);
        services.TryAddSingleton(endpointSecurity);

        services.AddHttpClient("provider-execution", client =>
        {
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AiGateway/0.1");
        })
        // No automatic redirects and no connections to private/reserved
        // addresses: see ProviderEndpointGuard (SSRF audit finding).
        .ConfigurePrimaryHttpMessageHandler(() =>
            ProviderEndpointGuard.CreateHandler(endpointSecurity));

        services.AddScoped<IProviderExecutor, OpenAiCompatibleProviderExecutor>();
        services.AddScoped<IAutoExecutionService, AutoExecutionService>();

        return services;
    }
}
