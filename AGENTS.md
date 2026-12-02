# Agent guidelines — temporary PR #15 / PR #16 integration branch

## Mandatory preflight before every task or continuation

The remote GitHub repository is the source of truth. This applies even when the user says only “Siga” or “continue”.

1. Read live global `main/README.md` and `main/docs/governance/`; use them as canonical global authority.
2. Read live HEADs of `feature/models-dev-catalog-persistence`, `fix/pr15-review-followups`, and this temporary branch.
3. Inspect PR #15, PR #16 and the temporary integration PR. Preserve the original PR #15 → PR #16 stacked relationship.
4. Verify exact source SHAs, base/head metadata and CI evidence. Do not infer combined validation from parent-branch runs.
5. Read this `AGENTS.md`, README, `docs/project-status.md`, and the relevant plans.
6. Verify implementation claims against code/configuration at the exact remote SHA.

## Scope and safety

- This branch exists only to reconcile and validate PR #15 HEAD `1c9864a8555d97b2a3554209488b93a0e1a94b25` with PR #16 HEAD `143fe31065e351ce076e06682a3ce0030f055b24`.
- Keep PR #15 and PR #16 source branches and PR metadata unchanged. Do not retarget, rebase, force-push, merge, close or delete either source PR/branch.
- Do not propagate this temporary merge into `main`, `integration/consolidated`, or either source branch.
- Only change this temporary integration branch while resolving the approved reconciliation.
- A passing CI run applies only to the exact commit it tested.
- Do not apply production migrations, publish GHCR images or deploy.
- Real OAuth, provider credentials, upstream execution and production validation remain deferred to their designated phase.

## Remote-only operating model

- Do not require or infer the user's local branch, local HEAD, working-tree state or local modifications.
- Do not ask for local Git commands as a precondition.
- Never claim anything about the user's local checkout.

## Mandatory documentation closeout

- Update this branch's `docs/project-status.md` and relevant plans whenever implementation, scope, tests, validation or next steps change.
- Keep PR #15 parser-contract work and PR #16 multi-user follow-ups separately identified while documenting the combined tree.
- Follow live `main/docs/governance/DOCUMENTATION-SYNC.md`.
- Report branch, exact resulting SHA, changed files, exact-SHA CI evidence and unresolved items.
- This temporary branch does not replace the separate global-memory PR process.

## Local execution safety

- Stop only processes started for verification after they are no longer needed.
- Before stopping anything that may already have been running for the user, ask first.
