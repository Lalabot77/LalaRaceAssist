param([string] $SimHub = 'C:\Program Files (x86)\SimHub', [string] $Samples)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
$exe = Join-Path $root 'bin\Release\EngineerRegression.exe'
& $compiler /nologo /langversion:7.3 /define:ENGINEER_FIXTURE /target:exe /platform:x86 /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/r:$SimHub\NCalc.dll" "$PSScriptRoot\EngineerBindings.cs" "/out:$exe" "$root\PitObservation.cs" "$root\DriverAuthority.cs" "/r:$root\bin\Release\Newtonsoft.Json.dll" "/r:$root\bin\Release\LaunchPlugin.dll" "$root\StintFuelMath.cs" "$root\EngineerOperations.cs" "$root\EngineerKeypad.cs" "$root\EngineerComparisons.cs" "$root\EngineerEnvironment.cs" "$root\EngineerGapTrend.cs" "$root\EngineerDisplay.cs" "$root\EngineerOverview.cs" "$root\EngineerPlan.cs" "$root\EngineerCompetitors.cs" "$root\EngineerTrial.cs" "$root\EngineerRecovery.cs" "$root\EngineerStore.cs" "$root\EngineerContinuity.cs" "$root\EngineerSession.cs" "$root\EngineerContext.cs" "$PSScriptRoot\EngineerRegression.cs" "$PSScriptRoot\EngineerRecoveryCases.cs" "$PSScriptRoot\EngineerRecording.cs"
if ($LASTEXITCODE) { throw 'Engineer test compilation failed.' }
& $exe $SimHub $Samples
if ($LASTEXITCODE) { throw 'Engineer regression failed.' }
