# Agent guidelines — PR #14 M6 branch

## Mandatory preflight before every task or continuation

This applies even when the user says only “Siga” or “continue”. The remote GitHub branch is the source of truth; conversation memory is not a substitute.

1. Read live global `main/README.md` and `main/docs/governance/`. Until PR #19 is merged, use its reviewed branch `governance/memory-workflow-recovery` as the pending global governance source.
2. Read the live HEAD of `integration/models-dev-catalog-m6`.
3. Inspect PR #14 and its live base/head relationship with `integration/consolidated`; preserve the PR target.
4. Verify review state and CI for the exact head SHA.
5. Read this `AGENTS.md`, README, `docs/project-status.md`, and the M6 plan in `docs/plans/validation/2026-11-27-models-dev-m6-manual-discovery.md`.
6. Verify the test and documentation claims against the exact remote SHA.
7. Report base drift or any material conflict before dependent work.

## Remote-only operating model

- Work against the explicitly assigned remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state or local modifications.
- Do not ask for local Git commands as a precondition.
- Never claim anything about the user's local checkout.

## Scope and branch safety

- This branch owns only the M6 manual-provider registration/discovery proof in PR #14.
- Do not expand M6 into external catalog importer, persistence, deployment or operational provider-policy changes without separate authorization.
- Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
- Do not synchronize divergent branches implicitly.
- A passing CI run applies only to the exact commit it tested.
- No live provider credentials or production validation are part of M6.

## Mandatory documentation closeout

- Update this branch's `docs/project-status.md` and M6 plan whenever scope, implementation, tests, validation or next steps change.
- Keep the manual-provider discovery boundary distinct from external catalog importer isolation.
- Update global memory through a separate reviewable PR to `main` when branch ownership, PR lineage or cross-branch status changes.
- Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md` from live `main` (or reviewed PR #19 until merged).
- Report branch, exact resulting SHA, changed files, exact-SHA CI evidence and unresolved items.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.
