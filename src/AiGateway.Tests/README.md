# AiGateway.Tests

xUnit test project (with `Microsoft.AspNetCore.TestHost` and EF Core InMemory) covering
the API surface, application policies and infrastructure parsers/synchronizers.

Run from the repository root:

```powershell
dotnet test src\AiGateway.Tests\AiGateway.Tests.csproj
```

## What is covered

- Public API authentication and endpoints — `PublicApiAuthenticationTests`, `PublicApiEndpointsTests`
- Admin authentication contract, endpoints and session revocation — `AdminAuthentication*Tests`, `AdminSessionRevocationTests`
- Provider creation and credential endpoints — `ProviderCreateEndpointTests`, `ProviderCredential*Tests`
- Provider seed loading, registry registration and policy — `JsonProviderSeedLoaderTests`, `ProviderRegistryRegistrationTests`, `ProviderPolicyTests`
- Discovery, parsing and model identity — `OpenAiCompatible*Tests`, `Antseed*Tests`, `OpenCodeZen*Tests`, `CommandCode*Tests`, `ModelIdentityResolverTests`
- Routing and AUTO execution — `AutoRouterTests`, `Routing*Tests`, `AutoExecutionServiceTests`, `OpenAiCompatibleProviderExecutorTests`
- Health, quota and catalog synchronization — `ProviderHealth*Tests`, `QuotaHeaderParserTests`, `CatalogSynchronizer*Tests`
- Persistence and migrations — `DatabaseMigrationTests`, `ProviderOfferTests`
- Credential encryption — `CredentialEncryptionTests`, `CredentialEncryptionConfigurationTests`

The suite is deterministic and never calls real upstream providers; real provider
validation is a manual step described in the root [README](../../README.md).
