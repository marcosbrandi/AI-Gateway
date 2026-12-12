[CmdletBinding()]
param(
    [string] $BaseSha,
    [string] $HeadSha
)

$ErrorActionPreference = "Stop"
$repoRoot = (Get-Location).Path

$requiredFiles = @(
    "README.md",
    "AGENTS.md",
    "docs/governance/CURRENT-STATE.md",
    "docs/governance/BRANCH-STRATEGY.md",
    "docs/governance/DEVELOPMENT-RULES.md",
    "docs/governance/DOCUMENTATION-SYNC.md",
    "docs/governance/DECISION-INDEX.md",
    "docs/decisions/ADR-001-dotnet11-aspire17.md",
    "docs/decisions/ADR-002-repository-governance.md"
)

foreach ($path in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $repoRoot $path) -PathType Leaf)) {
        throw "Required global memory/governance file is missing: $path"
    }
}

$readme = Get-Content -LiteralPath (Join-Path $repoRoot "README.md") -Raw
$agents = Get-Content -LiteralPath (Join-Path $repoRoot "AGENTS.md") -Raw
$currentState = Get-Content -LiteralPath (Join-Path $repoRoot "docs/governance/CURRENT-STATE.md") -Raw
$developmentRules = Get-Content -LiteralPath (Join-Path $repoRoot "docs/governance/DEVELOPMENT-RULES.md") -Raw
$documentationSync = Get-Content -LiteralPath (Join-Path $repoRoot "docs/governance/DOCUMENTATION-SYNC.md") -Raw
$decisionIndex = Get-Content -LiteralPath (Join-Path $repoRoot "docs/governance/DECISION-INDEX.md") -Raw

foreach ($requiredReference in @(
    "CURRENT-STATE.md",
    "BRANCH-STRATEGY.md",
    "DEVELOPMENT-RULES.md",
    "DOCUMENTATION-SYNC.md",
    "DECISION-INDEX.md"
)) {
    if ($readme -notmatch [regex]::Escape($requiredReference)) {
        throw "Global README does not point to required governance document: $requiredReference"
    }
}

if ($agents -notmatch "Mandatory preflight" -or
    $agents -notmatch "DOCUMENTATION-SYNC\.md" -or
    $agents -notmatch "Mandatory closeout") {
    throw "Root AGENTS.md must require governance preflight and documentation closeout."
}

if ($developmentRules -notmatch "Remote-only operating model" -or
    $developmentRules -notmatch "Conflict and retry protocol") {
    throw "DEVELOPMENT-RULES.md is missing mandatory operating/conflict sections."
}

if ($documentationSync -notmatch "Required memory artifacts" -or
    $documentationSync -notmatch "Closeout checklist" -or
    $documentationSync -notmatch "Propagation model") {
    throw "DOCUMENTATION-SYNC.md is missing required synchronization-contract sections."
}

if ($decisionIndex -notmatch "ADR-001" -or
    $decisionIndex -notmatch "ADR-002") {
    throw "DECISION-INDEX.md must index ADR-001 and ADR-002."
}

if ($currentState -notmatch "(?m)^\*\*Snapshot date:\*\*\s+\d{4}-\d{2}-\d{2}") {
    throw "CURRENT-STATE.md must declare a dated repository snapshot."
}

$markdownFiles = @("README.md", "AGENTS.md")
$markdownFiles += @(
    Get-ChildItem -LiteralPath (Join-Path $repoRoot "docs/governance") -Filter "*.md" -File -Recurse |
        ForEach-Object { [IO.Path]::GetRelativePath($repoRoot, $_.FullName) }
)
$markdownFiles += @(
    Get-ChildItem -LiteralPath (Join-Path $repoRoot "docs/decisions") -Filter "*.md" -File -Recurse |
        ForEach-Object { [IO.Path]::GetRelativePath($repoRoot, $_.FullName) }
)

$brokenLinks = [System.Collections.Generic.List[string]]::new()
$linkPattern = '\[[^\]]+\]\((?<target>[^)\s]+)(?:\s+"[^"]*")?\)'

foreach ($relativeFile in $markdownFiles) {
    $sourcePath = Join-Path $repoRoot $relativeFile
    $sourceDirectory = Split-Path -Parent $sourcePath
    $content = Get-Content -LiteralPath $sourcePath -Raw

    foreach ($match in [regex]::Matches($content, $linkPattern)) {
        $target = $match.Groups["target"].Value

        if ($target -match '(?i)^(https?|mailto|ftp|data):' -or
            $target.StartsWith("//") -or
            $target.StartsWith("#")) {
            continue
        }

        $target = ($target -split '[?#]', 2)[0]
        if ([string]::IsNullOrWhiteSpace($target)) {
            continue
        }

        $target = [uri]::UnescapeDataString($target)
        if ($target.StartsWith("/")) {
            $candidate = Join-Path $repoRoot $target.TrimStart("/")
        }
        else {
            $candidate = Join-Path $sourceDirectory $target
        }

        if (-not (Test-Path -LiteralPath $candidate)) {
            $brokenLinks.Add("$relativeFile -> $target")
        }
    }
}

if ($brokenLinks.Count -gt 0) {
    $details = $brokenLinks -join [Environment]::NewLine
    throw ("Broken relative Markdown links were found:" + [Environment]::NewLine + $details)
}

if ([string]::IsNullOrWhiteSpace($BaseSha) -xor [string]::IsNullOrWhiteSpace($HeadSha)) {
    throw "BaseSha and HeadSha must either both be supplied or both be omitted."
}

if ($BaseSha -and $HeadSha) {
    $changedFiles = @(git diff --name-only "$BaseSha...$HeadSha")
    if ($LASTEXITCODE -ne 0) {
        throw "Unable to calculate the exact pull-request diff."
    }

    Write-Host "Changed files in validated PR diff:"
    $changedFiles | ForEach-Object { Write-Host " - $_" }
}

Write-Host "Global governance validation passed."
Write-Host "- Required global memory and ADR files exist."
Write-Host "- README and AGENTS.md reference the governance contract."
Write-Host "- Mandatory preflight, closeout and synchronization sections exist."
Write-Host "- CURRENT-STATE.md declares a dated snapshot."
Write-Host "- Relative Markdown links in global memory/governance documents resolve."
if ($BaseSha -and $HeadSha) {
    Write-Host "- Exact base-to-head PR diff was inspected."
}
