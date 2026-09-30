param([string]$Url="https://freellm.sh/",[string]$OutputPath="artifacts/freellm-scan.json")
$ErrorActionPreference="Stop"
function Normalize-Text([string]$Value){if([string]::IsNullOrWhiteSpace($Value)){return ""};return (($Value-replace "\s+"," ").Trim())}
function Get-DateSignal([string]$Details){$m=[regex]::Match($Details,"\b(?<date>20\d{2}-\d{2}-\d{2})\b");if($m.Success){return $m.Groups["date"].Value};return $null}
$response=Invoke-WebRequest -Uri $Url -UseBasicParsing;$content=$response.Content
$sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($content))).ToLowerInvariant()
$text=$content-replace '<script[\s\S]*?</script>',' '-replace '<style[\s\S]*?</style>',' '-replace '<[^>]+>',' ';$text=[Net.WebUtility]::HtmlDecode($text);$text=$text-replace '\s+',' ';$text=$text.Trim()
$modelMatch=[regex]::Match($text,'(?<models>\d+) AI models');$providerMatch=[regex]::Match($text,'(?<providers>\d+) Providers')
$candidatePattern='(?<model>[A-Za-z0-9][A-Za-z0-9._:/-]*) Open (?<provider>.+?) Operational FREE(?<details>.*?)(?=(?:\s+[A-Za-z0-9][A-Za-z0-9._:/-]* Open )|$)'
$candidateMatches=[regex]::Matches($text,$candidatePattern)
$candidates=@($candidateMatches|ForEach-Object{$model=Normalize-Text $_.Groups["model"].Value;$provider=Normalize-Text $_.Groups["provider"].Value;$details=Normalize-Text $_.Groups["details"].Value
 [ordered]@{model=$model;provider=$provider;details=$details
 apiAccessible=[regex]::IsMatch($details,'\b(api|api access|api key|openai-compatible|endpoint)\b',[Text.RegularExpressions.RegexOptions]::IgnoreCase)
 codingCapable=[regex]::IsMatch($details,'\b(code|coding|programming|developer|agentic)\b',[Text.RegularExpressions.RegexOptions]::IgnoreCase)
 timeLimited=[regex]::IsMatch($details,'\b(limited|expires?|expir(?:es|y)|temporary|promotional|promotion|until)\b',[Text.RegularExpressions.RegexOptions]::IgnoreCase)
 expirationDate=Get-DateSignal $details}}|Sort-Object model,provider)
$semanticCandidates=@($candidates|ForEach-Object{[ordered]@{model=$_.model;provider=$_.provider;apiAccessible=$_.apiAccessible;codingCapable=$_.codingCapable;timeLimited=$_.timeLimited;expirationDate=$_.expirationDate}})
$semanticJson=$semanticCandidates|ConvertTo-Json -Compress -Depth 5;$catalogSignalSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($semanticJson))).ToLowerInvariant()
$scan=[ordered]@{source=$Url;scannedAt=[DateTimeOffset]::UtcNow.ToString("o");contentSha256=$sha256;catalogSignalSha256=$catalogSignalSha256;modelCount=if($modelMatch.Success){[int]$modelMatch.Groups["models"].Value}else{$null};providerCount=if($providerMatch.Success){[int]$providerMatch.Groups["providers"].Value}else{$null};visibleCandidateCount=$candidates.Count;candidates=$candidates;sourceStatus=$response.StatusCode}
New-Item -ItemType Directory -Force -Path (Split-Path $OutputPath -Parent)|Out-Null;$scan|ConvertTo-Json -Depth 6|Set-Content $OutputPath -Encoding utf8
Write-Host ("FreeLLM scan: {0} models, {1} providers, {2} normalized candidates, SHA256 {3}"-f $scan.modelCount,$scan.providerCount,$scan.visibleCandidateCount,$scan.contentSha256)
