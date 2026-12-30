"""Compile a disposable C# 7.3 source fixture. No plugin build or installation."""
import argparse
from pathlib import Path
import os
import re
import shutil
import subprocess
import tempfile

TOOLS = Path(__file__).resolve().parent
ROOT = TOOLS.parent

# Copy whole, uniquely named members verbatim. Require the current class indentation.
MEMBERS = """
MonitorCarOppH2HCheckState MonitorStaleCheckState MonitorPitWarningResult
PublishMonitorSystemEvent UpdateMonitorFuelDataRecoveredAutoClear
MaybeWriteMonitorEventCsv IsMonitorEventCsvRecordable ResolveMonitorEventCategory
ResetMonitorStaleHealthStates UpdateMonitorStaleCheckState SelectActiveMonitorStaleHealthState
CanPublishMonitorStaleHealthWarning ClearActiveMonitorStaleHealthWarningIfOwned
SelectActiveMonitorCarOppH2HCheckState PublishMonitorCarOppH2HHealthWarning
ShouldSuppressMonitorRaceEndingFuelGuidance IsMonitorPostPitRefuelOffInhibitActive
PublishMonitorPitWarningOrClear
""".split()


def monitor_members():
    src = (ROOT / 'LalaLaunch.cs').read_text(encoding='utf-8-sig')
    parts = ['using System; namespace LaunchPlugin { partial class MonitorFixture {']
    for name in MEMBERS:
        pattern = rf'^        private [\w ]+ {name}(?:\([^{{;]*?\))?\n        {{\n[\s\S]*?^        }}$'
        found = re.findall(pattern, src, re.M)
        expected = 2 if name == 'PublishMonitorPitWarningOrClear' else 1
        if len(found) != expected:
            raise ValueError(f'Review source boundary for {name}: {len(found)} matches')
        parts.extend(found)
    parts.extend(re.findall(
        r'^        private (?:readonly Monitor(?:Stale|CarOppH2H)CheckState |'
        r'const double Monitor(?:StaleRepeatLog|LaunchActiveTooLong|FuelDataRecoveredHold)Seconds |'
        r'(?:bool|double|int|DateTime) _monitor(?:FuelProjection|FuelLearning|FuelDataRecoveredSince|PostPitRefuelOff(?:Inhibit|Exit)))[^\n]+;$',
        src, re.M))
    return '\n'.join(parts + ['}}'])


def shift_members():
    src = (ROOT / 'LalaLaunch.cs').read_text(encoding='utf-8-sig')

    def one(pattern):
        matches = re.findall('^        ' + pattern + '$', src, re.M)
        if len(matches) != 1:
            raise ValueError(f'Review Shift Assist boundary for {pattern}: {len(matches)} matches')
        return matches[0]

    return '\n'.join([
        'using System; using System.Collections.Generic; namespace LaunchPlugin {',
        'partial class ShiftSettings {',
        one(r'private bool _shiftAssistEnabled = .*;\n        public bool ShiftAssistEnabled\n[\s\S]*?^        }'),
        '} partial class ShiftExport {',
        one(r'private static readonly object BoxedTrue = .*;'),
        one(r'private static readonly object BoxedFalse = .*;'),
        one(r'private readonly Dictionary<string, Func<object>> _attachedCoreGetters .*;'),
        one(r'private void AttachCore\(.*\n[\s\S]*?^        }'),
        one(r'private static string ResolvePropertySnapshotGroup\(.*\n[\s\S]*?^        }'),
        one(r'public void ShiftAssistToggle\(\)\n[\s\S]*?^        }'),
        'void Register() {',
        one(r'    AttachCore\("ShiftAssist\.Enabled", .*;'),
        one(r'    AttachCore\("ShiftAssist\.State", .*;'),
        '}}}'])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('suite', nargs='?', default='all', choices=['all', 'monitor', 'rejoin', 'shift', 'pit'])
    suite = parser.parse_args().suite
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp)
        env = dict(os.environ, DOTNET_CLI_HOME=tmp, DOTNET_NOLOGO='1',
                   DOTNET_CLI_TELEMETRY_OPTOUT='1', NUGET_PACKAGES=str(path / 'packages'))
        for name in ['MonitorSystem', 'RejoinAssistEngine', 'TrackLengthHelper', 'ShiftAssistEngine', 'PitServiceTimeModel']:
            shutil.copy(ROOT / (name + '.cs'), path)
        for file in (TOOLS / 'Driver').glob('*.cs'):
            shutil.copy(file, path)
        (path / 'Members.cs').write_text(monitor_members(), encoding='utf-8')
        (path / 'ShiftMembers.cs').write_text(shift_members(), encoding='utf-8')
        (path / 'Driver.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup>
  <TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType>
  <LangVersion>7.3</LangVersion><DefineConstants>ISOLATED</DefineConstants>
  <RestoreSources>$(MSBuildProjectDirectory)</RestoreSources>
</PropertyGroup></Project>""")
        build = subprocess.run(['dotnet', 'build', '--nologo', '-v:q'], cwd=tmp, env=env,
                               stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        if build.returncode or 'warning CS' in build.stdout:
            import sys
            print(build.stdout, file=sys.stderr)
        if build.returncode:
            return 2
        return subprocess.call(['dotnet', 'bin/Debug/net8.0/Driver.dll', suite,
                                str(ROOT / 'Docs/Internal/MonitorSystem_Messages.csv')], cwd=tmp, env=env)


if __name__ == '__main__':
    try:
        raise SystemExit(main())
    except (OSError, ValueError) as error:
        raise SystemExit(str(error))
