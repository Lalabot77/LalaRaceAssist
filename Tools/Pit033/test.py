"""CORE 033. Read pinned Git blobs only. Run isolated C# and dashboard expressions."""
import io
import json
import re
import subprocess
import tempfile
import zipfile
from collections import Counter
from pathlib import Path

HERE = Path(__file__).resolve().parent
MAIN = 'a0c7a37041b4a420c2621bf3f466c76e8a8524d4'
DEV = '33c99a8b333f0ee0675992e7e2e2e3b6263d436c'
DASH = 'f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e'
BEFORE = '76d146e5a8a33e005b876890a905b2c6da9fcf40'
HISTORY = ['547a0f95046df64941d7c6528a6e66d0916be960', MAIN,
           'cc3d51902b81143b0e607c9f23fa726d25f24353',
           'ff5b0a0be57b82d6295ae1334b06a10431cb10d1',
           '34305ec769d1267b689cd7de7c6a4c6eb9c34f93', DEV]


def blob(rev, name):
    return subprocess.check_output(['git', 'show', rev + ':' + name], cwd=HERE)


def source(rev, name):
    return blob(rev, name + '.cs').decode('utf-8-sig').replace('\r\n', '\n')


def member(src, name):
    result, = re.findall(r'^        (?:private|public) [\w ]+ ' + name +
                         r'\([^{;]*?\)\n        \{\n[\s\S]*?^        \}$', src, re.M)
    return result


def inert(code, before=False):
    # Remove the entire native implementation BEFORE compilation. No key-level mock.
    start = code.index('        private bool TryPostMessageChatCommand(')
    end = code.index('        internal void PublishFailure(', start)
    tail = code.index('        [DllImport("user32.dll")]')
    code = code[:start] + """
        private bool TryPostMessageChatCommand(int epoch, string text, out string reason, out bool changed)
        {
            changed = false;
            reason = "fixture";
            Probe.Contend();
            return Authority.RunWhileCurrent(epoch, () => Probe.Record(text));
        }
""" + code[end:tail] + '    }\n}\n'
    if before:
        code = code.replace('(int epoch, string text,', '(string text,').replace(
            'Authority.RunWhileCurrent(epoch, () => Probe.Record(text))', 'Probe.Record(text)')
    return code.replace('using System.Windows.Forms;', '').replace(
        'Thread.Sleep(ConfirmationDelayMs);', 'Probe.Confirm(ConfirmationDelayMs);')


def actions(rev):
    src = source(rev, 'LalaLaunch')
    names = """ExecutePitCommand SendPitFuelControlCommand SendPitTyreControlCommand
        ResolvePitCommandTransportMode PitFuelControlSetPush PitFuelControlSetNorm PitFuelControlSetSave
        PitFuelControlModeCycle PitFuelControlSourceCycle PitFuelControlCycleData PitToggleFuel
        SendPitFuelToggleCommand TriggerCustomMessageSlot""".split()
    fields = ''
    if rev == DEV:
        names += """TryPreparePitAction PitFuelControlSetMax ReadPitFuelMaxSnapshot NormalizeSessionTypeName
            IsOfflineTestingSession ResolvePitFuelControlSuppression IsFinitePositive IsFiniteNonNegative
            HasMeasuredFuel ReadFuelNumber TryNormalizeDriverCarMaxFuelPct ComputeLiveMaxFuelFromSimhub
            FuelHalfStep SafeReadDouble""".split()
        fields = re.search(r'private const double FuelNoiseEps = [^;]+;', src).group()
    lines = re.findall(r'^        public void Pit\w+\(\) (?:=> ExecutePitCommand|\{ if \().*$', src, re.M)
    return ('using System; using SimHub.Plugins; namespace LaunchPlugin { partial class Probe {\n' +
            fields + '\n' + '\n'.join(lines + [member(src, n) for n in names]) + '\n}}')


def run(rev, directory, compiler, refs):
    full = rev in (MAIN, DEV)
    if rev != BEFORE:
        parts = {name: source(rev, name) for name in ('DriverAuthority', 'EngineerContext')}
        parts['EngineerContext'] = 'using Stopwatch = LaunchPlugin.Clock;\n' + parts['EngineerContext']
    flags = ['PROBE']
    if rev in HISTORY[-2:]:
        flags.append('SDK')
    if rev == DEV:
        flags.append('DEV')
    if full:
        flags.append('FULL')
        parts['Actions'] = actions(rev)
        parts['PitCommandEngine'] = inert(source(rev, 'PitCommandEngine'))
        for name in ['PitFuelControlEngine', 'PitTyreControlEngine'] + (
                ['PitObservation', 'PitFuelMeasurement'] if rev == DEV else []):
            parts[name] = source(rev, name)
    probe = (HERE / 'Probe.cs.txt').read_text()
    if rev == BEFORE:
        parts = {'PitCommandEngine': inert(source(rev, 'PitCommandEngine'), before=True)}
        probe = probe[:probe.index('    partial class Probe')] + '''
    class Probe
    {
        internal static void Contend() { }
        internal static bool Record(string text) { seen.Add(text); return true; }
        static readonly List<string> seen = new List<string>();
        internal static void Confirm(int ms) { }
        static void Main()
        {
            var pm = new PluginManager();
            pm["DataCorePlugin.GameRawData.SessionData.WeekendInfo.SessionID"] = 0;
            pm["DataCorePlugin.GameRawData.SessionData.WeekendInfo.SubSessionID"] = 0;
            var engine = new PitCommandEngine();
            const PitCommandTransportMode mode = PitCommandTransportMode.DirectMessageOnly;
            engine.Execute(PitCommandAction.ClearAll, pm, 12, mode);
            engine.ExecuteRawPitCommand("source", "#fuel 8$", "fixture", mode);
            engine.ExecuteCustomMessage("slot", "fixture", "fixture", mode);
            if (string.Join(",", seen) != "#clear,#fuel 8,fixture") throw new Exception();
            Console.WriteLine("pre-gate 0/0 built-in, raw, custom reached sink. PASS checks=1");
        }
    }
}
'''
    parts['Probe'] = probe
    for name, code in parts.items():
        if re.search(r'DllImport|user32|PostVirtualKey|\bPostMessage\(|SendInput\(|Process\.|Thread.Sleep|extern bool', code):
            raise ValueError('Unexpected transport in ' + name)
        (directory / (name + '.cs')).write_text(code.replace('DateTime.UtcNow', 'Clock.UtcNow'))
    print(rev[:8], flush=True)
    subprocess.run(['dotnet', compiler, '-nologo', '-langversion:7.3', '-nowarn:0649',
                    '-define:' + ','.join(flags), '-out:Probe.dll',
                    *refs, *sorted(directory.glob('*.cs'))], cwd=directory, check=True)
    (directory / 'Probe.runtimeconfig.json').write_text(
        '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    subprocess.run(['dotnet', 'Probe.dll', str(HISTORY.index(rev) if rev != BEFORE else -1)], cwd=directory, check=True, timeout=20)


def buttons(obj):
    if isinstance(obj, dict):
        action = obj.get('TriggerAction')
        if isinstance(action, str) and action.startswith(('LalaLaunch.Pit.', 'LalaLaunch.CustomMessage', 'LalaLaunch.MsgCx')):
            yield action[11:], obj
        for child in obj.values():
            yield from buttons(child)
    elif isinstance(obj, list):
        for child in obj:
            yield from buttons(child)


def dashboards():
    original = 'Dash Files/Lala-Strategy Dash.simhubdash'
    assert blob(MAIN, original) == blob(DEV, original)
    registered = set(re.findall(r'this.AddAction\("([^"]+)"', source(DEV, 'LalaLaunch')))
    expressions = []
    for rev, name in [(MAIN, original), (DASH, 'Docs/Reviews/2026-12-28_Strategy_Dash_005/Lala-Strategy 005 DEV.simhubdash')]:
        with zipfile.ZipFile(io.BytesIO(blob(rev, name))) as archive:
            for path in sorted(archive.namelist()):
                if not path.endswith('.djson'):
                    continue
                counts = Counter()
                for action, obj in buttons(json.loads(archive.read(path).decode('utf-8-sig'))):
                    assert action in registered, action
                    counts[action] += 1
                    if rev == DASH:
                        for key in ('IsEnabled', 'Visible'):
                            expr = obj.get('Bindings', {}).get(key, {}).get('Formula', {}).get('Expression', '')
                            if 'return ' in expr:
                                expressions.append([action, key, expr])
                if counts:
                    print(path, ' '.join('%s=%d' % p for p in sorted(counts.items())), flush=True)
    subprocess.run(['node', HERE / 'buttons.js'], input=json.dumps(expressions), text=True, check=True)


if __name__ == '__main__':
    if not __debug__:
        raise RuntimeError('Assertions required')
    versions = subprocess.check_output(['dotnet', '--list-sdks'], text=True).splitlines()
    version, root = next(v for v in reversed(versions) if v.startswith('8.0.')).split(' [', 1)
    sdk = Path(root.rstrip(']')) / version
    packs = sdk.parents[1] / 'packs/Microsoft.NETCore.App.Ref'
    ref = max(packs.glob('8.0.*'), key=lambda p: int(p.name.split('.')[-1])) / 'ref/net8.0'
    for revision in [BEFORE] + HISTORY:
        with tempfile.TemporaryDirectory() as temp:
            run(revision, Path(temp), sdk / 'Roslyn/bincore/csc.dll',
                ['-r:' + str(p) for p in sorted(ref.glob('*.dll'))])
    dashboards()
