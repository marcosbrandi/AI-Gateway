# AiGateway.Api

The ASP.NET Core host for both the public Gateway API and the Admin API. Startup
(`Program.cs`) wires persistence, authentication, discovery, routing and execution,
then maps the endpoint groups. Feature registration lives in extension classes so
`Program.cs` stays small.

## Endpoints

### Public data plane (`PublicApiEndpoints`)

OpenAI-compatible routes under `/v1`, authenticated with a Gateway API key sent as
`Authorization: Bearer <key>`:

| Method | Path | Notes |
|---|---|---|
| `GET` | `/v1/models` | Lists models available in the catalog |
| `POST` | `/v1/chat/completions` | OpenAI Chat Completions |
| `POST` | `/v1/responses` | OpenAI Responses API |

`GET /health` (anonymous) is the liveness probe. `GET /` returns a JSON route listing.

### Admin management (`ManagementApiEndpoints`)

Routes under `/internal`, protected by the `Admin` policy (the `ai-gateway-admin`
cookie). Includes provider read/create (`GET`/`POST /internal/providers`), provider
credentials (`GET /internal/providers/credentials`, `PUT`/`DELETE
/internal/providers/{providerId}/credential`), catalog and offer synchronization,
model/offer/readiness/health/quota reads, routing eligibility, and internal AUTO
execution (`/internal/routing/execute`, `/internal/routing/responses`).

### Admin authentication (`AdminAuthenticationEndpoints`)

| Method | Path | Notes |
|---|---|---|
| `GET` | `/admin/auth/dev-login` | Development-only bypass; `404` outside Development |
| `GET` | `/admin/auth/providers` | Which OAuth providers are configured |
| `GET` | `/admin/auth/login/{provider}` | Starts the external OAuth challenge |
| `GET` | `/admin/auth/callback/{provider}` | Internal callback: validates the external ticket and issues the Admin cookie |
| `GET` | `/admin/auth/me` | Current Admin profile (Admin policy) |
| `POST` | `/admin/auth/logout` | Clears the Admin cookie (Admin policy) |

Google and GitHub OAuth schemes are registered **only** when their client id and
secret are configured, so an unconfigured run fails closed instead of failing options
validation. The external OAuth middleware callback is
`/admin/auth/external-callback/{provider}` (for example,
`http://localhost:5100/admin/auth/external-callback/google` for local Google OAuth).
After the middleware processes the provider response, the application redirects to the
internal `/admin/auth/callback/{provider}` endpoint, which validates the external ticket
and issues the Admin cookie. Register the **external** callback URI with Google/GitHub,
not the internal application callback.

Unauthenticated Admin requests answer `401` (and `403` when authenticated but not
authorized) rather than redirecting to a non-existent login page (`AdminCookieEvents`).

## Development-only tooling

When `ASPNETCORE_ENVIRONMENT=Development`, the API additionally publishes the OpenAPI
document at `/openapi/v1.json` and the interactive Scalar UI at `/scalar/v1`, and
enables the development bypass. Outside Development these are absent.

## Configuration highlights

| Setting | Purpose |
|---|---|
| `ConnectionStrings:ai-gateway` | PostgreSQL connection (injected by Aspire locally) |
| `AI_GATEWAY_CREDENTIAL_MASTER_KEY` | Credential-encryption master key (env var wins) |
| `CredentialEncryption:MasterKey` | Fallback master-key configuration key |
| `AiGateway:AdminOrigins` | Comma-separated Admin browser origins allowed by CORS |
| `AiGateway:AdminOrigin` | Single-origin fallback (used by docker-compose) |
| `AI_GATEWAY_ADMIN_EMAIL` | Bootstrap administrator email |
| `AI_GATEWAY_ADMIN_BYPASS_EMAIL` | Email the development bypass signs in as |
| `Authentication:Google:*` / `Authentication:GitHub:*` | OAuth client id/secret |

`UserSecretsId` is configured, so OAuth and master-key values can be kept in user
secrets during local development. Provider API keys are **not** configured here; they
are stored encrypted in PostgreSQL through the Admin API.

See the root [README](../../README.md) for the local development tutorial.
