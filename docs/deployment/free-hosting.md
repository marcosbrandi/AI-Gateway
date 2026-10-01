# Free Hosting

## Target architecture

The initial free-hosting deployment is split into three services:

| Component | Platform | Role |
|---|---|---|
| AI Gateway API | Koyeb Free | ASP.NET Core API and runtime |
| Blazor UI | Render Static Site | Browser UI when the UI is published as static WebAssembly |
| PostgreSQL | Supabase Free | Persistent application data |

GitHub remains the source of truth and GitHub Actions remains the CI gate.

Koyeb's current Free Instance provides one free web service per organization with 512 MB RAM, 0.1 vCPU and 2 GB SSD. It can scale to zero after one hour without traffic. This is suitable for the gateway's initial hobby/development deployment, not for a production SLA.

## API deployment

The repository contains a root `Dockerfile` designed for Koyeb's Dockerfile deployment.

Recommended Koyeb configuration:

- Service type: Web
- Builder: Dockerfile
- Dockerfile: `/Dockerfile`
- Exposed port: `8080`
- Protocol: HTTP
- Health check path: `/health`
- Minimum scale: the platform's Free Instance defaults
- Maximum scale: `1`
- Region: Frankfurt or Washington, D.C.

Required environment variables:

```text
ConnectionStrings__ai-gateway=<Supabase PostgreSQL connection string>
AI_GATEWAY_API_KEY=<initial gateway API key>
```

Do not commit either value.

The Supabase connection string should be taken from the project's **Connect** dialog. For an IPv4-only runtime, use Supabase's shared session pooler rather than assuming the direct database endpoint is reachable.

The gateway stores only a hash of `AI_GATEWAY_API_KEY`. The plaintext key must remain in the deployment secret/environment configuration.

## UI deployment

The repository currently contains a small static project site under `site/`. `render.yaml` makes that site deployable as a Render Static Site.

The planned administrative UI is Blazor. Before replacing the site with the Blazor UI, the UI project should be implemented as Blazor WebAssembly if the goal is to keep the frontend on a static free tier.

The UI must never contain:

- PostgreSQL credentials
- provider API keys
- the gateway's bootstrap API key

The browser should call the public gateway API using an authentication mechanism designed for the UI. The current gateway API key is intended for API clients and should not be embedded into a public static bundle.

## Database

Supabase PostgreSQL is the persistence layer. The API applies EF Core migrations during startup through `DatabaseInitializationHostedService`.

No application state should be written to the container filesystem. The Koyeb filesystem is treated as ephemeral.

## CI/CD

The deployment branch adds a Docker build to CI. A future production workflow can publish the image to GHCR, but that is intentionally not required for the initial Koyeb deployment because Koyeb can build directly from the repository's Dockerfile.

Render can automatically redeploy the static site from the linked branch. The Blueprint is configured to deploy only after GitHub checks pass.

## Deployment order

1. Create the Supabase PostgreSQL project and obtain the connection string.
2. Create the Koyeb Web Service from the GitHub repository using the Dockerfile.
3. Configure the database connection and initial gateway API key as Koyeb environment variables/secrets.
4. Verify `/health`.
5. Verify `/v1/models` and `/v1/chat/completions` using the gateway API key.
6. Create the Render Static Site from `render.yaml`.
7. When the Blazor UI is implemented, replace the temporary `site/` content with the generated static UI output and configure its API base URL.

## Important free-tier constraints

- Koyeb Free is a single small instance and can scale to zero.
- Render Static Sites are CDN-backed and do not require a running server.
- Supabase connection mode must match the network characteristics of the hosting environment.
- Provider credentials remain a separate concern and continue to follow the project's consolidated credential-validation plan.
