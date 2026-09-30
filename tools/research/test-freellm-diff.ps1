$ErrorActionPreference="Stop"
$root=Join-Path $PSScriptRoot "freellm-diff-test";New-Item -ItemType Directory -Force -Path $root|Out-Null
$previous=Join-Path $root "previous.json";$current=Join-Path $root "current.json";$output=Join-Path $root "diff.json";$markdown=Join-Path $root "diff.md"
@"
{"scannedAt":"2026-09-29T09:00:00Z","candidates":[
{"model":"alpha","provider":"Provider A","details":"Operational FREE","apiAccessible":false,"codingCapable":false,"timeLimited":false},
{"model":"beta","provider":"Provider B","details":"Operational FREE","apiAccessible":true,"codingCapable":false,"timeLimited":false},
{"model":"removed","provider":"Provider C","details":"Operational FREE","apiAccessible":true,"codingCapable":true,"timeLimited":false}]}
"@|Set-Content $previous -Encoding utf8
@"
{"scannedAt":"2026-09-30T09:00:00Z","candidates":[
{"model":"alpha","provider":"Provider A","details":"Operational FREE","apiAccessible":true,"codingCapable":true,"timeLimited":false},
{"model":"beta","provider":"Provider B","details":"Operational FREE","apiAccessible":true,"codingCapable":true,"timeLimited":true},
{"model":"added","provider":"Provider D","details":"Operational FREE","apiAccessible":true,"codingCapable":false,"timeLimited":true}]}
"@|Set-Content $current -Encoding utf8
& (Join-Path $PSScriptRoot "compare-freellm.ps1") -CurrentPath $current -PreviousPath $previous -OutputPath $output -MarkdownPath $markdown|Out-Null
$d=Get-Content $output -Raw|ConvertFrom-Json
if($d.counts.added -ne 1){throw "Expected one added candidate."};if($d.counts.removed -ne 1){throw "Expected one removed candidate."};if($d.counts.changed -ne 2){throw "Expected two changed candidates."};if($d.counts.newlyApiAccessible -ne 1){throw "Expected one newly API-accessible candidate."};if($d.counts.newlyCodingCapable -ne 2){throw "Expected two newly coding-capable candidates."};if($d.counts.expiringOrTimeLimited -ne 2){throw "Expected two expiring/time-limited candidates."}
Write-Host "FreeLLM semantic diff tests passed.";Remove-Item $root -Recurse -Force
