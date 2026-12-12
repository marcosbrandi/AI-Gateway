using AiGateway.GitHubWorkflowMcp.Validation;
using Xunit;

namespace AiGateway.GitHubWorkflowMcp.Tests.Validation;

public sealed class WorkflowRefValidatorTests
{
    [Theory]
    [InlineData("integration/consolidated")]
    [InlineData("feature/models-dev-catalog-persistence")]
    [InlineData("fix/pr15-review-followups")]
    [InlineData("security/ci-hardening-2026-12-11")]
    [InlineData("ci/efficiency-2026-12-11")]
    [InlineData("foundation/architecture")]
    [InlineData("deployment/contabo")]
    [InlineData("governance/consolidated-memory-sync")]
    [InlineData("research/freellm")]
    public void Validate_accepts_approved_branch_prefixes(string targetRef)
    {
        Assert.Equal(targetRef, WorkflowRefValidator.Validate(targetRef));
    }

    [Fact]
    public void Validate_accepts_full_commit_sha()
    {
        const string sha = "ab3a55e019b727b59159267cefe3ef7cecbeff5b";
        Assert.Equal(sha, WorkflowRefValidator.Validate(sha));
    }

    [Theory]
    [InlineData("main")]
    [InlineData("refs/heads/integration/consolidated")]
    [InlineData("users/marcos/feature")]
    [InlineData("integration/../main")]
    [InlineData("integration//branch")]
    [InlineData("integration/branch.lock")]
    [InlineData("integration/branch.")]
    [InlineData("integration/branch@{1}")]
    [InlineData("integration/branch;echo")]
    public void Validate_rejects_unapproved_or_invalid_refs(string targetRef)
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(targetRef));
    }

    [Fact]
    public void Validate_rejects_empty_ref()
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(" "));
    }
}
