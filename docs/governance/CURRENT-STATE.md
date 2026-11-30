# AI-Gateway — Global Repository State

**Snapshot date:** 2026-11-30  
**Purpose:** Navigation and governance snapshot, not a substitute for live GitHub state.  
**Authority:** Implementation evidence is the code/configuration on the owning branch at a verified SHA. Reconfirm every SHA and PR before acting.

## Branch snapshot

| Ref | SHA at snapshot | Responsibility |
|---|---|---|
| `main` | `ff5b56d0d99cb36a8bd9e41281d7ca70660a7b67` (parent of this governance work) | Global repository memory, governance and decision index |
| `integration/consolidated` | `9e2e799701a646e3f4759c0193a7ae08d179dd6f` | Designated consolidated implementation workstream at snapshot |

These branches are highly divergent: at the snapshot, `integration/consolidated` was 892 commits ahead of `main`, while `main` was 19 commits ahead of `integration/consolidated`. This is not an instruction to merge or synchronize them.

The live refs must be checked before every task. The branch named here is not permanently assigned to all future work.

## Technology baseline

- .NET 11; SDK baseline `11.0.100`.
- .NET Aspire 17; package baseline `17.0.0`.
- Consolidated branch evidence: `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.github/workflows/build.yml`, and `docs/project-status.md`.

The exact consolidated HEAD had no CI run identified at the snapshot. Build #1166 passed on code commit `a5e30f0c5e2ba002f53cfdceb129bd450ee32cdd`; seven later commits changed documentation only. Do not report Build #1166 as a run against the later HEAD.

## Open pull requests at snapshot

| PR | Head → base | Snapshot status | Notes |
|---|---|---|---|
| [#13](https://github.com/marcosbrandi/AI-Gateway/pull/13) | `integration/free-hosting-architecture` → `foundation/architecture` | Open | Legacy architecture review gate; do not merge or retarget implicitly |
| [#14](https://github.com/marcosbrandi/AI-Gateway/pull/14) | `integration/models-dev-catalog-m6` → `integration/consolidated` | Draft | Catalog workstream |
| [#15](https://github.com/marcosbrandi/AI-Gateway/pull/15) | `feature/models-dev-catalog-persistence` → `integration/consolidated` | Draft | Catalog persistence |
| [#16](https://github.com/marcosbrandi/AI-Gateway/pull/16) | `fix/pr15-review-followups` → `feature/models-dev-catalog-persistence` | Draft | Follow-up branch for #15 |

At the snapshot, successful Build runs were found for the heads of #14 and #15. #16 had no workflow run found. These are historical observations, not current CI status.

## Working-tree limitation

This snapshot was verified through GitHub remote refs and file APIs. The user's local working tree was not accessible and therefore was not verified as clean or synchronized.

## Authority rules

- Implementation state: inspect code/config/workflows on the task-owning branch at its live SHA.
- Approved decisions: global ADRs in the decision index, with explicit approval and scope.
- Technical architecture: owning branch's technical documentation, consistent with approved ADRs.
- Global memory: this branch's README and governance documents; a navigation/decision summary, not an implementation oracle.
- Conversation summaries: discovery hints only; verify in the repository.

See [Branch Strategy](BRANCH-STRATEGY.md), [Development Rules](DEVELOPMENT-RULES.md), and [Decision Index](DECISION-INDEX.md).
