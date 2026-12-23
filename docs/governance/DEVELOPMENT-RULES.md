# Development Rules and Mandatory Preflight

These rules apply before every task or continuation, including short instructions such as “Siga”, and before changing code, configuration, documentation, branches, commits or pull requests.

## Mandatory preflight

1. Confirm repository identity and the requested task.
2. Read the live `master/PROJECT_MEMORY.md`, the navigation/presentation `master/README.md`, and the global governance documents:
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
- Keep global governance changes separately reviewable through a PR to `master`.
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
- If a material cross-branch fact changes, update global memory through a separate reviewable PR to `master`, per the canonical materiality rule in `DOCUMENTATION-SYNC.md` §5A (adopted 2026-12-12): triggered by materiality (merge; PR opened/closed/retargeted/Draft↔ready; active head/base change; CI verdict on a cited SHA; decision or owner change; branch created/retired), not by commits; groupable at the milestone/handoff; no-change conclusions go in the task report only.
- Before declaring a task complete, perform the documentation synchronization closeout in `DOCUMENTATION-SYNC.md`.
- Conversation summaries and assistant memory are discovery hints, not authoritative project state. `PROJECT_MEMORY.md` is the canonical global memory; `README.md` is presentation/navigation only.

## Conflict and retry protocol

On a mismatch, stop the dependent action, gather branch/SHA/file/ADR/PR/code evidence, classify the discrepancy, and propose the smallest safe correction. Ask for clarification if approval or scope is ambiguous.

After a failed validation, diagnose the failing layer and wider impact before retrying. Retry only after a concrete correction or a justified transient-failure determination. Never repeat an unchanged failing operation blindly.
