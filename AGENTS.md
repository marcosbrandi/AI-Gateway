# Agent guidelines

## House rules

- **Stop the processes you start.** This repository is often run locally with Aspire
  (`aspire start` / `aspire run`) and attached to a debugger. If you start the stack,
  a dev server, or any long-running process to verify work, stop it when that work is
  done (`aspire stop --all --non-interactive`, then terminate leftover
  `AiGateway.*` / `dcp` processes). Do not leave your own instance running over the
  user's.
- Before stopping anything the user may already have running, ask first.

## Mandatory preflight before every task

The global repository governance is maintained on `main`. This branch may not contain the latest global governance files because implementation and governance branches are intentionally separate.

Before changing code, configuration, documentation, branches, commits or pull requests:

1. Confirm the repository and requested task.
2. Identify the task-owning branch explicitly; never assume `main` or the GitHub default branch is the implementation branch.
3. Record the current branch, HEAD SHA and working-tree state:
   - `git branch --show-current`
   - `git rev-parse HEAD`
   - `git status --short --branch`
4. Verify the live remote branch SHA and local ahead/behind state.
5. Inspect all open PRs involving the branch, including head/base, draft/open state, review state and CI for the exact head SHA. Preserve stacked PR relationships.
6. Read this `AGENTS.md`, the branch README, `docs/project-status.md`, and the relevant architecture/plan documents.
7. Read the global governance from remote `main`, not from this branch's possibly stale copy:
   - `README.md`
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs under `docs/decisions/`

   Fetch the current remote main ref first, then inspect the files from `origin/main` (for example, `git fetch origin main` followed by `git show origin/main:docs/governance/DEVELOPMENT-RULES.md`). If the files have not yet been merged into main, use the reviewed governance PR as the source and verify its current head.
8. Inspect relevant code, project files, package versions and CI workflows. In particular, verify the current .NET and Aspire baseline rather than relying on memory or an old README.
9. Identify local modifications, untracked files, in-progress user work and conflicts. Do not overwrite, discard or silently incorporate unrelated work.
10. Report material discrepancies before proceeding.

If the local working tree cannot be inspected, do not claim it is clean. If branch ownership, current HEAD, PR relationships, global governance or approval state cannot be verified, stop before making dependent changes and ask for the missing evidence.

## Branch and change safety

- Work only on the explicitly assigned task branch.
- Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or delete another branch/PR without explicit authorization.
- Do not synchronize divergent branches implicitly.
- Keep global governance changes in a separately reviewable PR to `main`.
- Preserve existing PR head/base relationships, especially stacked PRs.
- A passing CI run applies only to the exact commit it tested.
- An ADR marked `Approved` is not `Implemented` until code/configuration evidence confirms it.
- When sources disagree, stop the dependent action, compare branch/SHA/ADR/PR/code evidence, classify the discrepancy and ask for clarification if approval or scope is ambiguous.
- After a failed build or validation, investigate the root cause and wider impact before retrying. Do not repeat unchanged failing operations or add superficial catch-and-ignore behavior.
- Defer validations requiring provider credentials, external services, production access or user-owned secrets to the designated real-validation phase.
