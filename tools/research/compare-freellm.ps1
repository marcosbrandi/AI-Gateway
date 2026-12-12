param([Parameter(Mandatory=$true)][string]$CurrentPath,[Parameter(Mandatory=$true)][string]$PreviousPath,[Parameter(Mandatory=$true)][string]$OutputPath,[Parameter(Mandatory=$true)][string]$MarkdownPath,[int]$ExpiringWithinDays=14)
$ErrorActionPreference="Stop"
function Normalize-Text([object]$Value){if($null -eq $Value){return ""};return (($Value.ToString()-replace "\s+"," ").Trim())}
function Get-DateFromCandidate([object]$Candidate){
 if($Candidate.PSObject.Properties.Name -contains "expirationDate" -and -not [string]::IsNullOrWhiteSpace([string]$Candidate.expirationDate)){try{return [DateTime]::Parse([string]$Candidate.expirationDate).ToUniversalTime().Date}catch{}}
 $m=[regex]::Match((Normalize-Text $Candidate.details),"\b(?<date>20\d{2}-\d{2}-\d{2})\b");if($m.Success){try{return [DateTime]::ParseExact($m.Groups["date"].Value,"yyyy-MM-dd",$null).Date}catch{}}
 return $null
}
function Get-BoolSignal([object]$Candidate,[string]$PropertyName,[string]$Pattern){if($Candidate.PSObject.Properties.Name -contains $PropertyName){return [bool]$Candidate.$PropertyName};return [regex]::IsMatch((Normalize-Text $Candidate.details),$Pattern,[Text.RegularExpressions.RegexOptions]::IgnoreCase)}
function Normalize-Candidate([object]$Candidate){
 $model=Normalize-Text $Candidate.model;$provider=Normalize-Text $Candidate.provider;$expirationDate=Get-DateFromCandidate $Candidate
 [pscustomobject]@{key=("{0}|{1}"-f $provider.ToLowerInvariant(),$model.ToLowerInvariant());model=$model;provider=$provider;apiAccessible=Get-BoolSignal $Candidate "apiAccessible" "\b(api|api access|api key|openai-compatible|endpoint)\b";codingCapable=Get-BoolSignal $Candidate "codingCapable" "\b(code|coding|programming|developer|agentic)\b";timeLimited=Get-BoolSignal $Candidate "timeLimited" "\b(limited|expires?|expir(?:es|y)|temporary|promotional|promotion|until)\b";expirationDate=if($null -ne $expirationDate){$expirationDate.ToString("yyyy-MM-dd")}else{$null};details=Normalize-Text $Candidate.details}
}
function Read-Candidates([string]$Path){if(-not(Test-Path $Path)){return @()};$d=Get-Content $Path -Raw|ConvertFrom-Json;if($d.PSObject.Properties.Name -notcontains "candidates" -or $null -eq $d.candidates){return @()};return @($d.candidates|ForEach-Object{Normalize-Candidate $_})}
$currentDocument=Get-Content $CurrentPath -Raw|ConvertFrom-Json
$previousDocument=if(Test-Path $PreviousPath){Get-Content $PreviousPath -Raw|ConvertFrom-Json}else{$null}
$hasPreviousCandidates=$null -ne $previousDocument -and $previousDocument.PSObject.Properties.Name -contains "candidates" -and $null -ne $previousDocument.candidates
$current=@(Read-Candidates $CurrentPath);$previous=if($hasPreviousCandidates){@(Read-Candidates $PreviousPath)}else{@()}
$currentByKey=@{};$current|ForEach-Object{$currentByKey[$_.key]=$_};$previousByKey=@{};$previous|ForEach-Object{$previousByKey[$_.key]=$_}
$added=@();$removed=@();$changed=@();$newlyApiAccessible=@();$newlyCodingCapable=@();$expiring=@()
if($hasPreviousCandidates){
 foreach($c in $current){
  if(-not $previousByKey.ContainsKey($c.key)){$added+=$c;continue}
  $b=$previousByKey[$c.key];$fields=@();foreach($p in @("model","provider","apiAccessible","codingCapable","timeLimited","expirationDate")){if([string]$b.$p -ne [string]$c.$p){$fields+=$p}}
  if($fields.Count -gt 0){$changed+=[pscustomobject]@{key=$c.key;before=$b;after=$c;fields=@($fields)};if(-not $b.apiAccessible -and $c.apiAccessible){$newlyApiAccessible+=$c};if(-not $b.codingCapable -and $c.codingCapable){$newlyCodingCapable+=$c}}
 }
 foreach($c in $previous){if(-not $currentByKey.ContainsKey($c.key)){$removed+=$c}}
 $referenceDate=$null;if($currentDocument.scannedAt){try{$referenceDate=[DateTimeOffset]::Parse($currentDocument.scannedAt).UtcDateTime.Date}catch{}};if($null -eq $referenceDate){$referenceDate=[DateTime]::UtcNow.Date}
 foreach($c in $current){$expiration=$null;if($c.expirationDate){try{$expiration=[DateTime]::ParseExact($c.expirationDate,"yyyy-MM-dd",$null).Date}catch{}};if($c.timeLimited -or ($null -ne $expiration -and $expiration -ge $referenceDate -and $expiration -le $referenceDate.AddDays($ExpiringWithinDays))){$expiring+=$c}}
}
$diff=[ordered]@{generatedAt=[DateTimeOffset]::UtcNow.ToString("o");previousScannedAt=if($previousDocument){$previousDocument.scannedAt}else{$null};currentScannedAt=$currentDocument.scannedAt;baselineInitialized=-not $hasPreviousCandidates;added=@($added);removed=@($removed);changed=@($changed);newlyApiAccessible=@($newlyApiAccessible);newlyCodingCapable=@($newlyCodingCapable);expiringOrTimeLimited=@($expiring);counts=[ordered]@{added=$added.Count;removed=$removed.Count;changed=$changed.Count;newlyApiAccessible=$newlyApiAccessible.Count;newlyCodingCapable=$newlyCodingCapable.Count;expiringOrTimeLimited=$expiring.Count}}
New-Item -ItemType Directory -Force -Path (Split-Path $OutputPath -Parent)|Out-Null;New-Item -ItemType Directory -Force -Path (Split-Path $MarkdownPath -Parent)|Out-Null;$diff|ConvertTo-Json -Depth 8|Set-Content $OutputPath -Encoding utf8
$lines=[Collections.Generic.List[string]]::new();$lines.Add("# FreeLLM Semantic Diff");$lines.Add("");$lines.Add(("Generated: {0}"-f $diff.generatedAt));$lines.Add("")
if($diff.baselineInitialized){$lines.Add("The previous snapshot did not contain normalized candidates. This run establishes the semantic baseline; no candidate delta is reported.")}else{$lines.Add("| Classification | Count |");$lines.Add("|---|---:|");$lines.Add(("| Added | {0} |"-f $diff.counts.added));$lines.Add(("| Removed | {0} |"-f $diff.counts.removed));$lines.Add(("| Changed | {0} |"-f $diff.counts.changed));$lines.Add(("| Newly API-accessible | {0} |"-f $diff.counts.newlyApiAccessible));$lines.Add(("| Newly coding-capable | {0} |"-f $diff.counts.newlyCodingCapable));$lines.Add(("| Expiring/time-limited | {0} |"-f $diff.counts.expiringOrTimeLimited));$lines.Add("");foreach($s in @(@{Title="Added";Items=$added},@{Title="Removed";Items=$removed},@{Title="Newly API-accessible";Items=$newlyApiAccessible},@{Title="Newly coding-capable";Items=$newlyCodingCapable},@{Title="Expiring/time-limited";Items=$expiring})){$lines.Add("## $($s.Title)");if($s.Items.Count -eq 0){$lines.Add("_None._")}else{foreach($i in $s.Items){$lines.Add("- $($i.provider) / $($i.model)")}};$lines.Add("")};$lines.Add("## Changed");if($changed.Count -eq 0){$lines.Add("_None._")}else{foreach($i in $changed){$lines.Add(("- {0} — {1}"-f $i.key,($i.fields-join ", ")))}}}
$lines-join [Environment]::NewLine|Set-Content $MarkdownPath -Encoding utf8
[pscustomobject]@{SemanticChanged=($diff.baselineInitialized -or $added.Count -gt 0 -or $removed.Count -gt 0 -or $changed.Count -gt 0);BaselineInitialized=$diff.baselineInitialized;Counts=$diff.counts}
