"""Compile isolated production members. No plugin installation or native sender."""
from pathlib import Path
import re
import subprocess
import tempfile

here = Path(__file__).resolve().parent
root = here.parents[1]


def member(src, name):
    found = re.findall(r'^        (?:private|public) [\w ]+ ' + name +
                       r'\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$', src, re.M)
    if len(found) != 1:
        raise ValueError('Review member boundary: ' + name)
    return found[0]


def build(tmp):
    host = (root / 'LalaLaunch.cs').read_text(encoding='utf-8-sig')
    assert host.count('this.AddAction("Pit.FuelControl.SetMax", (a, b) => PitFuelControlSetMax());') == 1
    members = """PitFuelControlSetMax ReadPitFuelMaxSnapshot NormalizeSessionTypeName IsOfflineTestingSession
        ResolvePitFuelControlSuppression ResolvePitCommandTransportMode TryNormalizeDriverCarMaxFuelPct
        ComputeLiveMaxFuelFromSimhub SafeReadDouble""".split()
    (tmp / 'Host.cs').write_text('using System; using SimHub.Plugins; namespace LaunchPlugin { partial class Fixture {\n' +
                                '\n'.join(member(host, name) for name in members) + '\n}}')
    for name in ['EngineerContext', 'PitObservation', 'PitFuelMeasurement', 'DriverAuthority', 'PitFuelControlEngine', 'PitCommandEngine']:
        src = (root / (name + '.cs')).read_text()
        if name == 'PitCommandEngine':
            start = src.index('        private bool TryPostMessageChatCommand(')
            # Remove all native helpers up to the failure mapper, leaving feedback intact.
            end = src.index('        internal void PublishFailure', start)
            src = src[:start] + """
        private bool TryPostMessageChatCommand(int epoch, string command, out string reason, out bool changed)
        {
            changed = false;
            return Fixture.Post(epoch, command, out reason);
        }
""" + src[end:]
            src = src.replace('using System.Windows.Forms;', '')
            src = re.sub(r'        \[DllImport[\s\S]*?extern bool PostMessage[^;]+;', '', src)
            assert 'user32' not in src and 'PostVirtualKey' not in src
        src = src.replace('DateTime.UtcNow', 'Fixture.Now').replace('Stopwatch.GetTimestamp()', 'Fixture.Ticks')
        (tmp / (name + '.cs')).write_text(src)
    (tmp / 'Fixture.cs').write_bytes((here / 'Fixture.cs').read_bytes())
    (tmp / 'Test.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><LangVersion>7.3</LangVersion>
<RestoreSources>$(MSBuildProjectDirectory)</RestoreSources></PropertyGroup></Project>""")
    subprocess.run(['dotnet', 'run', '--project', 'Test.csproj'], cwd=tmp, check=True)


with tempfile.TemporaryDirectory() as directory:
    build(Path(directory))
