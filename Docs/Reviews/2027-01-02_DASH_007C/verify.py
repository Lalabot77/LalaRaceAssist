"""Offline verification against the actual package bytes and the retained parents."""
import argparse
import csv
from collections import Counter
import io
import json
from pathlib import Path
import re
import subprocess
import tempfile
import zipfile

from build import (HERE, PRIOR, ROOT, PHASE, build, original, name, items, unpack,
                   doc, output_name, INPUTS, blob, pack)
from inputs import PIT, PIT_DIR, sha, formulas


def run(args, data=None, cwd=HERE):
    result = subprocess.run(args, input=json.dumps(data).encode() if data else None,
                            cwd=cwd, stdout=subprocess.PIPE, check=True)
    return result.stdout.decode().strip()


def pit(files, root, legacy, temp):
    docs = {n[:-6]:doc(b) for n,b in files.items() if n.endswith('.djson')}
    docs['Lala-Strategy 008B DEV'] = docs.pop(root)
    scenarios = blob(PIT,PIT_DIR+'scenarios.cjs').decode()
    if not legacy:
        scenarios = scenarios.replace('GameRunning:true',"'DataCorePlugin.GameRunning':1,GameRunning:null")
        home = blob(PHASE,'Tools/Phase034/home.cjs').decode()
        (temp/'home.cjs').write_text(home.replace('GameRunning: true',"'DataCorePlugin.GameRunning': 1, GameRunning: null"))
        (temp/'root.json').write_bytes(files[root+'.djson'])
        print(run(['node','home.cjs','root.json'],cwd=temp))
    scenarios += '\nconst legacy='+json.dumps(legacy)+';\n'+(HERE/'pit.cjs').read_text()
    print('Parent' if legacy else '007C',run(['node','-e',scenarios],docs,temp))
    extra = json.loads((temp/'extra.json').read_text())
    print('Additional pit checks',extra['checks']-4396)
    return extra


def geometry(files, root):
    pages = doc(files[root+'.djson'])['Screens']
    wrapper = doc(files['H2HStratDash.djson'])
    assert (wrapper['BaseWidth'],wrapper['BaseHeight'])==(848,432)
    ids = set()
    for j in [12,13]:
        screen = pages[j]
        host = screen['Items'][3]['Childrens'][0]
        ids.add(host['WidgetUniqueInstanceId'])
        assert (host['Left'],host['Top'],host['Width'],host['Height'])==(104,105,848,432)
        back = next(i for p,i in items(screen['Items']) if i['Name']=='Return.Tap')
        assert back['Behavior']['Settings']['ScreenId']==pages[j-12]['ScreenId']
        assert screen['Items'][4]['Top']+screen['Items'][4]['Height']<=host['Top']
        for tab in wrapper['Screens']:
            child,heading,hit=tab['Items']
            assert '.NextScreenBehavior,' in hit['Behavior']['$type']
            for x,y in [(104,105),(951,105),(104,536),(951,536),(528,321),(103,320),(952,320),(900,80),(800,537)]:
                inside = (0<=x-104-hit['Left']<hit['Width'] and 0<=y-105-hit['Top']<hit['Height'])
                assert inside==(104<=x<952 and 105<=y<537)
            leaf = doc(files[child['FileName']])
            assert child['AutoSize'] and child['AutoSizeScale']==0.8
            assert heading['Width']==848 and heading['Height']==80
            for axis,origin,maximum in [('Width','Left',848),('Height','Top',432)]:
                assert abs(child[axis]-leaf['Base'+axis]*0.8)<0.001
                assert child[origin]+child[axis]<=maximum
                for path,i in items(leaf['Screens'][0]['Items']):
                    assert not i.get('Behavior') and not i.get('TriggerAction')
                    if axis in i and 'NoCar' not in path:
                        assert 0<=i[origin] and i[origin]+i[axis]<=leaf['Base'+axis],path
    assert len(ids)==2
    print('2 parents, 6 tab placements, 54 hit probes. Native return IDs preserved.')


def inventory(data):
    return {a:e for a,l,e in formulas(data)}


def expressions(tree,path=''):
    if isinstance(tree,list):
        for j,v in enumerate(tree):
            yield from expressions(v,path+'/'+str(j))
    elif isinstance(tree,dict):
        for k,v in tree.items():
            if k=='Expression' and v:
                yield path,v
            elif isinstance(v,(list,dict)):
                yield from expressions(v,path+'/'+k)


def table(header,rows):
    out=io.StringIO()
    writer=csv.writer(out,lineterminator='\n')
    writer.writerow(header.split())
    writer.writerows(rows)
    return out.getvalue().encode()


def main(folder,record):
    checks,players,edits,actions,aliases,parents,scenes=[],[],[],[],[],[],{}
    ids=set()
    with tempfile.TemporaryDirectory() as work:
        temp=Path(work)
        for k,source in INPUTS.items():
            old=original(k)
            r,f=unpack(old)
            raw=(folder/(name(k)+'.simhubdash')).read_bytes()
            new,g=unpack(raw)
            assert raw==build(k) and new==name(k)
            assert set(g)=={output_name(r,new,n) for n in f}
            meta=doc(g[new+'.djson'])
            assert meta['Id'] not in ids and meta['Id']!=doc(f[r+'.djson'])['Id']
            ids.add(meta['Id'])
            for field in ['Title','DashboardVersion']:
                assert meta['Metadata'][field]==doc(g[new+'.djson.metadata'])[field]
            parents.append([k,r,sha(old),new,meta['Metadata']['DashboardVersion'],meta['Id'],sha(raw)])
            _,orig=unpack(blob(*source))
            if k=='Strategy 008B':
                geometry(g,new)
                for files,root,legacy in [(f,r,True),(g,new,False)]:
                    extra=pit(files,root,legacy,temp)
                    scenes.update(extra['scenes'])
                    if not legacy:
                        scenes['transitions']=extra['states']
            for n,b in f.items():
                m=output_name(r,new,n)
                if not n.endswith('.djson'):
                    if n not in (r+'.djson.metadata','JavascriptExtensions/LalaDashboardVersion.js'):
                        assert b==g[m]
                    continue
                left,right=doc(b),doc(g[m])
                if n!=r+'.djson' and n.lower() not in ('h2hrace.djson','h2htrack.djson','dashmain.djson',
                                    'h2hstratdash.djson','strategypit.djson','strategyfueltank.djson'):
                    assert b==g[m],n
                if k=='Strategy 008B':
                    for path,e in expressions(left):
                        for alias in re.findall(r"(?:\$prop\('|\[)([A-Za-z0-9_]+)(?:'\)|\])",e):
                            if '$prop(' not in e or "$prop('"+alias+"')" in e:
                                aliases.append([n,path,alias])
                    assert not re.search(rb"(?<!\.)\bGameRunning\b",g[m])
                for before,after in zip(left['Screens'],right['Screens'],strict=True):
                    assert before['ScreenId']==after['ScreenId']
                    tab=after['Name']
                    if before.get('OverlayTriggerExpression')!=after.get('OverlayTriggerExpression'):
                        edits.append([k,m,tab,'','OverlayTriggerExpression',sha(json.dumps(before['OverlayTriggerExpression']).encode()),sha(json.dumps(after['OverlayTriggerExpression']).encode())])
                    lookup={}
                    if n.lower() in ('h2htrack.djson','h2hrace.djson'):
                        lookup={i['Name']:i for p,i in items(doc(orig[n])['Screens'][0]['Items'])}
                    for (p,i),(q,j) in zip(items(before['Items']),items(after['Items']),strict=True):
                        assert p==q
                        for field in ('TriggerAction','Behavior','FileName','WidgetUniqueInstanceId','SimulateKey','NextScreenCommand'):
                            assert i.get(field)==j.get(field),(p,field)
                        if 'TriggerAction' in j or 'Behavior' in j:
                            actions.append([k,m,tab,p,j.get('TriggerAction'),json.dumps(j.get('Behavior'))])
                        oldexp,newexp=inventory(i),inventory(j)
                        for a in sorted(oldexp.keys()|newexp.keys()):
                            if oldexp.get(a)!=newexp.get(a):
                                edits.append([k,m,tab,p,a,sha(oldexp.get(a,'').encode()),sha(newexp.get(a,'').encode())])
                        for a,l,e in formulas(j):
                            if l!='JS':
                                continue
                            row=dict(k=k,f=m,p=p,s=tab,a=a,lang=l,expr=e,changed=False)
                            if j['Name']=='PlayerName' and lookup and '/Text/' in a:
                                players.append(dict(row,before=oldexp[a]))
                            if e.startswith('function num(') and j['Name']!='PlayerName' and 'Exit' not in j['Name']:
                                row['changed']=True
                            if lookup and 'RelativeSecs' in p:
                                who=j['Name'].split('Relative')[0]
                                sec=lookup[who+'RelativeSecs']['Bindings']
                                row.update(old=sec['Text']['Formula']['Expression'],visible=sec['Visible']['Formula']['Expression'],
                                           minutes=lookup[who+'RelativeMins']['Bindings']['Text']['Formula']['Expression'])
                            checks.append(row)
                        if lookup and j['Name']!='PlayerName':
                            assert dict(i,Childrens=[])==dict(j,Childrens=[]),p
                        if k=='Strategy Original' and tab=='H2H' and j['Name'].startswith('Exit'):
                            target=j['Behavior']['Settings']['ScreenId']
                            dest=next(s['Name'] for s in right['Screens'] if s['ScreenId']==target)
                            assert (dest=='MainScreen-Basic')==('Simple' in j['Name'])
                            for mode in (True,False,0,1,None):
                                for e in newexp.values():
                                    output=run(['node','-e','console.log(new Function("$prop",'+json.dumps(e)+')(()=>'+json.dumps(mode)+'))'])
                                    assert (output=='true')==(('Simple' in j['Name'])==(mode in (False,0)))
        print(run(['node',HERE/'role.cjs'],players))
        result=json.loads(run(['node',PRIOR/'regression.cjs'],checks))
        print('Retained 007A cases',result['stats'])
        assert result['stats']['checks']==8192
        print('Native action/behaviour sites',len(actions),'Changed formulas',len(edits))
        print('Short aliases in archived Strategy',Counter(x[2] for x in aliases))
        evidence=pack({'actions.csv':table('package file screen item trigger behavior',actions),
                       'properties.csv':table('file location shortName',aliases),
                       'changes.csv':table('package file screen item field oldSHA256 newSHA256',edits),
                       'packages.csv':table('line parent oldSHA256 candidate version id SHA256',parents),
                       'scenes.json':json.dumps(scenes,sort_keys=True).encode()})
        if record:
            (HERE/'Evidence.zip').write_bytes(evidence)
        else:
            assert (HERE/'Evidence.zip').read_bytes()==evidence
    print('PASS · simulated JS and static package checks only')


if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('folder',type=Path,nargs='?',default=HERE/'Candidates')
    p.add_argument('--record',action='store_true')
    a=p.parse_args()
    main(a.folder,a.record)
