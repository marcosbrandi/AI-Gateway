# Shared Governance Adoption

**Status:** Validated; adoption integrated and exact-merge-SHA CI passed.  
**Adoption date:** 2026-12-22  
**Governance repository:** https://github.com/marcosbrandi/Repo-Governance  
**Published release alias:** `v1.0.0`  
**Authoritative governance commit:** `e12aed26b352e46977479e3fa96b1832076bc7b1`

## Applicable shared documents

All references below are pinned to the exact adopted governance commit:

- [Repository adoption policy](https://github.com/marcosbrandi/Repo-Governance/blob/e12aed26b352e46977479e3fa96b1832076bc7b1/docs/adoption/REPOSITORY-ADOPTION.md)
- [Shared roadmap-maintenance process](https://github.com/marcosbrandi/Repo-Governance/blob/e12aed26b352e46977479e3fa96b1832076bc7b1/docs/governance/ROADMAP-MAINTENANCE.md)
- [Versioning and publication policy](https://github.com/marcosbrandi/Repo-Governance/blob/e12aed26b352e46977479e3fa96b1832076bc7b1/docs/governance/VERSIONING.md)

## Project-owned artifact mapping

- **README summary:** `README.md on master`
- **Detailed roadmap:** `docs/project-roadmap.md on integration/consolidated`
- **Tracking issue:** Issue #94 on integration/consolidated

Implementation ownership remains on integration/consolidated; global repository memory is PROJECT_MEMORY.md on master. Do not conflate implementation-branch delivery with master.

## Adoption boundaries

This adoption shares only the roadmap-maintenance and publication processes described by the pinned documents. This repository retains ownership of its product scope, architecture, technical standards, priorities, estimates, acceptance criteria, issues, release decisions and delivery history.

The shared process requires the project to keep its own detailed roadmap, concise README summary and tracking issue synchronized; distinguish proposed, in-progress, integrated and validated work; and record exact branch/SHA, PR, exact-SHA CI and validation evidence for completed activities.

No other repository is made a dependency or authority by this adoption. Local naming and workflow details may differ as long as the shared minimum evidence and state distinctions are preserved.

## Validation evidence

- Adoption PR: #104 (squash-merged)
- Merge commit: `4a9f767ade9a7cfa52e6db99acb9d03b7a2b77e9`
- Post-merge CI: successful on the exact merge commit SHA

## Deviations

No intentional deviation from the shared process is recorded by this reference. Project-specific mappings and branch ownership above are not deviations; they preserve this repository's existing structure.
