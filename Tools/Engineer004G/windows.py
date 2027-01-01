"""Run from the separate 004G checkout, Python -X utf8 -B. See 004G report."""
import csv
import hashlib
import io
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
import time
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
F = '449c25b30650a6831080045dd0b2b8689c117703'
F1 = '140dc67c8bdb122a5523ff788214c3cdff6d2e7b'
assert sys.platform == 'win32' and __debug__ and sys.flags.utf8_mode
evidence, scratch, ms, reference = (Path(s).resolve(strict=True) for s in sys.argv[1:5])
assert not scratch.is_relative_to(ROOT) and not scratch.is_relative_to(reference.parent)
assert not any((p/'.git').exists() for p in (scratch,*scratch.parents))
assert not any(p.is_junction() or p.is_symlink() for p in (scratch,*scratch.parents))
assert scratch.drive and not scratch.drive.startswith('\\\\')
os.environ.update(TEMP=str(scratch), TMP=str(scratch))
sys.path.insert(0, str(HERE.parent / 'Engineer004F1'))
import run as start
import check
import measure


def capacity():
    free = shutil.disk_usage(scratch).free
    assert free > 21*1024**3, free
    return free


def git(*args):
    return subprocess.check_output(['git', *args], cwd=ROOT)


def build(out, earlier=False, split=False, original=False):
    assert not git('diff', '--name-only', F1, '--', '*.cs', '*.xaml', 'Tools/Engineer004B',
                   'Tools/Test-EngineerCloud.py', 'Tools/Engineer004F', 'Tools/Engineer004F1')
    out.mkdir()
    if earlier:
        src = out/'source'
        data = git('archive', '--format=zip', F, '--', '*.cs', 'Tools/Engineer004B',
                   'Tools/Test-EngineerCloud.py', 'Tools/Engineer004F')
        with zipfile.ZipFile(io.BytesIO(data)) as archive:
            archive.extractall(src)
        measure.ROOT = src
    else:
        measure.ROOT = ROOT

    class Classic:
        @staticmethod
        def run(args, cwd, check):
            assert args == ['dotnet', 'build', '-c', 'Release', '-v:q'] and cwd == out and check
            spec = (HERE.parent/'Engineer004B/windows.py').read_text().split('write_text(r"""')[1].split('"""')[0]
            assert '<DefineConstants>ENGINEER_FIXTURE</DefineConstants>' in spec
            (out/'Qualification.csproj').write_text(spec)
            shutil.copy2(reference, out/'Newtonsoft.Json.dll')
            subprocess.run([ms, 'Qualification.csproj', '/t:Rebuild', '/nr:false', '/m:1',
                            '/p:UseSharedCompilation=false', '/p:Configuration=Release',
                            '/p:Platform=AnyCPU', '/v:minimal'], cwd=out, check=True, timeout=90)
            exe = out/'out/Qualification.exe'
            print(out.name, hashlib.sha256(exe.read_bytes()).hexdigest())

    if original:
        fixture = runpy.run_path(str(HERE.parent/'Engineer004B/test.py'))
        fixture['project'](out)
        Classic.run(['dotnet','build','-c','Release','-v:q'],out,True)
        return

    def install(edit):
        (check.hooks if earlier else start.install)(edit)
        if split:
            edit("RecoveryCases","for (int i=0;i<600;i++) Tick(Now);",
                 "for (int i=0;i<600;i++) Tick(operation==\"Save\" ? 1+(i+1)/60d : Now);")
            for spaces, hook in ((20, 'Probe.Write(file,bytes,"half"); Probe.Hit("unflushed");'),
                                 (16, 'Probe.Write(file,bytes,value.StartsWith("P ") ? "journal" : "terminal");')):
                edit("EngineerStore", "\n"+" "*spaces+"file.Write(bytes, 0, bytes.Length);", "\n"+" "*spaces+hook)
        if not earlier:
            token = '    if (operation=="inspect")'
            edit('RecoveryCases', token, (HERE/'Observe.cs.txt').read_text()+'\n'+token)
        if out.name in ('ops-f','ops-f1'):
            anchor = '    if (operation == "Scale")'
            edit('RecoveryCases',anchor,(HERE/'Choices.cs.txt').read_text()+'\n'+anchor)
            anchor = 'check(session.RequestRecovery(session.InspectRecovery("0435Z"),true),"setup apply");'
            edit('RecoveryCases',anchor,'if(cut=="timed") Meter.Enabled=true; '+anchor)
            anchor = 'Console.WriteLine("RESULT " + Probe.Id);'
            edit('RecoveryCases',anchor,'if(cut=="timed") Meter.Save(folder); '+anchor)
        if not split:
            from stages import instrument
            instrument(edit, earlier)

    # Keep 004F's validated projection and 004D pin. Replace only its build command.
    real = measure.subprocess
    measure.evidence()
    Classic.check_output = staticmethod(subprocess.check_output)
    try:
        measure.subprocess = Classic
        measure.project(out, False, install)
    finally:
        measure.subprocess = real


def command(folder, phase):
    assert folder.resolve().is_relative_to(scratch)
    capacity()
    return [folder.parent/'out/Qualification.exe', folder, 'storage/'+phase]


def run(folder, phase):
    args = command(folder, phase)
    result = subprocess.run(args, cwd=folder.parent, text=True, capture_output=True, timeout=480)
    with (folder.parent/'process.log').open('a') as log:
        print(folder.name, phase, result.returncode, result.stdout, result.stderr, file=log)
    if result.returncode:
        print(result.stdout, result.stderr)
        result.check_returncode()
    return result.stdout


for module in (measure, check, start):
    module.command, module.run = command, run


def observe(out):
    for kind in ('reserve','reset','empty','ordinary','recovery','start','missing','damaged','busy','hold'):
        def seed(folder):
            folder.mkdir()
            check.independent(folder).mkdir()
            if kind == 'start':
                run(folder, 'joinCut/ok')
            elif kind != 'empty':
                run(folder, 'seedG/'+(kind if kind in ('ordinary','recovery','reset') else 'reserve'))
            proof = check.independent(folder)
            if kind == 'missing':
                next(proof.glob('*.head')).unlink()
            if kind == 'damaged':
                next(proof.glob('*.head')).write_bytes(b'bad')
            if kind == 'hold':
                Path(str(next(proof.glob('*.head')))+'.hold').write_bytes(b'hold')
            return proof
        modes = ['observer','driver']
        if kind == 'reserve':
            modes += ['switch','restore','withdraw','withdraw-driver']
        elif kind in ('start','recovery'):
            modes += ['withdraw','withdraw-driver']
        for mode in modes:
            folder = out/('obs-'+kind+'-'+mode)
            proof = seed(folder)
            before = check.files(folder),check.files(proof)
            output = run(folder, 'observeG/'+kind+'/'+mode)
            print(next(x for x in output.splitlines() if x.startswith('OBS ')),flush=True)
            if mode not in ('restore','withdraw','withdraw-driver','switch') and kind not in ('ordinary','empty'):
                assert before == (check.files(folder),check.files(proof))


def timed(version, name, phase, count=None):
    out = scratch/version
    path = out/name
    assert not path.exists()
    print(time.strftime('%FT%T'), version, name, capacity(), flush=True)
    if count:
        # The inherited formatter labels both protected builds 004F. Supply the actual identity.
        import contextlib
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            measure.measure(path, phase, count, False)
        print(output.getvalue().replace('004F,', '004'+version.upper()+','),end='')
    else:
        log = run(path, phase)
        assert 'END ' in log or (name=='choices' and 'PASS recovery process' in log)
    with (path/'metrics.csv').open() as f:
        rows = list(csv.DictReader(f))
    journal = next(path.glob('*.journal')).read_bytes()
    lines = journal.splitlines()
    ids = [json.loads(line[47:])['Id'] for line in lines[::2]]
    assert len(ids) == len(set(ids)) == len(rows)+1 and len(lines) == len(ids)*2
    assert ids[1:] == [row['id'] for row in rows]
    assert all(line[45:] == (b'C' if row['committed']=='True' else b'R') for line,row in zip(lines[3::2],rows))
    head = json.loads(next(check.independent(path).glob('*.head')).read_bytes()[45:])
    assert head['Operation']['Id']==ids[-1] and head['Sequence']==len(ids) and head['Length']==len(journal)
    assert json.loads(next(path.glob('*.json')).read_bytes())['Transaction']==ids[-1]
    if count is None:
        assert all(row['committed']=='True' for row in rows)
    report(path)


def report(path):
    with (path/'metrics.csv').open() as file:
        rows = [r for r in csv.DictReader(file) if r['committed']=='True']
    print(path.parent.name,path.name,len(rows),'depth',max(int(r['depth']) for r in rows))
    with (path/'summary.csv').open('w') as file:
        print('span,p50,p95,p99,max',file=file)
        for col in ('latency','wait','service','prep','snapshot','encode','journal','readback','pending',
                    'terminal','admission','tempFlush','lineFlush','proofFlush','proofCheck','proofInstall',
                    'replace','publish','separation'):
            if col not in rows[0] and col!='service':
                continue
            data = [float(r[col]) if col!='service' else float(r['latency'])-float(r['wait']) for r in rows]
            values = [measure.rank(data,q) for q in (.5,.95,.99,1)]
            print(col,*values,sep=',',file=file)
            if col in ('latency','wait','service','separation'):
                print(col,*values,flush=True)


def main():
    print('FREE', capacity())
    for suite in sys.argv[5:]:
        print(time.strftime('%FT%T'), suite, capacity(), flush=True)
        if suite == 'build':
            build(scratch/'f1')
            build(scratch/'f', earlier=True)
        elif suite in ('legacy','original','cuts','first','storage','faults','portable','slots','base','native','park'):
            from controls import execute
            execute(suite, scratch, evidence, build, run, capacity, check, start, HERE)
        elif suite == 'initial':
            for v in ('f','f1'):
                timed(v,'short','History/3/continuous')
            for v in ('f1','f'):
                timed(v,'burst','Burst/ok',384)
        elif suite == 'days':
            for v in ('f','f1'):
                timed(v,'full','History/36/continuous',982)
            for v in ('f1','f'):
                timed(v,'gap','History/36',984)
        elif suite == 'actions':
            for v in ('ops-f','ops-f1'):
                build(scratch/v,earlier=v=='ops-f')
            for v in ('ops-f1','ops-f'):
                timed(v,'choices','Choices/ok')
                for i in range(4):
                    path = scratch/v/('undo'+str(i))
                    run(path,'Undo/timed')
                    with (path/'metrics.csv').open() as f:
                        rows = list(csv.DictReader(f))
                    lines = next(path.glob('*.journal')).read_bytes().splitlines()
                    pair = [json.loads(x[47:]) for x in lines[-4::2]]
                    assert len(rows)==2 and [o['Id'] for o in pair]==[m['id'] for m in rows]
                    assert all(x.endswith(b' C') for x in lines[-3::2])
                    assert all(m['committed']=='True' for m in rows)
                    print(v,[(o['Kind'],m['latency']) for o,m in zip(pair,rows)])
        elif suite == 'cold':
            for v in ('f','f1'):
                for name in ('burst','full','gap'):
                    path = scratch/v/name
                    proof = check.independent(path)
                    primary = next(path.glob('*.json'))
                    txn = json.loads(primary.read_bytes())['Transaction']
                    evidence_before = check.files(path), check.files(proof)
                    elapsed, wall = [], []
                    for _ in range(12):
                        t0 = time.perf_counter()
                        value = run(path,'cold/'+txn)
                        wall.append(1000*(time.perf_counter()-t0))
                        elapsed.append(float(value.split('COLD ')[1].split()[0]))
                    assert evidence_before==(check.files(path),check.files(proof))
                    print(v,name,'cold12',elapsed,'wall',wall,flush=True)
        elif suite == 'late':
            assert not (scratch/'f1/sample').exists()
            start.performance(scratch/'f1')
        elif suite == 'observe':
            build(scratch/'e1')
            observe(scratch/'e1')
        elif suite == 'start':
            assert not (scratch/'f1/Stall').exists()
            start.cases(scratch/'f1')
        else:
            raise ValueError(suite)


if __name__ == '__main__':
    main()
