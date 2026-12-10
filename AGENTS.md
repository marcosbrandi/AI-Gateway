# Repository agent instructions

The canonical global repository memory is this branch's `README.md`. Before every task or continuation, including a short “Siga”, read it and the applicable `docs/governance/` documents.

## Mandatory preflight

1. Confirm repository and task.
2. Read `README.md` and:
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DOCUMENTATION-SYNC.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs.
3. Identify the task-owning branch from live GitHub refs, task scope and PR lineage. Do not assume `main` is the implementation branch.
4. Read the exact live remote HEAD SHA and inspect all open PRs involving the branch, including head/base, review state and CI for the exact SHA. Preserve stacked PRs.
5. Read the owning branch's `AGENTS.md`, README, `docs/project-status.md` and relevant plans.
6. Inspect code/configuration and verify claims against the owning branch.
7. Stop and report material contradictions before dependent work.

## Remote-only repository operation

- Use live remote GitHub refs and files as the source of truth.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state, untracked files or local modifications.
- Do not ask for local Git commands as a precondition for remote work.
- Never claim the user's local checkout is synchronized or clean.

## Change and synchronization rules

- Work only on the explicitly assigned branch.
- Keep implementation documentation on the owning branch.
- Update branch status and relevant plans whenever implementation, scope, validation or next steps change.
- Update global memory through a separate reviewable PR to `main` when global decisions, branch ownership, PR lineage or cross-branch status changes.
- Never synchronize divergent branches implicitly. Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or delete branches/PRs without explicit authorization.
- Preserve stacked PR relationships.
- Do not claim CI is green except for the exact SHA it tested.
- An approved ADR is not implemented until code/configuration evidence confirms it.
- Defer credentialed external services and production validation to their designated phase.
- Diagnose root cause and wider impact before retrying failures.

## Mandatory closeout

Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md`. Verify branch documentation against code and exact-SHA CI, assess global-memory impact, check links/PR lineage, and report branch, SHA, changed files, evidence and unresolved items. A task is not complete while required documentation remains stale.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.

## Mandatory cross-branch memory synchronization

Before and after every task, inspect repository-wide branch and PR changes, not just the assigned branch. Any meaningful change on any active branch requires:
- updating that branch's README, AGENTS, docs/project-status.md and relevant plan as appropriate;
- refreshing global README.md and docs/governance/CURRENT-STATE.md with material branch/PR/CI changes in the same task;
- recording exact SHAs and tying each validation result to the exact SHA tested;
- using a reviewable governance PR to main, extending an appropriate existing open governance PR where possible.

Do not defer memory synchronization to a future conversation. A task is not complete while required branch or global memory is stale. Never merge, rebase, retarget or rewrite implementation branches as part of documentation synchronization. Follow docs/governance/DOCUMENTATION-SYNC.md.
