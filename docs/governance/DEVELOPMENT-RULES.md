# Development Rules and Mandatory Preflight

These rules apply before every task or continuation, including short instructions such as “Siga”, and before changing code, configuration, documentation, branches, commits or pull requests.

## Mandatory preflight

1. Confirm repository identity and the requested task.
2. Read the live `main/README.md` and the global governance documents:
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DOCUMENTATION-SYNC.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs under `docs/decisions/`
3. Identify the task-owning branch explicitly. Never infer it from the default branch, a previous task, or conversation memory.
4. Read the live remote branch ref and record its exact HEAD SHA.
5. Inspect all open PRs involving the branch, including head/base, draft/open state, review state and CI for the exact head SHA. Preserve stacked PR relationships.
6. Read the owning branch's `AGENTS.md`, README, `docs/project-status.md`, and relevant architecture/plan documents from the live remote branch.
7. Inspect relevant source, configuration, project files, package versions and CI workflows to verify material assumptions.
8. Report material discrepancies before proceeding. If branch ownership, remote SHA, PR relationships, approval state or relevant source evidence cannot be verified, stop before dependent work.

## Remote-only operating model

- All repository work is performed against the explicitly designated remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state, untracked files or local modifications.
- Do not run or ask the user to run local Git commands as a precondition for remote repository work.
- The remote GitHub branch is the source of truth for repository work. The user updates their local checkout only after the remote branch is ready and the exact branch/SHA are reported.
- Never claim anything about the user's local checkout. Local synchronization is not a precondition for remote work.

## Change discipline

- Work only on the explicitly assigned task branch.
- Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or delete another branch/PR without explicit authorization.
- Preserve unrelated work and existing PR head/base relationships, especially stacked PRs.
- Do not synchronize divergent branches implicitly.
- Keep global governance changes separately reviewable through a PR to `main`.
- Do not mix unrelated workstreams in one PR.
- Defer validations requiring external services, provider credentials, production access or user-owned secrets to their designated real-validation phase.
- Analyze root cause and wider impact before retrying; do not repeat unchanged failing operations or add superficial catch-and-ignore behavior.
- Keep secrets out of source control and browser-visible configuration.
- Prefer reusable abstractions, vertical slices and small startup composition; avoid oversized startup files and unnecessary JavaScript.

## Decision and documentation discipline

- Global decisions require explicit repository-owner approval.
- Each ADR has a globally unique, permanent ID. Never reuse or renumber an ID, including after rejection.
- Preserve rejected, deferred and superseded decisions as history.
- An ADR marked `Approved` is not `Implemented` until code/configuration evidence confirms it on the owning branch.
- Update the owning branch's `docs/project-status.md` and relevant plan/architecture documents whenever implementation, scope, validation, decisions or next steps materially change.
- Branch-specific implementation details remain in the owning branch; global docs link to them rather than duplicating them.
- If branch ownership, PR lineage, a global decision or cross-branch status changes, update global memory through a separate reviewable PR to `main`.
- Before declaring a task complete, perform the documentation synchronization closeout in `DOCUMENTATION-SYNC.md`.
- Conversation summaries and assistant memory are discovery hints, not authoritative project state.

## Persistent-memory maintenance from every development branch

This requirement applies to **every branch under active development**, every contributor/agent and every task continuation. It is not limited to `integration/consolidated`, the default branch, or a branch that already has an automated documentation guard.

1. Treat persistent-memory maintenance as part of the task, not optional cleanup.
2. Update the owning branch's `docs/project-status.md` and relevant plan/architecture documents as implementation, scope, validation, decisions or next steps change.
3. At each meaningful milestone, before handing work to another branch/person, before switching workstreams, and before declaring a task complete, compare the branch's verified state with global memory.
4. If the active workstream, branch HEAD, exact-SHA validation, PR state, head/base relationship, dependency, ownership, pending/deferred work or cross-branch status has materially changed, update global memory through a **separate reviewable PR targeting `main`**. The PR must update:
   - `README.md` when global navigation, branch ownership, repository rules or active workstream descriptions change;
   - `docs/governance/CURRENT-STATE.md` when branch refs/SHAs, PR metadata/lineage, CI evidence or validation boundaries change;
   - `DEVELOPMENT-RULES.md` or `DOCUMENTATION-SYNC.md` when the repository-wide process itself changes.
5. Keep implementation detail in its owning branch. Global memory is a concise index and cross-branch snapshot; link to branch status/plans rather than duplicating implementation manuals.
6. An unmerged branch/PR must be labeled as in progress. Never imply its code is present in the PR base or `main`.
7. If an appropriate global-memory PR is already open, update that PR after verifying its base/head and scope; otherwise create a dedicated governance branch from the current `main`. Do not combine global governance changes with unrelated implementation.
8. Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs, or synchronize divergent source histories, without explicit authorization.
9. Record the exact code SHA tested. If a later docs-only commit moves the branch HEAD, state that CI validates the earlier code SHA and do not call the new HEAD fully validated until its own checks pass.
10. If global memory is already current, record that the comparison was performed and no global change was needed. Do not create meaningless snapshot churn.

**Completion gate:** no task is complete until branch-specific documentation is current and the global-memory impact has either been propagated through a reviewable PR or explicitly recorded as no change required.

## Conflict and retry protocol

On a mismatch, stop the dependent action, gather branch/SHA/file/ADR/PR/code evidence, classify the discrepancy, and propose the smallest safe correction. Ask for clarification if approval or scope is ambiguous.

After a failed validation, diagnose the failing layer and wider impact before retrying. Retry only after a concrete correction or a justified transient-failure determination. Never repeat an unchanged failing operation blindly.

## Mandatory cross-branch memory synchronization

This rule applies to every branch under development, not only the branch currently assigned to the task.

- At preflight, enumerate live repository branches and all open PRs; identify every branch whose HEAD, PR relationship or validation state changed since the latest global snapshot.
- Whenever work changes code, configuration, documentation, tests, plans, CI or PR metadata on any branch, update that branch's README/AGENTS/project status and relevant plan as appropriate, recording the resulting exact SHA and exact-SHA validation evidence.
- In the same task/continuation, assess and update global README.md and docs/governance/CURRENT-STATE.md for material branch HEAD changes, active workstreams, PR head/base relationships, draft/open/merged states and latest exact-SHA CI status.
- Do not wait for the user to ask for a memory refresh. Do not defer required synchronization to a later conversation or treat it as optional cleanup.
- Use an existing open global-memory PR when it is the correct review vehicle; otherwise create one dedicated documentation/governance branch from current main and a PR to main. Avoid duplicate or orphan governance PRs.
- Never merge, rebase, cherry-pick, retarget, force-push, close or delete implementation branches/PRs as a side effect of documentation synchronization.
- If a build is still running, record it as in progress; if no exact-head run exists, record that fact. Never infer current validation from an earlier SHA.
- A task is not complete until the owning branch documentation and required global-memory synchronization are committed to reviewable remote branches and their PRs are linked.
