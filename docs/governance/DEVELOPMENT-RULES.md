# Development Rules and Mandatory Preflight

These rules apply before any agent or contributor changes code, configuration, documentation, branches, commits or pull requests.

## Mandatory preflight

1. Confirm repository identity and requested task.
2. Identify the task-owning branch; never infer it from the default branch.
3. Record `git branch --show-current`, `git rev-parse HEAD`, and `git status --short --branch`.
4. Confirm the live remote branch SHA and whether local HEAD is ahead/behind.
5. Inspect open PRs involving the branch, including head, base, draft/open state, review state and CI for the exact head SHA.
6. Read the branch's `AGENTS.md`, README, project-status and relevant architecture/plan documents.
7. Read global `main/README.md` and the `main/docs/governance/` documents. When working in a divergent branch, retrieve them explicitly from the remote `main`; do not assume the local branch contains current governance.
8. Inspect relevant source/configuration/workflows to verify material assumptions, including the current .NET and Aspire baselines.
9. Identify local modifications, untracked files, in-progress user work and potential conflicts.
10. Report material mismatches before proceeding.

If the local working tree cannot be inspected, do not claim it is clean. If branch ownership, current SHA, relevant PR relationships or approval state cannot be verified, stop before making dependent changes and ask for the missing information.

## Change discipline

- Work only on the explicitly assigned branch.
- Do not merge, rebase, cherry-pick, reset, force-push, retarget or modify another branch without explicit authorization.
- Preserve unrelated changes and user work.
- Do not mix unrelated workstreams in one PR.
- Update relevant documentation in the same workstream as the implementation change.
- Keep global governance changes separately reviewable on `main`.
- Never represent `Approved` as `Implemented` without code/configuration evidence.
- Never claim CI is green without a successful run for the exact commit being reported.
- Defer validations requiring external services, provider credentials, production access or user-owned secrets to their explicitly designated validation phase.
- Analyze the wider impact and root cause before retrying a failed build or changing code; do not add superficial retry loops or broad catch-and-ignore behavior.
- Keep secrets out of source control and browser-visible configuration.
- Prefer reusable abstractions, vertical slices and small startup composition; avoid oversized startup files and unnecessary JavaScript.

## Decision and documentation discipline

- Global decisions require explicit repository-owner approval.
- Each ADR has a globally unique, permanent ID. Never reuse or renumber an ID, including after rejection.
- Preserve rejected, deferred and superseded decisions as history.
- A decision's state must reflect its actual lifecycle.
- Branch-specific implementation details remain in the owning branch; global docs link to them rather than duplicating them.
- Propagate an approved global decision to `main` through a reviewable PR.
- Conversation summaries and assistant memory are hints, not authoritative project state.

## Conflict and retry protocol

On a mismatch, stop the dependent action, gather branch/SHA/file/PR evidence, classify the discrepancy, and propose a correction. Ask for clarification if the approved intent is ambiguous.

After a failed validation, diagnose the failing layer and broader impact before retrying. Retry only after a concrete correction or a justified transient-failure determination. Never repeat an unchanged failing operation blindly.
