using AiGateway.Application.Models;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Infrastructure.Models;

public sealed class SeedModelClassifier : IModelClassifier
{
    public ModelClassification Classify(
        Provider provider,
        string modelId)
    {
        return new ModelClassification(
            provider.CapabilityHints,
            provider.PricingClassHint,
            provider.AllowanceTypeHint);
    }
}
