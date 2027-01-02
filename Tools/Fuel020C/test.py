"""Compile service bindings and visit logic against synthetic provider frames, without SimHub."""
from pathlib import Path
import re
import subprocess
import tempfile
import sys

here = Path(__file__).resolve().parent
root = here.parents[1]
host = (root / 'LalaLaunch.cs').read_text(encoding='utf-8-sig')


def section(start, end):
    pos = host.index(start)
    return host[pos:host.index(end, pos)]


def method(name):
    matches = re.findall(r'^        private [\w ]+ ' + name +
                         r'\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$', host, re.M)
    if len(matches) != 1:
        raise ValueError('Review method boundary for ' + name)
    return matches[0]


assert host.count('AttachFuelService();') == 1
assert (host.index('if (_fuelService.Current != null && CurrentFuelService == null)') <
        host.index('_engineer.Update(data.GameRunning') < host.index('bool flowContinuous = ObserveFuelFrame(') <
        host.index('var fuelVisit = _actualFuel.Observe(') <
        host.index('UpdateFuelService(pluginManager, fuelVisit, flowContinuous && onPitSurface, inLane,') <
        host.index('UpdateFinishTiming(\n') < host.index('MaybeWritePropertySnapshot(sessionTimeSec);'))
members = section('private readonly FuelServiceGuidance _fuelService', 'private bool HasFuelAuthority()')
members += section('private readonly PitFuelMeasurement _actualFuel', 'private void ResetFuelLapInterval(')
members += section('private FuelGuidance CurrentGuidance =>', 'private void AttachFuelGuidance()')
members += '\n'.join(method(name) for name in """
    ObserveFuelFrame HasFuelAuthority TryReadRawMfdSelectedFuelRequestLitres IsRefuelSelected
    IsFinitePositive IsFiniteNonNegative ReadFuelNumber FuelHalfStep HasMeasuredFuel
    TryNormalizeDriverCarMaxFuelPct ComputeLiveMaxFuelFromSimhub ResolvePropertySnapshotGroup
""".split())
for name in ('FuelNoiseEps', 'StartWindowSec', 'MaxDeltaPerTickLit'):
    members += section('private const double ' + name + ' =', ';') + ';\n'
phase = (root / 'RejoinAssistEngine.cs').read_text().split('public enum PitPhase')[1].split('}')[0]
cases = (here / 'Cases.cs.txt').read_text().replace('// MEMBERS', members).replace('// PHASE', 'public enum PitPhase' + phase + '}')
control = (root / 'PitFuelControlEngine.cs').read_text()
cases = cases.replace('// SOURCE', 'internal enum PitFuelControlSource' +
                      control.split('internal enum PitFuelControlSource')[1].split('}')[0] + '}')
cases = cases.replace('// DISPLAY', (here / 'Display.cs.txt').read_text())
cases = cases.replace('// FRAMES', (here / 'Frames.cs.txt').read_text())
with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    for name in ('FuelServiceGuidance', 'PitFuelMeasurement', 'FuelGuidance', 'DriverAuthority',
                 'EngineerContext', 'PitObservation'):
        filename = name + '.cs'
        assert '<Compile Include="' + filename + '" />' in (root / 'LaunchPlugin.csproj').read_text()
        (work / filename).write_bytes((root / filename).read_bytes())
    (work / 'Cases.cs').write_text(cases)
    (work / 'Test.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><LangVersion>7.3</LangVersion>
<RestoreSources>$(MSBuildProjectDirectory)</RestoreSources></PropertyGroup></Project>''')
    subprocess.run(['dotnet', 'run', '-c', 'Release', '--', *sys.argv[1:]], cwd=work, check=True)
