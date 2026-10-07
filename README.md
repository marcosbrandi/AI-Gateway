# AI Gateway

AI Gateway is a .NET-hosted, OpenAI-compatible AI gateway that gives clients one stable API while dynamically discovering, classifying, routing, and failing over across upstream AI providers.

## Core principle

> **Stable API for the client; dynamic AI infrastructure behind it.**

A client should not need to know which upstream provider or model is serving a request.

## Current status

The repository has completed the **foundation + free-hosting architecture consolidation** on:

`integration/free-hosting-architecture`

The consolidation combines:

- `foundation/architecture`
- `deployment/free-hosting`

The source branches are now treated as frozen for this phase. PR #12 integrated the deployment branch into the consolidation branch.

The current work is intentionally separated from real/runtime validation. Static review, automated tests, production Compose validation, and production image builds are complete; real environment, provider, and production deployment validation remain for the final validation phases.

### Current validation state

| Area | Status |
|---|---|
| Architecture consolidation | ✅ Complete |
| Local Aspire topology | ✅ Implemented |
| Admin UI | ✅ Implemented |
| Provider/model discovery implementation | ✅ Implemented |
| Automated tests | ✅ Passing in consolidated CI |
| Production Compose structure | ✅ Validated |
| Production API/Admin images | ✅ Built in CI |
| Real local/UI execution | ⏸️ Pending |
| Real provider/model validation | ⏸️ Pending |
| GHCR publish | ⏸️ Pending |
| Contabo deployment | ⏸️ Pending |
| Production HTTPS/DNS/browser validation | ⏸️ Pending |
| Rollback/recovery validation | ⏸️ Pending |

The latest consolidated CI validation reached **Build #556** with build, tests, research-script validation, production Compose validation, and API/Admin production image builds passing.

## Architecture

### Local development

```text
                 .NET Aspire
                     |
          +----------+----------+
          |          |          |
        API        Admin     PostgreSQL
          |          |
          +---- HTTP-API -----+
```

Aspire is the local orchestration boundary. The Admin application is Blazor WebAssembly and communicates with the API.

### Production target

```text
                         Internet
                            |
                         HTTPS
                            |
                         Nginx
                    +-------+-------+
                    |               |
                 Web/WASM         /api
                    |               |
                    |              API
                    |               |
                    +---------------+
                                    |
                               PostgreSQL
```

Production uses Docker Compose and published container images. Aspire is not the production orchestrator.

Nginx serves the Admin WebAssembly application and proxies `/api` to the API. The API and PostgreSQL are kept behind the Docker network rather than being directly exposed as public host services.

## Gateway capabilities

- OpenAI-compatible Gateway API
- Stable Gateway API keys
- Logical model aliases such as `auto`
- Dynamic provider and model discovery
- Provider × Model availability catalog
- Free-first routing with explicit policy controls
- Health-aware routing and automatic fallback
- Quota and rate-limit awareness
- Automatic retirement and recovery
- Streaming/SSE
- Administrative UI built with Blazor and MudBlazor
- PostgreSQL persistence
- OpenTelemetry and operational diagnostics
- Configuration-driven OpenAI-compatible providers
- Provider-specific discovery and metadata adapters
- Model identity resolution independent of provider availability

## Provider and model discovery

The discovery pipeline is implemented as a distinct catalog workflow:

```text
Provider Seed
     |
     v
Provider Registry
     |
     v
Discovery
     |
     v
Models / Offers
     |
     v
Metadata Parsing
     |
     v
Model Identity
     |
     v
Provider × Model Offer
     |
     v
Persistence
     |
     v
Reconciliation
     |
     v
Classification
     |
     v
Routing / AUTO
     |
     v
Execution
```

Automated tests cover the discovery, parsing, identity, offer, policy, routing, and execution components.

**Important:** automated tests do not constitute real upstream-provider validation. Real provider credentials, upstream responses, catalog reconciliation, and representative execution are intentionally deferred to the Providers / Models validation phase.

## Technology direction

- .NET 10 / ASP.NET Core
- C#
- Minimal APIs
- Vertical Slices
- PostgreSQL + EF Core
- Blazor WebAssembly + MudBlazor
- .NET Aspire for local orchestration
- HttpClientFactory and resilience pipelines
- OpenTelemetry
- No JavaScript
- PowerShell-oriented development workflow
- Docker Compose for production deployment

## Repository structure

```text
src/
  AiGateway.Api
  AiGateway.Admin
  AiGateway.Application
  AiGateway.Domain
  AiGateway.Infrastructure
  AiGateway.AppHost
  AiGateway.Tests

docs/
  architecture.md
  provider-model.md
  model-availability.md
  quota-policy.md
  security.md
  deployment/
    execution-checklist.md

tools/
```

## Documentation

### Architecture and behavior

- [Architecture](docs/architecture.md)
- [Routing](docs/routing.md)
- [Provider and Model Discovery](docs/provider-model.md)
- [Model Availability](docs/model-availability.md)
- [Quota and Policy](docs/quota-policy.md)
- [Security](docs/security.md)

### Deployment and validation

- [Deployment Execution Checklist](docs/deployment/execution-checklist.md)
- [Project Status](docs/project-status.md)

The deployment checklist is the operational source of truth for the current consolidation and the remaining validation work.

## Next stages

Real validation is deliberately divided into three groups and executed in this order.

### 1. Local environment / UI

**Goal:** prove that the complete local Aspire topology works at runtime.

For this phase, external Google/GitHub authentication is intentionally **not a prerequisite**. Local validation uses a development-only Admin authentication bypass for the configured administrator email. External OAuth remains a future validation phase.

Checklist:

- [ ] Start the application through Aspire
- [ ] Verify PostgreSQL startup and persistent storage
- [ ] Verify database migrations
- [ ] Verify API startup and `/health`
- [ ] Load the Admin WebAssembly UI
- [ ] Verify browser → API communication and CORS
- [x] Use development Admin authentication bypass for the configured administrator email
- [ ] Verify Google/GitHub OAuth — deferred to a future phase
- [ ] Verify Admin cookie/session lifecycle
- [ ] Verify inactive-user and authorization behavior
- [ ] Verify Admin management operations
- [ ] Verify catalog synchronization from the UI
- [ ] Verify deep links and browser refresh
- [ ] Restart the local topology
- [ ] Verify database persistence after restart

**Exit criteria:** the complete local topology starts successfully, the UI works, an authorized administrator can perform protected management operations, catalog synchronization works, and PostgreSQL data survives restart.

A failure in this group blocks the next group.

### Manual provider validation from VS Code

Real provider validation is **manual by design**. It must not be part of the normal CI build because it requires real credentials, network access, upstream availability, and may consume provider quota.

Run it from the repository workspace in VS Code, using the PowerShell terminal.

#### Before starting

#### Create and use .NET User Secrets

For local development, keep secrets outside the repository by using **ASP.NET Core User Secrets**. User Secrets are stored in the local user profile, not in the Git working tree.

From the VS Code integrated PowerShell terminal:

```powershell
# Go to the API project directory
cd .\src\AiGateway.Api

# Initialize User Secrets for this project
dotnet user-secrets init
```

The command adds a `UserSecretsId` to `src/AiGateway.Api/AiGateway.Api.csproj`. This value is an identifier only; it is not a secret.

Verify that the project has a User Secrets ID:

```powershell
dotnet user-secrets list
```

For the local credential-encryption master key, generate a random value and store it as a User Secret:

```powershell
$key = [Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Minimum 0 -Maximum 256 }))
dotnet user-secrets set "CredentialEncryption:MasterKey" $key
```

Verify that the setting exists:

```powershell
dotnet user-secrets list
```

**Do not copy the displayed secret into Git, documentation, screenshots, or chat.**

The API reads the master key from:

1. `AI_GATEWAY_CREDENTIAL_MASTER_KEY` environment variable, when supplied;
2. otherwise `CredentialEncryption:MasterKey` from configuration, which can come from User Secrets during local Development.

To remove the local master key:

```powershell
dotnet user-secrets remove "CredentialEncryption:MasterKey"
```

To clear all User Secrets for this API project:

```powershell
dotnet user-secrets clear
```

To see where User Secrets are stored:

```powershell
dotnet user-secrets --help
```

User Secrets are **development-only secret storage**. They are not an encryption vault and should not be used as the production secret-management mechanism.

##### Important: provider API keys

Do **not** create one User Secret per provider API key for normal gateway operation. Provider API keys are intended to be entered through the Admin UI and stored encrypted in PostgreSQL by the gateway.

User Secrets are appropriate for the **credential-encryption master key** and other local-development-only application secrets. Provider keys belong in the gateway credential store.

##### Google OAuth local development

When real Google OAuth is enabled for local validation, the application needs an OAuth 2.0 Web application client created in Google Cloud. The Google OAuth client credentials identify the **AI Gateway application**; they are not the credentials of the administrator who signs in.

The flow is:

~~~text
Google Cloud OAuth client
        |
        | Client ID + Client Secret
        v
.NET User Secrets
        |
        v
AiGateway.Api
        |
        | OAuth redirect
        v
Google
        |
        | callback
        v
AiGateway.Api
        |
        | Admin cookie
        v
Admin WebAssembly UI
~~~

#### 1. Create the Google OAuth client

During the future OAuth validation phase:

1. Open Google Cloud Console.
2. Select or create the Google Cloud project for the AI Gateway.
3. Configure the OAuth consent screen.
4. Create an **OAuth 2.0 Client ID**.
5. Choose **Web application** as the application type.
6. Add the local development redirect URI used by the API.

For the current local API topology, the expected callback is:

~~~text
http://localhost:5100/admin/auth/google/callback
~~~

Use the exact callback path configured by the application. OAuth redirect URIs must match the URI registered with Google.

Google will provide values similar to:

~~~text
Client ID:
123456789012-xxxxxxxxxxxxxxxx.apps.googleusercontent.com

Client Secret:
GOCSPX-xxxxxxxxxxxxxxxx
~~~

**Never commit either value to the repository.**

#### 2. Store the Google credentials in User Secrets

From the VS Code PowerShell terminal:

~~~powershell
cd .\src\AiGateway.Api

dotnet user-secrets set "Authentication:Google:ClientId" "<google-client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<google-client-secret>"
~~~

Verify that the settings exist:

~~~powershell
dotnet user-secrets list
~~~

You should see the setting names, but do not copy the secret values into Git, documentation, screenshots, or chat.

To remove them later:

~~~powershell
dotnet user-secrets remove "Authentication:Google:ClientId"
dotnet user-secrets remove "Authentication:Google:ClientSecret"
~~~

#### 3. Configure the authorized redirect URI in Google

The redirect URI configured in Google must exactly match the URI used by the API.

For local development:

~~~text
http://localhost:5100/admin/auth/google/callback
~~~

For production, do not reuse the localhost URI. Production OAuth configuration belongs to the production validation phase and must use the final HTTPS public origin.

#### 4. What happens during login

The administrator starts the Google login from the Admin application:

~~~text
Admin UI
   |
   v
GET /admin/auth/google
   |
   v
Google login/consent
   |
   v
GET /admin/auth/google/callback
   |
   +--> validate Google response
   +--> identify the user
   +--> authorize/create/update AdminUser
   +--> issue AiGateway.Admin cookie
   |
   v
Admin UI
~~~

The Google Client Secret remains server-side. It is **never sent to the browser** and the Admin WebAssembly application must not call Google directly with the client secret.

#### 5. Google account authorization

Having a valid Google OAuth client does not automatically make every Google account an AI Gateway administrator.

The application must still apply its own authorization rules after Google authentication. The authenticated Google identity is mapped to the gateway's `AdminUser` and authorization model.

During development, the existing development authentication bypass can be used instead of Google OAuth. Google OAuth is only required when explicitly validating the real external authentication flow.

#### 6. Common local OAuth failures

| Symptom | Likely cause |
|---|---|
| `redirect_uri_mismatch` | Google Console redirect URI does not exactly match the API callback URI |
| Client ID/secret configuration error | User Secret name/value is missing or incorrect |
| Google login succeeds but Admin access is denied | The Google identity is not authorized by the gateway |
| Callback cannot be reached | API is not running on the expected local port |
| OAuth works but browser is not authenticated | Cookie/authentication configuration needs investigation |

**Important:** creating the Google OAuth client and storing its credentials in User Secrets is configuration work. It does not prove that real Google OAuth works. Real Google login/callback/browser validation remains a separate external validation step.

##### Optional OAuth secrets

If you later enable real Google/GitHub OAuth locally, the OAuth client credentials can also be stored as User Secrets instead of `appsettings.Development.json`. For example:

```powershell
dotnet user-secrets set "Authentication:Google:ClientId" "<google-client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<google-client-secret>"

dotnet user-secrets set "Authentication:GitHub:ClientId" "<github-client-id>"
dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<github-client-secret>"
```

Use real OAuth credentials only during the OAuth validation phase; the current development authentication bypass does not require them.


1. Start the local application through Aspire.
2. Open the Admin WebAssembly UI.
3. Sign in using the development Admin authentication bypass.
4. Open the provider credentials management area.
5. Enter the API key for **one provider at a time**.
6. Never paste API keys into source files, `appsettings*.json`, `.env` files committed to Git, test fixtures, or chat messages.

The application stores provider credentials encrypted in PostgreSQL. The Admin API never returns the plaintext key.

#### Validation order

Validate one provider at a time and record the result before moving to the next provider:

1. **Credential** — save the key and verify the provider reports the credential as configured.
2. **Discovery** — run catalog synchronization and verify the provider/model discovery result.
3. **Models** — verify that discovered model IDs match the upstream provider.
4. **Offer** — verify pricing, allowance, capabilities, and availability classification.
5. **Health** — verify the provider can be reached and authenticated.
6. **Execution** — execute a minimal representative request against a known model.
7. **Quota** — verify that quota/rate-limit information is captured when the provider exposes it.
8. **AUTO** — verify that an eligible provider/model can participate in `auto` routing.
9. **Streaming/protocols** — test only the execution protocols the provider advertises.

Do not treat a successful API-key save as provider validation. A provider is validated only after the relevant discovery and execution checks succeed.

#### PowerShell workflow

Use the VS Code integrated terminal with PowerShell. The exact provider/model request should be kept deliberately small to avoid unnecessary token consumption.

Example local check:

```powershell
Invoke-RestMethod http://localhost:5100/health
```

After authenticating as Admin, use the Admin UI to synchronize the catalog and inspect provider/model state.

For real execution, use the gateway API key rather than sending the upstream provider key directly to the provider. This keeps the gateway responsible for credential storage, routing, health, quota observation, and fallback behavior.

If a provider fails validation, record the **first failing layer** (credential, discovery, parsing, classification, routing, or execution) and retry only that layer before changing unrelated components.


### 2. Providers / models

**Goal:** prove the discovery and execution pipeline against real upstream providers.

Checklist:

- [ ] Configure real provider credentials
- [ ] Validate provider registry entries
- [ ] Validate provider-specific discovery
- [ ] Validate OpenAI-compatible `/models` discovery
- [ ] Validate provider-specific response adapters
- [ ] Validate metadata parsing against real responses
- [ ] Validate model identity resolution
- [ ] Validate Provider × Model offer persistence
- [ ] Validate reconciliation: add/update/reactivate/unavailable
- [ ] Validate pricing, capability, and allowance classification
- [ ] Validate routing and `auto`
- [ ] Validate representative real provider execution
- [ ] Validate streaming where supported
- [ ] Validate each intended execution protocol

**Exit criteria:** real providers and models are discovered correctly, persisted catalog state matches upstream reality, unavailable providers/models are not falsely advertised, and representative execution succeeds.

A failure in this group blocks production validation.

### 3. CI/CD production

**Goal:** prove the complete production delivery path.

Checklist:

- [ ] Validate the intended GitHub Actions production path
- [ ] Publish API/Admin images to GHCR
- [ ] Use immutable Git SHA image tags
- [ ] Authenticate deployment to GHCR
- [ ] Deploy to Contabo
- [ ] Configure DNS and HTTPS
- [ ] Validate Nginx Web/API routing
- [ ] Validate production startup and health
- [ ] Validate PostgreSQL persistence
- [ ] Validate production authentication and browser behavior
- [ ] Record deployed version
- [ ] Validate health-gated deployment behavior
- [ ] Validate restart/persistence behavior
- [ ] Validate rollback to the last known-good version
- [ ] Validate backup/restore and recovery hardening

**Exit criteria:** CI produces the intended artifacts, deployment is reproducible, the expected version is running on Contabo, HTTPS/browser/API routing works, rollback is demonstrated, and persistence/recovery are understood.

## Validation rules

Real validation is intentionally not mixed into the consolidation work.

- Static inspection is not runtime validation.
- Passing automated tests is not real provider validation.
- Passing CI is not proof that Contabo is correctly deployed.
- Provider credentials are not committed to the repository.
- Production secrets and API keys are introduced only during the appropriate validation stage.
- Each validation failure is retried at the smallest relevant layer before moving forward.
- The last known-good production version must remain available before deployment changes are applied.

## Branch strategy

Current working branch:

`integration/free-hosting-architecture`

Source branches for this consolidation:

- `foundation/architecture`
- `deployment/free-hosting`

The consolidation is reviewed through **PR #13** into `foundation/architecture`.

PR #13 is intentionally a **review gate**. It should not be merged automatically as part of the validation workflow.

The next implementation/validation work should continue from the consolidated branch unless the branch strategy is explicitly changed.

## Guiding principle

The project follows a staged approach:

```text
Foundation
    ↓
Architecture Consolidation
    ↓
Structural Review
    ↓
Automated CI Validation
    ↓
1. Local Environment / UI
    ↓
2. Providers / Models
    ↓
3. CI/CD Production
    ↓
Operational Hardening
```

Each stage must provide evidence before the next stage begins.
