[CmdletBinding()]
param(
    [string] $BaseSha,
    [string] $HeadSha
)

$ErrorActionPreference = "Stop"

$requiredFiles = @(
    "README.md",
    "AGENTS.md",
    "docs/project-status.md",
    "docs/README.md"
)

foreach ($path in $requiredFiles) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required repository memory/documentation file is missing: $path"
    }
}

$readme = Get-Content -LiteralPath "README.md" -Raw
$agents = Get-Content -LiteralPath "AGENTS.md" -Raw
$status = Get-Content -LiteralPath "docs/project-status.md" -Raw

if ($readme -notmatch "Repository memory and branch handoff" -or
    $readme -notmatch "main/README\.md" -or
    $readme -notmatch "DOCUMENTATION-SYNC\.md") {
    throw "Branch README must identify the global memory and documentation synchronization contract."
}

if ($agents -notmatch "Mandatory preflight before every task or continuation" -or
    $agents -notmatch "Mandatory documentation closeout" -or
    $agents -notmatch "DOCUMENTATION-SYNC\.md") {
    throw "AGENTS.md must require global-memory preflight and documentation closeout."
}

if ($status -notmatch "(?m)^\*\*Last updated:\*\*" -or
    $status -notmatch "(?m)^\*\*Active work branch:\*\*") {
    throw "docs/project-status.md must state its update date and owning branch."
}

if ([string]::IsNullOrWhiteSpace($BaseSha) -xor [string]::IsNullOrWhiteSpace($HeadSha)) {
    throw "BaseSha and HeadSha must either both be supplied or both be omitted."
}

if ($BaseSha -and $HeadSha) {
    $changedFiles = @(git diff --name-only "$BaseSha...$HeadSha")
    if ($LASTEXITCODE -ne 0) {
        throw "Unable to calculate the pull-request file diff."
    }

    $implementationChanges = @($changedFiles | Where-Object {
        $_ -match '^(src|deploy|tools)/' -or
        $_ -match '^(AiGateway\.sln|global\.json|Directory\.[^/]+)$' -or
        $_ -match '^\.github/workflows/'
    })

    if ($implementationChanges.Count -gt 0 -and
        $changedFiles -notcontains "docs/project-status.md") {
        $sample = ($implementationChanges | Select-Object -First 10) -join ", "
        throw "Implementation/configuration changed without updating docs/project-status.md. Changed paths include: $sample"
    }
}

Write-Host "Documentation contract passed."
Write-Host "- Required branch memory files exist."
Write-Host "- README links to global memory and synchronization policy."
Write-Host "- AGENTS.md enforces preflight and closeout."
Write-Host "- Project status includes date and owning branch."
if ($BaseSha -and $HeadSha) {
    Write-Host "- Pull-request diff checked for project-status updates."
}
