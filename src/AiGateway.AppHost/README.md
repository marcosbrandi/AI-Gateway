# AiGateway.AppHost

The .NET Aspire orchestrator for local development. It is a thin composition root: it
declares resources, endpoints and environment, and contains no business logic.

## Resources

| Resource | Execution | Host endpoint | Internal endpoint / notes |
|---|---|---|---|
| `api` | Dockerfile container | `http://localhost:5100` | Container port 8080; readiness at `/health/ready` |
| `admin` | Dockerfile container | `http://localhost:5200` | Nginx on port 80; proxies `/api/` and OAuth callback paths to the API |
| `postgres` | Aspire-managed Docker container | Not published | PostgreSQL database `ai-gateway`; persistent volume `aigateway-postgres-data` |

The AppHost itself runs as developer tooling. API, Admin and PostgreSQL workloads run in
Docker. The API and Admin host ports are published for local browser/API access; the
API-to-PostgreSQL and Admin-to-API traffic remains on the Aspire container network.

## Parameters

| Parameter | Default | Purpose |
|---|---|---|
| `postgres-password` | `aigateway_dev_only_password` | PostgreSQL password |
| `admin-email` | `admin@example.com` | Bootstrap and Development-bypass administrator email |
| `credential-master-key` | `dev-only-master-key-not-for-production` | Credential-encryption key |

Override a parameter with an environment variable whose name contains a hyphen, e.g.:

```powershell
${env:Parameters__admin-email} = "you@example.com"
dotnet run --project src\AiGateway.AppHost\AiGateway.AppHost.csproj
```

## Environment and routing

The API container receives the AppHost environment, database connection reference,
Admin origin/CORS settings, bootstrap email and credential-encryption key. The
Development bypass email is aligned with the configured bootstrap Admin email.

AppHost shares the API project's `aigateway-api-dev` User Secrets ID. OAuth client IDs
and secrets configured through the existing API User Secrets workflow are forwarded
only during Development; client secrets are represented as secret parameters rather
than committed configuration or Docker build arguments. The PostgreSQL password and
credential-encryption master key are also secret parameters.

The Admin container serves the published Blazor WebAssembly files through Nginx. Its
browser API base is same-origin `/api/`; Nginx removes that prefix before proxying to
the API container. OAuth middleware callback paths under `/admin/auth/` are also routed
to the API because the provider redirects the browser to those root-level paths.

The Development bypass button is enabled only when the AppHost runs in Development.
The production Docker image defaults it to disabled. Google/GitHub OAuth client secrets
are deliberately **not** defaulted here; supply them through user secrets or the
environment. See the root [README](../../README.md) for the full local tutorial.
