# Developer rebuild. Supply the already extracted Microsoft.Web.WebView2 1.0.2903.40 package.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string] $Sdk,
    [Parameter(Mandatory = $true)][string] $Output
)
$ErrorActionPreference = 'Stop'
$compiler = (Get-Command csc.exe -CommandType Application -ErrorAction Stop).Source
$framework = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$managed = Join-Path $Sdk 'lib\net462'
$loader = Join-Path $Sdk 'runtimes\win-x64\native\WebView2Loader.dll'
$refs = @('mscorlib','System','System.Core','System.Drawing','System.Windows.Forms','System.Speech','System.Web.Extensions')
$files = foreach ($name in $refs) { Join-Path $framework "$name.dll" }
$web = foreach ($name in @('Core','WinForms')) { Join-Path $managed "Microsoft.Web.WebView2.$name.dll" }
foreach ($item in ($files + $web + @($loader))) {
    if (!(Test-Path -LiteralPath $item -PathType Leaf)) { throw "Missing dependency $item" }
}
if (Test-Path -LiteralPath $Output) { throw 'Choose a new evaluation directory outside the repository.' }
$folder = New-Item -ItemType Directory -Path $Output
$references = foreach ($item in ($files + $web)) { "/reference:$item" }
$exe = Join-Path $folder.FullName 'TestDirector.exe'
& $compiler /nologo /noconfig /nostdlib /langversion:7.3 /target:winexe /platform:x64 /deterministic /optimize+ /warnaserror "/out:$exe" @references (Join-Path $PSScriptRoot 'Companion.cs')
if ($LASTEXITCODE -ne 0) { throw 'Companion compilation failed.' }
Copy-Item -LiteralPath ($web + @($loader)) -Destination $folder.FullName
Copy-Item -LiteralPath (Join-Path $PSScriptRoot '..\Test-Director.html') -Destination $folder.FullName
foreach ($name in @('LICENSE.txt','NOTICE.txt')) {
    Copy-Item -LiteralPath (Join-Path $Sdk $name) -Destination (Join-Path $folder.FullName "WebView2-$name")
}
