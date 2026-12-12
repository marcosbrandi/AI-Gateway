# AiGateway.Infrastructure

Implementations of the Application contracts: persistence, provider clients and discovery,
credential storage/encryption, and background hosted services. Depends on Application and
Domain.

| Area | Examples |
|---|---|
| Persistence | `AiGatewayDbContext`, EF Core migrations, `DatabaseInitializationHostedService`, `ProviderBootstrapper` |
| Providers | `PostgresProviderRegistry`, `JsonProviderSeedLoader`, `ProviderDefinition`/`ProviderDefinitionMapper`, `OpenAiCompatibleProviderDiscovery`, `OpenAiCompatibleOfferDiscovery`, provider-specific parsers (Antseed, Command Code, OpenCode Zen) |
| Models | `PostgresModelCatalog`, `ModelCatalogSynchronizer`, `ModelIdentityResolver`, `ModelDiscoveryHostedService`, `SeedModelClassifier` |
| Execution | `OpenAiCompatibleProviderExecutor` |
| Health | `PostgresProviderHealthTracker`, `ProviderHealthResponseObserver` |
| Quota | `PostgresQuotaTracker`, `QuotaResponseObserver` |
| Security | `AesGcmCredentialEncryption`, `PostgresProviderCredentialStore`, `AdminAuthenticationService`, `GatewayApiKeyValidator`, `ExternalAuthenticationProviderRegistry` |

## Persistence

EF Core with PostgreSQL. Migrations are applied at startup by
`DatabaseInitializationHostedService`, so a deployed application version must be
compatible with the migration set it runs against. On startup the provider seed is
synchronized into the registry, then the background model-discovery cycle populates the
persistent catalog. The seed and the create-provider API share one vocabulary through
`ProviderDefinition`/`ProviderDefinitionMapper`.

## Credentials

Provider credentials are encrypted with AES-GCM using a single instance-level master key
(`AI_GATEWAY_CREDENTIAL_MASTER_KEY`, falling back to `CredentialEncryption:MasterKey`) and
stored in PostgreSQL. The API never returns a plaintext credential. See
[docs/security.md](../../docs/security.md).
