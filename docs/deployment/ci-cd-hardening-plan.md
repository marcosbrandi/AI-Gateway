# CI/CD Hardening Plan

**Owning implementation branch:** `integration/consolidated`  
**Execution branches:** one reviewable branch/PR per stage, targeting `integration/consolidated`.  
**Global governance:** `main` owns repository-wide memory; changes there remain separate PRs.  
**Safety boundary:** no merge, GHCR publication, database migration, Contabo deployment or production-secret use without separate explicit authorization.

This plan tracks the three agreed CI/CD hardening stages. It is separate from the product's real-validation groups (Local/UI, Providers/Models, CI/CD Production) in the deployment checklist.

## Stage 1 — Coverage and reliability

**Goal:** ensure the implementation branch has deterministic CI coverage for the actual application and its production packaging.

Scope:
- Run on relevant implementation-branch pushes and pull requests.
- Restore, build and test the .NET 11 solution.
- Validate repository PowerShell research scripts.
- Validate Docker Compose configuration.
- Build API and Admin production images without publishing them.
- Keep workflow permissions read-only unless a specific job requires more.
- Keep execution bounded and cancel obsolete work where appropriate.

Baseline evidence:
- The implementation branch already contains `.github/workflows/build.yml` with restore/build/test, PowerShell validation, Compose validation and local API/Admin image builds.
- Build #1451 passed on exact `integration/consolidated` HEAD `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421` ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/46996895828)).
- PR #33 is intentionally **not** the application Build workflow: `main` is the global-memory/governance branch and does not contain `AiGateway.sln`. PR #33 adds a global governance check to `main`; application Build belongs to the implementation branch.

Status: baseline coverage exists and has exact-HEAD green evidence. Further reliability/efficiency controls are tracked in the relevant stages and must not be inferred from the baseline run.

## Stage 2 — Security

**Goal:** reduce the attack surface of CI workflows and keep dependency maintenance active.

Scope:
- Pin every third-party GitHub Action to a verified full commit SHA, retaining its release tag as a comment.
- Apply least-privilege `GITHUB_TOKEN` permissions at workflow or job level.
- Keep write permissions confined to the job that needs them.
- Keep GitHub Pages deployment permissions scoped to its deployment job.
- Keep GHCR publication manual-only, with `packages: write` scoped to the publish job and SHA-addressed image tags.
- Configure scheduled Dependabot version updates for GitHub Actions, NuGet and Docker through a separate default-branch PR, with target-branch set to integration/consolidated. GitHub security-update PRs always target the default branch; this config does not redirect them to the implementation branch.
- Disable persisted checkout credentials in jobs that do not need to push to the repository.

Status: workflow hardening is implemented on `security/ci-hardening-2026-12-11`. Build #1601, Documentation Governance #144 and FreeLLM Semantic Diff Validation #4 all passed on exact PR head `8c72dfaaa1ce1007e05a3b156f8ad1301c34cacc`. PR #37 remains open for review. Dependabot scheduled version updates are proposed separately in PR #38 to `main` because its configuration must live on the repository default branch; they are not active until merged. Dependabot security-update PRs remain default-branch-only and depend on repository security settings, which were not changed or verified here. No image publication is part of this stage's implementation or validation.

## Stage 3 — Efficiency

**Goal:** reduce CI duration and avoid redundant work without weakening validation.

Scope:
- Review runner OS/type for each workflow based on the tools it actually uses.
- Apply concurrency groups and cancel obsolete runs where safe.
- Set explicit timeouts appropriate to each job.
- Add dependency/build caching only where it is deterministic and produces a measurable benefit.
- Review path filters and job dependencies to avoid unnecessary work while retaining required checks.

Status: implemented as a separate review proposal in [PR #39](https://github.com/marcosbrandi/AI-Gateway/pull/39), branch `ci/efficiency-2026-12-11`, based on `integration/consolidated` SHA `dc7aab2c81b2b666cdb2bdbe8b653a4a88f7f421`. Its exact final head `28d5ede6cf20920053572c844f0516f1c92d6ccd` passed Build #1613, Documentation Governance #156 and FreeLLM Semantic Diff Validation #16. PR #39 remains open and unmerged. Stage 3 was intentionally kept out of this Stage 2 security PR; the separate review boundary is preserved.

## Acceptance and closeout

For each stage:
1. Work on a dedicated branch from the verified implementation HEAD.
2. Preserve all existing PR head/base relationships.
3. Validate the exact resulting PR head; a prior green SHA does not validate later commits.
4. Update `docs/project-status.md` and this plan with exact evidence.
5. Keep the PR open for review. Do not merge or deploy without explicit authorization.
 

## Supplemental live status — 2026-12-12

This section supersedes the Stage 2 and Stage 3 status paragraphs above, including their older commit/run references and the generic statement that every stage targets `integration/consolidated`.

**Branch topology:** Stage 2 PR #37 targets `integration/consolidated`. Stage 3 PR #39 is stacked on the Stage 2 branch `security/ci-hardening-2026-12-11`; integrate #37 before #39. This is intentional so the Stage 3 diff is reviewed on top of the security baseline.

### Stage 2 — Security (PR #37)

- Branch: `security/ci-hardening-2026-12-11` → `integration/consolidated`.
- Current exact head: `c237d60ad17110913df119a79b58f75b79f8812a`.
- Exact-head checks passed: [Build #1614](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098804), [Documentation Governance #157](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098816), [FreeLLM Semantic Diff Validation #17](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48906098885).
- PR #37 remains open and unmerged.

### Stage 3 — Efficiency (PR #39)

- Branch: `ci/efficiency-2026-12-11` → `security/ci-hardening-2026-12-11` (PR #37).
- Current exact head before this documentation closeout: `b34e83de026d1a365fc35cdea3598317e6ac45a2`.
- Exact-head checks passed: [Build #1623](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248607), [Documentation Governance #165](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248652), [FreeLLM Semantic Diff Validation #25](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48967248628).
- PR #39 remains open and unmerged. Any subsequent documentation commit must be validated on its own exact head.

PR #38 remains a separate Dependabot configuration proposal targeting `main`; scheduled version updates target `integration/consolidated` and the configuration is not active until merged. Dependabot security-update PRs remain default-branch behavior and were not changed here.

No merge, GHCR publication, migration, production-secret operation or deployment was performed.


## Supplemental integration state — 2026-12-12

Stage 2 PR #37 was merged into `integration/consolidated` at `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad`. Its exact PR head `c237d60ad17110913df119a79b58f75b79f8812a` passed Build #1614, Documentation Governance #157 and FreeLLM Semantic Diff Validation #17 before merge. The merge commit tree is identical to the Stage 2 PR head tree.

Stage 3 PR #39 has been retargeted from the Stage 2 branch to `integration/consolidated`. A merge commit `1272563a6b2d47192930326dfa5a3fcfac469591` records the new base as an ancestor without changing the Stage 3 tree. The comparison against base `47820a0925fc4c4fbc9f601dc9baa39f8cdca7ad` is ahead-only (24 commits ahead, zero behind), with an 11-file Stage 3-only diff.

The retargeted exact head passed Build #1628 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634642)), Documentation Governance #170 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634625)) and FreeLLM Semantic Diff Validation #31 ([run](https://github.com/marcosbrandi/AI-Gateway/actions/runs/48969634626)). PR #39 remains open for final review and documentation closeout; it has not been merged. No GHCR publication, migration, production-secret operation or deployment was performed.
