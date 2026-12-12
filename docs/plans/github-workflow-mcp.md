# GitHub Workflow MCP — Implementation Plan

**Status:** Implementation in progress on the feature branch; exact-HEAD CI and remote-host activation pending.  
**Owning branch:** `feature/github-workflow-mcp-2026-12-12`  
**Base:** `integration/consolidated`

## Problem

The connected ChatGPT GitHub app exposes repository reads, PR operations and workflow reruns, but does not expose the GitHub Actions `workflow_dispatch` operation. The GitHub connection's ChatGPT permission setting cannot add an operation that the connector does not implement.

An immediate ChatGPT-compatible alternative is now available: the repository-owner can post `/validate-models-dev <40-character-commit-sha>` as a top-level comment on any open PR. The existing workflow on `main` accepts that command and validates the exact SHA. See [PR-comment dispatch instructions](../governance/WORKFLOW-DISPATCH.md). This route requires no separate MCP hosting or OAuth provider.

## Decision

Provide a small, standalone .NET 11 MCP server using the official C# MCP SDK over Streamable HTTP. The service is independent of the AI-Gateway inference API and Admin UI.

It authenticates ChatGPT users through OAuth 2.1 access tokens issued by an external authorization server (Auth0 is the documented setup). The service validates issuer, audience, lifetime and the `workflow:manage` permission. GitHub API calls use a separate dedicated GitHub App installation token. No personal access token is used.

### Available operations

- `validate_branch(targetRef)`: dispatch the existing default-branch `validate-selected-models-dev.yml` workflow with the selected branch or exact 40-character commit SHA as its `ref` input.
- `list_validation_runs(targetRef, limit)`: locate recent manual validation runs by their run title.
- `get_workflow_run(runId)`: inspect one run.
- `rerun_workflow(runId)`: rerun a completed unsuccessful run only when its workflow path is on a fixed safe allowlist.

The manual validation workflow already exists on `main`, accepts a `ref` input, checks out that requested ref and runs restore, build, the complete test suite, research-script validation, Compose validation, and local API/Admin image builds. It does not publish GHCR images or deploy.

### GitHub workflow_dispatch constraint

GitHub only receives `workflow_dispatch` for a workflow file present on the default branch. The service therefore dispatches the existing `validate-selected-models-dev.yml` from `main` and passes the requested implementation ref as its workflow input. The Actions run itself is a manual run on `main`, not a PR check attached to the target commit. The workflow's run title and logs identify the selected ref and exact checked-out SHA.

### Security boundaries

- Fixed repository: `marcosbrandi/AI-Gateway`; caller cannot choose owner or repository.
- GitHub App installation must be restricted to this repository.
- Required App permissions: Actions read/write and Metadata read-only.
- No Contents write, Packages write, Administration, Secrets, Deployments or Checks write.
- MCP requests require an OAuth 2.1 JWT whose issuer, audience and lifetime are validated and whose `scope` or `permissions` claim contains `workflow:manage`.
- The service publishes OAuth protected-resource metadata and a `WWW-Authenticate` challenge so ChatGPT can discover the authorization server.
- ChatGPT performs Authorization Code + PKCE; the service does not implement an authorization server or store user passwords.
- Target refs are limited to approved implementation/review prefixes or a full 40-character SHA.
- Dispatch is limited to the manual validation workflow; the only input is a target ref validated against approved branch prefixes or a full commit SHA. Callers cannot choose a workflow, repository or arbitrary inputs.
- Reruns are restricted to Build, Documentation Governance, FreeLLM Semantic Diff Validation and Validate selected models.dev.
- FreeLLM Discovery Scan (which updates its baseline) and Publish Production Images (GHCR) are excluded.
- Health endpoint exposes only a generic status; MCP endpoint requires authentication.
- TLS termination and protected secret storage are hosting responsibilities.

## Files

- `tools/github-workflow-mcp/`: .NET 11 MCP host, GitHub App token provider, GitHub Actions client, MCP tools, Dockerfile and setup guide.
- `tools/github-workflow-mcp.Tests/`: deterministic target-ref validation tests.
- `AiGateway.sln`: includes the standalone MCP host and its test project so the standard solution Build/Test jobs validate both.
- `Directory.Packages.props`: centrally pins `ModelContextProtocol.AspNetCore` 2.4.1 and `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.0.
- `.github/workflows/build.yml`: builds/tests the independent MCP project and includes its paths in CI.
- `docs/project-status.md`: records implementation and activation gates.

## ChatGPT plan availability and immediate fallback

OpenAI's current Help Center limits custom MCP server connections to ChatGPT Business and Enterprise/Edu on ChatGPT web. A Free account cannot connect this hosted MCP service directly. For the current Free account, use the already available repository-owner PR-comment command instead: add `/validate-models-dev <40-character-commit-sha>` as a top-level comment to an open PR. The workflow is defined on `main`, accepts only owner-authored comments on open PRs, checks out the exact SHA and runs the safe validation suite. This requires no new service, Auth0 tenant or GitHub App. See [Workflow Dispatch](../governance/WORKFLOW-DISPATCH.md).

The standalone MCP server remains an optional route for a future eligible Business or Enterprise/Edu workspace; it is not required to overcome the current GitHub connector's missing `workflow_dispatch` operation for this Free account.

## Validation and activation gates

1. Build and test the MCP host and its tests in GitHub Actions for the exact PR head SHA.
2. Review GitHub App permission scope, OAuth issuer/audience validation and source security.
3. Owner creates/configures the Auth0 tenant, API, CIMD client and the sole authorized operator. The OAuth provider must issue RS256 JWT access tokens with the exact resource audience and `workflow:manage` permission.
4. Owner creates the dedicated GitHub App, installs it only on AI-Gateway and stores the private key in the hosting secret store.
5. Host the container behind HTTPS and configure the Auth0 issuer, API audience/resource URI, GitHub App credentials and exact allowed host.
6. Register the remote MCP endpoint in ChatGPT using OAuth.
7. Perform a controlled validation of a non-production implementation ref; inspect the run and verify the exact checked-out SHA.
8. Only then use it for routine PR validation.

No GitHub App, Auth0 tenant/API/client, private key, hosted service or GHCR publication/deployment/migration was created/performed as part of this code change.
