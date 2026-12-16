$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
$exe = Join-Path $root 'bin\Release\EngineerRegression.exe'
& $compiler /nologo /langversion:7.3 /target:exe "/out:$exe" "$root\PitObservation.cs" "$root\DriverAuthority.cs" "/r:$root\bin\Release\Newtonsoft.Json.dll" "/r:$root\bin\Release\LaunchPlugin.dll" "$root\EngineerDisplay.cs" "$root\EngineerSession.cs" "$root\EngineerContext.cs" "$PSScriptRoot\EngineerRegression.cs"
if ($LASTEXITCODE) { throw 'Engineer test compilation failed.' }
& $exe
if ($LASTEXITCODE) { throw 'Engineer regression failed.' }
