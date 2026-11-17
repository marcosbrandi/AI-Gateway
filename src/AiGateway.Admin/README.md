# AiGateway.Admin

Blazor WebAssembly administration UI built with MudBlazor. It is a browser client only:
it never calls upstream providers directly and never receives provider credentials in
plaintext.

## Pages and services

- `Pages/Catalog.razor` (routes `/` and `/catalog`) — the signed-out sign-in panel plus the
  catalog view: provider credential status, catalog/offer synchronization and the provider
  list. This page is also the default landing page.
- `Services/AdminSession.cs` — calls `admin/auth/me`, `admin/auth/providers` and
  `admin/auth/logout`. It treats `302`/`401` from `/admin/auth/me` as "not signed in".
- `Services/AiGatewayAdminClient.cs` / `IAiGatewayAdminClient.cs` — typed client for the
  management endpoints (catalog and offer synchronization, provider credentials).
- `Services/CookieHandler.cs` — sends browser credentials (the `ai-gateway-admin` cookie)
  with API calls.

## Sign-in

While signed out the UI shows:

- **Continue with development bypass** — visible when `AiGateway:DevelopmentAuthEnabled`
  is `true` (the local default). Calls `GET /admin/auth/dev-login`.
- **Continue with Google** / **Continue with GitHub** — always visible; they complete only
  once the matching OAuth client is configured on the API.

The UI renders only the OAuth buttons the API reports as configured, so a button never
`404`s on click, and it falls back to the sign-in panel whenever a management call returns
`401`.

## Configuration (`wwwroot/appsettings*.json`)

| Setting | Purpose |
|---|---|
| `AiGateway:ApiBaseUrl` | API base address (`http://localhost:5100/` locally, `/api/` in production) |
| `AiGateway:DevelopmentAuthEnabled` | Show the development-bypass button (Development only) |

In production the Admin is served as static files by Nginx, which also proxies `/api` to
the API. See the root [README](../../README.md) for the local sign-in walkthrough.
