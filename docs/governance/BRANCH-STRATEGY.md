# Branch Strategy and Authority

## Branch roles

### `main` — global governance

Owns the global repository map, governance rules, ADR index and global decisions. It is not automatically the active implementation branch and is not an authoritative snapshot of every feature's implementation.

### Task-owning implementation branch

A task must be assigned explicitly to an implementation branch. At the 2026-11-30 snapshot, `integration/consolidated` was the designated consolidated workstream. Reconfirm the live ref, project status, task scope and open PR relationships before each task.

### Initiative and historical branches

A branch dedicated to an initiative is authoritative only for that initiative's work, within its explicitly assigned scope. It does not become globally authoritative merely because it is newer, has an open PR, or is named as the GitHub default branch.

## Authority by information type

| Information | Authoritative source |
|---|---|
| What is implemented | Code, configuration and CI on the task-owning branch at a verified SHA |
| Implementation summary | That branch's project-status document, checked against code and CI |
| What was approved | Applicable ADR with explicit approval and scope |
| Technical architecture | Owning branch's technical docs, subordinate to approved ADRs |
| Global rules and decisions | `main` governance and ADRs |
| Work in progress | Initiative plan and PR on its owning branch |
| Chat history / assistant memory | Non-authoritative discovery aid only |

An ADR can be `Approved` while not implemented. A code implementation does not by itself prove that a global architectural decision was approved.

## PR and synchronization rules

1. Changes are reviewed through PRs targeting the owning branch.
2. Global decisions are propagated to `main` through a separately reviewable PR.
3. A local implementation PR and its global governance PR may be separate; do not require a merge order that creates false claims of implementation.
4. Do not copy commits or files between divergent branches without an explicit plan and review.
5. Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
6. Preserve the full head/base relationship of existing PRs, including stacked PRs.
7. A PR being open or green does not mean it is approved or merged.

## Conflict protocol

When sources disagree:

1. Stop the action that depends on the disputed fact.
2. Record the exact branch, SHA, file, ADR and PR references.
3. Check whether a later approved ADR explicitly supersedes an earlier one.
4. Inspect the actual code/configuration on the owning branch.
5. Classify the conflict as stale documentation, approved-but-not-implemented, implementation drift, branch divergence, or ambiguous approval.
6. Propose the smallest safe correction.
7. Ask the repository owner when approval or scope cannot be established.

Never resolve a conflict merely by choosing the newest timestamp, `main`, the default branch, or the branch with the largest commit count.
