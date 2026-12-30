#requires -Version 7.4
# Private advertisements and fixture processes only. No installed host or dispatch.
param([ValidateSet('Target','Stress','Combined')][string]$Profile='Target')
$ErrorActionPreference='Stop'
$source=Get-Content "$PSScriptRoot/../IdlePublisher.cs" -Raw
Add-Type -TypeDefinition ($source + @'
namespace IdleTests {
using System.Threading;
using System.Threading.Tasks;
public static class IdleOverlap {
    public static int[] Measure(string dir, int total, bool legacy, long[] timings) {
        string path=Path.Combine(dir,"idle.json");
        Action<int> publish=i=>{
            byte[] bytes=Encoding.UTF8.GetBytes("{\"sequence\":"+i+",\"end\":true}");
            if (!legacy) { Lala.Development.IdlePublisher.Publish(path,bytes); return; }
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            using (var f=File.Open(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                f.Write(bytes,0,bytes.Length); f.Flush(true);
            }
            if (File.Exists(path)) File.Replace(temp,path,null);
            else File.Move(temp,path);
        };
        publish(1);
        var ready=new CountdownEvent(2);
        var stop=new CancellationTokenSource();
        int[] reads=new int[10];
        Func<int,Task> start=offset=>Task.Run(()=>{
            int last=0, consecutive=0;
            while (!stop.IsCancellationRequested) {
                int seen;
                try {
                    using (var f=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete))
                    using (var r=new StreamReader(f)) {
                        var wire=r.ReadToEnd();
                        seen=int.Parse(wire.Split(':')[1].Split(',')[0]);
                        if (seen<last || wire!="{\"sequence\":"+seen+",\"end\":true}") throw new InvalidDataException("Torn idle");
                    }
                } catch(IOException ex) when (ex.HResult==unchecked((int)0x80070002) || ex.HResult==unchecked((int)0x80070020)) {
                    if ((ex.HResult & 65535)==32) consecutive++; else consecutive=0;
                    reads[offset+4]=Math.Max(reads[offset+4],consecutive);
                    reads[offset+((ex.HResult & 65535)==2 ? 1 : 2)]++;
                    continue;
                }
                consecutive=0;
                if (++reads[offset]==1) ready.Signal();
                if (seen>last) reads[offset+3]++;
                last=seen;
            }
        });
        Task a=start(0), b=start(5);
        try {
            if (!ready.Wait(3000)) throw new Exception("Missing readers");
            for(int i=2;i<=total;i++) {
                long startTick=System.Diagnostics.Stopwatch.GetTimestamp();
                publish(i);
                timings[i-2]=System.Diagnostics.Stopwatch.GetTimestamp()-startTick;
            }
        } finally {
            stop.Cancel();
            if(!Task.WaitAll(new[]{a,b},3000)) throw new Exception("Missing stop");
        }
        if(reads[3]<2 || reads[8]<2) throw new Exception("No overlap");
        return reads;
    }
}
}
public static class IdleHarness {
    public static void Publish(string path,string wire) {
        Lala.Development.IdlePublisher.Publish(path,System.Text.Encoding.UTF8.GetBytes(wire));
    }
}
'@) -Language CSharp -CompilerOptions '/langversion:7.3'
. "$PSScriptRoot/Campaign.ps1"
$root=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B6-idle-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($root)
"Private idle evidence $root"
$plan=Read-Campaign (Get-Content "$PSScriptRoot/single.json" -Raw)
$plan.campaignId=[guid]::NewGuid().ToString()
$c=New-Run $plan $PID
$c.instance='a'*32
$c.home="$root/instances/$($c.instance)"
$c.started=[Diagnostics.Process]::GetCurrentProcess().StartTime.ToUniversalTime().Ticks
[void][IO.Directory]::CreateDirectory("$($c.home)/inbox")
$c.recording=@{digest='A'*64}
$path="$($c.home)/idle.json"
$realRead=(Get-Command Read-Record).ScriptBlock
$script:adjust=0L
function Get-Tick { if ($script:fixed) { return $script:fixed }; [Diagnostics.Stopwatch]::GetTimestamp()+$script:adjust }
function New-Advertisement {
    [ordered]@{expires=(Get-Tick)+120*$frequency;frequency=$frequency;hostId=$PID;hostStart=$c.started
        instance=$c.instance;offer='b'*32;sequence=4;tick=Get-Tick;utc=[datetime]::UtcNow.Ticks;version='0.7.0.0'}
}
function Publish-IdleFixture([string]$Wire) {
    [IdleHarness]::Publish($path,$Wire)
}

# Move the publication to a known side of an actual failed open. Limit the
# injected schedule to this child PowerShell scope. Never intercept commands.
function Read-Record($Path,$Limit=8192) {
    if ([IO.Path]::GetFileName($Path) -cne 'idle.json') { return & $realRead $Path $Limit }
    $probe.reads++
    try { $raw=& $realRead $Path $Limit }
    catch [IO.FileNotFoundException] {
        if ($probe.reads -eq 1 -and $probe.publish) {
            if ($probe.ctx.permission -or $probe.ctx.dispatch) { throw 'Premature action' }
            Publish-IdleFixture $probe.publish
            if ($probe.late) { $script:adjust=$frequency*2 }
            if ($probe.withdraw) { $probe.ctx.space.Stopped=$true }
        }
        throw
    }
    if ($probe.slow -and $probe.reads -eq 2) { $script:adjust=$frequency*2 }
    $raw
}
function Start-IdleCase($Name) {
    $script:fixed=$null
    $script:adjust=0L
    if ([IO.File]::Exists($path)) { [IO.File]::Move($path,"$root/$Name.prior") }
    $state=$c.Clone()
    $state.idleReads=@{rereads=0}
    $script:probe=@{reads=0;name=$Name;ctx=$state}
    $state
}
function Expect-IdleStop($State,$Reads,$Message,[long]$Limit=[long]::MaxValue) {
    $before=$State.offer
    try { Assert-Idle $State $Limit; throw 'Accepted invalid idle' }
    catch {
        if ($_.Exception.Message -eq 'Accepted invalid idle' -or $_.Exception.ToString() -notmatch $Message) { throw }
        $detail=Get-FaultDetail $_
        Write-Record "$root/$($probe.name).stop" (ConvertTo-Wire @{read=$State.idleReads;detail=$detail})
    }
    if ($probe.reads -ne $Reads -or ![object]::ReferenceEquals($before,$State.offer) -or
        $State.permission -or $State.dispatch) { throw "Invalid stop $($probe.name), reads=$($probe.reads)" }
}

$x=Start-IdleCase Initial
$probe.publish=ConvertTo-Wire (New-Advertisement)
Assert-Idle $x
if ($probe.reads -ne 2 -or $x.offer.sequence -ne 4 -or $x.idleReads.last.first.hresult -ne -2147024894) {
    throw 'Initial absence not established'
}
$x.guard=@{Origin=Get-Tick;Seconds=90}
[IO.File]::Move($path,"$root/initial.saved")
$probe.reads=0
$o=New-Advertisement
$o.expires=$x.offer.expires
$o.sequence=10
$probe.publish=ConvertTo-Wire $o
Assert-Idle $x
if ($probe.reads -ne 2 -or $x.offer.sequence -ne 10 -or $x.idleReads.rereads -ne 2) { throw 'Post-arm sequence' }
'PASS initial missing name, same fresh post-arm offer at sequence 10, one reread each'

foreach ($test in 'Late','Slow','NoRoom','Expired','PreArm','Dispatch','Withdraw','NoPublisher','Locked') {
    $x=Start-IdleCase $test
    $o=New-Advertisement
    $until=(Get-Tick)+$frequency
    $probe.publish=ConvertTo-Wire $o
    switch ($test) {
        Late { $probe.late=$true; Expect-IdleStop $x 1 'withdrawn or expired' $until }
        Slow { $probe.slow=$true; Expect-IdleStop $x 2 'withdrawn or expired' $until }
        NoRoom { $script:fixed=Get-Tick; $x.offer=[pscustomobject]$o; $x.offer.expires=(Get-Tick)+$frequency/200
            Expect-IdleStop $x 1 'withdrawn or expired' }
        Expired { $x.guard=@{Origin=(Get-Tick)-90*$frequency;Seconds=90};Expect-IdleStop $x 0 'withdrawn or expired' }
        PreArm { $x.space=@{Stopped=$false};$x.prepareUntil=$until;$probe.late=$true
            Expect-IdleStop $x 1 'withdrawn or expired' }
        Dispatch { $x.guard=@{Origin=(Get-Tick)-10*$frequency;Seconds=90};$probe.slow=$true
            Expect-IdleStop $x 2 'withdrawn or expired' }
        Withdraw { $x.prepareUntil=$until;$x.space=@{Stopped=$false};$probe.withdraw=$true;Expect-IdleStop $x 1 'withdrawn or expired' }
        NoPublisher {
            $x.target=Start-Process -FilePath (Get-Process -Id $PID).Path -WindowStyle Hidden -PassThru -ArgumentList '-NoProfile','-Command','"exit 37"'
            if (!$x.target.WaitForExit(6000) -or $x.target.ExitCode -ne 37) { throw 'Publisher fixture exit' }
            Publish-IdleFixture (ConvertTo-Wire (New-Advertisement))
            Expect-IdleStop $x 0 'withdrawn or expired'
        }
        Locked {
            Publish-IdleFixture $probe.publish
            $f=[IO.File]::Open($path,'Open','ReadWrite','None')
            try { Expect-IdleStop $x 2 'IOException' } finally { $f.Dispose() }
            $final=Read-Record "$root/Locked.stop"|ConvertFrom-Json
            if ($x.idleReads.last.first.hresult -ne -2147024864 -or $final.detail.hresult -ne -2147024864) { throw 'Wrong lock refusal' }
        }
    }
}
'PASS arrival and completion beyond cutoff, insufficient margin, expired campaign, STOP, departed publisher and persistent lock'

foreach ($test in 'Stale','ExpiredOffer','Campaign','Instance','Version','Host','Nonce','Regressed','ChangedExpiry','Malformed','MissingField','Duplicate','WrongType','Contradiction','Rejected','InvalidSecond') {
    $x=Start-IdleCase $test
    $o=New-Advertisement
    $x.offer=[pscustomobject]$o
    $wire=ConvertTo-Wire $o
    $reads=1
    $message='Inactive offer'
    switch ($test) {
        Stale { $o.tick-=2*$frequency }
        ExpiredOffer { $o.expires=(Get-Tick)-1 }
        Campaign { $x.run+='.wrong';$reads=0;$message='campaign changed' }
        Instance { $o.instance='f'*32 }
        Version { $o.version='0.0.0.0' }
        Host { $o.hostId++ }
        Nonce { $o.offer='c'*32 }
        Regressed { $o.sequence-- }
        ChangedExpiry { $o.expires++ }
        Malformed { $wire='{';$message='JsonReaderException' }
        MissingField { $o.Remove('utc');$message='Incomplete idle' }
        Duplicate { $wire='{"sequence":4,'+$wire.Substring(1);$message='Duplicate idle' }
        WrongType { $o.sequence='4';$message='InvalidOperationException' }
        Contradiction { $o.campaignId='foreign';$message='Unexpected idle' }
        Rejected { $o.offer='d'*32;$x.offer=$null;Write-Record "$($x.home)/$($o.offer).rejected.json" '{}' }
        InvalidSecond { $probe.publish='{';$reads=2;$message='JsonReaderException' }
    }
    if ($test -notin 'Malformed','Duplicate') { $wire=ConvertTo-Wire $o }
    if ($test -ne 'InvalidSecond') { Publish-IdleFixture $wire }
    Expect-IdleStop $x $reads $message
}
'PASS stale, expired, foreign binding, rejected, regressed, malformed, incomplete and contradictory data refused'

$x=Start-IdleCase Handoff
$x.sealed=$true
$x.betweenDeadline=(Get-Tick)+35*$frequency
$x.guard=@{Origin=(Get-Tick)-30*$frequency;Seconds=120}
$prior=New-Advertisement
$prior.tick-=10*$frequency
Publish-IdleFixture (ConvertTo-Wire $prior)
$until=(Get-Tick)+2*$frequency
Assert-Idle $x $until $prior.offer
if ($x.offer) { throw 'Old A admitted' }
[IO.File]::Move($path,"$root/oldA")
$new=New-Advertisement
$new.offer='c'*32
$new.sequence=50
$probe.reads=0
$probe.publish=ConvertTo-Wire $new
Assert-Idle $x $until $prior.offer
if ($x.offer.offer -ne $new.offer -or $probe.reads -ne 2) { throw 'B observation' }
$held=[IO.File]::Open($path,'Open','Read','Read,Delete')
try {
    $new.sequence++
    Publish-IdleFixture (ConvertTo-Wire $new)
    $old=[IO.StreamReader]::new($held).ReadToEnd()|ConvertFrom-Json
    Assert-Idle $x $until $prior.offer
    if ($old.sequence -ne 50 -or $x.offer.sequence -ne 51) { throw 'Replacement view' }
} finally { $held.Dispose() }
'PASS handoff rejects old offer, survives a missing name, held reader sees prior complete file and next open sees growth'

$x=Start-IdleCase Absent
try { Assert-Idle $x;throw 'Missing publication accepted' }
catch [IO.FileNotFoundException] { Stop-FailedRun $x $_.Exception.Message $_ 3>$null }
$abort=Read-Record "$($x.run)/abort"|ConvertFrom-Json
$result=Read-Record "$($x.slot)/result.json" 32768|ConvertFrom-Json
if ($probe.reads -ne 2 -or $abort.idleRead.first.hresult -ne -2147024894 -or $abort.detail.hresult -ne -2147024894 -or
    $result.failure.idleRead.attempts -ne 2 -or $result.verdict -ne 'SKIPPED' -or $result.dispatch -or
    $result.invocations -or (Test-Path "$($x.slot)/request.json") -or !(Test-Path "$root/outstanding.json")) { throw 'Missing STOP evidence' }
'PASS persistent absence retains first and final evidence, skipped result and outstanding claim without permission'

# Exactly two readers per wave, counting every failed open. No retry in
# either publisher. The old comparison uses the pre-correction replacement.
function Test-Publication($Name,$Count,[bool]$Legacy) {
    $dir="$root/$Name"
    [void][IO.Directory]::CreateDirectory($dir)
    $elapsed=[long[]]::new($Count)
    $reads=[IdleTests.IdleOverlap]::Measure($dir,($Count+1),$Legacy,$elapsed)
    $wire=@{legacy=$Legacy;readers=$reads;frequency=$frequency;publishTicks=$elapsed}
    Write-Record "$root/$Name.json" (ConvertTo-Wire $wire) -Limit 32768
    if (!$Legacy -and ($reads[1] -or $reads[2] -or $reads[6] -or $reads[7])) { throw "Unavailable corrected advertisement $reads" }
    if ((Read-Record "$dir/idle.json"|ConvertFrom-Json).sequence -ne $Count+1 -or
        @(Get-ChildItem $dir -Filter '*.tmp').Count) { throw 'Incomplete publication' }
    if ($Legacy -and [math]::Max($reads[4],$reads[9]) -lt 2) { throw 'Consecutive sharing fault not reproduced' }
    "PASS $Name $Count publications, complete / missing / shared / distinct / max consecutive sharing errors $reads"
}
try { [IdleHarness]::Publish("$root/request.json",'{}'); throw 'Overwrite scope lost' }
catch { if ($_.Exception.GetBaseException().Message -ne 'Unexpected advertisement' -or
    (Test-Path "$root/request.json")) { throw } }
if ($Profile -eq 'Target') { Test-Publication Legacy 200 $true }
$waves=if ($Profile -eq 'Stress') { 3 } else { 1 }
for ($w=1;$w -le $waves;$w++) { Test-Publication "Atomic$w" 200 $false }
