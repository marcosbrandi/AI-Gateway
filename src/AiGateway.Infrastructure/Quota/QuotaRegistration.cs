using AiGateway.Application.Quota;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure.Quota;

public static class QuotaRegistration
{
    public static IServiceCollection AddQuotaTracking(
        this IServiceCollection services)
    {
        services.AddSingleton<IQuotaTracker, PostgresQuotaTracker>();
        services.AddSingleton<IQuotaResponseObserver, QuotaResponseObserver>();
        return services;
    }
}
