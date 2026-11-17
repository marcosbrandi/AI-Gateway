# AiGateway.Domain

Core domain models and policies. This project has **no project references** — it is the
innermost layer, reasoned about by Application and persisted by Infrastructure.

| Area | Types |
|---|---|
| Providers | `Provider`, `ProviderOffer`, `ProviderCredential`, `ProviderReadiness` |
| Models | `DiscoveredModel`, `ModelCapabilities`, `ModelEconomics` |
| Quota | `QuotaObservation`, `QuotaScope`, `QuotaUnit`, `QuotaConfidence` |
| Health | `ProviderHealth` |
| Security | `AdminUser`, `GatewayApiKey` |

Routing policy itself lives in the Application layer; the Domain supplies the
capabilities and economics those policies evaluate. See
[docs/provider-model.md](../../docs/provider-model.md) and
[docs/model-availability.md](../../docs/model-availability.md).
