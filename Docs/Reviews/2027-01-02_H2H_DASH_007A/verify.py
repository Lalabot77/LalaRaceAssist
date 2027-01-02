"""Semantic review and executable archive tests. Requires Python 3, Git and Node."""
import argparse
import copy
import csv
import io
import json
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import zipfile

from inputs import HERE, INPUTS, DEV, CORE, PIT, PIT_DIR, blob, doc, items, formulas, sha, title, unpack
from assemble import migrate, output_name, pack

ROOT = HERE.parents[2]
sys.path.insert(0, str(ROOT/'Tools'))
from dashboard_inventory import inventory

# Focused semantic diff. Preserve the entire tree except presentation bindings
# and the enumerated static presentation fields on the affected leaves.
def fixed(tree):
    out = copy.deepcopy(tree)
    for screen in out['Screens']:
        for _, item in items(screen['Items']):
            for part in [item, item.get('BorderStyle', {})]:
                for attr in ['Text','Visible','BorderTop','BorderBottom','BorderLeft','BorderRight']:
                    part.pop(attr, None)
                bindings = part.get('Bindings', {})
                for field in ['Text','Visible','TextColor','BackgroundColor','BorderColor','FontSize']:
                    bindings.pop(field, None)
                if not bindings:
                    part.pop('Bindings', None)
    return out


def index(it):
    return {a: (l,e) for a,l,e in formulas(it)}


def table(header, data):
    out = io.StringIO()
    writer = csv.writer(out,lineterminator='\n')
    writer.writerow(header.split())
    writer.writerows(data)
    return out.getvalue().encode()


def execute(args, data=None, cwd=None):
    return subprocess.run(args, input=data, stdout=subprocess.PIPE, cwd=cwd, check=True).stdout


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory', nargs='?', type=Path, default=HERE/'Candidates')
    parser.add_argument('--record', action='store_true')
    args = parser.parse_args()
    logs, rows, parents, locations, routes, assets, static = [], [], [], [], [], [], []
    scripts, used, ids = {}, set(), set()
    contacts = []
    strategy_instances = set()

    def log(*parts):
        line = ' '.join(map(str, parts))
        print(line,flush=True)
        logs.append(line)

    def store(expr):
        if not expr:
            return ''
        hashcode = sha(expr.encode())
        scripts[hashcode] = expr
        return hashcode

    def properties(expr):
        return set(re.findall(r"LalaLaunch\.([A-Za-z0-9_.]+)", expr))

    for key, ref in INPUTS.items():
        source = blob(*ref)
        archive = args.directory/(title(key)+'.simhubdash')
        raw = archive.read_bytes()
        old, bef = unpack(source)
        new, aft = unpack(raw)
        assert new == title(key) and new != old
        assert set(aft) == {output_name(old,new,n) for n in bef}
        assert migrate(key, source) == raw
        root = old+'.djson'
        newroot = new+'.djson'
        body = doc(aft[newroot])
        version = body['Metadata']['DashboardVersion']
        assert body['Id'] not in ids and body['Id'] != doc(bef[root])['Id']
        ids.add(body['Id'])
        for a,b in [(doc(bef[root])['Metadata'],body['Metadata']),
                    (doc(bef[root+'.metadata']),doc(aft[newroot+'.metadata']))]:
            assert dict(a,Title=new,DashboardVersion=version)==b
        screens = nodes = widgets = changes = legacy = 0
        for file,data in bef.items():
            target = output_name(old,new,file)
            result = aft[target]
            assets.append([key,file,target,sha(data),sha(result),data==result])
            if not file.endswith('.djson'):
                if file.endswith('LalaDashboardVersion.js'):
                    pattern = rb'const LALA_DASH_(NAME|VERSION) = "[^"]*";'
                    assert re.sub(pattern,b'',data)==re.sub(pattern,b'',result)
                    assert version.encode() in result and new.encode() in result
                elif file != root+'.metadata':
                    assert result==data, file
                continue
            before,after=doc(data),doc(result)
            if file==root:
                before.update(Id=after['Id'],Metadata=after['Metadata'])
                if key!='Strategy Original':
                    assert before==after
            elif file.lower() not in ('h2htrack.djson','h2hrace.djson','h2hdelta.djson',
                                      'dashmain.djson','ontrackopp.djson','racing ahd bhd.djson',
                                      'engineerobserverrace.djson',
                                      'engineerobserverphysical.djson'):
                assert data==result,file
            if before!=after:
                assert fixed(before)==fixed(after),file
            screens+=len(after['Screens'])
            for os,ns in zip(before['Screens'],after['Screens']):
                screen=ns['Name']
                for (p,i),(q,j) in zip(items(os['Items']),items(ns['Items'])):
                    nodes+=1
                    assert p==q
                    loc=[key,file,target,screen,ns.get('ScreenId'),p]
                    if 'TriggerAction' in i or 'Behavior' in i:
                        assert i==j,loc
                        behavior = i.get('Behavior') or {}
                        contacts.append(loc+[i.get('TriggerAction'),behavior.get('$type'),
                                             (behavior.get('Settings') or {}).get('ScreenId')])
                    if key=='Strategy 008B' and (j.get('FileName') or '').lower()=='h2hstratdash.djson':
                        strategy_instances.add((screen,j['WidgetUniqueInstanceId']))
                    if j.get('FileName') or j.get('WidgetUniqueInstanceId'):
                        widgets+=1
                        routes.append(loc+[j.get('FileName'),j.get('WidgetUniqueInstanceId')])
                    oldexp,newexp=index(i),index(j)
                    for prop in ('TextColor','BackgroundColor'):
                        oldcolour=i.get('Bindings',{}).get(prop,{})
                        colour=j.get('Bindings',{}).get(prop,{})
                        if colour.get('Mode')==4 and colour['Formula'].get('Interpreter')==1 and newexp!=oldexp:
                            assert colour.get('EnableMiddleColor') and colour['MiddleColor']!='#FF000000',(file,p)
                            for field in ['EnableMiddleColor','MiddleColor']:
                                if colour.get(field)!=oldcolour.get(field):
                                    static.append(loc+[prop,field,oldcolour.get(field),colour.get(field)])
                    for part in ['','BorderStyle']:
                        left,right=(item.get(part,{}) if part else item for item in (i,j))
                        for field in ['Text','Visible','BorderTop','BorderBottom','BorderLeft','BorderRight']:
                            if left.get(field)!=right.get(field):
                                static.append(loc+[part,field,left.get(field),right.get(field)])
                    for a in sorted(oldexp.keys()|newexp.keys()):
                        l,e=oldexp.get(a,('',''))
                        lang,expr=newexp.get(a,('',''))
                        changed=(l,e)!=(lang,expr)
                        if changed:
                            changes+=1
                            used.update(properties(expr))
                        if changed or file.lower().startswith(('h2h','engineerduel','engineerobserver')) or (
                                file in ['Racing AHD BHD.djson','OnTrackOpp.djson'] or re.search('H2H(Race|Track)',e)):
                            locations.append(loc+[a,changed,l,store(e),' '.join(sorted(properties(e))),
                                                  lang,store(expr),' '.join(sorted(properties(expr)))])
                        assert not re.search('secondstotimespan[^;]*gap',expr,re.I),(file,p)
                        if file.lower().startswith(('h2h','engineerobserver')) or file in (
                                'Racing AHD BHD.djson','OnTrackOpp.djson'):
                            assert 'secondstotimespan' not in expr.lower(),(file,p)
                            assert 'GapToPlayerSec' not in expr and 'DriverBehind_00_Gap' not in expr
                            if 'Driver Behind/' in p:
                                assert not re.search(r'(Car\.Ahead|Opp\.Ahead|H2H\w+\.Ahead)',expr)
                            if 'Driver Ahead/' in p:
                                assert not re.search(r'(Car\.Behind|Opp\.Behind|H2H\w+\.Behind)',expr)
                        if file.lower() in ('h2htrack.djson','h2hrace.djson'):
                            f='Race' if 'race' in file.lower() else 'Track'
                            if 'RelativeMins' in p:
                                assert not newexp and j['Visible'] is False and j['Text']==''
                                legacy+=1
                            if 'RelativeSecs' in p and expr:
                                assert not re.search(r'Gap\.RelativeSec|GapToPlayerSec|Gap\.Sec',expr)
                                side=j['Name'].split('Relative')[0]
                                assert f'H2H{f}.{side}.LiveGapSec' in expr
                                assert (".Behind" if side=="Ahead" else ".Ahead") not in expr
                                assert 'FormatString' not in j['Bindings']['Text']
                        if lang!='JS':
                            continue
                        row=dict(k=key,f=file,p=p,a=a,s=screen,lang=lang,expr=expr,old=e,changed=changed)
                        if file.lower() in ('h2htrack.djson','h2hrace.djson') and 'RelativeSecs' in p:
                            m=next(v for _,v in items(os['Items']) if v['Name']==i['Name'].replace('Secs','Mins'))
                            row.update(minutes=m['Bindings']['Text']['Formula']['Expression'],
                                       visible=i['Bindings']['Visible']['Formula']['Expression'])
                        rows.append(row)
        assert legacy==4
        parents.append([key,*ref,old,doc(bef[root])['Metadata']['DashboardVersion'],sha(source),archive.name,
                        version,body['Id'],sha(raw),len(aft),screens,nodes,widgets,changes])
        log(key,version,'members',len(aft),'screens',screens,'items',nodes,'widgets',widgets,'changed sites',changes)
        if key=='Strategy 008B':
            with tempfile.TemporaryDirectory() as temp:
                trees={n[:-6]:doc(d) for n,d in aft.items() if n.endswith('.djson')}
                trees[old]=trees.pop(new)
                pit=execute(['node','-e',blob(PIT,PIT_DIR+'scenarios.cjs')],json.dumps(trees).encode(),temp)
                log('008B pit regression',pit.decode().strip().splitlines()[-1])
    assert len(list(args.directory.glob('*.simhubdash')))==len(INPUTS)
    assert strategy_instances=={('Basic h2h','f76b7b89-0cf9-5223-917d-9058ccfb0cfb'),
                                ('Advanced h2h','23d5273b-09c5-5ebf-9444-7f897b8054f2')}
    log('Preserved native TriggerAction or Behavior objects',len(contacts))
    tests=json.loads(execute(['node',HERE/'regression.cjs'],json.dumps(rows).encode()))
    log('Archive JS',tests['stats'])
    for rev in (DEV,CORE):
        with tempfile.TemporaryDirectory() as temp:
            base=Path(temp)
            code = execute(['git','archive','--format=zip',rev,'*.cs','LaunchPlugin.csproj'],cwd=ROOT)
            with zipfile.ZipFile(io.BytesIO(code)) as z:
                z.extractall(base)
            for name in [
                         'Docs/Internal/SimHubParameterInventory.md',
                         'Docs/Subsystems/Dashboard_Management/Dash_Integration.md',
                         'Docs/Internal/Plugin_UI_Tooltips.md']:
                (base/name).parent.mkdir(exist_ok=True,parents=True)
                (base/name).write_bytes(blob(rev,name))
            missing=used-inventory(base)['property'].keys()
            assert not missing,missing
            log(rev,len(used),'changed-site property names registered')
    log('Scoped formula inventory',len(locations),'sites',len(scripts),'unique bodies')
    log('PASS. Offline only. No native NCalc, Jint, rendering or commands.')
    evidence=pack({
        'packages.csv':table('line revision parent folder version parentSHA256 candidate DEVversion id SHA256 members screens items widgets changed',parents),
        'sites.csv':table('line parentFile file screen screenId path property changed oldLang oldSHA256 oldProperties lang SHA256 properties',locations),
        'formulas.json':json.dumps(scripts,sort_keys=True,indent=2).encode(),
        'widgets.csv':table('line parentFile file screen screenId path child instance',routes),
        'contacts.csv':table('line parentFile file screen screenId path action behavior destination',contacts),
        'assets.csv':table('line source target beforeSHA256 SHA256 identical',assets),
        'presentation.csv':table('line parentFile file screen screenId path part field before after',static),
        'matrix.csv':table('line rival test policy valid idx type input actual',tests['matrix']),
        'samples.json':json.dumps(tests['visuals'],indent=2).encode()})
    for name,content in [('Inventory.zip',evidence),('Results.txt',('\n'.join(logs)+'\n').encode())]:
        if args.record:
            (HERE/name).write_bytes(content)
        elif (HERE/name).exists():
            assert (HERE/name).read_bytes()==content,name


if __name__=='__main__':
    main()
