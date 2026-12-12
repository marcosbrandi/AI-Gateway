# AI Gateway

AI Gateway is a .NET-hosted, OpenAI-compatible AI gateway that gives clients one stable API while dynamically discovering, classifying, routing, and failing over across upstream AI providers.

## Core principle

> **Stable API for the client; dynamic AI infrastructure behind it.**

A client should not need to know which upstream provider or model is serving a request.

## Repository memory and branch handoff

The canonical global repository memory is [`main/README.md`](https://github.com/marcosbrandi/AI-Gateway/blob/main/README.md), with its detailed policies in [`main/docs/governance/`](https://github.com/marcosbrandi/AI-Gateway/tree/main/docs/governance). This branch owns its implementation status and technical plans. Before every task or continuation, read the live global memory, this branch's `AGENTS.md`, README and `docs/project-status.md`, then verify the live remote SHA and PR/base relationships. Update this branch's status and relevant plans as work changes; global branch/PR/decision changes require a separate reviewable PR to `main`. See [Documentation Sync Contract](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/DOCUMENTATION-SYNC.md).

## Current status

The repository has completed the **foundation + free-hosting architecture consolidation** on:

`integration/consolidated`

This branch is based on `integration/free-hosting-architecture` and preserves the cloud-platform evaluation research from `deployment/free-hosting`. The earlier source branches remain historical references; no source branch has been deleted. PR #13 remains an open review gate against `foundation/architecture` and has not been merged.

The verified `integration/consolidated` base for the current CI/CD work was `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`; **Build #1451** passed on that exact base ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46996895828)). Stage 2 security hardening is proposed separately in [PR #37](https://github.com/marcosbrandi/AI-Gateway/pull/37), whose exact head `c237d60ad17110913df119a79b58f75b79f8812a` passed Build #1614 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098804)), Documentation Governance #157 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098816)) and FreeLLM Semantic Diff Validation #17 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098885)). Stage 3 efficiency is proposed in [PR #39](https://github.com/marcosbrandi/AI-Gateway/pull/39), stacked on Stage 2 PR #37. Its reconciled code head `87816e48e8b39fdfe8ba7ca7b440dddf61d0b887` passed Build #1622 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013858)), Documentation Governance #164 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013842)) and FreeLLM Semantic Diff Validation #24 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967013852)). Earlier independent-branch checks are historical and do not replace these exact-head results. Each result applies only to its stated SHA. CI does not prove real provider credentials, external OAuth/browser behavior, GHCR publication, Contabo deployment, production HTTPS, PostgreSQL runtime persistence, backup/restore, or rollback. Those remain separate validation work.

### Current validation state

| Area | Status |
|---|---|
| Architecture consolidation | ✅ Complete |
| Local Aspire topology | ✅ Implemented |
| Admin UI | ✅ Implemented |
| Provider/model discovery implementation | ✅ Implemented |
| Automated tests | ✅ Build #1622 passed on reconciled PR #39 code head `87816e48e8b39fdfe8ba7ca7b440dddf61d0b887` |
| Production Compose structure | ✅ Validated |
| Production API/Admin images | ✅ Built in CI |
| Real local/UI execution | ✅ Complete (2026-10-07; development authentication bypass) |
| Deterministic provider/model catalog tests | ✅ Passing |
| Credentialed real provider/model validation | ⏸️ Pending |
| GHCR publish | ⏸️ Pending |
| Contabo deployment | ⏸️ Pending |
| Production HTTPS/DNS/browser validation | ⏸️ Pending |
| Rollback/recovery validation | ⏸️ Pending |

Build #1043 passed for implementation snapshot `562b897bdfb55e35b775cc9380ab319d638870fa` ([workflow run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/44092219830)). This includes trusted-proxy configuration and network isolation changes. CI success does not prove real upstream-provider behavior, external OAuth, or a production deployment.

## Product and identity architecture — approved target

The following is the approved product direction, **not a claim about the current implementation**. The current code remains an Admin-oriented foundation; public multi-user registration and user-owned provider credentials have not yet been implemented.

- The product remains free and publicly accessible for now. Ordinary users may register; there are no subscriptions, billing plans, per-user quotas, or commercial entitlements.
- The approved target configures the single master administrator through `AdminUser:Email`. Public registration must always create an ordinary active user, never an administrator. The configured master remains an administrator and cannot be demoted or deactivated through the UI; the master may promote ordinary users through the `IsAdmin` flag.

Example `appsettings.json`:

```json
{
  "AdminUser": {
    "Email": "master@example.com"
  }
}
```

This is the approved target configuration, not the current bootstrap implementation. The current external sign-in bootstrap uses `AI_GATEWAY_ADMIN_EMAIL` and creates the first `AdminUser` only while the `AdminUsers` table is empty. Do not interpret the table name as a configuration key or CSV list.
- External identities are linked by stable `(provider, subject)` identity, never by email alone. Admin sign-in requires a verified email from the identity provider.
- Each user owns their AI-Gateway API keys. Existing Gateway API keys are to be assigned to the master during migration without changing their IDs, hashes, prefixes, status, or timestamps. A Gateway API key authenticates its owner for inference; it never grants Admin UI privileges.
- Provider registration and homologation remain Admin-only. Ordinary users may register their own upstream provider credentials only for already homologated providers. One active credential is allowed per `(UserId, ProviderId)`; replacement rotates that user's credential.
- Existing global provider credentials are to be assigned to the master after their persisted inventory and provenance are checked. New credentials are user-owned and encrypted at rest.
- Registering a user's provider credential makes the corresponding provider models visible to that user immediately; it does not prove the credential is valid or guarantee successful execution. Readiness and execution remain separate operational states.
- Model catalog visibility, candidate generation, credential resolution, routing, execution, and audit/usage records must all carry the authenticated Gateway API key owner's user context. No user's credentials or model access may leak to another user.
- Provider homologation is distinct from operational enablement and AUTO candidacy. The planned review states are `NotReviewed`, `Approved`, and `Rejected`; seed entries begin as `NotReviewed`. Approval alone does not enable a provider.
- Provider/account quota observations must be scoped to the relevant upstream account or credential where appropriate. They are not user quotas and must not block users through invented per-user limits.

Until implementation and migration are complete, describe these points as target architecture only. Existing behavior described in the local-development instructions below is the current implementation baseline.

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

Nginx serves the Admin WebAssembly application and proxies `/api` to the API. Compose separates the proxy-facing network (Nginx + API) from an internal data network (API + PostgreSQL); PostgreSQL is not attached to the proxy-facing network. Forwarded headers are accepted only from the configured Nginx proxy IP (`PROXY_IP`), with the proxy subnet and address configurable through `.env`.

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

- .NET 11 / ASP.NET Core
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
  routing.md
  provider-model.md
  model-availability.md
  quota-policy.md
  security.md
  project-status.md
  deployment/
    execution-checklist.md
    aspire-contabo-plan.md
    ci-cd-efficiency-plan.md
  plans/
  research/

tools/
  seed/          # bootstrap provider catalog (providers.json + schema)
  research/      # models.dev / free-LLM capture and comparison scripts
```

## Local development tutorial

This section walks through running the stack locally and enabling Admin sign-in.

### Prerequisites

| Requirement | Version / notes |
|---|---|
| .NET SDK | `11.0.100` or later feature band (`global.json` uses `latestFeature`) |
| .NET Aspire | 17.0.0 packages; the AppHost bundles the CLI and remains started with `dotnet run` |
| Docker Desktop / Engine | Required — Aspire starts PostgreSQL in a container |
| A GitHub or Google account | Only needed for Admin sign-in |

Verify the toolchain before starting:

```powershell
dotnet --version
docker version
```

### 1. Start the stack

Aspire is the local orchestrator. From the repository root:

```powershell
dotnet run --project src\AiGateway.AppHost\AiGateway.AppHost.csproj
```

This starts three resources and prints the dashboard URL:

| Resource | URL | Purpose |
|---|---|---|
| API | `http://localhost:5100` | Gateway and Admin API |
| Admin | `http://localhost:5200` | Blazor WebAssembly admin UI |
| PostgreSQL | container-managed | Persistence |

Useful checks once running:

```powershell
# Liveness (process-only; independent of PostgreSQL)
Invoke-WebRequest http://localhost:5100/health/live -UseBasicParsing | Select-Object -ExpandProperty Content
# -> {"status":"ok"}

# Readiness (includes PostgreSQL connectivity)
Invoke-WebRequest http://localhost:5100/health/ready -UseBasicParsing | Select-Object -ExpandProperty Content
# -> {"status":"ready","dependencies":{"database":"ok"}}

# Backward-compatible /health alias also checks readiness

# Which sign-in providers are configured
Invoke-WebRequest http://localhost:5100/admin/auth/providers -UseBasicParsing |
    Select-Object -ExpandProperty Content
# -> {"providers":[{"id":"google","displayName":"Google","configured":false},
#                  {"id":"github","displayName":"GitHub","configured":false}]}
```

> **Note:** the API reserves port `5100`, but the API process itself listens on a
> dynamically assigned port behind the Aspire proxy. Always test through
> `localhost:5100` rather than the raw process port.

### 2. Sign in locally (development bypass)

Open the Admin UI:

```text
http://localhost:5200
```

The Admin home page **is** the sign-in page. While signed out it shows three buttons:

| Button | Shown when | Purpose |
|---|---|---|
| **Continue with development bypass** | `AiGateway:DevelopmentAuthEnabled` is `true` | Sign in locally with no OAuth (the local default) |
| **Continue with Google** | Always | Real OAuth sign-in (see step 3) |
| **Continue with GitHub** | Always | Real OAuth sign-in (see step 3) |

The Google/GitHub buttons are always visible; they only complete once their OAuth client
credentials are configured in step 3.

#### Development bypass (no OAuth required)

Click **Continue with development bypass**. It calls `GET /admin/auth/dev-login`, signs you in
as the Development Administrator, and returns you to the Admin UI. There is no local password.

The bypass is gated to the **Development** environment and returns `404` anywhere else. It signs
in the address configured in `AI_GATEWAY_ADMIN_BYPASS_EMAIL`
(`src/AiGateway.Api/appsettings.Development.json`), creating the `AdminUser` row on first use. If
that setting is empty, the endpoint answers `401`.

You can also drive it from the CLI, which is handy for API work:

```powershell
$jar = "$env:TEMP\ag-cookies.txt"
curl.exe -s -c $jar -o NUL "http://localhost:5100/admin/auth/dev-login"  # issues the ai-gateway-admin cookie
curl.exe -s -b $jar "http://localhost:5100/admin/auth/me"                # -> {"role":"Admin", ...}
```

#### Interactive API reference (Scalar)

In Development the API also publishes an OpenAPI document and an interactive Scalar UI:

| URL | Purpose |
|---|---|
| `http://localhost:5100/openapi/v1.json` | OpenAPI 3.1 document |
| `http://localhost:5100/scalar/v1` | Interactive Scalar UI |

The Admin cookie is scoped to the `localhost` **host**, not the port, so signing in once at
`http://localhost:5200` is enough for Scalar at `http://localhost:5100/scalar/v1` to send it too.
Scalar's **Test Request** buttons then call the Admin-protected `/internal/*` routes — for example
`POST /internal/providers` — using your session. Unauthenticated calls return `401`.

> The development bypass, OpenAPI, and Scalar are all gated to the **Development** environment.
> Outside Development they are absent and the endpoints return `404`.

**Admin authentication is external OAuth by design — there is no local password.** The bypass
exists only to keep local development off the OAuth path; Google/GitHub remain the real sign-in
mechanism described in step 3.

### 3. Configure Admin sign-in

Google/GitHub OAuth client credentials are stored as .NET **User Secrets** during local development, so they stay out of the repository. The administrator identity is managed separately by the API.
`UserSecretsId` is already configured on `AiGateway.Api`.

#### Google

Create an OAuth client in the Google Cloud console, then:

```powershell
dotnet user-secrets set --project src\AiGateway.Api\AiGateway.Api.csproj "Authentication:Google:ClientId" "<your-client-id>"
dotnet user-secrets set --project src\AiGateway.Api\AiGateway.Api.csproj "Authentication:Google:ClientSecret" "<your-client-secret>"
```

Register this authorized redirect URI:

```text
http://localhost:5100/admin/auth/external-callback/google
```

#### GitHub

Create an OAuth app at GitHub → Settings → Developer settings → OAuth Apps, then:

```powershell
dotnet user-secrets set --project src\AiGateway.Api\AiGateway.Api.csproj "Authentication:GitHub:ClientId" "<your-client-id>"
dotnet user-secrets set --project src\AiGateway.Api\AiGateway.Api.csproj "Authentication:GitHub:ClientSecret" "<your-client-secret>"
```

Set the callback URL to:

```text
http://localhost:5100/admin/auth/external-callback/github
```

GitHub is usually the faster path because it does not require a verified app.

### 4. Set the bootstrap administrator

The **first** successful external sign-in creates the administrator. Bootstrap requires
**both** conditions (`AdminAuthenticationService`):

1. `AI_GATEWAY_ADMIN_EMAIL` matches the signing-in account's email, and
2. the `AdminUsers` table is **empty** (first user wins).

The AppHost supplies this as a parameter with a development default of
`admin@example.com`. Override it with an environment variable in the same command:

```powershell
${env:Parameters__admin-email} = "you@example.com"
dotnet run --project src\AiGateway.AppHost\AiGateway.AppHost.csproj
```

> The `${env:...}` braces are **required** — the parameter key contains a hyphen.
> Set it to the **same address** you will sign in with. If any admin row already
> exists, bootstrap is refused.

### 5. Verify sign-in

1. Open `http://localhost:5200`
2. The Google/GitHub button now completes sign-in (the buttons are always visible; step 3 makes them functional)
3. Complete sign-in — you are redirected to `http://localhost:5200`
4. `GET /admin/auth/me` returns your profile; management endpoints become available

### Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| No "Continue with development bypass" button | `AiGateway:DevelopmentAuthEnabled` is not `true` | Set it in `src/AiGateway.Admin/wwwroot/appsettings.Development.json` (the local default is `true`) |
| Development bypass returns `401` | `AI_GATEWAY_ADMIN_BYPASS_EMAIL` is empty | Set it in `src/AiGateway.Api/appsettings.Development.json` |
| `/admin/auth/dev-login` returns `404` | Not running in the Development environment | Set `ASPNETCORE_ENVIRONMENT=Development` |
| Sign-in 404s | Callback URI mismatch | Must match `/admin/auth/external-callback/{provider}` exactly |
| Sign-in returns "Forbidden" | `AI_GATEWAY_ADMIN_EMAIL` mismatch, or `AdminUsers` not empty | Set the configured development administrator email correctly; use a separate disposable development database for a fresh bootstrap. Do not clear identity tables in a shared or persistent database. |
| Browser blocks `/admin/auth/me` (CORS) | Admin origin not allowed | Ensure `AiGateway__AdminOrigins` includes the Admin origin (`http://localhost:5200`) |
| `401` on `/admin/auth/me` while signed out | Expected | The Admin cookie answers `401` rather than redirecting to a non-existent login page |

### 6. Stop the stack

Stop the AppHost with `Ctrl+C`. Aspire shuts down the child resources, but verify nothing
is left behind:

```powershell
Get-Process -Name "AiGateway.Api","AiGateway.Admin","AiGateway.AppHost","dcp" -ErrorAction SilentlyContinue |
    Stop-Process -Force
```

Aspire spawns several detached `dcp` helper processes that can survive shutdown and hold
file locks in `bin/`, causing `MSB3021`/`MSB3027` on the next build.

### Running the API without Aspire

Useful for focused debugging. You must supply a connection string explicitly — Aspire
normally injects it:

```powershell
${env:ConnectionStrings__ai-gateway} = "Host=127.0.0.1;Port=5432;Database=ai-gateway;Username=postgres;Password=aigateway_dev_only_password"
${env:ASPNETCORE_URLS} = "http://127.0.0.1:5310"
dotnet run --project src\AiGateway.Api\AiGateway.Api.csproj
```

> The braces around `${env:...}` are **required** in PowerShell — the connection-string
> key contains a hyphen, which `$env:AiGateway-x` cannot parse.
>
> The database name is `ai-gateway` (hyphenated), matching Aspire's `AddDatabase("ai-gateway")`.

Run tests with:

```powershell
dotnet test src\AiGateway.Tests\AiGateway.Tests.csproj
```

## Documentation

### Architecture and behavior

- [Architecture](docs/architecture.md)
- [Routing](docs/routing.md)
- [Provider and Model Discovery](docs/provider-model.md)
- [Model Availability](docs/model-availability.md)
- [Quota and Policy](docs/quota-policy.md)
- [Security](docs/security.md)
- [Cloud Platform Evaluations](docs/research/cloud-platform-evaluations-2026-10-14.md)

### Deployment and validation

- [Deployment Execution Checklist](docs/deployment/execution-checklist.md)
- [CI/CD Efficiency Plan](docs/deployment/ci-cd-efficiency-plan.md)
- [Project Status](docs/project-status.md)

The deployment checklist is the operational source of truth for the current consolidation and the remaining validation work.

## Next stages

Real validation is deliberately divided into three groups and executed in this order.

### 1. Local environment / UI — complete

**Completed:** 2026-10-07, using the development-only Admin authentication bypass for the configured administrator email. Google/GitHub OAuth validation remains intentionally deferred.

The local Aspire topology, PostgreSQL persistence, migrations, API health, Admin WASM UI, browser/API flow, Admin session and authorization behavior, management operations, catalog synchronization, deep links, and restart persistence were reported validated. These checks do not validate external OAuth or production hosting.

A failure discovered during later work must be classified and retried at the smallest affected layer before proceeding.

### Manual provider validation from VS Code

Real provider validation is **manual by design**. It must not be part of the normal CI build because it requires real credentials, network access, upstream availability, and may consume provider quota.

Run it from the repository workspace in VS Code, using the PowerShell terminal.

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
http://localhost:5100/admin/auth/external-callback/google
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
http://localhost:5100/admin/auth/external-callback/google
~~~

For production, do not reuse the localhost URI. Production OAuth configuration belongs to the production validation phase and must use the final HTTPS public origin.

#### 4. What happens during login

The administrator starts the Google login from the Admin application:

~~~text
Admin UI
   |
   v
GET /admin/auth/login/google
   |
   v
Google login/consent
   |
   v
GET /admin/auth/external-callback/google
   |
   +--> validate the Google response (OAuth handler)
   +--> redirect to /admin/auth/callback/google
   |
   v
GET /admin/auth/callback/google
   |
   +--> identify the user
   +--> authorize/create/update AdminUser
   +--> issue the ai-gateway-admin cookie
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

#### Provider credentials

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
Invoke-RestMethod http://localhost:5100/health/ready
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

`integration/consolidated`

Historical source branches:

- `foundation/architecture`
- `deployment/free-hosting`
- `integration/free-hosting-architecture` (immediate parent)

The new branch preserves the prior integration baseline and adds the cloud-platform evaluation research. PR #13 still points from the predecessor branch to `foundation/architecture`; it remains an open review gate and has not been merged or closed. Do not merge, close, or delete branches without explicit authorization.

The next authorized implementation/validation work should continue from `integration/consolidated`.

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

## Global repository governance

The global repository memory and governance rules are maintained on `main`, separately from this implementation branch. Before starting work, consult the current versions of:

- [Global repository map](https://github.com/marcosbrandi/AI-Gateway/blob/main/README.md)
- [Current repository state](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/CURRENT-STATE.md)
- [Branch strategy and authority](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/BRANCH-STRATEGY.md)
- [Mandatory development preflight](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/DEVELOPMENT-RULES.md)
- [Global decision index](https://github.com/marcosbrandi/AI-Gateway/blob/main/docs/governance/DECISION-INDEX.md)

These links point to `main`; do not assume equivalent files in this branch are current.


## CI/CD implementation integration — 2026-12-12

Stage 2 PR #37 has been merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. Stage 3 PR #39 is retargeted to that implementation branch. Its reconciliation commit is `1272563a6b2d47192930326dfa5a3fcfac469591`; the tree is unchanged from the prior Stage 3 head and the new base is now an ancestor. The resulting PR comparison is ahead-only (24 commits ahead, zero behind) and the diff contains only Stage 3 files.

The retargeted PR #39 head passed Build #1628, Documentation Governance #170 and FreeLLM Semantic Diff Validation #31. See the [Stage 3 efficiency plan](docs/deployment/ci-cd-efficiency-plan.md) for exact evidence and remaining closeout. PR #39 remains open; no GHCR publication or deployment has occurred.
