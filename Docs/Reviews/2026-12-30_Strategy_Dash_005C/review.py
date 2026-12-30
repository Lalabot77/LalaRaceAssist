"""Editable offline illustrations. Requires ReportLab, PyMuPDF and the two trusted PREVIEW ZIPs."""
from io import BytesIO
import json
from pathlib import Path
from zipfile import ZipFile

import fitz
from reportlab import rl_config
from reportlab.lib.colors import HexColor
from reportlab.lib.utils import ImageReader, simpleSplit
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas

here = Path(__file__).resolve().parent
before = here.parent / '2026-12-28_Strategy_Dash_005'
url = 'https://github.com/Lalabot77/LalaRaceAssist/blob/codex/904-dash-005c-race-header/Docs/Reviews/' + here.name
background, card, ink, muted, cyan, amber = '#06151D','#0D232E','#FFFFFF','#BACAD4','#39D9F5','#FFCA68'


def screens(folder):
    with ZipFile(next(folder.glob('* PREVIEW.simhubdash'))) as z:
        doc = json.loads(z.read(next(n for n in z.namelist() if n.endswith(' PREVIEW.djson'))))
        for name in ('Regular', 'Bold'):
            ttf = z.read(next(k for k in z.namelist() if k.endswith('Roboto-'+name+'.ttf')))
            pdfmetrics.registerFont(TTFont(name, BytesIO(ttf)))
        icon = fitz.open(stream=z.read(next(k for k in z.namelist() if k.endswith('Settings.svg'))), filetype='svg')
        gear = ImageReader(BytesIO(icon[0].get_pixmap(matrix=fitz.Matrix(3,3),alpha=True).tobytes()))
    return {s['Name']: s['Items'] for s in doc['Screens']}, gear


old, _ = screens(before)
new, gear = screens(here)
W,H = 396,700
rl_config.useA85 = 0  # Keep compressed PDF streams binary.
pdf = canvas.Canvas(str(here/'Owner-review.pdf'), pagesize=(W,H), invariant=True)
pdf.setAuthor('Lala Race Assist')
pdf.setTitle('DASH 005C | Race Header Integrity | Offline review')


def box(x,y,w,h,colour,r=0):
    pdf.setFillColor(HexColor(colour))
    pdf.roundRect(x,H-y-h,w,h,r,fill=1,stroke=0)


def label(x,y,txt,sz=12,colour=ink,weight='Bold',align=0):
    pdf.setFillColor(HexColor(colour))
    pdf.setFont(weight,sz)
    [pdf.drawString,pdf.drawCentredString,pdf.drawRightString][align](x,H-y,txt)


def note(y,txt):
    for k,line in enumerate(simpleSplit(txt,'Regular',13,360)):
        label(18,y+17*k,line,13,muted,'Regular')


def native(items, override, x=0, y=0):
    for i in items:
        if not i.get('Visible',True):
            continue
        l,t = x+i.get('Left',0),y+i.get('Top',0)
        w,h = i.get('Width',0),i.get('Height',0)
        if i.get('IsRectangleItem'):
            colour = i['BackgroundColor']
            if not colour.startswith('#00'):
                box(l,t,w,h,'#'+colour[-6:],i.get('BorderStyle',{}).get('RadiusTopLeft',0))
        if i.get('IsTextItem'):
            text = override.get(i['Name'],i['Text'])
            weight = 'Bold' if i.get('FontWeight') == 'Bold' else 'Regular'
            a = i.get('HorizontalAlignment',0)
            sz = i['FontSize']
            label(l+w*a/2,t+h/2+sz*.34,text,sz,'#'+i['TextColor'][-6:],weight,a)
        if i.get('SVGFile') == 'Settings.svg':
            pdf.drawImage(gear,l,H-t-h,w,h,mask='auto')
        native(i.get('Childrens',[]),override,l,t)


def dashboard(y, items, header=None):
    pdf.saveState()
    scale=360/1060
    pdf.translate(18,H-y-H*scale)
    pdf.scale(scale,scale)
    native(items,dict(zip(['Session.Limit','Session.Left'],header or [])))
    pdf.restoreState()


def page(n,title):
    box(0,0,W,H,background)
    box(18,17,4,13,cyan)
    label(29,28,'DASH 005C    /    OFFLINE ILLUSTRATION',10,cyan)
    label(378,28,f'{n:02}    /    06',10,muted,align=2)
    label(18,62,title,23)
    label(18,681,'SYNTHETIC     /     NO SIMHUB RENDER',9,muted)
    label(378,681,'OPEN IMAGE  ↗',10,cyan,align=2)
    pdf.linkURL(url+f'/images/{n:02}.png',(273,10,382,38),relative=0)


def compare(y,a,b):
    for x,pair,col,version in [(18,a,muted,'005B'),(202,b,cyan,'005C')]:
        box(x,y,176,84,card,8)
        label(x+10,y+16,version,9,col)
        label(x+88,y+37,pair[0],13,muted,align=1)
        label(x+88,y+68,pair[1],23,ink,align=1)


def row(y,title,a,b,desc):
    label(18,y,title,15,cyan)
    compare(y+12,a,b)
    note(y+117,desc)


lime = ('-- LAPS LEFT','23:49:02')
for n,mode in enumerate(('Basic','Advanced'),1):
    page(n,'Lime Rock   /   '+mode)
    note(87,'26-lap race with an administrative clock. The example uses 19 laps to the cap. The clock value is illustrative.')
    label(18,135,'005B    /    Reconstructed fault',12,amber)
    dashboard(143,old[mode+' Single'],lime)
    label(18,348,'005C    /    Offline candidate',12,cyan)
    dashboard(356,new[mode+' Single'])
    compare(550,lime,('TO 26 LAP CAP / TIME?','19 LAPS'))
    label(18,655,'TIME? means the second limit is unconfirmed.' if n==1 else
          'The 20.6-lap forecast stays in its own tile.',12)
    pdf.showPage()

page(3,'Which limit applies?')
row(98,'Timed sprint   /   20 minutes',('TIME LEFT','14:15'),('LEFT OF 20:00','14:15'),
    'The upper line gives the schedule. The lower line keeps the running clock.')
row(280,'Endurance   /   24 hours',('TIME LEFT','24:00:00'),('LEFT OF 24:00:00','24:00:00'),
    'The declared time limit stands. A long duration alone says nothing about its purpose.')
row(462,'Dual limit   /   26 laps and 1,000 seconds',('-- LAPS LEFT','08:20'),('TO 26 LAP CAP / TIME?','19 LAPS'),
    'The second limit is real in this fixture. CORE still needs to identify it. Until then the clock is withheld, just as it is at Lime Rock.')
pdf.showPage()

page(4,'Before the green flag')
row(98,'Garage   /   timed event',('TIME LEFT','01:30'),('RACE DURATION','24:00:00'),
    'The 90-second staging clock cannot describe a 24-hour event.')
row(280,'Grid and start ready   /   Basic',('-- LAPS LEFT','01:30'),('LAP CAP / TIME?','26 LAPS'),
    'Show the full declared cap. A provisional native count of 25 does not shorten the race.')
row(462,'Formation   /   Advanced',('-- LAPS LEFT','00:45'),('LAP CAP / TIME?','26 LAPS'),
    'Wait for running authority before showing remaining laps. The first valid green reading can still be 26.')
pdf.showPage()

page(5,'Expiry and the flag')
row(98,'Time expires   /   racing continues',('TIME LEFT','00:00'),('TIME EXPIRED','00:00'),
    'CORE phase 2 with a zero clock. The driver keeps racing. No added lap count is assumed.')
row(270,'Leader finishes   /   player still racing',('TIME LEFT','05:00'),('OVERALL LEADER','FINISHED'),
    'The replacement five-minute clock stays out of the header. Class results remain separate.')
label(18,438,'Player finish and cooldown   /   both versions',15,cyan)
dashboard(450,new['Basic Finish'])
note(651,'The existing result view replaces the running header.')
pdf.showPage()

page(6,'Evidence gaps')
row(98,'Unresolved format',('TIME LEFT','23:49:02'),('RACE','--'),
    'A time flag alone cannot rule out a missing lap declaration. The event needs more evidence.')
row(280,'Count withdrawn   /   cap still known',('-- LAPS LEFT','23:49:02'),('TO 26 LAP CAP / TIME?','--'),
    'Keep the confirmed constraint. A fractional fuel forecast is never a substitute for the native counter.')
row(462,'A lapped driver   /   one remaining',('LAPS LEFT','--'),('LEFT OF 26 LAPS','1 LAP'),
    'The leader-relative count includes the current lap. The player’s own completed laps do not change it. A genuine zero reads 0 LAPS.')
pdf.showPage()
pdf.save()
with fitz.open(here/'Owner-review.pdf') as doc:
    for n,p in enumerate(doc,1):
        assert len(p.get_links())==1
        p.get_pixmap(matrix=fitz.Matrix(2.5,2.5)).save(here/f'images/{n:02}.png')
