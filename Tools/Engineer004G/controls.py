"""Synthetic controls. Stop only a process this run created, by its verified creation handle."""
import csv
import json
from pathlib import Path
import runpy
import shutil
import subprocess
from types import SimpleNamespace


def execute(suite, scratch, evidence, build, run, capacity, check, start, here):
    original = here.parent/'Engineer004B'
    stop = runpy.run_path(str(evidence/'Tools/Engineer004B/windows.py'))['stop_child']
    out = scratch/suite
    if suite in ('legacy','original','base'):
        build(out, original=True)
    elif suite in ('first','cuts','storage','faults','native','park','portable','slots'):
        build(out, split=(suite=='park'))
    exe = (out/'out/Qualification.exe').resolve(strict=True)
    assert exe.is_relative_to(scratch)

    class Child:
        def __init__(self, args, **kwargs):
            assert Path(args[0])==exe and Path(args[1]).resolve().is_relative_to(out)
            capacity()
            self.child = subprocess.Popen(args, **kwargs)
            self.stdout = self.child.stdout
            self.wait = self.child.wait
            self.poll = self.child.poll

        def __enter__(self):
            return self

        def __exit__(self, *exc):
            return self.child.__exit__(*exc)

        def kill(self):
            assert stop(self.child, exe), 'child exited before interruption'

    guarded = SimpleNamespace(Popen=Child, PIPE=subprocess.PIPE, run=subprocess.run)
    if suite=='original':
        test = runpy.run_path(str(original/'test.py'))['exercise']
        test.__globals__['subprocess'] = guarded
        test(out,[exe],False)
    elif suite=='legacy':
        runpy.run_path(str(original/'legacy.py'))['exercise'](out,[exe])
    elif suite=='base':
        subprocess.run([exe],cwd=out,check=True,timeout=120)
        runpy.run_path(str(here.parent/'Test-EngineerCloud.py'))['check_bindings'](out)
        for folder, phases in [('cold','save return receipt'), ('replacement','replace replacement-return'),
                               ('interrupted','failure failure-return'),('reserve','reserve-save reserve-read reserve-expire reserve-reset')]+[
                                   (x,x) for x in ('materiality','admission','queued','working','keypad-advice','reserve-advice')]:
            for phase in phases.split():
                subprocess.run([exe,out/folder,phase],cwd=out,check=True,timeout=90)
    elif suite in ('first','cuts'):
        module = start if suite=='first' else check
        module.subprocess = guarded
        module.cuts(out)
    elif suite=='storage':
        saved = check.check_held

        def both(folder,txn,label):
            for index in (1,2):
                saved(folder,txn,label+' pass '+str(index))
        check.check_held = both
        check.restore(out)
    elif suite=='slots':
        start.separation(out)
    elif suite=='portable':
        check.faults(out)
    elif suite in ('faults','native'):
        campaign = runpy.run_path(str(evidence/'Tools/Engineer004D/campaign.py'))
        for function in ('run','edge','command','cold'):
            campaign[function].__globals__.update(exe=exe,out=out)
        if suite=='faults':
            for cut,stage,file in campaign['faults']():
                name = '-'.join([cut,stage,file])
                folder = out/name
                output = run(folder,'/'.join(['Apply',cut,stage,file]))
                txn = output.split('FAULT ')[1].split()[0]
                shutil.copytree(folder,out/(name+'-raw'))
                if stage=='before' and file in ('primary','bak','lock','journal') and cut=='fault-share':
                    run(folder,'challenge/'+json.loads(campaign['get'](folder))['Transaction'])
                else:
                    expected = 'clean' if cut=='fault-peer' else 'repair' if stage=='replaced' or (
                        stage=='admitted' and cut=='fault-attribute') else 'blocked'
                    campaign['cold'](folder,'Apply',txn,expected)
                print('PASS',name,flush=True)
        else:
            with (out/'race.csv').open('x',newline='') as table:
                campaign['edge'].__globals__['table']=table
                writer=csv.writer(table)
                writer.writerow('case op requested_us issue_us return_us exit sent id primary backup temporary journal attempts admissions calls returned_marker receipt installed disposed_marker cold'.split())
                for n in range(4):
                    for op in ('Save','Apply','Undo'):
                        print('FREE',capacity(),flush=True)
                        for delay in campaign['offsets']:
                            campaign['edge'](out/f'{op}-{delay}-{n}',op,delay,writer)
    elif suite=='park':
        for stage in ('start half unflushed temp-before temp-after prepared journal line-P-before line-P-after local-P '
                      'P-begin P-written P-flushed P-swapped P-verified pending enter admitted delivered replace replaced '
                      'terminal line-C-before line-C-after local-C C-begin C-written C-flushed C-swapped C-verified '
                      'published released').split():
            for operation in ('Save','Apply'):
                print(operation,stage,run(out/(operation+'-'+stage),operation+'/hold-'+stage),flush=True)
    else:
        raise ValueError(suite)
