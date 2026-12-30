param([switch]$Pair)
$ErrorActionPreference='Stop'; . "$PSScriptRoot/Campaign.ps1"; $ctx=@{plan=Read-Campaign (Get-Content -Raw "$PSScriptRoot/single.json");offer=@{offer='a'*32;instance='b'*32;hostId=$PID;hostStart=[datetime]::UtcNow.Ticks};guard=@{Origin=Get-Tick};recording=@{digest='A'*64};id=[guid]::NewGuid().ToString()}
if ($Pair) {
    $ctx.plan=Read-Campaign (Get-Content -Raw "$PSScriptRoot/pair.json")
    $ctx.first=@{id='previous'}
    $ctx.secondGate=Get-Tick
}
$p=New-Permission $ctx
$env:IARequest=ConvertTo-Wire $p
$env:IAIntent=ConvertTo-Wire ([ordered]@{binding=$p;digest=Get-Digest $env:IARequest;tick=Get-Tick})
$env:IAPath=(Resolve-Path "$PSScriptRoot/../bin/002IB5B6/Release/LalaDevelopmentTools.dll").Path
$check=@'
$ErrorActionPreference="Stop"
$a=[Reflection.Assembly]::LoadFile($env:IAPath)
$e=$a.GetType("Lala.Development.TrialExchange",$true)
if ($a.GetName().Version.ToString() -ne '0.6.3.0' -or [Environment]::Is64BitProcess) { throw 'Wrong fixture DLL' }
$root=Join-Path ([IO.Path]::GetTempPath()) ('Lala-IB5B6-wire-'+[guid]::NewGuid())
[void][IO.Directory]::CreateDirectory($root)
$path=[IO.Path]::Combine([string]$root,'idle.json')
$publish=$a.GetType("Lala.Development.IdlePublisher",$true).GetMethod("Publish",[Reflection.BindingFlags]"NonPublic, Static")
[void]$publish.Invoke($null,@($path,[Text.Encoding]::UTF8.GetBytes('first')))
$held=[IO.File]::Open($path,'Open','Read','Read,Delete')
try {
    [void]$publish.Invoke($null,@($path,[Text.Encoding]::UTF8.GetBytes('second')))
    if ([IO.StreamReader]::new($held).ReadToEnd() -ne 'first' -or [IO.File]::ReadAllText($path) -ne 'second') {
        throw 'x86 publication'
    }
} finally { $held.Dispose() }
"PASS x86 held reader and atomic idle replacement"
foreach($kind in "Permission","StartIntent") {
    $t=$a.GetType("Lala.Development.$kind",$true)
    $method=$e.GetMethod("Decode",[Reflection.BindingFlags]"NonPublic, Static").MakeGenericMethod($t)
    $bytes=[Text.Encoding]::UTF8.GetBytes($(if ($kind -eq "Permission"){$env:IARequest}else{$env:IAIntent}))
    $obj=$method.Invoke($null,(,$bytes))
    if ($null -eq $obj -or [Environment]::Is64BitProcess){throw "Decode failed"}
    "PASS x86 CLR $kind"
}
'@
& "$env:WINDIR\SysWOW64\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -EncodedCommand ([Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($check)))
if ($LASTEXITCODE) { throw 'Framework wire round trip failed' }
