# Contributing to AI-Gateway

Thank you for your interest in AI-Gateway. This repository uses a two-layer
governance model, so please identify the correct branch before starting work.

## Before you start

1. Read the root [`README.md`](README.md) and the governance documents it links
   to, especially:
   - [`docs/governance/CURRENT-STATE.md`](docs/governance/CURRENT-STATE.md)
   - [`docs/governance/BRANCH-STRATEGY.md`](docs/governance/BRANCH-STRATEGY.md)
   - [`docs/governance/DEVELOPMENT-RULES.md`](docs/governance/DEVELOPMENT-RULES.md)
   - [`docs/governance/DOCUMENTATION-SYNC.md`](docs/governance/DOCUMENTATION-SYNC.md)
   - [`docs/governance/DECISION-INDEX.md`](docs/governance/DECISION-INDEX.md)
2. Read [`AGENTS.md`](AGENTS.md). Its preflight and documentation closeout rules
   apply to every task and continuation.
3. Confirm the task-owning branch from live GitHub refs and pull-request
   lineage. `master` is the global memory and governance branch; it is not
   automatically the implementation branch.
4. Inspect open pull requests involving that branch, including head/base
   relationships and checks for the exact head SHA. Preserve stacked pull
   requests.

Do not merge, rebase, cherry-pick, reset, force-push, retarget, close or delete
existing branches or pull requests without explicit authorization from the
repository owner.

## Security issues

Do not report vulnerabilities or exposed secrets in public issues or pull
requests. Follow [`SECURITY.md`](SECURITY.md) and use GitHub private
vulnerability reporting. Never commit real provider credentials, Gateway API
keys, tokens or other secrets.

## Changes

- Keep each pull request limited to one coherent workstream.
- Write all code in English, including identifiers, comments, XML
  documentation, error messages and test names.
- Keep secrets out of source control and browser-visible configuration.
- Update the owning branch's `docs/project-status.md` and relevant plans when
  implementation, scope, validation or next steps change.
- If global decisions, branch ownership, pull-request lineage or cross-branch
  status change, update the global memory in a separate reviewable pull request
  to `master`, following the documentation synchronization contract.
- Do not claim CI is green except for the exact commit SHA that the checks
  tested.
- Clearly distinguish implemented, approved, in-progress, pending, deferred and
  not-validated work. An open or green pull request is not automatically
  approved or merged.

## Pull requests

Use the pull-request template and include:

- the owning branch and the reason for the change;
- the exact head SHA and relevant check results;
- documentation and status updates;
- validation performed and validation intentionally deferred;
- any effect on stacked pull requests or branch relationships.

Real provider credentials, OAuth and production validation belong to their
designated validation phase and must not be introduced merely to make a pull
request pass.
