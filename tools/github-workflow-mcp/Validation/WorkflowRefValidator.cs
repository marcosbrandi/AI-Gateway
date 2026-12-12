using System.Text.RegularExpressions;

namespace AiGateway.GitHubWorkflowMcp.Validation;

public static partial class WorkflowRefValidator
{
    private static readonly string[] AllowedPrefixes =
    [
        "integration/",
        "feature/",
        "fix/",
        "security/",
        "ci/",
        "foundation/",
        "deployment/",
        "governance/",
        "research/"
    ];

    public static string Validate(string targetRef)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetRef);

        if (Regex.IsMatch(targetRef, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
        {
            return targetRef;
        }

        if (!AllowedPrefixes.Any(prefix => targetRef.StartsWith(prefix, StringComparison.Ordinal)))
        {
            throw new ArgumentException(
                "Only approved implementation and review branch prefixes, or a full 40-character commit SHA, are accepted.",
                nameof(targetRef));
        }

        if (!BranchCharactersRegex().IsMatch(targetRef)
            || targetRef.Contains("//", StringComparison.Ordinal)
            || targetRef.Contains("..", StringComparison.Ordinal)
            || targetRef.EndsWith("/", StringComparison.Ordinal)
            || targetRef.EndsWith(".", StringComparison.Ordinal)
            || targetRef.Contains("@{", StringComparison.Ordinal)
            || targetRef.Split('/').Any(segment =>
                segment.Length == 0
                || segment is "." or ".."
                || segment.StartsWith(".", StringComparison.Ordinal)
                || segment.EndsWith(".", StringComparison.Ordinal)
                || segment.EndsWith(".lock", StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("The requested branch name is not a valid safe Git ref.", nameof(targetRef));
        }

        return targetRef;
    }

    [GeneratedRegex("^[A-Za-z0-9][A-Za-z0-9._/-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex BranchCharactersRegex();
}
