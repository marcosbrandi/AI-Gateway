using AiGateway.Application.Execution;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Execution;

public static class ExecutionRegistration
{
    public static IServiceCollection AddProviderExecution(
        this IServiceCollection services)
    {
        services.AddHttpClient("provider-execution", client =>
        {
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AiGateway/0.1");
        });

        services.AddScoped<IProviderExecutor, OpenAiCompatibleProviderExecutor>();
        services.AddScoped<IAutoExecutionService, AutoExecutionService>();

        return services;
    }
}
