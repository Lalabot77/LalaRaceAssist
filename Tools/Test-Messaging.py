"""MSGV1 and custom message metadata. Disposable C# 7.3 source run. Requires .NET 8 SDK, no restore feed."""
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]


def custom_message_source():
    source = (ROOT / 'LalaLaunch.cs').read_text(encoding='utf-8-sig')

    def member(signature, indent=8):
        pad = ' ' * indent
        matches = re.findall(rf'^{pad}{re.escape(signature)}[^\n]*\n{pad}{{.*?^{pad}}}$', source, re.M | re.S)
        if len(matches) != 1:
            raise ValueError(f'Review custom message fixture boundary for {signature}')
        return matches[0]

    if source.count('AttachCustomMessageExports();') != 1:
        raise ValueError('Expected one custom message registration')
    return '\n'.join([
        'using System; using System.ComponentModel; using System.Runtime.CompilerServices;',
        'using Newtonsoft.Json; namespace LaunchPlugin {',
        member('public class CustomMessageSlot ', 4),
        'partial class CustomMessageCases {',
        next(line for line in source.splitlines() if 'const int CustomPitMessageSlotCount =' in line),
        member('private void AttachCore('),
        member('private void AttachCustomMessageExports('),
        member('private static string ResolvePropertySnapshotGroup('),
        '} }'])


def run():
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp)
        for source in [*sorted((ROOT / 'Messaging').glob('*.cs')),
                       ROOT / 'TrackMarkerMessagingModels.cs', ROOT / 'Tools/MessagingCases.cs',
                       ROOT / 'Tools/CustomMessageCases.cs']:
            shutil.copy(source, path)
        (path / 'CustomMessageSource.cs').write_text(custom_message_source(), encoding='utf-8')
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
