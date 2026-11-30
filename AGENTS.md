# Agent guidelines — PR #15 feature branch

## Mandatory preflight before every task or continuation

This applies even when the user says only “Siga” or “continue”. The remote GitHub branch is the source of truth; conversation memory is not a substitute.

1. Read live global `main/README.md` and `main/docs/governance/`. Until PR #19 is merged, use its reviewed branch `governance/memory-workflow-recovery` as the pending global governance source.
2. Read the live HEAD of `feature/models-dev-catalog-persistence`.
3. Inspect PR #15 and all PRs involving this branch. Preserve PR #16 as a stacked child whose base is this branch.
4. Verify current PR head/base SHAs, review state and CI for the exact head SHA.
5. Read this `AGENTS.md`, `README.md`, `docs/project-status.md` and the relevant plans, especially `docs/plans/multi-user-provider-access.md`.
6. Verify implementation claims against code/configuration at the exact remote SHA.
7. Report material discrepancies and stop dependent work before making changes.

## Remote-only operating model

- Work against the explicitly assigned remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state or local modifications.
- Do not ask for local Git commands as a precondition.
- Never claim anything about the user's local checkout.

## Branch and PR safety

- Work only on the explicitly assigned branch.
- PR #15 targets `integration/consolidated`; its target branch has advanced beyond the PR's recorded base snapshot. Re-evaluate the merge base before any future review/merge.
- PR #16 targets this branch and is stacked on PR #15. Do not retarget, merge, rebase, cherry-pick, close or delete either PR/branch without explicit authorization.
- Do not synchronize divergent branches implicitly.
- A passing CI run applies only to the exact commit it tested.
- Do not apply production migrations or deploy without explicit authorization.
- Real OAuth, provider credentials, upstream execution and production validation remain deferred to the designated real-validation phase.

## Mandatory documentation closeout

- Update this branch's `docs/project-status.md` and relevant plans whenever implementation, scope, tests, validation or next steps change.
- Distinguish this branch's implementation from work in its base or stacked child PR.
- Update global memory through a separate reviewable PR to `main` when branch ownership, PR lineage, global decisions or cross-branch status changes.
- Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md` from live `main` (or reviewed PR #19 until merged).
- Report branch, exact resulting SHA, changed files, exact-SHA CI evidence and unresolved items.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.
