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
3. Read the live remote branch ref and record its exact HEAD SHA. The remote GitHub branch is the source of truth.
4. Inspect all open PRs involving the branch, including head/base, draft/open state, review state and CI for the exact head SHA. Preserve stacked PR relationships.
5. Read this `AGENTS.md`, the branch README, `docs/project-status.md`, and the relevant architecture/plan documents from the remote branch.
6. Read the global governance from remote `main`, not from this branch's possibly stale copy:
   - `README.md`
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs under `docs/decisions/`

   Read these files directly from the live GitHub `main` ref (or use the reviewed governance PR if they have not yet been merged). Do not rely on a local checkout as the source of truth.
7. Inspect relevant code, project files, package versions and CI workflows remotely. In particular, verify the current .NET and Aspire baseline rather than relying on memory or an old README.
8. Report material discrepancies before proceeding.

## Remote-only operating model

- All repository work is performed against the explicitly designated remote GitHub branch.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state, untracked files or local modifications.
- The user updates their local checkout only after the remote branch is ready and the assistant reports the exact branch and HEAD SHA.
- Do not claim anything about the user's local checkout. Local synchronization is not a precondition for remote work.
- If the remote branch SHA, PR relationships, global governance, CI evidence or approval state cannot be verified, stop before making dependent changes and ask for the missing remote evidence.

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
