using System.ComponentModel;
using AiGateway.GitHubWorkflowMcp.Services;
using ModelContextProtocol.Server;

namespace AiGateway.GitHubWorkflowMcp.Tools;

[McpServerToolType]
public sealed class GitHubActionsTools(GitHubActionsClient actionsClient)
{
    [McpServerTool(Name = "validate_branch"), Description("Dispatches the repository's approved manual validation workflow for an implementation branch or exact commit SHA. It builds/tests the selected ref without publishing images or deploying.")]
    public Task<string> ValidateBranch(
        [Description("Branch name such as integration/models-dev-catalog-reconciliation, or a full 40-character commit SHA.")] string targetRef,
        CancellationToken cancellationToken) =>
        actionsClient.DispatchValidationAsync(targetRef, cancellationToken);

    [McpServerTool(Name = "list_validation_runs"), Description("Lists recent manual validation runs for the exact target branch or commit SHA.")]
    public Task<string> ListValidationRuns(
        [Description("The same branch name or commit SHA supplied to validate_branch.")] string targetRef,
        [Description("Maximum number of recent runs to inspect (1-25).")] int limit,
        CancellationToken cancellationToken) =>
        actionsClient.ListValidationRunsAsync(targetRef, limit, cancellationToken);

    [McpServerTool(Name = "get_workflow_run"), Description("Returns run status and conclusion. The reported branch and SHA identify the workflow source ref; for manual dispatch the selected implementation ref is shown in the run title and its resolved checkout SHA must be verified in the workflow logs.")]
    public Task<string> GetWorkflowRun(
        [Description("Numeric GitHub Actions run ID.")] long runId,
        CancellationToken cancellationToken) =>
        actionsClient.GetWorkflowRunAsync(runId, cancellationToken);

    [McpServerTool(Name = "rerun_workflow"), Description("Reruns a completed GitHub Actions run only when its workflow is on the safe allowlist. GHCR publication and FreeLLM baseline scans are blocked.")]
    public Task<string> RerunWorkflow(
        [Description("Numeric GitHub Actions run ID.")] long runId,
        CancellationToken cancellationToken) =>
        actionsClient.RerunWorkflowAsync(runId, cancellationToken);
}
