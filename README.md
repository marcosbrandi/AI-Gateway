# AI Gateway

> **Current consolidated implementation snapshot — 2026-12-16:** this branch is `integration/consolidated`, HEAD `61f52e6c0c9991b60bc497ab3096e4f76509e665`. PR #72 merged the documentation-only Build path correction; README.md, AGENTS.md and docs/** now trigger the required Build workflow. PR #29 (catalog/multi-user/Playground), PR #30 (Auth-Gateway identity mapping/provisioning preparation), PR #52 (security high findings), and PR #64 (approval-gated registration/product decisions) are integrated. The default branch and canonical global memory are `master`, not `main`: [global README](https://github.com/marcosbrandi/AI-Gateway/blob/master/README.md) and [governance](https://github.com/marcosbrandi/AI-Gateway/tree/master/docs/governance). PR #48 is an optional open Draft targeting this branch. The detailed project status below is superseded by the current-state section in `docs/project-status.md`; historical material is retained for traceability.
>
AI Gateway is a .NET-hosted, OpenAI-compatible AI gateway that gives clients one stable API while dynamically discovering, classifying, routing, and failing over across upstream AI providers.

## Core principle

> **Stable API for the client; dynamic AI infrastructure behind it.**

A client should not need to know which upstream provider or model is serving a request.

## Repository memory and branch handoff

The canonical global repository memory is [`master/README.md`](https://github.com/marcosbrandi/AI-Gateway/blob/master/README.md); global rules are in [`master/docs/governance/`](https://github.com/marcosbrandi/AI-Gateway/tree/master/docs/governance). This branch (`feature/auth-gateway-integration`, PR #30) carries the catalog/Playground baseline merged into `integration/consolidated` via PR #29, the PR #52 security fixes, and the Auth-Gateway consumer integration. PR #30 targets `integration/consolidated` and remains open and Draft; its history was synchronized by explicit two-parent merge, never rebased. Before every continuation, verify this branch's exact SHA and all relevant live PR relationships, then read this branch's `AGENTS.md`, README, project status and plans. See the [Documentation Sync Contract](https://github.com/marcosbrandi/AI-Gateway/blob/master/docs/governance/DOCUMENTATION-SYNC.md).

## Current status

This is the Auth-Gateway consumer integration branch:

`feature/auth-gateway-integration`

PR #29 was merged into `integration/consolidated` (`ad9b3cd2`) and PR #52's security fixes followed (`7f602e20`). PR #30 was retargeted from the PR #29 branch to `integration/consolidated` and synchronized with `7f602e20` by an explicit two-parent merge (first parent: PR #30 head `c0114b7f`; second parent: consolidated `7f602e20`), resolving only documentation conflicts in this README and `docs/project-status.md`. PR #30 remains open and Draft and has not been merged.

The branch contains the reconciled multi-user/catalog/Playground baseline plus Auth-Gateway identity mapping, provisioning and security preparation. Reusable BFF browser/session integration and end-to-end validation remain pending.

### Current validation state

| Area | Status |
|---|---|
| Public models.dev provider/model catalog | Implemented; separate from runtime configuration |
| Multi-user identity, user-owned Gateway keys and provider credentials | Implemented in code |
| Shared user-scoped eligibility for Playground and external inference | Implemented in code |
| Multi-turn Playground chat | Implemented; full conversation history forwarded; browser SSE streaming now implemented; multimodal content and tool calls remain deferred |
| Catalog bootstrap, synchronization and initialization hardening | Implemented in code |
| Home Dashboard and detail popups | Implemented in code |
| Playground response handling | Upstream SSE is proxied directly to the browser response stream; the Admin client consumes deltas incrementally without buffering the full response |
| Dedicated real-provider validation | Deferred |
| Production migration, GHCR publication and deployment | Not performed |

| Auth-Gateway identity mapping and provisioning preparation (PR #30) | Implemented in code on this branch; OIDC/BFF callback not connected |
| Security audit high findings (SSRF guard, rate limiting, DEV/AppHost fail-closed) | Merged into `integration/consolidated` via PR #52 (`7f602e20`); numeric limits and registration policy remain owner decisions, defaults are proposals |
| Merge of PR #30 into `integration/consolidated`, production migration and deployment | Not performed |

PR #29 was merged into `integration/consolidated` on 2026-12-12 (merge commit `ad9b3cd2`), and the security-audit high-findings fixes were merged via PR #52 (merge commit `7f602e20`, current consolidated head). PR #30 has been retargeted to `integration/consolidated` and synchronized with that head by an explicit two-parent merge preserving both histories; it remains open and Draft. Exact-head `build` and `documentation-contract` validation of the synchronized head is recorded in the PR; earlier runs validate only their own SHAs.

The Playground response path copies upstream content directly to `HttpResponse.Body`. Browser Playground requests set `stream=true`; the account-scoped endpoint proxies the upstream `text/event-stream` response and the Blazor client applies OpenAI Chat Completions delta content incrementally. Cancellation remains tied to the browser request token. Multimodal content and tool calls remain deferred.

PR #15 and PR #16 remain open and Draft with their original source branch relationships unchanged. Real upstream authentication and credentials, production migrations, GHCR publication, deployment, HTTPS, backup/restore and rollback remain deferred.

## Approved M3 mapping contract

The approved source-mapping decision is preserved in [Models.dev mapping contract v1](docs/plans/models-dev-mapping-contract-v1.md). The Application parser is the single runtime implementation; the earlier Infrastructure parser prototype was retired during reconciliation to avoid duplicate implementations. The synthetic nested-shape fixture is retained and exercised by the Application parser tests.

## Parser contract conformance follow-up

The application models.dev parser has been aligned with the approved M3 mapping contract on this branch. The correction preserves provider `doc`, source-reference provider-model `cost`, complete independent-model `weights`, fractional non-negative limits, strict modality/cost/reasoning-option validation and bounded unknown-field path diagnostics. `reasoning_options` is validation-only; cost remains reference metadata and never affects operational offers, internal economics, free/paid classification, quota or routing. Deterministic positive/negative tests were added. Parser correction code SHA is `7e0a6d1fd35d7370b8d886d67edf35f0702973cb`; later documentation-only commits advanced the branch. The parser implementation was included in the PR #15 selected-ref validation of `1c9864a8555d97b2a3554209488b93a0e1a94b25`; [run #46628659671](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46628659671) passed the full validation, including the complete gzip seed and test suite. This evidence applies to the PR #15 source SHA, not by itself to the combined integration commit.

## Product, identity and inference architecture

The product remains free and publicly accessible for now. Ordinary users may register; there are no subscriptions, billing plans, per-user quotas or commercial entitlements.

- Configure the master administrator through `AdminUser:Email`, falling back to `AI_GATEWAY_ADMIN_EMAIL`. A verified external identity matching that email receives Admin privileges. Other verified external identities create ordinary users.
- External identities are linked by stable `(provider, subject)` values, never by matching email alone.
- The browser session cookie and Gateway API keys are separate authentication domains.
- Each user owns their Gateway API keys. The full key is shown only once; only a hash is stored. A Gateway API key identifies its owner for inference and never grants Admin privileges.
- Each user owns their upstream provider credentials. They are encrypted at rest and stored by `(UserId, ProviderId)`.
- Provider enablement is per user. The global `Provider.Enabled` flag remains an Admin-controlled platform gate; a provider is operational for a user only when that gate is enabled, the user enabled it, and the user has an active credential.
- The public models.dev catalog remains global and informational. It does not depend on API keys or operational enablement.
- Playground and external inference use the same user-scoped eligibility service. The browser session identifies the Playground user; the validated Gateway API key identifies the external caller. Direct model IDs, AUTO routing and fallback cannot bypass eligibility.
- Upstream quota observations are scoped to the user-owned provider credential; provider-wide infrastructure health remains shared. The Gateway does not impose per-user quotas or billing.
- The home Dashboard separates public catalog totals from the current user's operational providers/models and invalid provider keys. Each metric has a detail popup.
- Saving an upstream key sets its state to Unknown. Observed successful upstream responses mark it Valid; HTTP 401 marks it Invalid; HTTP 403 is not automatically treated as an invalid key. No dedicated live validation occurs on save.
- Provider homologation and Admin user-promotion UI are not part of the current implementation.

The authoritative implementation sequence, migration behavior, API contracts, work-package status and acceptance criteria are in [Multi-user Provider Access and Dashboard](docs/plans/multi-user-provider-access.md).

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

Aspire is the mandatory local orchestration boundary. Docker is mandatory for the API, Admin frontend and PostgreSQL workloads. **Current individual-mode topology:** the AppHost now builds API and Admin from their Dockerfiles and runs both as containers alongside PostgreSQL. Runtime validation is being added through a Docker-backed AppHost smoke test; do not treat image-build CI alone as proof of container networking, readiness or persistence. See [Development Environment — Aspire + Docker](docs/development-environment.md).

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

### 4. Configure the master administrator

Public external sign-in creates an ordinary user unless the verified email matches the configured master email. The master can be created even after ordinary users already exist; the AdminUsers table does not need to be empty.

Configuration precedence:

1. `AdminUser:Email`
2. `AI_GATEWAY_ADMIN_EMAIL` (used by the local AppHost parameter)

The AppHost supplies `AI_GATEWAY_ADMIN_EMAIL` as a parameter with a development default of `admin@example.com`. Override it with an environment variable in the same command:

```powershell
${env:Parameters__admin-email} = "you@example.com"
dotnet run --project src\AiGateway.AppHost\AiGateway.AppHost.csproj
```

> The `${env:...}` braces are **required** — the parameter key contains a hyphen.
> Set it to the same verified address you will use for the master sign-in. Other users may sign in with their own verified Google/GitHub accounts and receive ordinary-user access.

Existing pre-multi-user Admin accounts retain Admin status during migration. External identities are never linked solely by email; the stable provider/subject pair must match. If the configured master email is already associated with a different external subject, the login fails closed rather than creating or linking a duplicate account.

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
| Master sign-in returns "Forbidden" | Verified email does not match the configured master email, or that email is already linked to a different external subject | Confirm AdminUser:Email / AI_GATEWAY_ADMIN_EMAIL and use the same external identity that owns the configured master account. Do not clear identity tables in a shared or persistent database. |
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
- [Multi-user Provider Access and Dashboard Plan](docs/plans/multi-user-provider-access.md)
- [Cloud Platform Evaluations](docs/research/cloud-platform-evaluations-2026-10-14.md)

### Deployment and validation

- [Deployment Execution Checklist](docs/deployment/execution-checklist.md)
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

## Branch strategy and handoff

The canonical global branch map, PR inventory and governance rules are maintained on
[`main/README.md`](https://github.com/marcosbrandi/AI-Gateway/blob/main/README.md) and
[`main/docs/governance/`](https://github.com/marcosbrandi/AI-Gateway/tree/main/docs/governance).
This README is branch-specific and must not be used as a substitute for live GitHub
metadata.

`feature/auth-gateway-integration`

Upstream integration baseline:

- `integration/consolidated` at `7f602e20` (PR #29 merged as `ad9b3cd2`; PR #52 security fixes merged as `7f602e20`)

PR #30 targets `integration/consolidated` directly and remains open and Draft. The synchronization merge preserves PR #30's prior history as first parent and the consolidated head as second parent; no history was rebased. Continue Auth-Gateway consumer work here unless the repository owner explicitly selects another workstream. Do not merge, close, rebase, retarget or delete branches without explicit authorization.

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


## Consolidation validation boundary

The PR #15 + PR #16 integration code was validated on exact code SHA `abee87f245b9e561d8179f9c881ee5c1d62f2d33` by [selected-ref run #46990997388](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990997388) and [Build #46990982562](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46990982562). Documentation follow-up HEAD `0a273ff34d34dbe6302503897941e91afda79f33` passed [Build #46991788600](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46991788600). These runs validate the source reconciliation branch only, not the new two-parent integration commit. The new two-parent code commit `9df7060ff1a7c0cec4d6ed2599b7384918334a9c` passed exact-SHA [Build #1452](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46998335719) and [Documentation Governance #50](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46998335745). Build #1452 completed restore/build, all 337 tests, research-script checks, production Compose validation and both production image builds. The PostgreSQL integration service ran PostgreSQL 18.7, aligned with production Compose.

## Auth-Gateway consumer integration

The `feature/auth-gateway-integration` branch prepares AI-Gateway to use the central [Auth-Gateway](https://github.com/marcosbrandi/Auth-Gateway) identity service. The integration preserves AI-Gateway's local `AdminUser.Id` and local authorization model while mapping the validated central identity by exact `(iss, sub)`. Email is profile data and is never an account-linking key.

The consumer uses Auth-Gateway's reusable BFF libraries for browser authentication and server-side token custody. AI-Gateway remains responsible for local account activation, Admin privileges, user-owned data, Gateway API keys, upstream AI-provider credentials, quotas and model routing.

- [Auth-Gateway integration plan](docs/plans/auth-gateway-integration.md)
- [Current integration status](docs/project-status.md)
- [Security invariants](docs/security.md)

This work is kept in the separate feature branch `feature/auth-gateway-integration`, based on PR #29 through an explicit merge commit. It does not replace the existing Google/GitHub login until the BFF contract, browser topology and end-to-end validation are ready. No pull request merge, production migration or deployment has been performed.

## Exact-head validation closeout — 2026-12-09

The current stack-sync head `d824f44db4dd31f8674b864878b4760592f2a2b3` passed [Build #1550](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308303892):

- Restore and build succeeded with 0 warnings / 0 errors.
- 412 automated tests passed, with 0 failed and 0 skipped.
- Research-script validation, production Compose validation and FreeLLM semantic diff tests passed.
- Both the API production image and Admin web production image built successfully.

This is exact-SHA Build evidence for the stack-sync head, which contains PR #29's regression-test checkpoint. No Documentation Governance result is claimed for SHA `d824f44db4dd31f8674b864878b4760592f2a2b3`. The current docs/merge-only stack-sync head is `b5d38091658bc4e79d00a3481c302bd566d1edc0`; Build #1555 is running on that exact head.

PR #30 remains open and Draft, stacked on PR #29. No PR merge, production migration, GHCR publication or deployment was performed.

## PR #29 inherited exact-head validation — 2026-12-09

PR #29's checkpoint `b231a4c438ef02361bba00cad0835753e12e3d9b` passed both [Build #1549](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308195036) and [Documentation Governance #108](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48308194947). Build #1549 reported 385 passed tests, 0 failed, 0 skipped, 0 warnings and 0 errors; research scripts, production Compose, FreeLLM semantic diff and both production image builds passed. This evidence applies to that exact PR #29 checkpoint, not to subsequent documentation commits or this PR #30 branch head.

## Final exact-head validation — 2026-12-09

The current PR #30 stack-sync head `ea8f4ecaeb601d8d2b447c05eadd44dc5a093984` passed [Build #1559](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48311943892).

- Build succeeded with 0 warnings and 0 errors.
- 412 tests passed; 0 failed and 0 skipped.
- FreeLLM semantic diff tests passed.
- Research-script validation, production Compose validation, API production image and Admin web production image all passed.

The earlier PR #30 checkpoint `d824f44db4dd31f8674b864878b4760592f2a2b3` also passed Build #1550. No Documentation Governance result is claimed for PR #30.

PR #30 remains open and Draft, stacked on PR #29. No PR merge, production migration, GHCR publication or deployment was performed.


## CI/CD implementation integration — 2026-12-12

Stage 2 PR #37 has been merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. Stage 3 PR #39 is retargeted to that implementation branch. Its reconciliation commit is `1272563a6b2d47192930326dfa5a3fcfac469591`; the tree is unchanged from the prior Stage 3 head and the new base is now an ancestor. The resulting PR comparison is ahead-only (24 commits ahead, zero behind) and the diff contains only Stage 3 files.

The retargeted PR #39 head passed Build #1628, Documentation Governance #170 and FreeLLM Semantic Diff Validation #31. See the [Stage 3 efficiency plan](docs/deployment/ci-cd-efficiency-plan.md) for exact evidence and remaining closeout. PR #39 remains open; no GHCR publication or deployment has occurred.


## Current handoff — 2026-12-12

The current PR #29 implementation head is `b4bc9328e5bf2ed33d86f5df0a2ca6401a413f77`.
The individual DEV AppHost now declares API, Admin and PostgreSQL as Docker containers:
API host port 5100 → container 8080; Admin host port 5200 → Nginx port 80; PostgreSQL
retains the pinned 18.7 image and persistent named volume. The API has an Aspire
readiness probe; Admin waits for API readiness. Nginx proxies same-origin `/api/`
requests and root-level `/admin/auth/` callback paths. AppHost shares the API User
Secrets ID and forwards local OAuth settings only in Development.

Exact-head CI passed [Build #49011659645](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659645):
0 warnings/errors, 388 tests passed, research scripts, production Compose and both
production images. [Documentation Governance #49011659655](https://github.com/marcosbrandi/AI-Gateway/actions/runs/49011659655)
also passed. This does not prove the Aspire AppHost has been run; container inventory,
DNS, health-aware startup, browser routing/sign-in and database persistence still
require a Docker-backed runtime smoke test. Integrated shared-PostgreSQL composition
and containerized migration workflows remain pending.

Superseded later on 2026-12-12: PR #29 merged into `integration/consolidated` (`ad9b3cd2`), PR #52 security fixes merged (`7f602e20`), and PR #30 was retargeted to `integration/consolidated` and synchronized; it remains open and Draft. No GHCR publication, production migration or deployment was performed.
