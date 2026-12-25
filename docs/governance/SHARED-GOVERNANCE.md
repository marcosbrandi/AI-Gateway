# Shared Governance Adoption

**Status:** Adopted and validated (v1.3.0).  
**Adoption date:** 2026-12-23  
**Governance repository:** https://github.com/marcosbrandi/Repo-Governance  
**Published release alias:** `v1.3.0`  
**Authoritative governance commit:** `6658389af2e8bab1068c8750d64e3de2bc73277e`

## v1.3.0 adoption evidence

- Adoption PR: [#108](https://github.com/marcosbrandi/AI-Gateway/pull/108) (squash-merged into `master`).
- Merge commit: [`c7a679a506eb78fd438c91d009632b22b94ceaf7`](https://github.com/marcosbrandi/AI-Gateway/commit/c7a679a506eb78fd438c91d009632b22b94ceaf7).
- Post-merge validation: [Global Governance workflow run #51427974280](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51427974280) succeeded on the exact merge commit SHA above.
- Automated source-branch cleanup: [workflow run #51428100497](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51428100497) succeeded; a subsequent branch lookup confirmed that the adoption source branch is absent.

## Adopted v1.5.0 baseline

- **Adopted release:** [`v1.5.0`](https://github.com/marcosbrandi/Repo-Governance/releases/tag/v1.5.0).
- **Authoritative governance commit:** [`40defd73fb4fbb11e5aa0f53969fd5989dab745b`](https://github.com/marcosbrandi/Repo-Governance/commit/40defd73fb4fbb11e5aa0f53969fd5989dab745b).
- **Normative requirement:** [Decision 0007 — Verify GitHub workflow event identity](https://github.com/marcosbrandi/Repo-Governance/blob/40defd73fb4fbb11e5aa0f53969fd5989dab745b/docs/decisions/0007-github-workflow-event-identity.md), incorporated into [Normative Process Verification](https://github.com/marcosbrandi/Repo-Governance/blob/40defd73fb4fbb11e5aa0f53969fd5989dab745b/docs/governance/PROCESS-VERIFICATION.md).
- **Adoption PR:** this repository's baseline-adoption PR has been merged into `master`.
- **Merge commit:** `8ebc92e4ed8d69a8cfd0ebdc74ccd43cb3e91031`.
- **Exact-merge-SHA validation:** [workflow run #51717019808](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51717019808) completed successfully against the merge commit above.
- **Source-branch cleanup:** [workflow run #51717058824](https://github.com/marcosbrandi/AI-Gateway/actions/runs/51717058824) completed successfully; the adoption source branch was confirmed absent.
- **Status:** adopted and validated. This repository now records Repo-Governance v1.5.0 as its shared-process baseline.

## Applicable shared documents

All references below are pinned to the exact adopted governance commit:

- [Repository adoption policy](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/adoption/REPOSITORY-ADOPTION.md)
- [Shared roadmap-maintenance process](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/ROADMAP-MAINTENANCE.md)
- [Branch lifecycle](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/BRANCH-LIFECYCLE.md)
- [Normative process verification](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/PROCESS-VERIFICATION.md)
- [Versioning and publication policy](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/VERSIONING.md)

- [Roadmap-to-codebase reconciliation](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/ROADMAP-CODEBASE-RECONCILIATION.md)
- [Project documentation standard](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/PROJECT-DOCUMENTATION-STANDARD.md)
- [Documentation synchronization](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/DOCUMENTATION-SYNC.md)
- [Documentation validation](https://github.com/marcosbrandi/Repo-Governance/blob/6658389af2e8bab1068c8750d64e3de2bc73277e/docs/governance/DOCUMENTATION-VALIDATION.md)

## Project-owned artifact mapping

- **README summary:** `README.md on master`
- **Detailed roadmap:** `docs/project-roadmap.md on integration/consolidated`
- **Tracking issue:** Issue #94 on integration/consolidated

Implementation ownership remains on integration/consolidated; global repository memory is PROJECT_MEMORY.md on master. Do not conflate implementation-branch delivery with master.

## Adoption boundaries

This repository explicitly adopted the v1.3.0 baseline through the project-owned adoption pull request recorded below. The adoption is integrated into `master` and passed the required post-merge validation against the exact merge commit SHA. This repository retains ownership of its product scope, architecture, technical standards, priorities, estimates, acceptance criteria, issues, release decisions and delivery history.

The shared process requires the project to keep its own detailed roadmap, concise README summary and tracking issue synchronized; distinguish proposed, in-progress, integrated and validated work; and record exact branch/SHA, PR, exact-SHA CI and validation evidence for completed activities.

No other repository is made a dependency or authority by this adoption. Local naming and workflow details may differ as long as the shared minimum evidence and state distinctions are preserved.

## Documentation mapping

The shared documentation standard applies to project history and decision records as well as the roadmap and README. Preserve project-owned content and use the existing canonical locations; reconcile any gaps through project-owned follow-up work. This adoption record does not claim that every project documentation-standard requirement is already implemented or validated; those remain subject to this project's own roadmap and delivery process.

## Previous adoption validation evidence

The evidence below applies to the v1.0.0 adoption, not to this proposed upgrade.

- Adoption PR: #104 (squash-merged)
- Merge commit: `4a9f767ade9a7cfa52e6db99acb9d03b7a2b77e9`
- Post-merge CI: successful on the exact merge commit SHA

## Deviations

No intentional deviation from the shared process is recorded by this reference. Project-specific mappings and branch ownership above are not deviations; they preserve this repository's existing structure.
