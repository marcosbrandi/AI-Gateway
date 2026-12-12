# AI-Gateway GitHub Workflow MCP

A standalone .NET 11 MCP server that lets ChatGPT dispatch and monitor a narrowly allowlisted set of GitHub Actions validations in `marcosbrandi/AI-Gateway`.

It is independent of the AI-Gateway inference API and Admin UI.

## MCP tools

| Tool | Purpose |
|---|---|
| `validate_branch(targetRef)` | Dispatches the default-branch `validate-selected-models-dev.yml` workflow, passing an approved branch or exact commit SHA as its `ref` input. |
| `list_validation_runs(targetRef, limit)` | Finds recent manual validation runs whose title contains the requested ref. |
| `get_workflow_run(runId)` | Reads status, conclusion, GitHub workflow ref/SHA and run URL. |
| `rerun_workflow(runId)` | Reruns only completed unsuccessful runs from an explicit safe workflow allowlist. |

The rerun allowlist is limited to Build, Documentation Governance, FreeLLM Semantic Diff Validation and Validate selected models.dev. **FreeLLM Discovery Scan and Publish Production Images are excluded.**

GitHub requires the dispatched workflow file to exist on the default branch. The service therefore dispatches `validate-selected-models-dev.yml` from `main` and passes the requested implementation ref as an input. The resulting Actions run is a manual run on `main`, not a PR check attached to the target commit. The workflow records the exact checked-out SHA in its logs; verify that SHA before treating the run as validation evidence.

## Authentication model

ChatGPT custom MCP servers use OAuth 2.1 for authenticated tools. This service is an OAuth resource server; it does not implement its own authorization server. It validates JWT access tokens issued by an OAuth 2.1 / OIDC provider. The documented setup below uses Auth0 and Client ID Metadata Documents (CIMD).

The GitHub App is a separate machine identity used only for GitHub API calls. The ChatGPT user's OAuth token is never forwarded to GitHub.

### Auth0 setup

1. Create an Auth0 tenant.
2. Create an API:
   - Identifier: the exact public MCP endpoint URL, including `/mcp`, e.g. `https://mcp.example.com/mcp`.
   - Signing algorithm: RS256.
   - Enable RBAC and add the API permission `workflow:manage`.
   - Enable adding permissions to access tokens if using the Auth0 `permissions` claim.
3. Create a role such as `Workflow Operator`, assign only the `workflow:manage` permission, and assign that role only to the user who should be allowed to operate this MCP server.
4. Enable Client ID Metadata Document (CIMD) registration in Auth0.
5. After creating the custom MCP connection in ChatGPT, copy the ChatGPT CIMD URL shown for that connection. Import that URL as a third-party application in Auth0.
6. Grant that CIMD application access to this API and only the `workflow:manage` permission. Do not grant unrelated APIs or scopes.

Auth0 must issue an RS256 JWT access token whose issuer matches the configured authority, whose audience matches the configured resource URI, and whose `scope` or `permissions` claim includes `workflow:manage`.

### Service configuration

Configure these environment variables in the hosting platform:

| Variable | Description |
|---|---|
| `GitHubApp__AppId` | GitHub App numeric ID |
| `GitHubApp__InstallationId` | Installation ID for `marcosbrandi/AI-Gateway` |
| `GitHubApp__PrivateKeyPem` | GitHub App private key PEM; literal `\\n` sequences are converted to newlines |
| `GitHubApp__Owner` | `marcosbrandi` |
| `GitHubApp__Repository` | `AI-Gateway` |
| `McpAuth__Authority` | Exact Auth0 issuer URL, normally ending in `/`, e.g. `https://tenant.us.auth0.com/` |
| `McpAuth__Audience` | Auth0 API identifier; must equal `McpAuth__ResourceUri` |
| `McpAuth__ResourceUri` | Canonical public MCP endpoint URL, including `/mcp` |
| `McpAuth__RequiredScope` | `workflow:manage` |
| `AllowedHosts` | Exact public hostname(s), separated by semicolons |

The service publishes RFC 9728 protected-resource metadata at `/.well-known/oauth-protected-resource/mcp` (derived from the configured resource URI) and returns a `WWW-Authenticate` challenge pointing to that exact URL. Auth0 provides the authorization-server discovery document and performs the user login, consent, PKCE and token issuance.

### GitHub App setup

Create a GitHub App dedicated to this service and install it on **only** `marcosbrandi/AI-Gateway`.

Required repository permissions:

- **Actions: Read and write** — dispatch, inspect and rerun workflows.
- **Metadata: Read-only** — mandatory repository metadata access.

Do not grant Contents write, Packages write, Administration, Secrets, Deployments, Checks write, or other permissions. No webhook subscription is needed.

Keep the App private key in the hosting platform's protected secret store. Never commit it or expose it to a browser.

## Hosting

Build and run the container from the repository root:

```powershell
docker build -f tools/github-workflow-mcp/Dockerfile -t ai-gateway-workflow-mcp:local .
docker run --rm -p 8080:8080 `
  -e GitHubApp__AppId=... `
  -e GitHubApp__InstallationId=... `
  -e GitHubApp__PrivateKeyPem="-----BEGIN RSA PRIVATE KEY-----\\n...\\n-----END RSA PRIVATE KEY-----" `
  -e McpAuth__Authority=https://tenant.us.auth0.com/ `
  -e McpAuth__Audience=https://mcp.example.com/mcp `
  -e McpAuth__ResourceUri=https://mcp.example.com/mcp `
  -e McpAuth__RequiredScope=workflow:manage `
  -e AllowedHosts=mcp.example.com `
  ai-gateway-workflow-mcp:local
```

Terminate TLS at a trusted HTTPS reverse proxy. Do not expose the MCP endpoint over plain public HTTP. The `/healthz` and `/.well-known/oauth-protected-resource/mcp` metadata endpoints are public; `/mcp` requires a valid RS256 OAuth access token with the configured issuer, audience and `workflow:manage` permission.

## Connect ChatGPT

Use ChatGPT on the web and add a custom MCP server/plugin:

1. Open **Plugins** and choose **Add custom MCP server**.
2. Set the public endpoint to `https://mcp.example.com/mcp`.
3. Select **OAuth** authentication.
4. Complete the Auth0 login and consent flow.
5. Install the plugin and review its discovered tools.

Availability and workspace policies are controlled by ChatGPT. The ChatGPT client performs OAuth 2.1 Authorization Code + PKCE; this service validates the resulting access token.

**Plan limitation:** OpenAI's current Help Center states that custom MCP server connections are available to ChatGPT Business and Enterprise/Edu customers on the web, not Free accounts. If you are using a Free account, this hosted MCP service cannot be connected directly to that account today. The repository already has a no-hosting alternative: use the connected GitHub app to add this exact top-level comment to an open PR:

```text
/validate-models-dev <40-character-commit-sha>
```

Only the repository owner can trigger it; the workflow checks out the exact SHA and runs the full safe validation. See [Workflow Dispatch](../../docs/governance/WORKFLOW-DISPATCH.md). The comment is visible in the PR conversation.

**ChatGPT availability note:** Current ChatGPT documentation limits custom MCP server connections to eligible Business and Enterprise/Edu workspaces on ChatGPT web; mobile clients cannot create these connections. If custom MCP access is unavailable, use the repository-owner PR-comment dispatch documented in [`docs/governance/WORKFLOW-DISPATCH.md`](../../docs/governance/WORKFLOW-DISPATCH.md), which works through the existing connected GitHub app.

## Operational limits

- The service is fixed to one repository; callers cannot choose an owner or repository.
- Dispatch accepts only approved implementation/review branch prefixes (`integration/`, `feature/`, `fix/`, `security/`, `ci/`, `foundation/`, `deployment/`, `governance/`, `research/`) or a full 40-character commit SHA.
- Dispatch invokes only the default-branch `validate-selected-models-dev.yml` workflow.
- No GHCR publication, deployment, migration, baseline update, arbitrary workflow input or repository mutation tool is exposed.
- Rerun accepts only completed unsuccessful runs from the explicit safe workflow-path allowlist.
- Dispatch acceptance is not workflow success. Always inspect the run and verify its checked-out SHA.
