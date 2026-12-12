using AiGateway.GitHubWorkflowMcp.Validation;
using Xunit;

namespace AiGateway.Tests;

public sealed class WorkflowRefValidatorTests
{
    [Theory]
    [InlineData("integration/consolidated")]
    [InlineData("feature/models-dev-catalog-persistence")]
    [InlineData("security/ci-hardening-2026-12-11")]
    [InlineData("a21ffa00dca70438e3994393df220b1250fb369f")]
    public void Validate_accepts_approved_branch_names_and_full_commit_shas(string targetRef)
    {
        Assert.Equal(targetRef, WorkflowRefValidator.Validate(targetRef));
    }

    [Theory]
    [InlineData("main")]
    [InlineData("refs/heads/integration/consolidated")]
    [InlineData("feature/../main")]
    [InlineData("feature//invalid")]
    [InlineData("feature/.hidden")]
    [InlineData("feature/trailing.")]
    [InlineData("feature/name.lock")]
    [InlineData("feature/name with spaces")]
    [InlineData("0123456789abcdef")]
    public void Validate_rejects_unapproved_or_invalid_refs(string targetRef)
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(targetRef));
    }

    [Fact]
    public void Validate_rejects_empty_ref()
    {
        Assert.Throws<ArgumentException>(() => WorkflowRefValidator.Validate(string.Empty));
    }
}
