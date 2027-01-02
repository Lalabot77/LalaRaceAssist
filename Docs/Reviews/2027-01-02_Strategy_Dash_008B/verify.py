"""Audit this trusted candidate offline. Node runs formulas with fake properties only."""
import csv, hashlib, io, json, re, subprocess, zipfile
from pathlib import Path
from collections import Counter

here = Path(__file__).resolve().parent
title = 'Lala-Strategy 008B DEV'
package = here / (title + '.simhubdash')
sha = lambda b: hashlib.sha256(b).hexdigest()
with zipfile.ZipFile(package) as z:
    assert not z.testzip()
    entries = [p.replace('\\', '/') for p in z.namelist()]
    assert len(set(p.lower() for p in entries)) == len(entries)
    assert all(p.startswith(title + '/') and '..' not in p for p in entries)
    files = {p.split('/',1)[1]: z.read(n) for p,n in zip(entries,z.namelist())}
defs = {k[:-6]:json.loads(v.decode('utf-8-sig')) for k,v in files.items() if k.endswith('.djson')}
dash = defs[title]
meta = dash['Metadata']
assert meta == json.loads(files[title+'.djson.metadata'])
assert meta['Title']==title and meta['DashboardVersion']=='v0.8.2'
assert dash['BaseWidth']==1060 and dash['BaseHeight']==540 and len(dash['Screens'])==meta['ScreenCount']==114
assert dash['Id']=='a29266d0-4977-5fa5-b94f-4461e288a5fb'
assert set(['_SHFonts/Roboto-Bold.ttf','_SHFonts/Roboto-Regular.ttf','NOTICE.txt','LICENSE-2.0.txt']) <= files.keys()
bindings, actions, widgets = [], [], []
formulas = {}
def record(path, field, f):
    code=f.get('Expression','')
    if not code: return
    engine='JS' if f.get('Interpreter')==1 else 'NCalc'
    token=sha(code.encode())
    formulas[token]=code
    bindings.append([path,field,engine,token])
def scan(items,path):
    for j,x in enumerate(items):
        address=path+'/'+str(j)+' '+x['Name']
        for k,b in x.get('Bindings',{}).items():
            record(address,k,b['Formula'])
        if 'WidgetUniqueInstanceId' in x:
            widgets.append([address,x['FileName'],x['WidgetUniqueInstanceId']])
            assert x['FileName'] in files
        if '.ButtonItem,' in x['$type']:
            b=x.get('Behavior',{})
            target=b.get('Settings',{}).get('ScreenId','')
            actions.append([address,x.get('TriggerAction',''),b.get('$type','').split(',')[0].split('.')[-1],target,
                            *(x.get(k,'') for k in ['Left','Top','Width','Height','Visible','IsEnabled','SimulateKey','TriggerSimHubInputName','TriggerControlMapperRoleName']),
                            ','.join(x.get('Bindings',{})),json.dumps(b,ensure_ascii=False,separators=(',',':'))])
            assert x.get('TriggerAction')!='LalaLaunch.Pit.FuelSetMax'
        scan(x.get('Childrens',[]),address)
for name,doc in defs.items():
    for j,s in enumerate(doc['Screens']):
        path=name+'/'+str(j)+' '+s['Name']
        for k,v in s.items():
            if isinstance(v,dict) and 'Expression' in v:record(path,k,v)
        scan(s['Items'],path)
print('SHA256',sha(package.read_bytes()))
print(len(defs),'definitions,',len(widgets),'widget sites,',len(actions),'buttons,',len(bindings),'formula sites',dict(Counter(b[2] for b in bindings)),len(formulas),'unique expressions')
print('DEV screens',meta['ScreenCount'],'Production assets outside this archive.')
def table(fields,rows):
    output=io.StringIO()
    csv.writer(output,lineterminator='\n').writerows([fields.split(),*rows])
    return output.getvalue()
with zipfile.ZipFile(here/'Inventory.zip','w') as z:
    for file,content in [('Bindings.csv',table('Location Field Interpreter ExpressionSHA256',bindings)),
                         ('Actions.csv',table('Location Action Behavior Target X Y Width Height Visible Enabled Key Input Role Bindings BehaviorJSON',actions)),
                         ('Widgets.csv',table('Location File InstanceID',widgets)),
                         ('Expressions.json',json.dumps(formulas,ensure_ascii=False,indent=1))]:
        z.writestr(zipfile.ZipInfo(file,(2027,1,2,0,0,0)),content,compress_type=zipfile.ZIP_DEFLATED)
subprocess.run(['node',str(here/'scenarios.cjs')],input=json.dumps(defs,ensure_ascii=False).encode(),check=True,cwd=here)
