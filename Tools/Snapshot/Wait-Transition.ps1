# Read-only operator cue. Neither guard depends on this console.
param(
    [Parameter(Mandatory)][string]$Evidence,
    [Parameter(Mandatory)][ValidateRange(1,2147483647)][int]$Race,
    [Parameter(Mandatory)][ValidateSet('Finish','Live')][string]$Until
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Campaign.ps1"
$plan = Get-Content -LiteralPath "$Evidence/plan.json" -Raw | ConvertFrom-Json
if ($plan.termination -ne '018E' -or $Race -gt $plan.maximum) { throw 'Check campaign plan' }
$target = Get-Process -Id $plan.hostId
if ($target.ProcessName -ne 'SimHubWPF' -or $target.StartTime.ToUniversalTime().Ticks -ne [long]$plan.started) {
    throw 'Host changed'
}
$workers = foreach ($name in 'primary','reserve') {
    $worker,$bound,$started,$offset = (Get-Content -LiteralPath "$Evidence/$name.ready") -split ' '
    if ($bound -ne "$($plan.hostId)" -or $started -ne $plan.started -or $offset -ne "$($plan.offset)") {
        throw 'Guard binding mismatch'
    }
    Get-Process -Id $worker
}
if ($workers[0].Id -eq $workers[1].Id) { throw 'Require two workers' }
$wait = [Diagnostics.Stopwatch]::StartNew()
$budget = if ($Until -eq 'Finish') { 60 } else { 3 }
do {
    $journals = foreach ($name in 'primary','reserve') {
        if ((Get-Item -LiteralPath "$Evidence/$name.err").Length -or
            ([datetime]::UtcNow - (Get-Item -LiteralPath "$Evidence/$name.csv").LastWriteTimeUtc).TotalSeconds -ge 5) {
            throw 'Guard unhealthy'
        }
        ,@(Get-Content -LiteralPath "$Evidence/$name.events")
    }
    if ($target.HasExited -or $workers[0].HasExited -or $workers[1].HasExited) { throw 'Process exited' }
    if (Test-Transition $journals[0] $journals[1] $Race $Until) {
        $target.Refresh()
        if (!$plan.window -or $target.MainWindowHandle.ToInt64() -ne $plan.window -or
            $target.MainWindowTitle -cne $plan.title) { throw 'Verify original SimHub window immediately' }
        if ($Until -eq 'Finish') {
            $stamp = $journals[0][-1].Split('|')[2]
            $age = [datetime]::Now - [datetime]::ParseExact($stamp,'yyyy-MM-dd HH:mm:ss,fff',[cultureinfo]::InvariantCulture)
            if ($age.TotalSeconds -lt 0 -or $age.TotalSeconds -ge 10) { throw 'Stale finish. Intervene immediately.' }
        }
        $journals[0] | Select-Object -Last 3
        return
    }
    Start-Sleep -Milliseconds 100
} while ($wait.Elapsed.TotalSeconds -lt $budget)
throw "No paired $Until confirmation. Check host and intervene."
