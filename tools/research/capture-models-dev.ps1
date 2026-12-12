[CmdletBinding()]
param(
    [string] $OutputDirectory = (Join-Path $env:TEMP ("ai-gateway-models-dev-" + (Get-Date -Format "yyyyMMdd-HHmmss"))),
    [int] $TimeoutSeconds = 90
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$endpoints = @(
    [pscustomobject]@{ Name = "api"; Url = "https://models.dev/api.json?type=all" },
    [pscustomobject]@{ Name = "models"; Url = "https://models.dev/models.json?type=all" },
    [pscustomobject]@{ Name = "catalog"; Url = "https://models.dev/catalog.json?type=all" }
)

New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null

$handler = [System.Net.Http.HttpClientHandler]::new()
$handler.AllowAutoRedirect = $true
$client = [System.Net.Http.HttpClient]::new($handler)
$client.Timeout = [TimeSpan]::FromSeconds($TimeoutSeconds)

$results = [System.Collections.Generic.List[object]]::new()

try {
    foreach ($endpoint in $endpoints) {
        $response = $null
        $body = $null
        $record = [ordered]@{
            Name = $endpoint.Name
            RequestedUrl = $endpoint.Url
            FinalUrl = $null
            RetrievedAtUtc = [DateTimeOffset]::UtcNow.ToString("O")
            HttpStatus = $null
            ContentType = $null
            ByteCount = $null
            Sha256 = $null
            JsonValid = $false
            TopLevelKind = $null
            TopLevelKeys = @()
            TopLevelCounts = @{}
            PayloadPath = $null
            Error = $null
        }

        try {
            $response = $client.GetAsync($endpoint.Url).GetAwaiter().GetResult()
            $body = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()

            $record.FinalUrl = $response.RequestMessage.RequestUri.AbsoluteUri
            $record.HttpStatus = [int]$response.StatusCode
            $record.ContentType = if ($response.Content.Headers.ContentType) {
                $response.Content.Headers.ContentType.ToString()
            } else {
                $null
            }
            $record.ByteCount = $body.Length
            $record.Sha256 = [Convert]::ToHexString(
                [System.Security.Cryptography.SHA256]::HashData($body)
            ).ToLowerInvariant()

            $payloadPath = Join-Path $OutputDirectory ($endpoint.Name + ".json")
            [System.IO.File]::WriteAllBytes($payloadPath, $body)
            $record.PayloadPath = $payloadPath

            if (-not $response.IsSuccessStatusCode) {
                throw "HTTP request failed with status $([int]$response.StatusCode)."
            }

            if ($body.Length -eq 0) {
                throw "Response body is empty."
            }

            $mediaType = $response.Content.Headers.ContentType.MediaType
            if ([string]::IsNullOrWhiteSpace($mediaType) -or
                ($mediaType -ne "application/json" -and -not $mediaType.EndsWith("+json", [StringComparison]::OrdinalIgnoreCase))) {
                throw "Expected a JSON content type, received '$mediaType'."
            }

            $jsonText = [System.Text.Encoding]::UTF8.GetString($body)
            $document = [System.Text.Json.JsonDocument]::Parse($jsonText)
            try {
                $root = $document.RootElement
                $record.TopLevelKind = $root.ValueKind.ToString()

                if ($root.ValueKind -ne [System.Text.Json.JsonValueKind]::Object) {
                    throw "Expected a top-level JSON object, received '$($record.TopLevelKind)'."
                }

                if ($root.ValueKind -eq [System.Text.Json.JsonValueKind]::Object) {
                    $keys = [System.Collections.Generic.List[string]]::new()
                    $counts = [ordered]@{}

                    foreach ($property in $root.EnumerateObject()) {
                        $keys.Add($property.Name)
                        $value = $property.Value
                        switch ($value.ValueKind) {
                            "Object" {
                                $counts[$property.Name] = [pscustomobject]@{
                                    Kind = "Object"
                                    PropertyCount = @($value.EnumerateObject()).Count
                                }
                            }
                            "Array" {
                                $counts[$property.Name] = [pscustomobject]@{
                                    Kind = "Array"
                                    ItemCount = $value.GetArrayLength()
                                }
                            }
                            default {
                                $counts[$property.Name] = [pscustomobject]@{
                                    Kind = $value.ValueKind.ToString()
                                }
                            }
                        }
                    }

                    $record.TopLevelKeys = @($keys)
                    $record.TopLevelCounts = $counts
                }
                elseif ($root.ValueKind -eq [System.Text.Json.JsonValueKind]::Array) {
                    $record.TopLevelCounts = @{ RootArrayItemCount = $root.GetArrayLength() }
                }

                $record.JsonValid = $true
            }
            finally {
                $document.Dispose()
            }
        }
        catch {
            $record.Error = $_.Exception.Message
            Write-Error -Message ("Capture failed for '{0}': {1}" -f $endpoint.Name, $record.Error) -ErrorAction Continue
        }
        finally {
            if ($response) { $response.Dispose() }
        }

        $results.Add([pscustomobject]$record)
    }
}
finally {
    $client.Dispose()
    $handler.Dispose()
}

$manifest = [ordered]@{
    CapturedAtUtc = [DateTimeOffset]::UtcNow.ToString("O")
    Machine = [Environment]::MachineName
    PowerShellVersion = $PSVersionTable.PSVersion.ToString()
    OutputDirectory = (Resolve-Path $OutputDirectory).Path
    Results = @($results)
}

$manifestPath = Join-Path $OutputDirectory "manifest.json"
$manifest | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath $manifestPath -Encoding utf8

Write-Host ""
Write-Host "Capture directory: $((Resolve-Path $OutputDirectory).Path)"
Write-Host "Manifest: $manifestPath"
$results |
    Select-Object Name, HttpStatus, ContentType, ByteCount, Sha256, JsonValid, TopLevelKind, PayloadPath, Error |
    Format-Table -AutoSize

if (@($results | Where-Object { -not $_.JsonValid -or $_.HttpStatus -lt 200 -or $_.HttpStatus -ge 300 }).Count -gt 0) {
    throw "One or more source captures failed validation. Keep the artifacts for diagnosis; do not use them as fixtures."
}

Write-Host "All three complete response bodies were saved and passed HTTP/JSON validation."
Write-Host "This script records payload shape; it does not select an endpoint or infer model identity."
