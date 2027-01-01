param([Parameter(Mandatory=$true)][string]$Evidence, [Parameter(Mandatory=$true)][string]$ReferenceRoot)
$ErrorActionPreference='Stop'
$tools=Split-Path $PSScriptRoot
$release=Join-Path (Split-Path $tools) 'bin\Release'
$csc=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -all -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
$fw=Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$dir=(New-Item -ItemType Directory -Path $Evidence).FullName
$exe=Join-Path $release 'View004G.exe'
$source=Get-Content -Raw (Join-Path $tools 'EngineerViewRegression.cs')
$before='Call(session,"Confirm","1/1",41.0,3.15,false,null,null);'
$after='if(!(bool)Call(session,"Confirm",Read(session,"EditToken"),41.0,3.15,false)) throw new Exception("Initial confirmation");'
if(!$source.Contains($before)){throw 'Review Confirm adapter'}
$source=$source.Replace($before,$after)
$source | Set-Content -Encoding utf8 "$dir\View.cs"
& $csc /nologo /langversion:7.3 /platform:x86 /debug:pdbonly "/out:$exe" "/r:$release\LaunchPlugin.dll" "/r:$fw\PresentationCore.dll" "/r:$fw\PresentationFramework.dll" "/r:$fw\WindowsBase.dll" "/r:$fw\System.Xaml.dll" "$dir\View.cs"
if($LASTEXITCODE){throw 'WPF adapter compilation'}
& $exe $ReferenceRoot "$release\LaunchPlugin.dll" $dir
if($LASTEXITCODE){throw 'WPF fixture failed'}
