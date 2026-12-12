# GitHub Workflow MCP — Implementation Plan

**Status:** Implemented on the feature branch; CI and remote-host activation pending.  
**Owning branch:** `feature/github-workflow-mcp-2026-12-12`  
**Base:** `integration/consolidated`

## Problem

The connected ChatGPT GitHub app exposes repository reads, PR operations and workflow reruns, but does not expose the GitHub Actions `workflow_dispatch` operation. The GitHub connection's ChatGPT permission setting cannot add an operation that the connector does not implement.

## Decision

Provide a small, standalone .NET 11 MCP server using the official C# MCP SDK over Streamable HTTP. The service is independent of the AI-Gateway inference API and Admin UI.

It authenticates to GitHub through a dedicated GitHub App installation token. The MCP endpoint has a separate bearer token for its caller. No personal access token is used.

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
- MCP requests require a separate bearer token of at least 32 characters, compared in constant time.
- Target refs are limited to approved implementation/review prefixes or a full 40-character SHA.
- Dispatch is limited to the manual validation workflow; no arbitrary workflow, inputs, repository or ref selection.
- Reruns are restricted to Build, Documentation Governance, FreeLLM Semantic Diff Validation and Validate selected models.dev.
- FreeLLM Discovery Scan (which updates its baseline) and Publish Production Images (GHCR) are excluded.
- Health endpoint exposes only a generic status; MCP endpoint requires authentication.
- TLS termination and protected secret storage are hosting responsibilities.

## Files

- `tools/github-workflow-mcp/`: .NET 11 MCP host, GitHub App token provider, GitHub Actions client, MCP tools, Dockerfile and setup guide.
- `tools/github-workflow-mcp.Tests/`: deterministic target-ref validation tests.
- `Directory.Packages.props`: centrally pins `ModelContextProtocol.AspNetCore` 2.4.1.
- `.github/workflows/build.yml`: builds/tests the independent MCP project and includes its paths in CI.
- `docs/project-status.md`: records implementation and activation gates.

## Validation and activation gates

1. Build and test the MCP host and its tests in GitHub Actions for the exact PR head SHA.
2. Review App permission scope and source security.
3. Owner creates the dedicated GitHub App, installs it only on AI-Gateway and stores the private key in the hosting secret store.
4. Host the container behind HTTPS, configure the MCP bearer token and exact allowed host.
5. Register the remote MCP endpoint in a ChatGPT client/workspace that supports custom MCP apps.
6. Perform a controlled validation of a non-production implementation ref; inspect the run and verify the exact checked-out SHA.
7. Only then use it for routine PR validation.

No App was created, no private key/token was generated, no service was hosted, and no GHCR publication, deployment or migration was performed as part of this code change.
