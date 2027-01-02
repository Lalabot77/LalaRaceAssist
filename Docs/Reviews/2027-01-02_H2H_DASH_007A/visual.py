"""Generate a public synthetic comparison, never a renderer capture."""
from functools import lru_cache
import io
import json
import zipfile
from PIL import Image, ImageDraw, ImageFont
from inputs import HERE, doc, items, title, unpack

_, files = unpack((HERE/'Candidates'/(title('Head2Head')+'.simhubdash')).read_bytes())
track = doc(files['H2HTrack.djson'])
row = {i['Name']:i for path,i in items(track['Screens'][0]['Items']) if '/1 Ahead/' in path}
with zipfile.ZipFile(HERE/'Inventory.zip') as z:
    examples = json.loads(z.read('samples.json'))

@lru_cache(None)
def font(size, style):
    return ImageFont.truetype(io.BytesIO(files['_SHFonts/Roboto-'+style+'.ttf']),size)

image = Image.new('RGB',(1560,1030),'#10151C')
g = ImageDraw.Draw(image)
ink, quiet, accent, attention = '#F2F6FA','#ADBECD','#70E2C0','#FFBF79'

def label(x,y,text,size,colour=ink,style='Medium',anchor='lm'):
    g.text((x,y),text,font=font(size,style),fill=colour,anchor=anchor)

def card(left, y, sample, field):
    scale=716/track['BaseWidth']
    g.rectangle((left,y,left+716,y+66),fill='black')
    for name,col in [('AheadPos','rank'),('AheadClass',None),('DriverAhead','name'),
                     ('AheadRelativeSecs',field),('AheadLastLap','lap')]:
        it=row[name]
        l=left+scale*it['Left']
        r=l+scale*it['Width']
        if name in ('AheadClass','AheadPos'):
            g.rectangle((l,y+8,r,y+58),fill='#215886')
        if col is None:
            continue
        value=sample[col]
        side='m' if col=='rank' else 'l' if col=='name' else 'r'
        x={'m':(l+r)/2,'l':l,'r':r-3}[side]
        if value=='reject':
            label(x,y+33,'REJECT*',21,attention,anchor='rm')
        else:
            size=round(scale*it['FontSize'])
            if len(value)>4 and col=='after':
                size=round(scale*min(it['FontSize'],int((it['Width']-12)/(.59*len(value)))))
            label(x,y+32,value,size,'#FFFFFF',anchor=side+'m')

label(48,46,'DASH 007A     /     STANDALONE     /     TRACK AHEAD',21,accent,'Bold')
label(1512,46,'SYNTHETIC    •    OFFLINE',20,quiet,'Medium','rm')
label(48,110,'Does the gap belong to the named rival?',47,ink,'Bold')
label(48,178,'BEFORE    /    Physical slot 01',24,quiet)
label(796,178,'AFTER    /    Selected Track rival',24,accent)
notes=[
    'The nearest car is also the selected rival. Both clocks show the same gap.',
    'The nearest car is A at 1.5 s. The selected rival is B at 8.2 s.',
    'The gap is NaN. Rank, driver and last lap remain available.',
    'The selected car has index 0. A matching live slot confirms a measured 0.0 s.',
    'At 3,600 s the old minute component wraps. The new clock shows total minutes.'
]
for n,sample in enumerate(examples):
    y=213+147*n
    g.line((48,y,1512,y),fill='#304150',width=1)
    label(49,y+34,sample['test'],23,ink,'Bold')
    label(311,y+34,notes[n],21,quiet)
    card(48,y+63,sample,'before')
    card(796,y+63,sample,'after')
g.line((48,950,1512,950),fill='#304150',width=1)
label(48,987,'* REJECT marks a modelled conversion failure. Native fallback, clipping and frame order require SimHub.',20,attention)
image.save(HERE/'Comparison.png',optimize=True)
