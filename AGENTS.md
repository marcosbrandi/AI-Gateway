# Agent guidelines

## House rules

- **Stop the processes you start.** This repository is often run locally with Aspire
  (`aspire start` / `aspire run`) and attached to a debugger. If you start the stack,
  a dev server, or any long-running process to verify work, stop it when that work is
  done (`aspire stop --all --non-interactive`, then terminate leftover
  `AiGateway.*` / `dcp` processes). Do not leave your own instance running over the
  user's.
- Before stopping anything the user may already have running, ask first.

## Mandatory preflight before every task or continuation

This applies even when the user sends only “Siga”, “continue” or another short follow-up. Do not rely on the previous conversation as a substitute for checking repository memory.

The global repository governance is maintained on `master`. This branch may not contain the latest global governance files because implementation and governance branches are intentionally separate.

Documentation-only changes now trigger the required Build workflow as well as `documentation-contract`: `.github/workflows/build.yml` includes `README.md`, `AGENTS.md` and `docs/**` in its pull-request and push path filters. For PRs targeting `integration/consolidated`, both `build` and `documentation-contract` must pass on the exact PR head before merge.

Before changing code, configuration, documentation, branches, commits or pull requests:

1. Confirm the repository and requested task.
2. Identify the task-owning branch explicitly; never assume `master` or the GitHub default branch is the implementation branch.
3. Read the live remote branch ref and record its exact HEAD SHA. The remote GitHub branch is the source of truth.
4. Inspect all open PRs involving the branch, including head/base, draft/open state, review state and CI for the exact head SHA. Preserve stacked PR relationships.
5. Read this `AGENTS.md`, the branch README, `docs/project-status.md`, and the relevant architecture/plan documents from the remote branch.
6. Read the global governance from remote `master`, not from this branch's possibly stale copy:
   - `README.md`
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DOCUMENTATION-SYNC.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs under `docs/decisions/`

   Read these files directly from the live GitHub `master` ref (or use the reviewed governance PR if they have not yet been merged). Do not rely on a local checkout as the source of truth.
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
- Keep global governance changes in a separately reviewable PR to `master`.
- Preserve existing PR head/base relationships, especially stacked PRs.
- A passing CI run applies only to the exact commit it tested.
- An ADR marked `Approved` is not `Implemented` until code/configuration evidence confirms it.
- When sources disagree, stop the dependent action, compare branch/SHA/ADR/PR/code evidence, classify the discrepancy and ask for clarification if approval or scope is ambiguous.
- After a failed build or validation, investigate the root cause and wider impact before retrying. Do not repeat unchanged failing operations or add superficial catch-and-ignore behavior.
- Defer validations requiring provider credentials, external services, production access or user-owned secrets to the designated real-validation phase.

## Mandatory documentation closeout

Before declaring any task complete:

1. Update this branch's `docs/project-status.md` whenever implementation, scope, validation, work-package state or next steps materially change.
2. Update the relevant plan/architecture document with detailed decisions and acceptance evidence; do not duplicate large implementation details into the global README.
3. Record tests/CI only against the exact SHA they validated. Distinguish an earlier green code commit from a later documentation-only HEAD.
4. Check whether branch ownership, global decisions, PR head/base relationships or cross-branch status changed. If so, create/update a separate reviewable PR to global `master` memory; do not copy commits or synchronize divergent histories implicitly.
5. Verify links, filenames, PR references, status vocabulary and the branch README handoff to global governance.
6. Report branch, exact resulting SHA, changed documentation, exact-SHA CI evidence and unresolved items.

A task is not complete while its required documentation or global-memory impact is unresolved. If the relevant remote source cannot be verified, stop and report the limitation rather than guessing.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.

## Mandatory roadmap tracking

The canonical implementation progress document is `docs/project-roadmap.md` on the owning implementation branch (`integration/consolidated`), with tracking issue [#94](https://github.com/marcosbrandi/AI-Gateway/issues/94). After every completed activity, update both before starting the next activity: activity/phase/overall estimates, exact owning branch and SHA, PR/merge evidence, exact-SHA CI, validation level, next queue and decision history. Keep this separate from global governance on `master`. Open/Draft PR work is not integrated. Preserve owner deferrals, especially FreeLLM automation and optional PR #48; do not resume deferred work without explicit authorization.

## Independent project governance

This repository owns its roadmap, priorities, architecture, acceptance and releases. Connected projects retain independent governance. Track dependencies as contracts and integration risks, not authority over another project's backlog. Verify partner delivery against evidence in the owning repository.

After each completed activity, update the detailed roadmap and tracking issue, and synchronize the compact phase/percentage summary and roadmap link in the master README via PR. Do not treat open PRs or unverified runtime work as completed.
