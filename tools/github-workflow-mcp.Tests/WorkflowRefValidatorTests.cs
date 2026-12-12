using AiGateway.GitHubWorkflowMcp.Validation;
using Xunit;

namespace AiGateway.GitHubWorkflowMcp.Tests;

public sealed class WorkflowRefValidatorTests
{
    [Theory]
    [InlineData("integration/consolidated")]
    [InlineData("integration/models-dev-catalog-reconciliation")]
    [InlineData("feature/models-dev-catalog-persistence")]
    [InlineData("feature/auth-gateway-integration")]
    [InlineData("fix/pr15-review-followups")]
    [InlineData("security/ci-hardening-2026-12-11")]
    [InlineData("ci/efficiency-2026-12-11")]
    [InlineData("foundation/architecture")]
    [InlineData("deployment/contabo")]
    [InlineData("governance/consolidated-memory-sync")]
    [InlineData("governance/post-pr23-memory-snapshot")]
    [InlineData("research/freellm")]
    [InlineData("0123456789abcdef0123456789abcdef01234567")]
    public void Validate_accepts_approved_branch_prefixes_and_full_commit_shas(string targetRef)
    {
        Assert.Equal(targetRef, WorkflowRefValidator.Validate(targetRef));
    }

    [Theory]
    [InlineData("main")]
    [InlineData("refs/heads/integration/branch")]
    [InlineData("users/marcos/feature")]
    [InlineData("integration/../main")]
    [InlineData("integration//branch")]
    [InlineData("integration/branch.lock")]
    [InlineData("integration/.hidden/branch")]
    [InlineData("integration/segment./branch")]
    [InlineData("integration/branch.")]
    [InlineData("integration/branch@{1}")]
    [InlineData("integration/branch?input=true")]
    [InlineData("integration/branch;echo")]
    [InlineData("unknown/branch")]
    [InlineData("0123456789abcdef")]
    public void Validate_rejects_unapproved_or_malformed_refs(string targetRef)
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(targetRef));
    }

    [Fact]
    public void Validate_rejects_empty_ref()
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(" "));
    }
}
