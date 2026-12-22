# Documentation and Persistent-Memory Synchronization Contract

**Applies to:** every branch and every task in this repository.  
**Global authority:** live `master/PROJECT_MEMORY.md` and `master/docs/governance/`; `master/README.md` is presentation/navigation only.  
**Implementation authority:** the owning branch's code/configuration and branch-specific documentation at a verified remote SHA.

This contract operationalizes ADR-002. It prevents global memory, branch status and PR history from drifting apart.

## 1. Required memory artifacts

### Global layer — `master`

Maintain:
- `PROJECT_MEMORY.md`: canonical global repository memory, purpose, branch map, PR lineage, cross-branch context and links to authoritative sources.
- `README.md`: concise product presentation and navigation; it links to `PROJECT_MEMORY.md` and detailed governance without duplicating global memory.
- `docs/governance/CURRENT-STATE.md`: dated snapshot of relevant branch SHAs, active PRs, head/base relationships, merged governance PRs and known validation boundaries.
- `docs/governance/BRANCH-STRATEGY.md`: which information belongs globally or to a branch, and how changes propagate.
- `docs/governance/DEVELOPMENT-RULES.md`: mandatory preflight, change discipline and closeout.
- `docs/governance/DECISION-INDEX.md` plus ADRs: globally approved decisions and their lifecycle.
- This document: the synchronization contract.

Global memory must remain a map and decision record, not a duplicate implementation manual.

### Branch layer — each task-owning branch

Maintain:
- `AGENTS.md`: mandatory branch workflow and safety rules; points to live global governance.
- `README.md`: branch purpose, scope, quick navigation and links to global memory.
- `docs/project-status.md`: current implemented state, exact evidence, pending/deferred work and next safe step.
- Relevant plans/architecture documents: detailed design, acceptance criteria, work-package progress and decision rationale.

A branch must not claim another branch's work as implemented. A feature PR being open does not mean its changes are present in the PR base or in `integration/consolidated`.

## 2. Preflight — before every task or continuation

1. Read live `master/PROJECT_MEMORY.md`, the navigation/presentation `master/README.md`, and the applicable global governance/ADRs.
2. Read the live remote HEAD SHA of the proposed task branch.
3. Inspect all open PRs involving that branch and preserve each actual head/base relationship.
4. Read the branch's `AGENTS.md`, README, project status and relevant plans.
5. Verify the implementation and CI claims against the exact remote SHA.
6. If any source conflicts, stop dependent work and record the discrepancy before editing.

This applies even when the user says only “Siga”, “continue” or gives a short follow-up. A previous conversation summary is not a substitute for this preflight.

## 3. Change-to-document mapping

| Change made | Required documentation review/update |
|---|---|
| Code/configuration behavior | Owning branch `docs/project-status.md`; relevant architecture/design doc |
| Work-package progress or acceptance result | Owning branch plan and project status |
| Test/CI/validation result | Owning branch project status with exact SHA and run link |
| Deferred external/API-key/production validation | Owning branch status and validation checklist; retain explicit boundary |
| New/changed technical decision | Owning branch decision/plan; global ADR only if global scope and owner-approved |
| Branch creation, retirement or ownership change | Global `CURRENT-STATE.md`, README branch map and owning branch handoff |
| PR creation, retargeting, stacking, merge or closure | Global `CURRENT-STATE.md` and branch-specific status where relevant |
| Cross-branch dependency or divergence change | Global branch map/status plus each affected owning branch's handoff |
| Global rule or repository architecture decision | Approved global ADR/index and global README/governance |

A documentation-only task must also update the relevant status and navigation when those documents would otherwise remain misleading.

## 4. Closeout checklist — mandatory before saying “done”

- [ ] The owning branch is still the intended branch and its live SHA is recorded.
- [ ] The code/configuration state matches the branch's project-status claims.
- [ ] Tests and CI are described only for the exact SHA they validated.
- [ ] The plan/checklist reflects completed, pending, deferred and rejected work accurately.
- [ ] The branch README and `AGENTS.md` do not contradict global governance.
- [ ] PR head/base relationships, draft/open/merged states and dependencies are correct.
- [ ] Global memory impact has been assessed; a separate PR to `master` exists if required.
- [ ] Links, paths, filenames, issue/PR references and ADR IDs resolve.
- [ ] Unavailable evidence and remaining uncertainty are explicitly stated.
- [ ] Final report names branch, exact SHA, changed documents, CI evidence and unresolved items.

Do not mark the task complete if a required documentation update is missing. Do not say “synchronized” merely because files were copied.

## 5. Propagation model — no implicit branch synchronization

1. Make implementation and branch-specific documentation changes on the owning branch.
2. If global memory changes, create a separate documentation/governance branch from the current `master` and open a PR targeting `master`.
3. Review the global PR for factual consistency with the owning branch's verified SHA and PR state.
4. Merge only through the repository owner's normal review/authorization process.
5. Do not merge, rebase, cherry-pick, force-push, retarget or copy commits between divergent implementation branches without explicit authorization.
6. A global PR may link to an unmerged implementation PR, but must label it as proposed/in progress and must never imply the implementation is already in the base branch.
7. After any relevant PR merge/closure, refresh the global snapshot from live GitHub state.

This is controlled documentation propagation, not automatic synchronization of source histories.

## 5A. Materiality-based cross-branch synchronization (adopted 2026-12-12)

This section is the canonical statement of the cross-branch synchronization rule adopted by the repository owner on 2026-12-12, replacing the stricter proposal in PR #31. `AGENTS.md`, `DEVELOPMENT-RULES.md` and `README.md` point here instead of restating it, so the rule cannot diverge between copies.

**Trigger — materiality, not commits.** Propagation to global memory is required when a material cross-branch fact changes:

- a pull request is merged, opened, closed, retargeted, or moves between Draft and ready;
- the head or base of an active workstream branch changes in a way that alters the branch/PR map;
- a CI verdict lands for an exact head SHA that global memory cites;
- a global decision is approved, superseded or rejected, or a workstream changes owner;
- a branch is created for a new workstream or retired.

Ordinary commits, work-in-progress pushes and micro-tasks that change none of the above do not trigger a governance PR.

**Propagation.** When triggered, update global memory through a separate reviewable PR to `master`: `PROJECT_MEMORY.md` for repository-wide context and cross-branch memory, `README.md` for product presentation/navigation, and `docs/governance/CURRENT-STATE.md` for the dated branch/PR/SHA/CI snapshot. for the dated branch/PR/SHA/CI snapshot. Propagation may be grouped at the milestone or handoff that completes the material change; it is not required inside every micro-task, but it must not be deferred to a future conversation or left for the owner to request.

**Placement and evidence.** Implementation detail stays on the owning branch; global memory is a concise index/snapshot that links to it, records exact SHAs, and cites CI evidence only for the exact SHA tested. Unmerged work is labelled in progress and never implied to be in its base branch.

**No-change record.** If a materiality check finds nothing global to update, record that conclusion in the task report only. Do not create empty commits or governance PRs to prove the check happened.

**Gate.** A task or milestone is not complete while material global memory is stale: either the propagation PR exists (merged, or open awaiting owner review with that state stated), or the task report records why no global change was required.

**Limits.** Documentation synchronization never authorizes merging, rebasing, cherry-picking, retargeting, force-pushing, closing or deleting implementation branches/PRs; those need their own explicit authorization. Never copy commits or files between divergent branches silently. A documentation-only commit does not inherit CI validation from an earlier SHA.

## 6. Status vocabulary

Use these terms consistently:
- **Implemented:** present in the named branch's code/configuration and supported by evidence.
- **Approved:** explicit owner-approved decision; may not yet be implemented.
- **In progress:** work exists on a named branch/PR but is not merged into the target branch.
- **Pending:** planned but not yet started or awaiting a stated dependency.
- **Deferred:** intentionally postponed, with the reason/boundary recorded.
- **Validated:** the stated test or operational validation passed for the exact named SHA/environment.
- **Not validated:** no evidence for the stated validation; never infer success from static review or a different SHA.

Do not use “complete” without naming the scope and evidence.

## 7. Conflict handling

When global memory, branch documentation, PR metadata and code disagree:
1. Stop the action that depends on the disputed information.
2. Capture branch names, SHAs, file paths, PR numbers and relevant ADRs.
3. Determine whether the issue is stale documentation, branch divergence, unmerged implementation, missing approval or implementation drift.
4. Correct the source document on its owning branch; update global memory separately if cross-branch facts changed.
5. Preserve history and do not erase commits or rewrite divergent branch histories to make documentation appear consistent.

If evidence cannot be retrieved, say so and leave the item unverified.

## 8. Enforcement coverage at the 2026-11-30 recovery snapshot

The policy applies repository-wide. Automated enforcement is being introduced branch by branch and must not be overstated:

- **Global `main`:** root `AGENTS.md` and this governance PR establish mandatory global-memory preflight and closeout once PR #19 is merged.
- **`integration/consolidated`:** PR #20 adds `.github/workflows/documentation-governance.yml` and `tools/validation/Validate-DocumentationSync.ps1`. The documentation-contract job and full Build #1401 passed on PR #20 code/documentation head `e455fa6c3f341d84f6cdd62bc7b671e3f4ef2f8f`. A later AGENTS.md process-safety update moved the live head to `0fa3580f39fbc28abe4a77afe60ef447173adda7`; no exact-head run was verified for that final documentation commit. The guard becomes part of the consolidated base when PR #20 is merged.
- **PR #15 / PR #16 stacked branches:** the validator/workflow exists on the live PR #15 base branch and on PR #16's head branch. The PR workflow checks out the exact PR head before validating branch README/AGENTS/status and the base-to-head diff. No successful documentation-guard run for PR #16's current head `34dd97ffa5f937708e07d70a19cca27c1f869d7a` was verified at this snapshot. Do not claim that PR #16 has passed the automated guard until an exact run is verified.
- **PR #13 / `foundation/architecture`:** branch-specific `AGENTS.md` on the PR #13 head enforces the manual preflight/closeout. No automated documentation guard has been added to its base branch in this recovery.
- **PR #14:** its target is `integration/consolidated`; it is covered by the consolidated guard after PR #20 is merged. Its branch-specific README, status and `AGENTS.md` were reconciled, but its exact updated head still requires CI.

The presence of a workflow file is not evidence that it ran. Always verify the run and exact commit. Until a guard is present in the PR's base branch and a successful run is visible, use the manual checklist as mandatory.


### Global `main` governance validation

- PR #33 introduces `.github/workflows/global-governance.yml` and `tools/validation/Validate-GlobalGovernance.ps1` for pull requests targeting `main` and pushes to `main`.
- The validator checks the required global memory/governance/ADR files, required governance references and sections, a dated `CURRENT-STATE.md` snapshot, and relative Markdown links across the root memory, governance documents and decision records. For pull requests it also inspects the exact base-to-head diff.
- The workflow uses runner-provided Git and PowerShell without third-party Actions. This is intentionally a **global documentation/governance check**, not an application Build/test workflow. Full application Build/test validation belongs to the implementation branch that contains `AiGateway.sln` and the application projects.
- PR #33 remains open; its exact-head workflow result must be verified before describing this guard as validated or merged.
