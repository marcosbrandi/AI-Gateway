# ADR-002 — Repository Memory, Authority and Preflight

- **Status:** Approved
- **Decision date:** 2026-11-30
- **Scope:** Global repository governance and agent/contributor workflow
- **Approval:** Explicit authorization by the repository owner on 2026-11-30
- **Implementation:** This ADR records the approved policy. Enforcement in implementation branches is tracked separately.
- **Supersedes:** No earlier ADR

## Context

The repository has divergent branches with different responsibilities and different levels of implementation detail. The global README on `main` had become stale and incorrectly described the technology baseline and active branch. The consolidated implementation branch contains authoritative implementation details that are not present in `main`.

A single document or branch cannot be treated as the authority for every category of information.

## Decision

1. `main` owns global repository memory, governance rules, the global decision index and global ADRs.
2. Each implementation branch owns its code, configuration, CI evidence, project status and detailed technical documentation within its assigned scope.
3. The active task branch must be explicitly identified and revalidated before every task.
4. The repository owner has final approval authority for global decisions. Reviewers may advise but are not delegated approval authority unless explicitly designated.
5. Approved global decisions are propagated to `main` through a reviewable PR. Do not synchronize branches implicitly.
6. Global ADR IDs are unique, permanent and never reused or renumbered, including for rejected proposals.
7. An approved decision is not considered implemented until code/configuration evidence confirms it.
8. Conflicts must be investigated using branch, SHA, ADR, PR and implementation evidence. Do not resolve them solely by recency, default-branch status or commit count.
9. Mandatory preflight includes repository, branch, HEAD, working-tree status, open PRs, branch instructions, global governance, relevant technical documents and code/configuration verification.
10. If local working-tree state or other required evidence cannot be inspected, state the limitation and do not claim verification.

## Consequences

- Global governance and implementation documentation are intentionally separate.
- A branch-specific decision does not become global without explicit approval.
- Global decision propagation is reviewable and traceable.
- CI can validate mechanical documentation consistency, but semantic approval and architectural correctness remain review responsibilities.
