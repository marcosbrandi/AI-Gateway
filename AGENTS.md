# Agent guidelines — PR #16 stacked follow-up branch

## Mandatory preflight before every task or continuation

This applies even when the user says only “Siga” or “continue”. The remote GitHub branch is the source of truth; conversation memory is not a substitute.

1. Read live global `main/README.md` and `main/docs/governance/`. Until PR #19 is merged, use its reviewed branch `governance/memory-workflow-recovery` as the pending global governance source.
2. Read the live HEAD of `fix/pr15-review-followups` and the live HEAD of its base branch `feature/models-dev-catalog-persistence`.
3. Inspect PR #16 and PR #15. Preserve PR #16 as a stacked child of PR #15.
4. Compare the PR #16 recorded base SHA with the live PR #15 branch SHA. Stop and report base drift; do not rebase or retarget implicitly.
5. Verify review state and CI for the exact PR #16 head SHA.
6. Read this `AGENTS.md`, `README.md`, `docs/project-status.md` and `docs/plans/multi-user-provider-access.md`.
7. Verify implementation claims against code/configuration at the exact remote SHA.

## Remote-only operating model

- Work against the explicitly assigned remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state or local modifications.
- Do not ask for local Git commands as a precondition.
- Never claim anything about the user's local checkout.

## Branch and PR safety

- This branch is `fix/pr15-review-followups`; PR #16 targets `feature/models-dev-catalog-persistence`.
- PR #16 is not independent of PR #15. Preserve the stacked relationship.
- The PR #15 base branch advanced after PR #16's recorded base snapshot. Re-evaluate the merge base before future review/integration.
- Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
- Do not synchronize divergent branches implicitly.
- A passing CI run applies only to the exact commit it tested.
- Do not apply production migrations or deploy without explicit authorization.
- Real OAuth, provider credentials, upstream execution and production validation remain deferred.

## Mandatory documentation closeout

- Update this branch's `docs/project-status.md` and relevant plans whenever implementation, scope, tests, validation or next steps change.
- Record PR #16-specific follow-up work here; do not copy PR #15 status unchanged.
- Update global memory through a separate reviewable PR to `main` when branch ownership, PR lineage, global decisions or cross-branch status changes.
- Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md` from live `main` (or reviewed PR #19 until merged).
- Report branch, exact resulting SHA, changed files, exact-SHA CI evidence and unresolved items.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.
