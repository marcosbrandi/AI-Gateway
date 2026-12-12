using System.Net.Http.Json;
using System.Text.Json;
using AiGateway.GitHubWorkflowMcp.Configuration;
using AiGateway.GitHubWorkflowMcp.Validation;
using Microsoft.Extensions.Options;

namespace AiGateway.GitHubWorkflowMcp.Services;

public sealed class GitHubActionsClient(
    IHttpClientFactory httpClientFactory,
    GitHubAppTokenProvider tokenProvider,
    IOptions<GitHubAppOptions> options)
{
    private const string DispatchWorkflowFile = "validate-selected-models-dev.yml";
    private static readonly HashSet<string> RerunnableWorkflowPaths = new(StringComparer.Ordinal)
    {
        ".github/workflows/build.yml",
        ".github/workflows/documentation-governance.yml",
        ".github/workflows/freellm-diff-validation.yml",
        ".github/workflows/validate-selected-models-dev.yml"
    };

    private readonly GitHubAppOptions _options = options.Value;

    public async Task<string> DispatchValidationAsync(string targetRef, CancellationToken cancellationToken)
    {
        var safeRef = WorkflowRefValidator.Validate(targetRef);
        var body = new
        {
            // workflow_dispatch must target the default branch; the workflow's own input selects the code ref.
            @ref = "main",
            inputs = new Dictionary<string, string> { ["ref"] = safeRef }
        };

        using var request = await CreateRequestAsync(
            HttpMethod.Post,
            $"actions/workflows/{DispatchWorkflowFile}/dispatches",
            cancellationToken);
        request.Content = JsonContent.Create(body);

        using var response = await GetClient().SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return $"GitHub accepted validation for '{safeRef}'. The workflow run is queued; use list_validation_runs with the same ref to follow it.";
    }

    public async Task<string> ListValidationRunsAsync(
        string targetRef,
        int limit,
        CancellationToken cancellationToken)
    {
        var safeRef = WorkflowRefValidator.Validate(targetRef);
        var boundedLimit = Math.Clamp(limit, 1, 25);
        var path = $"actions/workflows/{DispatchWorkflowFile}/runs?branch=main&event=workflow_dispatch&per_page={boundedLimit}";
        using var request = await CreateRequestAsync(HttpMethod.Get, path, cancellationToken);
        using var response = await GetClient().SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var runs = document.RootElement.GetProperty("workflow_runs")
            .EnumerateArray()
            .Where(run => (GetString(run, "display_title") + GetString(run, "run_name")).Contains(safeRef, StringComparison.Ordinal))
            .Select(MapRun)
            .ToArray();

        return runs.Length == 0
            ? $"No manual validation run for '{safeRef}' was found in the latest {boundedLimit} workflow runs."
            : JsonSerializer.Serialize(runs, new JsonSerializerOptions { WriteIndented = true });
    }

    public async Task<string> GetWorkflowRunAsync(long runId, CancellationToken cancellationToken)
    {
        if (runId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(runId), "Workflow run ID must be positive.");
        }

        using var request = await CreateRequestAsync(HttpMethod.Get, $"actions/runs/{runId}", cancellationToken);
        using var response = await GetClient().SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(MapRun(document.RootElement), new JsonSerializerOptions { WriteIndented = true });
    }

    public async Task<string> RerunWorkflowAsync(long runId, CancellationToken cancellationToken)
    {
        if (runId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(runId), "Workflow run ID must be positive.");
        }

        using var detailsRequest = await CreateRequestAsync(HttpMethod.Get, $"actions/runs/{runId}", cancellationToken);
        using var detailsResponse = await GetClient().SendAsync(detailsRequest, cancellationToken);
        await EnsureSuccessAsync(detailsResponse, cancellationToken);

        await using var stream = await detailsResponse.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var run = document.RootElement;
        var workflowPath = GetString(run, "path").Split('@', 2)[0];
        var status = GetString(run, "status");

        if (!RerunnableWorkflowPaths.Contains(workflowPath))
        {
            throw new InvalidOperationException(
                "This workflow is not in the safe rerun allowlist. FreeLLM baseline scans and GHCR publication are intentionally excluded.");
        }

        if (!string.Equals(status, "completed", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only completed workflow runs can be rerun.");
        }

        var conclusion = GetString(run, "conclusion");
        if (conclusion is not ("failure" or "startup_failure" or "cancelled" or "timed_out" or "action_required"))
        {
            throw new InvalidOperationException("Only unsuccessful workflow runs can be rerun.");
        }

        using var rerunRequest = await CreateRequestAsync(HttpMethod.Post, $"actions/runs/{runId}/rerun", cancellationToken);
        using var rerunResponse = await GetClient().SendAsync(rerunRequest, cancellationToken);
        await EnsureSuccessAsync(rerunResponse, cancellationToken);
        return $"GitHub accepted a full rerun of workflow run {runId} ({workflowPath}).";
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method,
        string path,
        CancellationToken cancellationToken)
    {
        var token = await tokenProvider.GetInstallationTokenAsync(cancellationToken);
        var request = new HttpRequestMessage(method, $"repos/{_options.Owner}/{_options.Repository}/{path}");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private HttpClient GetClient() => httpClientFactory.CreateClient("GitHubApi");

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new InvalidOperationException(
            $"GitHub Actions API returned HTTP {(int)response.StatusCode}: {body}");
    }

    private static WorkflowRunSummary MapRun(JsonElement run) => new(
        GetLong(run, "id"),
        GetString(run, "name"),
        GetString(run, "display_title"),
        GetString(run, "status"),
        GetString(run, "conclusion"),
        GetString(run, "head_branch"),
        GetString(run, "head_sha"),
        GetString(run, "event"),
        GetString(run, "html_url"),
        GetString(run, "created_at"),
        GetString(run, "updated_at"));

    private static string GetString(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private static long GetLong(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.TryGetInt64(out var number)
            ? number
            : 0;

    private sealed record WorkflowRunSummary(
        long Id,
        string Workflow,
        string Title,
        string Status,
        string? Conclusion,
        string WorkflowSourceBranch,
        string WorkflowSourceSha,
        string Event,
        string Url,
        string CreatedAt,
        string UpdatedAt);
}
