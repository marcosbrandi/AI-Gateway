



[CmdletBinding()]
# API readiness was observed within about a minute in CI; 300s leaves ample
# headroom for image builds while failing faster on a stuck topology.
param([ValidateRange(60, 1800)][int]$StartupTimeoutSeconds = 300)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$logRoot = if ($env:RUNNER_TEMP) { $env:RUNNER_TEMP } else { [System.IO.Path]::GetTempPath() }
$stdoutPath = Join-Path $logRoot "ai-gateway-apphost-$PID.stdout.log"
$stderrPath = Join-Path $logRoot "ai-gateway-apphost-$PID.stderr.log"
$process = $null
$originalEnvironment = @{}
$environmentNames = @('ASPNETCORE_ENVIRONMENT', 'DOTNET_ENVIRONMENT', 'ASPIRE_ENVIRONMENT', 'ASPIRE_ALLOW_UNSECURED_TRANSPORT', 'AiGateway__DevelopmentAuth__Enabled')
foreach ($name in $environmentNames) {
    $originalEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}

function Get-HttpResponse {
    param([Parameter(Mandatory)][string]$Uri, [switch]$NoRedirect)
    $handler = [System.Net.Http.HttpClientHandler]::new()
    $handler.AllowAutoRedirect = -not $NoRedirect.IsPresent
    $client = [System.Net.Http.HttpClient]::new($handler)
    $client.Timeout = [TimeSpan]::FromSeconds(5)
    try {
        $response = $client.GetAsync($Uri).GetAwaiter().GetResult()
        $body = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
        $location = if ($null -ne $response.Headers.Location) { $response.Headers.Location.ToString() } else { $null }
        return [pscustomobject]@{ StatusCode = [int]$response.StatusCode; Body = $body; Location = $location }
    }
    finally {
        $client.Dispose()
        $handler.Dispose()
    }
}

function Get-PortBindings {
    param($Ports, [Parameter(Mandatory)][string]$ContainerPort)
    if ($null -eq $Ports) { return $null }
    $property = $Ports.PSObject.Properties[$ContainerPort]
    if ($null -eq $property) { return $null }
    return $property.Value
}

function Test-HostPort {
    param($PortBindings, [Parameter(Mandatory)][string]$ExpectedPort)
    if ($null -eq $PortBindings) { return $false }
    foreach ($binding in $PortBindings) {
        if ($binding.HostPort -eq $ExpectedPort) { return $true }
    }
    return $false
}

$originalLocation = Get-Location
$containersBefore = @(& docker ps -aq)
if ($LASTEXITCODE -ne 0) { throw 'Docker is unavailable; cannot run the Aspire container smoke test.' }

try {
    Set-Location $repoRoot
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:DOTNET_ENVIRONMENT = 'Development'
    $env:ASPIRE_ENVIRONMENT = 'Development'
    $env:ASPIRE_ALLOW_UNSECURED_TRANSPORT = 'true'
    # The development login bypass requires this explicit opt-in in
    # addition to the Development environment (fail-closed default).
    $env:AiGateway__DevelopmentAuth__Enabled = 'true'

    Write-Host "Starting Docker-backed Aspire AppHost from $repoRoot"
    # --no-launch-profile: the committed launch profile binds the Aspire dashboard
    # and resource service to HTTPS endpoints that require a trusted developer
    # certificate, which a headless CI runner does not have. The smoke test only
    # needs the orchestrated containers, so it runs the AppHost with unsecured
    # transport (ASPIRE_ALLOW_UNSECURED_TRANSPORT) and explicit Development
    # environment variables instead of the interactive dashboard profile.
    $arguments = @('run', '--project', 'src/AiGateway.AppHost/AiGateway.AppHost.csproj', '--no-launch-profile')
    $process = Start-Process -FilePath 'dotnet' -ArgumentList $arguments -WorkingDirectory $repoRoot -PassThru -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath

    $deadline = [DateTimeOffset]::UtcNow.AddSeconds($StartupTimeoutSeconds)
    $lastProgress = [DateTimeOffset]::MinValue
    $lastStatus = 'no response yet'
    $apiReady = $false
    $adminReady = $false
    $proxyReady = $false
    while ([DateTimeOffset]::UtcNow -lt $deadline) {
        if ($process.HasExited) { throw "Aspire AppHost exited early with code $($process.ExitCode)." }
        $probeResults = @()
        try {
            $api = Get-HttpResponse -Uri 'http://localhost:5100/health/ready'
            $apiReady = $api.StatusCode -eq 200 -and $api.Body -match '"status"\s*:\s*"ready"'
            $probeResults += "api=$($api.StatusCode)"
        }
        catch { $probeResults += "api=error:$($_.Exception.Message)" }
        try {
            $admin = Get-HttpResponse -Uri 'http://localhost:5200/'
            $adminReady = $admin.StatusCode -eq 200
            $probeResults += "admin=$($admin.StatusCode)"
        }
        catch { $probeResults += "admin=error:$($_.Exception.Message)" }
        try {
            $proxy = Get-HttpResponse -Uri 'http://localhost:5200/api/health/ready'
            $proxyReady = $proxy.StatusCode -eq 200 -and $proxy.Body -match '"database"\s*:\s*"ok"'
            $proxyBody = $proxy.Body
            if ($proxyBody.Length -gt 120) { $proxyBody = $proxyBody.Substring(0, 120) }
            $probeResults += "proxy=$($proxy.StatusCode) body=$proxyBody"
        }
        catch { $probeResults += "proxy=error:$($_.Exception.Message)" }
        $lastStatus = $probeResults -join ' '
        if ($apiReady -and $adminReady -and $proxyReady) { break }
        if ([DateTimeOffset]::UtcNow -ge $lastProgress.AddSeconds(30)) {
            $lastProgress = [DateTimeOffset]::UtcNow
            Write-Host "Smoke test progress: $lastStatus"
        }
        Start-Sleep -Seconds 5
    }

    if (-not $apiReady) { throw 'API readiness did not return HTTP 200 with status=ready.' }
    if (-not $adminReady) { throw 'Admin Nginx did not serve the Blazor application on port 5200.' }
    if (-not $proxyReady) { throw 'Admin same-origin /api/ proxy did not reach the ready API and database.' }

    # This Development-only endpoint creates/updates the local test administrator.
    # It does not contact Google, GitHub or any external identity provider.
    $devLogin = Get-HttpResponse -Uri 'http://localhost:5200/admin/auth/dev-login' -NoRedirect
    if ($devLogin.StatusCode -ne 302) { throw "Development bypass expected HTTP 302; received HTTP $($devLogin.StatusCode)." }
    if ($devLogin.Location -notmatch '^http://localhost:5200/?$') { throw "Unexpected Development bypass redirect: '$($devLogin.Location)'." }

    $containersAfter = @(& docker ps -q)
    if ($LASTEXITCODE -ne 0) { throw 'Could not enumerate running Docker containers after AppHost startup.' }
    $newIds = @($containersAfter | Where-Object { $_ -notin $containersBefore })
    if ($newIds.Count -lt 3) { throw "Expected API, Admin and PostgreSQL containers; found $($newIds.Count)." }

    $containers = foreach ($id in $newIds) {
        $details = @(& docker inspect $id | ConvertFrom-Json)[0]
        if ($LASTEXITCODE -ne 0 -or $null -eq $details) { throw "Could not inspect container $id." }
        [pscustomobject]@{ Id = $id; Name = $details.Name.TrimStart('/'); Image = $details.Config.Image; Ports = $details.NetworkSettings.Ports }
    }
    $postgres = $containers | Where-Object { $_.Image -like '*postgres:18.7*' } | Select-Object -First 1
    # Aspire/DCP publishes container ports on ephemeral host ports and proxies
    # the fixed endpoint ports (5100/5200, already proven by the readiness
    # probes above), so docker inspect does not show 5100/5200 host bindings.
    # Assert the container target ports are published instead.
    $apiContainer = $containers | Where-Object { $null -ne (Get-PortBindings -Ports $_.Ports -ContainerPort '8080/tcp') } | Select-Object -First 1
    $adminContainer = $containers | Where-Object { $null -ne (Get-PortBindings -Ports $_.Ports -ContainerPort '80/tcp') } | Select-Object -First 1
    if ($null -eq $postgres) { throw 'PostgreSQL 18.7 container was not found.' }
    if ($null -eq $apiContainer) { throw 'API container publishing 8080/tcp was not found.' }
    if ($null -eq $adminContainer) { throw 'Admin container publishing 80/tcp was not found.' }

    Write-Host 'Docker-backed Aspire smoke test passed:'
    Write-Host "  API: $($apiContainer.Name) ($($apiContainer.Image))"
    Write-Host "  Admin: $($adminContainer.Name) ($($adminContainer.Image))"
    Write-Host "  PostgreSQL: $($postgres.Name) ($($postgres.Image))"
    Write-Host '  API readiness/database, Admin root and same-origin API proxy: HTTP 200'
    Write-Host "  Development bypass through Nginx: HTTP 302 -> $($devLogin.Location)"
}
catch {
    $failureMessage = $_.Exception.Message
    $diagnostics = [System.Collections.Generic.List[string]]::new()
    $diagnostics.Add("Failure: $failureMessage")
    $diagnostics.Add("Last readiness status: $lastStatus")
    try {
        $diagnostics.Add('--- docker ps -a ---')
        $diagnostics.Add((& docker ps -a --format '{{.Names}} | {{.Image}} | {{.Status}} | {{.Ports}}' 2>&1 | Out-String))
        $atFailure = @(& docker ps -aq 2>$null)
        foreach ($id in @($atFailure | Where-Object { $_ -notin $containersBefore })) {
            $name = (& docker inspect --format '{{.Name}} {{.Config.Image}} {{.State.Status}} exit={{.State.ExitCode}}' $id 2>&1 | Out-String).Trim()
            $diagnostics.Add("--- container $name (last 12 log lines) ---")
            $diagnostics.Add((& docker logs --tail 12 $id 2>&1 | Out-String))
        }
    }
    catch { $diagnostics.Add("Docker diagnostics unavailable: $($_.Exception.Message)") }
    foreach ($path in @($stdoutPath, $stderrPath)) {
        if (Test-Path $path) {
            $diagnostics.Add("--- $path (last 25 lines) ---")
            $diagnostics.Add((Get-Content $path -Tail 25 | Out-String))
        }
    }
    $diagnosticText = ($diagnostics -join "`n")
    Write-Host $diagnosticText
    if ($env:GITHUB_ACTIONS -eq 'true') {
        # Surface a bounded diagnostic summary as a workflow annotation so the
        # failure cause is visible without downloading the full job log.
        $annotation = $diagnosticText
        if ($annotation.Length -gt 5500) { $annotation = $annotation.Substring(0, 5500) }
        $annotation = $annotation.Replace('%', '%25').Replace("`r", '%0D').Replace("`n", '%0A')
        Write-Host "::error title=AppHost smoke test diagnostics::$annotation"
    }
    throw $failureMessage
}
finally {
    if ($null -ne $process -and -not $process.HasExited) {
        Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
        $process.WaitForExit(10000) | Out-Null
    }
    # Remove only containers created by this script; preserve the named PostgreSQL data volume.
    $atEnd = @(& docker ps -aq 2>$null)
    $created = @($atEnd | Where-Object { $_ -notin $containersBefore })
    if ($created.Count -gt 0) { & docker rm --force $created | Out-Null }
    foreach ($name in $environmentNames) {
        $value = $originalEnvironment[$name]
        if ($null -eq $value) { Remove-Item "Env:$name" -ErrorAction SilentlyContinue }
        else { [Environment]::SetEnvironmentVariable($name, $value, 'Process') }
    }
    Set-Location $originalLocation
}
