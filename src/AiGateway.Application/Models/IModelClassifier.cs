using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;

namespace AiGateway.Application.Models;

public interface IModelClassifier
{
    ModelClassification Classify(
        Provider provider,
        string modelId);
}

public sealed record ModelClassification(
    ModelCapabilities Capabilities,
    ModelPricingClass PricingClass,
    ModelAllowanceType AllowanceType);
