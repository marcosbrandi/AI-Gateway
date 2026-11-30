# AiGateway.AppHost

The .NET Aspire orchestrator for local development. It is a thin composition root: it
declares resources, endpoints and environment, and contains no business logic.

## Resources

| Resource | Endpoint | Notes |
|---|---|---|
| `api` | `http://localhost:5100` | Gateway and Admin API; health-checked on `/health` |
| `admin` | `http://localhost:5200` | Blazor WebAssembly UI; waits for the API |
| `postgres` | container-managed | PostgreSQL hosting the `ai-gateway` database |

## Parameters

| Parameter | Default | Purpose |
|---|---|---|
| `postgres-password` | `aigateway_dev_only_password` | PostgreSQL password |
| `admin-email` | `admin@example.com` | Bootstrap administrator email |
| `credential-master-key` | `dev-only-master-key-not-for-production` | Credential-encryption key |

Override a parameter with an environment variable whose name contains a hyphen, e.g.:

```powershell
${env:Parameters__admin-email} = "you@example.com"
dotnet run --project src\AiGateway.AppHost\AiGateway.AppHost.csproj
```

## Environment wiring

Aspire starts projects with `--no-launch-profile`, so the AppHost explicitly propagates
`ASPNETCORE_ENVIRONMENT`/`DOTNET_ENVIRONMENT` to the API and Admin (otherwise a local run
silently becomes Production). It also sets `AiGateway__AdminOrigins`,
`AI_GATEWAY_ADMIN_EMAIL` and `AI_GATEWAY_CREDENTIAL_MASTER_KEY`, and pins the PostgreSQL
data volume (`aigateway-postgres-data`) so data survives across runs.

Google/GitHub OAuth client secrets are deliberately **not** defaulted here; supply them
through user secrets or the environment. See the root [README](../../README.md) for the
full local tutorial.
