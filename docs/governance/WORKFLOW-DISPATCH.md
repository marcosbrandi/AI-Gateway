# Triggering selected-ref validation from a pull request

The GitHub Actions workflow **Validate selected models.dev branch** can be triggered from a PR conversation without using the Actions UI or a separate MCP host.

## Command

Add a top-level PR conversation comment containing exactly:

```text
/validate-models-dev <40-character-commit-sha>
```

Replace the placeholder with the full commit SHA to validate. The command must be the entire comment; extra text is rejected.

## Authorization and safety

- Only a comment authored by the repository owner is accepted.
- The comment must be on an open pull request in this repository, not an ordinary issue.
- The command accepts only a full 40-character hexadecimal commit SHA, not a branch name or arbitrary input.
- The workflow is loaded from the default branch (`master`) and checks out the exact requested commit.
- It records the resolved checkout SHA in the run log before building.
- It runs restore, build, tests, research-script validation, Compose validation and local API/Admin image builds.
- It does not publish GHCR images, deploy, run migrations or update the FreeLLM baseline.

The same workflow remains available through `workflow_dispatch` for maintainers who prefer the Actions UI and need to validate a branch name.

## Using it from ChatGPT

The connected GitHub app can add a top-level PR comment. Ask ChatGPT to post the command above to the target PR, supplying the exact commit SHA. Then inspect the resulting Actions run and verify its recorded checkout SHA before treating the result as validation evidence.

The comment is a visible PR conversation entry. Do not use this command on a PR unless you intend to start the full validation workflow.
