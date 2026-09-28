param(
    [string]$Url = "https://freellm.sh/",
    [string]$OutputPath = "artifacts/freellm-scan.json"
)

$ErrorActionPreference = "Stop"

$response = Invoke-WebRequest -Uri $Url -UseBasicParsing
$content = $response.Content

$sha256 = [Convert]::ToHexString(
    [Security.Cryptography.SHA256]::HashData(
        [Text.Encoding]::UTF8.GetBytes($content)
    )
).ToLowerInvariant()

$text = $content -replace '<script[\s\S]*?</script>', ' '
$text = $text -replace '<style[\s\S]*?</style>', ' '
$text = $text -replace '<[^>]+>', ' '
$text = [System.Net.WebUtility]::HtmlDecode($text)
$text = $text -replace '\s+', ' '
$text = $text.Trim()

$modelMatch = [regex]::Match($text, '(?<models>\d+) AI models')
$providerMatch = [regex]::Match($text, '(?<providers>\d+) Providers')

# FreeLLM currently renders a paged catalog rather than exposing a documented
# machine-readable feed. Capture the visible model/provider/free-status tuples
# as a semantic signal so scheduled scans can detect catalog changes beyond a
# whole-page hash change.
$candidatePattern = '(?<model>[A-Za-z0-9][A-Za-z0-9._:/-]*) Open (?<provider>.+?) Operational FREE(?<details>.*?)(?=(?:\s+[A-Za-z0-9][A-Za-z0-9._:/-]* Open )|$)'
$candidateMatches = [regex]::Matches($text, $candidatePattern)

$candidates = @(
    $candidateMatches |
        ForEach-Object {
            [ordered]@{
                model = $_.Groups["model"].Value
                provider = $_.Groups["provider"].Value.Trim()
                details = $_.Groups["details"].Value.Trim()
            }
        } |
        Sort-Object model, provider
)

$candidateJson = $candidates | ConvertTo-Json -Compress -Depth 5
$candidateSha256 = [Convert]::ToHexString(
    [Security.Cryptography.SHA256]::HashData(
        [Text.Encoding]::UTF8.GetBytes($candidateJson)
    )
).ToLowerInvariant()

$scan = [ordered]@{
    source = $Url
    scannedAt = [DateTimeOffset]::UtcNow.ToString("o")
    contentSha256 = $sha256
    catalogSignalSha256 = $candidateSha256
    modelCount = if ($modelMatch.Success) { [int]$modelMatch.Groups["models"].Value } else { $null }
    providerCount = if ($providerMatch.Success) { [int]$providerMatch.Groups["providers"].Value } else { $null }
    visibleCandidateCount = $candidates.Count
    candidates = $candidates
    sourceStatus = $response.StatusCode
}

New-Item -ItemType Directory -Force -Path (Split-Path $OutputPath -Parent) | Out-Null
$scan | ConvertTo-Json -Depth 5 | Set-Content -Path $OutputPath -Encoding utf8

Write-Host ("FreeLLM scan: {0} models, {1} providers, SHA256 {2}" -f $scan.modelCount, $scan.providerCount, $scan.contentSha256)
