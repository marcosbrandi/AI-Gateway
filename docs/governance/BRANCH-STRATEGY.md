# Branch Strategy and Authority

## Branch roles

### `master` — canonical global memory and governance

`master/PROJECT_MEMORY.md` is the canonical global repository memory. It owns the repository purpose, cross-branch map, current PR lineage snapshot and links to authoritative branch documentation. `master/README.md` is the product presentation and navigation entry point. `master/docs/governance/` contains the detailed policies and dated global state.

`master` is not automatically the implementation branch. Global memory must not claim that work is implemented merely because a feature branch or PR contains it.

### Task-owning implementation branch

Every implementation or documentation task has one explicitly assigned owning branch. That branch owns its code/configuration, CI evidence, `AGENTS.md`, branch README, `docs/project-status.md`, plans and detailed technical documents.

At the 2026-11-30 snapshot, `integration/consolidated` is the consolidated implementation workstream. This is a snapshot, not a permanent rule that all future tasks belong there.

### Initiative and historical branches

A dedicated branch is authoritative only for its assigned initiative and scope. It does not become globally authoritative merely because it is newer, has an open PR, or has a larger commit count.

## Authority by information type

| Information | Authoritative source |
|---|---|
| Global repository memory and cross-branch map | Live `master/PROJECT_MEMORY.md` |
| Global workflow and conflict rules | Live `master/docs/governance/` |
| Approved global decisions | Global ADR with explicit approval, indexed in `DECISION-INDEX.md` |
| What a branch actually implements | Code/configuration on that branch at a verified SHA |
| Implementation summary and validation state | That branch's `docs/project-status.md`, checked against code and exact-SHA CI |
| Branch-specific architecture and execution details | That branch's technical docs and plans |
| Work-in-progress scope and review state | Owning branch's plan and live PR |
| Chat history / assistant memory | Discovery aid only; never authoritative evidence |

An ADR may be `Approved` while implementation remains pending. A code implementation does not by itself prove global approval.

## Required memory structure

1. **Global layer (`master`):** concise, stable repository context, cross-branch ownership, PR lineage, approved global decisions and links to branch-specific sources.
2. **Branch layer:** exact implementation status, completed/pending work, technical details, validation evidence and next safe step.
3. **PR layer:** scope, head/base relationship, review state, exact-head CI and deferred validation boundaries.

Do not maintain duplicate detailed implementation memories in multiple branches. Do not use a stale branch README as a substitute for live global memory. A branch README should identify its own role and link to `PROJECT_MEMORY.md` and the applicable governance documents.

## PR and synchronization rules

1. Changes are reviewed through PRs targeting the owning branch.
2. Branch-specific implementation documentation is updated in the same branch and workstream as the implementation.
3. Global decisions, changes to branch ownership, PR lineage or cross-branch status are propagated to `master` through a separate, reviewable PR.
4. Global and branch documentation PRs may be separate; do not force a merge order that creates false implementation claims.
5. Documentation propagation is not permission to copy code or commits between divergent branches.
6. Do not merge, rebase, cherry-pick, retarget, close or delete branches/PRs without explicit authorization.
7. Preserve the full head/base relationship of existing PRs, including stacked PRs.
8. A PR being open or green does not mean it is approved or merged.
9. A passing CI run applies only to the exact commit it tested.
10. A task is not complete while required branch documentation or global-memory impact remains unresolved.

## Documentation lifecycle

### Before work
- Read live `master/PROJECT_MEMORY.md`, the navigation/presentation `master/README.md`, and all applicable global governance documents.
- Identify the task-owning branch from live refs, PR lineage and task scope.
- Read the owning branch's `AGENTS.md`, README, project status and relevant plans.
- Verify the remote SHA and exact-head CI/review state.
- Stop and report material conflicts before dependent changes.

### During work
- Update the owning branch's documentation whenever scope, implementation, tests, validation or next steps change.
- Keep `docs/project-status.md` concise and factual; detailed history belongs in the relevant plan/changelog.
- Distinguish implemented, approved-but-not-implemented, pending, deferred and not-validated states.
- Do not copy global governance into a branch as an independent authority; link to `master`.

### At closeout
- Verify the branch documentation against code/configuration and exact-SHA CI.
- Determine whether the global map, decision index, branch ownership or PR relationships changed.
- If yes, open/update a separate PR to `master`.
- Verify all relevant links and record the exact branch SHA.
- Report any source that could not be checked; never claim full synchronization without evidence.

## Conflict protocol

When sources disagree:

1. Stop the action that depends on the disputed fact.
2. Record the exact branch, SHA, file, ADR and PR references.
3. Check whether a later approved ADR explicitly supersedes an earlier one.
4. Inspect the actual code/configuration on the owning branch.
5. Classify the conflict as stale documentation, approved-but-not-implemented, implementation drift, branch divergence, or ambiguous approval.
6. Propose the smallest safe correction.
7. Ask the repository owner when approval or scope cannot be established.

Never resolve a conflict merely by choosing the newest timestamp, `master`, the default branch, or the branch with the largest commit count.
