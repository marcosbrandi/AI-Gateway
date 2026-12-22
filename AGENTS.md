# Repository agent instructions

The canonical global repository memory is `PROJECT_MEMORY.md` on `master`. The root `README.md` is the product presentation and navigation entry point. Before every task or continuation, including a short “Siga”, read `PROJECT_MEMORY.md`, `README.md` and the applicable `docs/governance/` documents.

## Mandatory preflight

1. Confirm repository and task.
2. Read `README.md` and:
   - `docs/governance/CURRENT-STATE.md`
   - `docs/governance/BRANCH-STRATEGY.md`
   - `docs/governance/DEVELOPMENT-RULES.md`
   - `docs/governance/DOCUMENTATION-SYNC.md`
   - `docs/governance/DECISION-INDEX.md`
   - applicable ADRs.
3. Identify the task-owning branch from live GitHub refs, task scope and PR lineage. Do not assume `master` is the implementation branch.
4. Read the exact live remote HEAD SHA and inspect all open PRs involving the branch, including head/base, review state and CI for the exact SHA. Preserve stacked PRs.
5. Read the owning branch's `AGENTS.md`, README, `docs/project-status.md` and relevant plans.
6. Inspect code/configuration and verify claims against the owning branch.
7. Stop and report material contradictions before dependent work.

## Remote-only repository operation

- Use live remote GitHub refs and files as the source of truth.
- Do not require, request or infer the user's local branch, local HEAD, ahead/behind count, working-tree state, untracked files or local modifications.
- Do not ask for local Git commands as a precondition for remote work.
- Never claim the user's local checkout is synchronized or clean.

## Change and synchronization rules

- Work only on the explicitly assigned branch.
- Keep implementation documentation on the owning branch.
- Update branch status and relevant plans whenever implementation, scope, validation or next steps change.
- Update global memory through a separate reviewable PR to `master` when a material cross-branch fact changes, per the canonical materiality rule in `docs/governance/DOCUMENTATION-SYNC.md` §5A (adopted 2026-12-12). Propagation may be grouped at the milestone/handoff; a no-change conclusion is recorded in the task report, without empty commits.
- Never synchronize divergent branches implicitly. Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or delete branches/PRs without explicit authorization.
- Preserve stacked PR relationships.
- Do not claim CI is green except for the exact SHA it tested.
- An approved ADR is not implemented until code/configuration evidence confirms it.
- Defer credentialed external services and production validation to their designated phase.
- Diagnose root cause and wider impact before retrying failures.

## Mandatory closeout

Before declaring work complete, follow `docs/governance/DOCUMENTATION-SYNC.md`. Verify branch documentation against code and exact-SHA CI, assess global-memory impact, check links/PR lineage, and report branch, SHA, changed files, evidence and unresolved items. A task is not complete while required documentation remains stale.

## Local execution safety

- If you start a local Aspire stack, development server, debugger-attached process or other long-running process to verify work, stop the processes you started when the verification is complete.
- Before stopping anything that may already have been running for the user, ask first. Never terminate the user's existing processes as cleanup.

## UI standard — shared across the ecosystem (owner, 2026-12-17)

All of the owner's projects follow the same MudBlazor UI pattern:

- MudBlazor is the component library for pages, layouts, navigation, forms, tables, dialogs and dashboard visualizations.
- The home page is a MudBlazor dashboard component — statistics with charts and stat cards, expandable and filterable, with drill-down — not a static landing page.
- The app bar shows the logged-in user icon/menu at the top-right (profile, settings, sign out). Before Auth-Gateway login lands, the Development-only admin-mode toggle occupies that role; afterwards the logged-in role decides what is editable.
- Same pages, routes and endpoints for Admin, regular user and Visitor — the only difference is what is editable or shown; never a separate admin area.
- All code and UI text in English, always and without exception; localization is a future stage.

- Technical reference for evaluating Blazor dashboard/component libraries: https://adminlte.io/blog/blazor-admin-dashboard-templates/ — evaluate and suggest libraries from it when dashboard work comes up. MudBlazor remains the ecosystem standard unless the owner decides otherwise. Candidates worth evaluating: Radzen (charts/data grid), ApexCharts-style charts, and TabBlazor shell/layout ideas. Premium templates are visual reference only; no adoption without an explicit owner decision.
- Visual template reference: https://mudblazorwithjwt.azurewebsites.net/personal/dashboard — dashboard shell (app bar with user avatar/menu top-right, left navigation drawer with sections, breadcrumb, stat cards/charts) and its login component (centered Sign In card) as template references.
