"""Pillow synthetic draw lists. No host or capture inputs."""
import io
import json
import zipfile
from functools import lru_cache
from PIL import Image, ImageDraw, ImageFont
from build import HERE, unpack, original, name, doc, items

key = 'Strategy 008B'
_,before=unpack(original(key))
_,after=unpack((HERE/'Candidates'/(name(key)+'.simhubdash')).read_bytes())
with zipfile.ZipFile(HERE/'Evidence.zip') as z:
    data=json.loads(z.read('scenes.json'))

ink='#F4F9FF'
mint='#5BE5CB'
grey='#B4C7D7'
amber='#FFC452'
base='#101B28'
pictures=HERE/'gallery'
pictures.mkdir(exist_ok=True)


@lru_cache(None)
def font(n):
    return ImageFont.truetype(io.BytesIO(after['_SHFonts/Roboto-Bold.ttf']),n)


def colour(c):
    return '#'+c[3:] if c and c.startswith('#FF') else None


def text(im,x,y,v,size,c=ink,align=0):
    ImageDraw.Draw(im).text((x,y),v,fill=c,font=font(round(size)),anchor=['lm','mm','rm'][align])


def box(im,x,y,w,h,fill):
    ImageDraw.Draw(im).rectangle((round(x),round(y),round(x+w)-1,round(y+h)-1),fill)


def panel(files,player,embedded=True):
    wrap=doc(files['H2HStratDash.djson'])['Screens'][1]
    child,head,_=wrap['Items']
    scale=child.get('AutoSizeScale',1) if embedded else 1
    x,y=(child['Left'],child['Top']) if embedded else (0,0)
    im=Image.new('RGB',(848,432) if embedded else (1051,429),'black')
    if embedded:
        text(im,head['Width']/2,head['Height']/2,head['Text'],head['FontSize'],ink,1)
    face=doc(files['H2HTrack.djson'])['Screens'][0]
    values={'AheadPos':'3','DriverAhead':'Rival A','AheadRelativeSecs':'8.2','AheadLastLap':'1:24.25',
            'BehindPos':'5','DriverBehind':'Rival B','BehindRelativeSecs':'2.3','BehindLastLap':'1:24.61',
            'PlayerPos':'4','PlayerName':player,'PlayerLastLap':'1:24.36','AheadDeltaMeLL':'0.1','BehindDeltaMeLL':'-0.3'}
    for path,i in items(face['Items']):
        label=i['Name']
        if 'Width' not in i or not i['Visible'] or 'NoData' in label or 'NoCar' in label:
            continue
        l=x+i['Left']*scale
        t=y+i['Top']*scale
        w=i['Width']*scale
        h=i['Height']*scale
        fill=colour(i.get('BackgroundColor'))
        sector=label.startswith('ADS')
        if label.endswith(('Pos','Class')):
            fill='#64BCE7'
        if sector:
            fill='#364959'
        if fill:
            box(im,l,t,w,h,fill)
        value='--' if sector else values.get(label)
        if value:
            a=i.get('HorizontalAlignment',1)
            text(im,[l+3,l+w/2,l+w-4][a],t+h/2,value,i['FontSize']*scale,colour(i.get('TextColor')) or ink,a)
    return im


def pit(scene):
    im=Image.new('RGB',(1060,540),'#06151D')
    for label,x,y,w,h,fill,stroke,line,radius,value,c,size,align in data[scene]:
        if colour(fill):
            box(im,x,y,w,h,colour(fill))
        if value and size:
            a=align or 0
            if font(round(size)).getlength(str(value))>w+2:
                print('Width review',scene,label,w,value)
            text(im,[x+1,x+w/2,x+w-1][a],y+h/2,str(value),size,colour(c) or ink,a)
    return im


def compare(file,title,left,right,caption,first='007A',second='007C'):
    w,h=left.size
    im=Image.new('RGB',(2*w+90,h+224),base)
    text(im,30,46,title,34)
    text(im,im.width-30,46,'DASH 007C   /   SIMULATED',22,mint,2)
    for x,label,pic,c in [(30,first,left,amber),(w+60,second,right,mint)]:
        text(im,x,105,label,24,c)
        im.paste(pic,(x,139))
    text(im,30,h+182,caption,23,grey)
    im.save(pictures/(file+'.png'),optimize=True)


compare('role','Local driver role lost',panel(before,'Rival B',False),panel(after,'--',False),
        'The duplicated centre name withdraws. The selected gaps and independent lap data stay on screen.')
compare('viewport','Strategy   /   848 × 432 viewport',panel(before,'Driver P'),panel(after,'Driver P'),
        'Both layouts use the same host. The revised widget keeps the entire lap column and Behind row inside its bounds.')
compare('pit','Stationary service   /   optional service feed absent',pit('before'),pit('after'),
        'The qualified provider reports running. The lane, box and clock remain available while unsupported fuel estimates withdraw.')
compare('final','Witnessed stop   /   FINAL and Valid arrive separately',pit('after'),pit('final'),
        'The final overlay uses the original five-second age window. A warning takes priority and consumes time inside that window.',
        '007C   /   Witnessed stationary service','007C   /   After the out-lap')
