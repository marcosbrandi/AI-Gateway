# CI/CD Efficiency Plan

**Owning implementation branch:** `integration/consolidated`  
**Execution branch:** `ci/efficiency-2026-12-11`  
**Stack base (PR #37):** `c237d60ad17110913df119a79b58f75b79f8812a`  
**Original implementation base SHA:** `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`  
**Related security-hardening proposal:** [PR #37](https://github.com/marcosbrandi/AI-Gateway/pull/37), which is the base/parent review for this stacked PR.  
**Safety boundary:** no merge, GHCR publication, database migration, Contabo deployment or production-secret use is authorized by this stage.

## Objective

Reduce unnecessary CI work and bound execution time without weakening application, documentation, research-script, Compose or image-build validation.

This is a focused Stage 3 change. Security hardening remains a separate review in PR #37, and PR #39 is deliberately stacked on it so the security change is reviewed/integrated first. Dependabot remains a separate default-branch proposal in PR #38. Action SHA references match the pinned versions introduced by PR #37.

## Changes

### 1. Trigger scope and path filters

- Application Build runs on implementation branches (`foundation/**`, `integration/**`, and push validation for `deployment/**`); `security/**` is included to validate the temporary stacked review branch for PR #39.
- Pull requests targeting global-memory `main` do not run the application Build because `main` is not the implementation branch and does not contain `AiGateway.sln`. Global governance validation remains separate.
- Build is limited to application source, solution/project/build configuration, research scripts, Docker/Compose assets and the Build workflow itself. Documentation-only edits do not consume a full application Build.
- FreeLLM semantic-diff validation is limited to relevant implementation-branch and stacked `security/**` pushes/PRs and its own scripts/workflow. Its existing path filters are retained.
- Documentation Governance remains independent and runs for all pull requests targeting `integration/consolidated` and the stacked `security/**` review branches; it is not path-filtered because it also enforces documentation closeout when code changes.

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

The Stage 3 implementation has been reconciled on top of PR #37 so that the review stack is sequential: PR #37 (security) → PR #39 (efficiency). The reconciled PR #39 code head `87816e48e8b39fdfe8ba7ca7b440dddf61d0b887` passed Build #1622, Documentation Governance #164 and FreeLLM Semantic Diff Validation #24. The previous independent-branch checks on `ab22b015e351a243695600f68ac2b318219aa4e7` and earlier implementation checks on `db0fff45eeefaccf33b049c1ccb2861cd4bb4156` are historical only. No merge, GHCR publication, migration or deployment is part of this stage.


## Supplemental integration state — 2026-12-12

PR #37 (Stage 2 security) has been merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. PR #39 has been retargeted to `integration/consolidated`. To preserve the review ancestry, the Stage 3 branch received a merge commit `1272563a6b2d47192930326dfa5a3fcfac469591` with the current implementation branch as its second parent. The merge commit's tree is unchanged from the prior Stage 3 head; it only records the now-integrated Stage 2 base.

The exact PR #39 head `1272563a6b2d47192930326dfa5a3fcfac469591` has a clean ahead-only comparison against the new implementation base `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad` (24 commits ahead, zero behind; merge base equals the new base). Its 11-file diff contains only Stage 3 workflow efficiency and its related documentation; no Stage 2 changes are duplicated.

Exact-head validation on this retargeted PR head:
- Build #1628 — [success](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634642), including restore, Release build, tests, research scripts, Compose validation and both local production-image builds.
- Documentation Governance #170 — [success](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634625).
- FreeLLM Semantic Diff Validation #31 — [success](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634626).

PR #39 remains open and unmerged pending final documentation closeout validation. No GHCR publication, migration, production-secret operation or deployment was performed.
