"""Read trusted pinned Git objects only. No installation, host, dashboard or source edits."""
import argparse
import hashlib
import io
import json
import os
from pathlib import Path
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
DEV = '33c99a8b333f0ee0675992e7e2e2e3b6263d436c'
DASH = '823b30086fc700db30fc72b3b062d4f64e040519'
ROOT = 'Docs/Reviews/2026-12-30_Strategy_Dash_005C/'
OLD = 'Docs/Reviews/2026-12-28_Strategy_Dash_005/'


def blob(path, ref=DASH):
    return subprocess.check_output(['git', 'show', ref + ':' + path], cwd=HERE)


def package(name, folder=ROOT):
    raw = blob(folder + name + '.simhubdash')
    if folder == ROOT:
        assert hashlib.sha256(raw).hexdigest() + '  ' + name + '.simhubdash' in blob(ROOT + 'SHA256SUMS.txt').decode().splitlines()
    with zipfile.ZipFile(io.BytesIO(raw)) as z:
        member, = [n for n in z.namelist() if n.replace(chr(92), '/') == name + '/' + name + '.djson']
        return {s['Name']: s for s in json.loads(z.read(member))['Screens']}


def find(item, key):
    if item.get('Name') == key:
        return item
    for child in item.get('Items', []) + item.get('Childrens', []):
        found = find(child, key)
        if found:
            return found


def expressions(item):
    return {k: v['Formula']['Expression'] for k, v in item['Bindings'].items()}


def dashboard():
    modes = ['Basic', 'Advanced']
    old = package('Lala-Strategy 005 DEV', OLD)
    dev = package('Lala-Strategy 005C DEV')
    fixed = package('Lala-Strategy 005C PREVIEW')
    keys = ['Session.Limit', 'Session.Left']
    pairs = {m + '/' + i['Name']: [expressions(find(i, k))['Text'] for k in keys]
             for m in modes for i in dev[m]['Items'] if find(i, keys[0])}
    examples = {n: [find(i, k)['Text'] for k in keys] for n, i in fixed.items() if find(i, keys[0])}
    assert len(examples) == len(pairs) == 44
    payload = dict(pairs=pairs, examples=examples,
                   legacy=[expressions(find(old['Basic'], k))['Text'] for k in keys],
                   utility={k: expressions(find(dev['Shared Session'], k)) for k in ('Competition.Limit', 'Competition.Left')},
                   visibility={m: {i['Name']: expressions(i)['Visible'] for i in dev[m]['Items'][:-2]} for m in modes})
    fixture = blob(ROOT + 'verify.cjs').decode()
    result = json.loads(subprocess.check_output(['node', '-e', fixture], input=json.dumps(payload).encode()))
    assert result['checks'] == 248
    print('Historical DASH 005C package checks:', result['checks'], flush=True)
    # Make an unsupported future property available to existing consumers.
    lookup = "key => frame[key.replace"
    assert fixture.count(lookup) == 1
    fixture = fixture.replace(lookup, '''key => key === 'LalaLaunch.Race.Header' ? '{"v":2}' : frame[key.replace''')
    # Observe the same frames, including invalid JS values, before JSON could coerce them.
    assert fixture.count('function check(frame, expected, layer) {') == fixture.count('function session(frame,limit,left) {') == 1
    fixture = fixture.replace('function check(frame, expected, layer) {',
                              'function check(frame, expected, layer) { probe.main(frame,expected,layer);')
    fixture = fixture.replace('function session(frame,limit,left) {',
                              'function session(frame,limit,left) { probe.session(frame,limit,left);')
    fixture = fixture.replace('process.stdout.write(JSON.stringify({checks,values}))', 'probe.finish(examples)')
    subprocess.run(['node', '-e', "const probe=require('./contract.cjs');\n" + fixture],
                   input=json.dumps(payload).encode(), cwd=HERE, check=True)


def extracted():
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        (folder / 'FuelProjectionMath.cs').write_bytes(blob('FuelProjectionMath.cs', DEV))
        (folder / 'Probe.cs').write_bytes((HERE / 'Probe.cs.txt').read_bytes())
        (folder / 'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>')
        (folder / 'Probe.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType>
<LangVersion>7.3</LangVersion><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup>
<ItemGroup><Reference Include="Newtonsoft.Json" HintPath="$(MSBuildBinPath)/Newtonsoft.Json.dll"/></ItemGroup>
</Project>''')
        env = dict(os.environ, DOTNET_CLI_HOME=tmp, DOTNET_NOLOGO='1', DOTNET_CLI_TELEMETRY_OPTOUT='1')
        subprocess.run(['dotnet', 'build', '-c', 'Release', '--disable-build-servers'], cwd=tmp, env=env, check=True)
        subprocess.run(['dotnet', 'bin/Release/net8.0/Probe.dll'], cwd=tmp, env=env, check=True)


if __name__ == '__main__':
    if not __debug__:
        raise SystemExit('Assertions must be enabled')
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--dash-only', action='store_true')
    parser.add_argument('--probe-only', action='store_true')
    args = parser.parse_args()
    if args.dash_only and args.probe_only:
        parser.error('choose one subset or omit both switches')
    if not args.probe_only:
        dashboard()
    if not args.dash_only:
        extracted()
