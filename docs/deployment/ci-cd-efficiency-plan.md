# CI/CD Efficiency Plan

**Owning implementation branch:** `integration/consolidated`  
**Execution branch:** `ci/efficiency-2026-12-11`  
**Verified base SHA:** `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`  
**Related security-hardening proposal:** [PR #37](https://github.com/marcosbrandi/AI-Gateway/pull/37), independently based on the same implementation SHA.  
**Safety boundary:** no merge, GHCR publication, database migration, Contabo deployment or production-secret use is authorized by this stage.

## Objective

Reduce unnecessary CI work and bound execution time without weakening application, documentation, research-script, Compose or image-build validation.

This is a focused Stage 3 change. The security hardening and dependency-update proposals remain separate review items; this plan does not change their PR relationships. Action SHA references currently mirror the exact versions proposed in PR #37 so validation can run while both reviews remain open; the identical pins converge when either change is merged.

## Changes

### 1. Trigger scope and path filters

- Application Build runs on implementation branches (`foundation/**`, `integration/**`, and push validation for `deployment/**`).
- Pull requests targeting global-memory `main` do not run the application Build because `main` is not the implementation branch and does not contain `AiGateway.sln`. Global governance validation remains separate.
- Build is limited to application source, solution/project/build configuration, research scripts, Docker/Compose assets and the Build workflow itself. Documentation-only edits do not consume a full application Build.
- FreeLLM semantic-diff validation is limited to implementation-branch pushes/PRs and its own relevant scripts/workflow. Its existing path filters are retained.
- Documentation Governance remains independent and continues to run for all pull requests targeting `integration/consolidated`; it is not path-filtered because it also enforces documentation closeout when code changes.

### 2. Concurrency and cancellation

| Workflow | Policy | Reason |
|---|---|---|
| Build | Cancel older run for the same PR/branch | A newer commit supersedes an older application validation |
| Documentation Governance | Cancel older run for the same PR/branch | Only the latest branch documentation state needs validation |
| FreeLLM Semantic Diff Validation | Cancel older run for the same PR/branch | The latest script state supersedes earlier checks |
| FreeLLM Discovery Scan | Serialize; do not cancel an active scan | The scan compares and may commit a shared baseline |
| GitHub Pages | Keep existing cancellation | A newer site deployment supersedes an older one |
| GHCR image publication | Serialize; do not cancel an active publication | Avoid interrupting an explicitly started publish operation |

### 3. Explicit timeouts

| Workflow job | Timeout |
|---|---:|
| Build | 30 minutes |
| Documentation Governance | 10 minutes |
| FreeLLM Semantic Diff Validation | 10 minutes |
| FreeLLM Discovery Scan | 20 minutes |
| GitHub Pages | 10 minutes |
| Manual GHCR publication | 30 minutes |

Timeouts fail a hung job rather than leaving runners occupied indefinitely. They do not silently retry or suppress failures.

### 4. NuGet cache

- Cache `~/.nuget/packages` using a full-SHA-pinned `actions/cache` release.
- Cache key includes project files, shared `.props`/`.targets` and `global.json`; the OS is part of the key.
- A broad OS-specific restore key allows safe reuse of previously downloaded package versions while normal `dotnet restore` remains authoritative.
- The repository has no `packages.lock.json` files. The setup-dotnet lock-file-dependent cache mode is therefore not enabled.
- No Docker layer cache is added in this stage: the current workflow uses direct `docker build`, and introducing Buildx/cache exporters would add a separate build-path change that is not required to obtain the deterministic NuGet cache benefit.

### 5. Runner review

- The .NET/Compose/image Build remains on Ubuntu.
- PowerShell FreeLLM validation and scanning remain on Windows; this stage does not assume cross-platform script equivalence without dedicated validation.
- GitHub Pages moves from Windows to Ubuntu because the job only checks out static content and invokes GitHub Pages actions; no Windows-specific tool is used.

## Validation and acceptance

1. Validate workflow YAML and action syntax through GitHub Actions execution.
2. Confirm Build still performs restore, Release build, tests, PowerShell validation, Compose validation and both local production-image builds whenever relevant paths change.
3. Confirm documentation governance still runs for every PR to `integration/consolidated`.
4. Confirm FreeLLM semantic diff still runs for its relevant scripts and implementation branches.
5. Confirm the scheduled/manual scan retains its baseline-update behavior and cannot be cancelled by a newer run.
6. Confirm Pages remains deployable and GHCR publication remains manual-only.
7. Record results only for the exact final PR head. A successful run on the base SHA or an earlier PR commit is not evidence for a later head.

## Status

Implementation changes are present on the execution branch. Exact final PR #39 head `ab22b015e351a243695600f68ac2b318219aa4e7` passed Build #1615, Documentation Governance #158 and FreeLLM Semantic Diff Validation #18. The earlier Build #1612 recorded a ~888 MB NuGet cache hit. Exact final-head Build #1615 completed restore, Release build, tests, research-script validation, Compose validation and both local production-image builds. The earlier implementation-bearing SHA `db0fff45eeefaccf33b049c1ccb2861cd4bb4156` separately passed #1611/#154/#14. PR #39 remains open for review; no merge, GHCR publication, migration or deployment is part of this stage.
