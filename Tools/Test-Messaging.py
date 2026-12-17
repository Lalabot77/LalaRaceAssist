"""TASK 011. Disposable C# 7.3 source run. Requires .NET 8 SDK, no restore feed."""
import os
from pathlib import Path
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]


def run():
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp)
        for source in [*sorted((ROOT / 'Messaging').glob('*.cs')),
                       ROOT / 'TrackMarkerMessagingModels.cs', ROOT / 'Tools/MessagingCases.cs']:
            shutil.copy(source, path)
        (path / 'Cases.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup>
  <TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType>
  <LangVersion>7.3</LangVersion><RestoreSources>$(MSBuildProjectDirectory)</RestoreSources>
</PropertyGroup>
<ItemGroup><Reference Include="Newtonsoft.Json" HintPath="$(MSBuildToolsPath)/Newtonsoft.Json.dll"/></ItemGroup>
</Project>""")
        env = dict(os.environ, DOTNET_CLI_HOME=tmp, DOTNET_NOLOGO='1',
                   DOTNET_CLI_TELEMETRY_OPTOUT='1', NUGET_PACKAGES=str(path / 'packages'))
        subprocess.run(['dotnet', 'build', '-v:q'], cwd=tmp, env=env, check=True)
        subprocess.run(['dotnet', 'bin/Debug/net8.0/Cases.dll'], cwd=tmp, env=env, check=True)
        return (path / 'Messages.json').read_text(encoding='utf-8-sig')


if __name__ == '__main__':
    run()
