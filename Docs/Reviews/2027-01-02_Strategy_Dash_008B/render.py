"""Optional offline proof sheets from verify.py draw lists. No host rendering."""
from pathlib import Path
from playwright.sync_api import sync_playwright
import base64, json, zipfile, html, os
root=Path(__file__).resolve().parent
images=root/'gallery'
images.mkdir(exist_ok=True)
with zipfile.ZipFile(next(root.glob('*.simhubdash'))) as z:
    face=base64.b64encode(z.read(next(n for n in z.namelist() if n.endswith('Roboto-Bold.ttf')))).decode()
def colour(v):
    if not v: return 'transparent'
    return '#'+v[3:]+v[1:3] if len(v)==9 else v
css="""<style>@font-face{font-family:r;src:url(data:font/ttf;base64,"""+face+""")}body{background:#06151D;margin:0}div{box-sizing:border-box;position:absolute;display:flex;align-items:center;white-space:pre;font-family:r,sans-serif;line-height:1}</style>"""
with sync_playwright() as p:
    browser=p.chromium.launch(executable_path=os.getenv('CHROMIUM','/usr/bin/chromium'),args=['--no-sandbox'])
    page=browser.new_page(viewport={'width':1060,'height':540})
    failures=set()
    for scene,rows in json.loads((root/'frames.json').read_text()).items():
        doc=css
        for name,x,y,w,h,fill,stroke,line,radius,text,c,size,alignment in rows:
            align=['flex-start','center','flex-end'][alignment or 0]
            doc+=f'<div id="{html.escape(name)}" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;background:{colour(fill)};border:{line}px solid {colour(stroke)};border-radius:{radius}px;font-size:{size}px;justify-content:{align};color:{colour(c)}"><span>{html.escape(str(text))}</span></div>'
        page.set_content(doc)
        page.evaluate('document.fonts.ready')
        for err in page.evaluate("""Array.from(document.querySelectorAll('span')).filter(s=>s.textContent&&(s.offsetWidth>s.parentNode.offsetWidth+1||s.offsetHeight>s.parentNode.offsetHeight+1)).map(s=>s.parentNode.id+' '+s.textContent+' '+s.offsetWidth+'/'+s.parentNode.offsetWidth)"""):
            failures.add(err)
        page.screenshot(path=images/(scene+'.png'))
    browser.close()
print('Text overflows',sorted(failures))
assert not failures
