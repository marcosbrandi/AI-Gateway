$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "freellm-baseline-state.ps1")

$sample = [ordered]@{
    source = "https://freellm.sh/"
    scannedAt = "2026-12-17T12:00:00Z"
    modelCount = 153
    providerCount = 18
    visibleCandidateCount = 1
    candidates = @(
        [ordered]@{
            model = "sample-code-model"
            provider = "Sample Provider"
            apiAccessible = $true
            codingCapable = $true
            timeLimited = $false
            expirationDate = $null
        }
    )
} | ConvertTo-Json -Depth 6

$body = New-FreeLlmBaselineCommentBody -Json $sample
if ($body -notmatch '<!-- freellm-baseline-state:v1 -->') {
    throw "The baseline state marker is missing."
}

$restored = Get-FreeLlmBaselineJsonFromComment -Body $body
$actual = $restored | ConvertFrom-Json
if ($actual.modelCount -ne 153 -or $actual.providerCount -ne 18) {
    throw "The compressed baseline round-trip changed catalog counts."
}
if ($actual.candidates.Count -ne 1 -or $actual.candidates[0].model -ne "sample-code-model") {
    throw "The compressed baseline round-trip changed candidate identity."
}

$malformedRejected = $false
try {
    Get-FreeLlmBaselineJsonFromComment -Body "<!-- freellm-baseline-state:v1 --><pre>not-a-valid-payload</pre>" | Out-Null
}
catch {
    $malformedRejected = $true
}
if (-not $malformedRejected) {
    throw "Malformed baseline state was not rejected."
}

Write-Host "FreeLLM baseline state tests passed."
