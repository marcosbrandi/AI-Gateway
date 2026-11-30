# Agent guidelines — PR #13 free-hosting architecture review branch

## Mandatory preflight before every task or continuation

This applies even when the user says only “Siga” or “continue”. The remote GitHub branch is the source of truth; conversation memory is not a substitute.

1. Read live global `main/README.md` and `main/docs/governance/`. Until PR #19 is merged, use its reviewed branch `governance/memory-workflow-recovery` as the pending global governance source.
2. Read the live HEAD of `integration/free-hosting-architecture`.
3. Inspect PR #13 and its live head/base relationship with `foundation/architecture`.
4. Verify review state and CI for the exact head SHA.
5. Read this `AGENTS.md`, README, `docs/project-status.md`, and relevant architecture/deployment/checklist documents.
6. Verify claims against the exact remote code/configuration SHA.
7. Report discrepancies before proceeding.

## Remote-only operating model

- Work against the explicitly assigned remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state or local modifications.
- Do not ask for local Git commands as a precondition.
- Never claim anything about the user's local checkout.

## Scope and branch safety

- This branch owns the free-hosting architecture review candidate for PR #13.
- PR #13 targets `foundation/architecture`; preserve that base/head relationship.
- Keep this review separate from PR #14 M6 and PRs #15/#16 catalog/multi-user implementation.
- Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
- Do not synchronize divergent branches implicitly.
- A passing CI run applies only to the exact commit it tested.
- No real provider credentials, OAuth, GHCR publication, Contabo deployment, production HTTPS, backup/restore or rollback validation is implied by deterministic CI.

## Mandatory documentation closeout

- Update this branch's `docs/project-status.md` and relevant architecture/deployment docs whenever scope, implementation, validation or next steps change.
- Update global memory through a separate reviewable PR to `main` when branch ownership, PR lineage, global decisions or cross-branch status changes.
- Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md` from live `main` (or reviewed PR #19 until merged).
- Report branch, exact resulting SHA, changed files, exact-SHA CI evidence and unresolved items.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.
