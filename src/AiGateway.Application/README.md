# AiGateway.Application

Framework-agnostic contracts and use cases — the interfaces and orchestration that the API
and Infrastructure implement or call. Depends only on `AiGateway.Domain`.

| Area | Examples |
|---|---|
| Providers | `IProviderRegistry`, `IProviderDiscovery`, `IOfferDiscovery`, `IOfferCatalog`, `IProviderCredentialStore`, `ProviderReadinessService` |
| Models | `IModelCatalog`, `IModelClassifier`, `IModelCatalogSynchronizer` |
| Routing | `IAutoRouter` / `AutoRouter`, `IRoutingEligibilityService`, `RoutingEligibilityPolicy` |
| Execution | `IAutoExecutionService` / `AutoExecutionService`, `IProviderExecutor`, `ExecutionProtocol` |
| Health | `IProviderHealthTracker`, `ProviderHealthPolicy`, `IProviderHealthResponseObserver` |
| Quota | `IQuotaTracker`, `IQuotaResponseObserver`, `QuotaHeaderParser` |
| Catalog | `ICatalogSynchronizer`, `ICatalogSynchronizationGate` |
| Security | `ICredentialEncryption`, `IGatewayApiKeyValidator`, `IExternalAuthenticationProviderRegistry` |

Routing decisions belong to the Gateway, not to upstream providers. See
[docs/architecture.md](../../docs/architecture.md) and [docs/routing.md](../../docs/routing.md).
