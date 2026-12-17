function ConvertTo-FreeLlmBaselinePayload {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Json)

    $inputBytes = [System.Text.Encoding]::UTF8.GetBytes($Json)
    $outputStream = [System.IO.MemoryStream]::new()
    $gzipStream = [System.IO.Compression.GZipStream]::new($outputStream, [System.IO.Compression.CompressionMode]::Compress)
    try {
        $gzipStream.Write($inputBytes, 0, $inputBytes.Length)
    }
    finally {
        $gzipStream.Dispose()
    }

    try {
        return [Convert]::ToBase64String($outputStream.ToArray())
    }
    finally {
        $outputStream.Dispose()
    }
}

function ConvertFrom-FreeLlmBaselinePayload {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Payload)

    $compressed = [Convert]::FromBase64String($Payload)
    $inputStream = [System.IO.MemoryStream]::new($compressed)
    $gzipStream = [System.IO.Compression.GZipStream]::new($inputStream, [System.IO.Compression.CompressionMode]::Decompress)
    $reader = [System.IO.StreamReader]::new($gzipStream, [System.Text.Encoding]::UTF8)
    try {
        return $reader.ReadToEnd()
    }
    finally {
        $reader.Dispose()
        $gzipStream.Dispose()
        $inputStream.Dispose()
    }
}

function New-FreeLlmBaselineCommentBody {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Json)

    $payload = ConvertTo-FreeLlmBaselinePayload -Json $Json
    return @"
<!-- freellm-baseline-state:v1 -->
<details>
<summary>Machine-managed FreeLLM semantic baseline. Do not edit manually.</summary>

<pre>$payload</pre>
</details>
"@
}

function Get-FreeLlmBaselineJsonFromComment {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Body)

    $match = [regex]::Match($Body, '<!-- freellm-baseline-state:v1 -->[\s\S]*?<pre>(?<payload>[A-Za-z0-9+/=]+)</pre>')
    if (-not $match.Success) {
        throw "The stored FreeLLM baseline comment is malformed; refusing to reset the baseline."
    }

    $json = ConvertFrom-FreeLlmBaselinePayload -Payload $match.Groups["payload"].Value
    return $json
}
