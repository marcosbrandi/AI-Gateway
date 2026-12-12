# AI-Gateway GitHub Workflow MCP

A small, independent .NET 11 MCP server that lets an authenticated ChatGPT/MCP client request safe GitHub Actions validation and inspect or rerun approved workflow runs.

It is intentionally separate from the AI-Gateway inference API and Admin UI.

## Exposed MCP tools

| Tool | Purpose |
|---|---|
| `validate_branch(targetRef)` | Dispatches the default-branch workflow `validate-selected-models-dev.yml`, passing the requested branch or exact commit SHA as its `ref` input. That workflow checks out the selected ref and runs restore, build, the complete test suite, research-script validation, Compose validation, and local API/Admin image builds. |
| `list_validation_runs(targetRef, limit)` | Finds recent manual validation runs whose title contains the requested ref. |
| `get_workflow_run(runId)` | Reads the status, conclusion, branch, head SHA and URL for a run. |
| `rerun_workflow(runId)` | Reruns a completed run only if its workflow path is on the safe allowlist. |

The rerun allowlist is limited to Build, Documentation Governance, FreeLLM Semantic Diff Validation and Validate selected models.dev. **FreeLLM Discovery Scan and Publish Production Images are explicitly excluded.**

The dispatch uses `ref=main` because GitHub requires a `workflow_dispatch` workflow file on the default branch. The workflow's own `inputs.ref` selects the implementation branch or exact commit to validate. The resulting Actions run is a manual run on the default branch, and its `run-name` records the selected target ref; it is not a PR check attached to the target commit. The workflow itself records the exact checked-out SHA in its logs.

## GitHub App setup

Create a GitHub App dedicated to this service and install it on **only** `marcosbrandi/AI-Gateway`.

Required repository permissions:

- **Actions: Read and write** — dispatch and rerun workflows.
- **Metadata: Read-only** — required repository metadata access.

Do not grant Contents write, Packages write, Administration, Secrets, Deployments, Checks write, or other permissions. The service does not need a webhook subscription.

Create a private key for the App and record:

- App ID
- Installation ID for the single-repository installation
- Private key PEM

Configure these environment variables in the hosting platform:

| Variable | Description |
|---|---|
| `GitHubApp__AppId` | GitHub App numeric ID |
| `GitHubApp__InstallationId` | Installation ID for `marcosbrandi/AI-Gateway` |
| `GitHubApp__PrivateKeyPem` | App private key PEM; literal `\\n` sequences are converted to newlines |
| `McpAuth__BearerToken` | Random, private bearer token of at least 32 characters |
| `GitHubApp__Owner` | `marcosbrandi` |
| `GitHubApp__Repository` | `AI-Gateway` |
| `AllowedHosts` | Exact public hostname(s), separated by semicolons |

Generate an MCP bearer token on Windows PowerShell:

```powershell
$bytes = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48)
[Convert]::ToBase64String($bytes)
```

Keep the GitHub App private key and MCP bearer token in the host's protected secret store. Never commit them, place them in appsettings, or expose them to a browser.

## Hosting

Build and run the container from the repository root:

```powershell
docker build -f tools/github-workflow-mcp/Dockerfile -t ai-gateway-workflow-mcp:local .
docker run --rm -p 8080:8080 \
  -e GitHubApp__AppId=... \
  -e GitHubApp__InstallationId=... \
  -e GitHubApp__PrivateKeyPem="-----BEGIN RSA PRIVATE KEY-----\\n...\\n-----END RSA PRIVATE KEY-----" \
  -e McpAuth__BearerToken=... \
  -e AllowedHosts=localhost \
  ai-gateway-workflow-mcp:local
```

Terminate TLS at a trusted HTTPS reverse proxy and keep the container on a private network. Do not expose an unauthenticated MCP endpoint to the public internet. The `/healthz` endpoint returns only a generic health status; all MCP traffic at `/mcp` requires the configured bearer token.

## ChatGPT connection

After the service is hosted at a stable HTTPS URL, add it as a remote MCP app in a ChatGPT client that supports custom MCP apps. Configure the MCP endpoint URL as `https://YOUR_HOST/mcp` and supply the bearer token using the host's supported authorization configuration. Availability and the exact UI steps depend on the ChatGPT account/workspace and client.

## Operational limits

- The service is fixed to one repository; callers cannot choose an owner or repository.
- Dispatch accepts only approved implementation/review branch prefixes (`integration/`, `feature/`, `fix/`, `security/`, `ci/`, `foundation/`, `deployment/`, `governance/`, `research/`) or a full 40-character commit SHA.
- Dispatch invokes only the default-branch `validate-selected-models-dev.yml` workflow. This is the safe, full build/test/Compose/image-build path already available on `main`.
- No GHCR publication, deployment, migration, baseline update, arbitrary workflow input or repository mutation tool is exposed.
- Rerun accepts only completed runs from the explicit safe workflow-path allowlist.
- Dispatch acceptance is not workflow success. Always inspect the run and verify its checked-out SHA before treating validation as evidence.
