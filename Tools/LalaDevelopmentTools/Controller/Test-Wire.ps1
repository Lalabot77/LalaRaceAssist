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
$env:IAPath=(Resolve-Path "$PSScriptRoot/../bin/002IB5B1/Release/LalaDevelopmentTools.dll").Path
$check=@'
$ErrorActionPreference="Stop"
$a=[Reflection.Assembly]::LoadFile($env:IAPath)
$e=$a.GetType("Lala.Development.TrialExchange",$true)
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
