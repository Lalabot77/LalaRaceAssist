# Deterministic 002IB3 replay. Optional -Archive points to the original private
# evidence directory. No installed host or process launch.
param([string]$Archive)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/Campaign.ps1"
function Expect($Actual,$Expected) {
    if ($Actual -cne $Expected) { throw "Expected $Expected, saw $Actual" }
}
$hz=10000000L
$dispatch=@{tick=5*$hz;utc=[datetime]::UtcNow.Ticks}
$session=1
$plan=@{Controller=21;Created=$dispatch.utc-12*$hz;HostId=22;Started=$dispatch.utc-50*$hz
    Profile='single';Origin=$hz;UtcTicks=$dispatch.utc-4*$hz;Path='X:\Fixture\Host.exe'}
$campaign=[guid]::NewGuid().ToString()
$id=[guid]::NewGuid().ToString()
$base=Join-Path ([IO.Path]::GetTempPath()) $campaign
$slotPath="$base/01-$id"
[void][IO.Directory]::CreateDirectory($slotPath)
$permission=[ordered]@{campaignId=$campaign;ordinal=1;requestId=$id;gate='A';gateTick=$hz;profile='single'
    operation='returnLiveOnce';hostId=22;hostStart=$plan.Started;frequency=$hz;entryUntil=16*$hz
    issued=3*$hz;utc=$dispatch.utc-2*$hz;reader='IRacing';expected=@{file='20260616_133857.telemetry'}}
$request=ConvertTo-Wire $permission
$intent=ConvertTo-Wire ([ordered]@{binding=$permission;digest=Get-Digest $request;tick=4*$hz})
Write-Record "$slotPath/request.json" $request
Write-Record "$slotPath/start-intent.json" $intent
$ctx=Get-ForwardIntent $base $plan 1 $hz $hz
$born=$dispatch.utc+245242
$wire=New-ForwardReceipt $plan $permission $ctx.hash $dispatch 23 $born $session
$proof=@{id=23;born=$born;cimBorn=$born-2;path=$plan.Path;hash=$forwardImage;session=$session
    command='"X:\Fixture\Host.exe" -startreplay IRacing 20260616_133857.telemetry'
    parent=21;parentBorn=$plan.Created}
function New-Slot {
    @{ordinal=1;context=$ctx;id=23;born=$born;since=$dispatch.tick+350000;firstEnd=$dispatch.tick+530000;proof='pending'}
}
# Captured first-positive clock through rejection, normalized to dispatch.
$offsets=@{
    primary=348756,1867805,3279298,4655273,6027747,7278827,8601783,9877407,11274704
    reserve=349613,1874289,3282420,4654932,6026545,7276566,8645718,9885360,11273260
}
if ($Archive) {
    $original=Get-Content "$Archive/Final/final.json"|ConvertFrom-Json
    $events=Get-Content "$Archive/ProcessArchive/process.jsonl"|ConvertFrom-Json
    $launch=$original.launcher
    $actual=($events|Where-Object {$_.kind -eq 'Identity' -and $_.id -eq $launch.id}).data
    $exit=($events|Where-Object {$_.kind -eq 'Exit' -and $_.id -eq $launch.id}).data
    $guards=Get-Content "$Archive/Final/guards/plan.json"|ConvertFrom-Json
    if ($actual.created -ne $launch.created -or $actual.parent -ne $guards.Controller -or
        $actual.parentBorn -ne $guards.Created -or $actual.path -ne $guards.Path -or
        $actual.imageHash -cne $forwardImage -or $actual.session -ne $session -or
        $actual.arguments -cne ('"'+$guards.Path+'" '+(Get-ForwardArguments 1)) -or
        $exit.exited-$actual.created -ne 12621568) { throw 'Original identity drift' }
}
foreach ($role in 'primary','reserve') {
    $times=$offsets[$role]
    if ($Archive) {
        $lines=Get-Content "$Archive/Final/guards/$role.polls"
        $positive=@($lines|Where-Object {$_ -like 'poll,*' -and $_.Split(',')[6] -ne '0'})
        Expect $positive.Count 9
        for ($i=0;$i -lt 9;$i++) {
            $v=$positive[$i].Split(',')
            Expect $v[5] 'FirstStart'
            Expect $v[6] 1
            Expect $v[10].Trim() "$($launch.id)/$($launch.created)"
            Expect ([long]$v[1]-$launch.dispatch.tick) $times[$i]
            Expect ([long]$v[8]) ($times[$i]-$times[0])
        }
    }
    $s=New-Slot
    $clockBase=$dispatch.tick
    $observedProof=$proof
    $boundPlan=$plan
    $receipt=$wire
    if ($Archive) {
        $clockBase=$launch.dispatch.tick
        $s.id=$launch.id
        $s.born=$launch.created
        $s.firstEnd=[long]$positive[0].Split(',')[3]
        $boundPlan=$guards
        $intentText=Get-Content "$Archive/Final/01-*/start-intent.json" -Raw
        $binding=$intentText|ConvertFrom-Json
        $s.context=@{tick=$binding.tick;permission=$binding.binding;hash=Get-ForwardDigest $intentText}
        $receipt=New-ForwardReceipt $guards $binding.binding $s.context.hash $launch.dispatch $s.id $s.born $session
        # The new receipt is reconstructed, and CIM precision is modeled from
        # the verified birth. Neither field was independently archived in IB3.
        $observedProof=@{id=$s.id;born=$actual.created;cimBorn=$actual.created;session=$actual.session
            parent=$actual.parent;parentBorn=$actual.parentBorn;path=$actual.path
            command=$actual.arguments;hash=$actual.imageHash}
    }
    $s.since=$clockBase+$times[0]
    $old=@()
    $new=@()
    foreach ($elapsed in $times) {
        $now=$clockBase+$elapsed
        # Original: one extra, FirstStart, non-empty continuously.
        $old+=if ($now-$s.since -ge $hz) { 'threshold' } else { 'continue' }
        # Counterfactual publication and independent proof by poll three.
        if ($elapsed -eq $times[2]) {
            Expect (Test-ForwardReceipt $receipt $boundPlan $s $session $now $hz) bound
            $s.proof=Test-ForwardProof $observedProof $boundPlan $s $session
        }
        $new+=Get-ForwardDecision $s $now $hz
    }
    Expect ($old -join ',') ((@('continue')*8+@('threshold')) -join ',')
    Expect ($new -join ',') ((@('pending')*2+@('verified')*7) -join ',')
    "PASS $role old threshold at $(($times[8]-$times[0])/$hz) s, corrected $new"
}

foreach ($delay in 0,($hz-1),$hz,($hz+1)) {
    $s=New-Slot
    $now=$s.since+$delay
    $expected=if ($delay -ge $hz) { 'unresolved-timeout' } else { 'pending' }
    Expect (Get-ForwardDecision $s $now $hz) $expected
    Expect (Test-ForwardReceipt $wire $plan $s $session $now $hz) bound
    Expect (Get-ForwardDecision $s $now $hz) $expected
    $s.proof=Test-ForwardProof $proof $plan $s $session
    if ($delay -lt $hz) {
        Expect (Get-ForwardDecision $s $now $hz) verified
        Expect (Get-ForwardDecision $s ($dispatch.tick+2*$hz-1) $hz) verified
        Expect (Get-ForwardDecision $s ($dispatch.tick+2*$hz) $hz) dispatch-ceiling
        Expect (Get-ForwardDecision $s ($dispatch.tick+2*$hz+1) $hz) dispatch-ceiling
    } else { Expect (Get-ForwardDecision $s $now $hz) unresolved-timeout }
}
$s=New-Slot
foreach ($field in 'id','born','cimBorn','path','hash','session','command','parent','parentBorn') {
    $bad=$proof.Clone()
    $bad[$field]=0
    Expect (Test-ForwardProof $bad $plan $s $session) os-mismatch
}
foreach ($field in 'campaign','ordinal','request','intent','gate','gateTick','profile','controller','controllerBorn',
    'host','hostBorn','child','childBorn','image','sha256','session','arguments','dispatch','utc') {
    $bad=$wire|ConvertFrom-Json
    $bad.$field=0
    Expect (Test-ForwardReceipt (ConvertTo-Wire $bad) $plan $s $session $s.since $hz) receipt-mismatch
}
$s.process=@{HasExited=$false}
$w=@{slot=$s;hz=$hz;session=$session}
$p=@{Id=23;StartTime=[datetime]::new($born+100,[DateTimeKind]::Utc)}
Expect (Update-ForwardGuard $w $plan @($p) FirstStart 1 2 $null) replacement
Expect (Update-ForwardGuard $w $plan @($p,$p) FirstStart 1 2 $null) multiple
Expect (Update-ForwardGuard $w $plan @($p) Settling 1 2 $null) settlement
Expect (Update-ForwardGuard $w $plan @($p) Between 1 2 $null) outside-dispatch
$p.Id=24
Expect (Update-ForwardGuard $w $plan @($p) FirstStart 1 2 $null) replacement
$s.retired=$true
Expect (Update-ForwardGuard $w $plan @($p) FirstStart 1 2 $null) retired
foreach ($exitStamp in 504911232000000000L,$born,([datetime]::UtcNow.AddHours(1).Ticks)) {
    if ($null -ne (Get-ForwardExit @{ExitTime=[datetime]::new($exitStamp)} $born)) { throw 'Invalid exit time accepted' }
}
'PASS missing, delayed and exact boundaries, receipts and OS identity, PID reuse, replacement, retirement, multiple, settlement and invalid exits'

# An empty census can be the first sample after a cutoff. Require a valid
# earlier OS exit, and never allow a second child in the same slot.
foreach ($verified in $false,$true) {
    $limit=if ($verified) { 2*$hz } else { $hz }
    $begin=[datetime]::UtcNow.AddSeconds(-4).Ticks
    foreach ($delta in -1,0,1,$null) {
        $endStamp=if ($null -ne $delta) { [datetime]::new(($begin+$limit+$delta),[DateTimeKind]::Utc) }
        $instance=@{process=@{HasExited=$true;ExitTime=$endStamp};born=$begin+1;ordinal=1
            verified=$verified;utc=$begin;firstUtc=$begin;dispatch=$hz;since=$hz}
        $watch=@{slot=$instance;hz=$hz}
        $after=$hz+$limit+100
        $expected=if ($delta -eq -1) { 'exited' } else { 'late-or-unknown-exit' }
        Expect (Update-ForwardGuard $watch $plan @() FirstRun $after $after $null) $expected
        Expect (Update-ForwardGuard $watch $plan @($p) FirstRun $after $after $null) retired
    }
}
'PASS retirement across one- and two-second cutoffs, including unavailable OS exit'
