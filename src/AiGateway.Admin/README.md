# AiGateway.Admin

Blazor WebAssembly administration UI built with MudBlazor. It is a browser client only:
it never calls upstream providers directly and never receives provider credentials in
plaintext.

## Pages and services

- `Pages/Catalog.razor` (routes `/` and `/catalog`) — the signed-out sign-in panel plus the
  operational catalog view: provider credential status and provider discovery/offer synchronization.
  This page is also the default landing page.
- `Pages/ExternalCatalog.razor` (route `/external-catalog`) — external source status, active
  snapshot counts, last attempt/success, durable run history, run details and on-demand enqueue.
- `Services/AdminSession.cs` — calls `admin/auth/me`, `admin/auth/providers` and
  `admin/auth/logout`. It treats `302`/`401` from `/admin/auth/me` as "not signed in".
- `Services/AiGatewayAdminClient.cs` / `IAiGatewayAdminClient.cs` — typed client for the
  management endpoints (provider credentials, provider discovery, offers, and external catalog status/history/enqueue).
- `Services/CookieHandler.cs` — sends browser credentials (the `ai-gateway-admin` cookie)
  with API calls.

## Sign-in

While signed out the UI shows:

- **Continue with development bypass** — visible when `AiGateway:DevelopmentAuthEnabled`
  is `true` (the local default). Calls `GET /admin/auth/dev-login`.
- **Continue with Google** / **Continue with GitHub** — always visible. Each button starts
  the corresponding API OAuth challenge; it works only when that provider's client id and
  client secret are configured on the API. An unconfigured provider returns `404`.

The sign-in panel falls back whenever a management call returns `401`. The external catalog
page links back to the sign-in page when opened without an authenticated session.

## Configuration (`wwwroot/appsettings*.json`)

| Setting | Purpose |
|---|---|
| `AiGateway:ApiBaseUrl` | API base address (`http://localhost:5100/` locally, `/api/` in production) |
| `AiGateway:DevelopmentAuthEnabled` | Show the development-bypass button (Development only) |

In production the Admin is served as static files by Nginx, which also proxies `/api` to
the API. See the root [README](../../README.md) for the local sign-in walkthrough.
