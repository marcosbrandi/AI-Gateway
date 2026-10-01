# Free Hosting

## Target architecture

The initial free-hosting deployment is split into three services:

| Component | Platform | Role |
|---|---|---|
| AI Gateway API | Azure Container Apps Consumption | Aspire-native ASP.NET Core container runtime |
| Blazor UI | Render Static Site | Browser UI when the UI is published as static WebAssembly |
| PostgreSQL | Supabase Free | Persistent application data |

GitHub remains the source of truth and GitHub Actions remains the CI gate.

Azure Container Apps is the primary deployment target because .NET Aspire has first-class publish/deploy support for it. The Consumption plan currently includes a monthly free grant of 180,000 vCPU-seconds, 360,000 GiB-seconds and 2 million HTTP requests per subscription. Usage beyond those grants is billed, so Azure budget controls should be configured before production use.

Koyeb remains a valid zero-cost alternative for hobby deployments. Its Free Instance provides 512 MB RAM, 0.1 vCPU and 2 GB SSD, with scale-to-zero after one hour, but Aspire does not have a native Koyeb deployment target.

## Aspire deployment

The repository should use a .NET Aspire AppHost as the deployment model.

Development:

```text
Aspire AppHost
   |
   +-- AI Gateway API
   +-- PostgreSQL container (local development)
   +-- Aspire Dashboard
```

Cloud:

```text
Aspire AppHost
   |
   +-- Azure Container Apps
   |      |
   |      +-- AI Gateway API
   |
   +-- external Supabase PostgreSQL
```

Aspire can publish target-specific artifacts and deploy directly to supported targets. For Docker/Podman environments it can also generate Docker Compose artifacts.

## API deployment

The intended Azure Container Apps configuration is:

- Workload: Consumption
- Container port: `8080`
- Health check path: `/health`
- Minimum replicas: `0` when cost minimization is the priority
- Maximum replicas: `1` for the initial deployment

Required secret/configuration values:

```text
ConnectionStrings__ai-gateway=<Supabase PostgreSQL connection string>
AI_GATEWAY_API_KEY=<initial gateway API key>
```

Do not commit either value.

The gateway stores only a hash of `AI_GATEWAY_API_KEY`. The plaintext key must remain in Azure configuration/secrets.

The Supabase connection string should be taken from the project's **Connect** dialog. For an IPv4-only runtime, use Supabase's appropriate pooler/connection option rather than assuming the direct database endpoint is reachable.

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

No application state should be written to the container filesystem.

## CI/CD

The Aspire AppHost will become the source of deployment topology. GitHub Actions should validate:

1. restore/build/test;
2. the Aspire AppHost;
3. the generated deployment artifacts;
4. the container image when a Docker target is used.

A future workflow can run `aspire deploy` against Azure using GitHub-provided Azure credentials. Secrets must remain in GitHub/Azure secret stores.

## Deployment order

1. Create the Supabase PostgreSQL project and obtain the connection string.
2. Add the .NET Aspire AppHost and model the API.
3. Validate the AppHost locally with the Aspire Dashboard.
4. Publish the Azure Container Apps artifacts.
5. Configure Azure secrets/environment variables.
6. Deploy and verify `/health`.
7. Verify `/v1/models` and `/v1/chat/completions` using the gateway API key.
8. Create the Render Static Site from `render.yaml`.
9. When the Blazor UI is implemented, publish its WebAssembly output to Render and configure its API base URL.

## Alternatives

### Koyeb Free

Useful when the absolute requirement is a permanently free, very simple container host. The trade-off is that deployment is external to Aspire's native target model.

### Docker Compose on a free/Always Free VM

Useful when maximum control and predictable infrastructure matter more than managed hosting. Oracle Cloud Always Free currently includes Ampere A1 compute equivalent to 2 OCPUs and 12 GB memory, subject to regional capacity. Aspire can generate Docker Compose artifacts that can run on a VM with Docker or Podman.

This is the most infrastructure-heavy option and should remain an alternative rather than the default.

### Render

Render is a straightforward alternative for the API and remains our static-site target for the UI. Its Free web services spin down after 15 minutes of inactivity and can take about a minute to start again, so it is less attractive for an API intended to feel continuously available.

## Important free-tier constraints

- Azure Container Apps free usage is a monthly grant, not an unlimited Always Free VM.
- Configure Azure budgets/alerts before deploying.
- Render Static Sites are free and CDN-backed.
- Supabase remains the persistent database.
- Provider credentials remain a separate concern and continue to follow the project's consolidated credential-validation plan.
