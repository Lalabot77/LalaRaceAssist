"""Emit self-contained Dash Studio JS formula bodies with literal, auditable property names."""
import re

# No mutable state or JS extension dependency. Expand property tokens at export time.
NUM = """function num(x){return typeof x==='number' && isFinite(x);}
function yes(x){return x===true || x===1;}
function label(x){return typeof x==='string' && !/^(?:-*|undefined|null|NaN)$/i.test(x.trim());}"""
CLOCK = """
function clock(x){
  if(!num(x) || Math.abs(x)>=922337203685.4775) return '--';
  var a=Math.abs(x), t=Math.round(a*10), sign=x<0 && t>0?'-':'';
  if(t<600) return sign+(t/10).toFixed(1);
  var seconds=Math.max(60,Math.floor(a));
  return sign+Math.floor(seconds/60)+':'+('0'+seconds%60).slice(-2);
}"""
LAP = """
function lap(x){
  if(!num(x) || x<=0 || x>=922337203685.4775) return '--';
  var cs=Math.round(x*100);
  if(!cs) return '--';
  return Math.floor(cs/6000)+':'+('0'+Math.floor(cs/100)%60).slice(-2)+'.'+('0'+cs%100).slice(-2);
}"""


def js(code, fallback="'--'"):
    code = re.sub(r'@([\w.]+)', lambda m: "$prop('LalaLaunch." + m[1] + "')", code)
    return NUM + ('\n' + CLOCK if 'clock(' in code else '') + (
        '\n' + LAP if 'lap(' in code else '') + '\ntry {\n' + code + '\n} catch (e) { return ' + fallback + '; }'


def bind(item, prop, code, fallback="'--'", gradient=False):
    b = item.setdefault('Bindings', {})
    if not gradient:
        b[prop] = {'Mode': 2}
    b[prop]['Formula'] = {'Interpreter': 1, 'JSExt': 1, 'Expression': js(code, fallback)}
    if prop == 'Text':
        item['Text'] = '--'


def retire(item):
    # A hidden text item can still evaluate. Remove both old expressions.
    item.pop('Bindings', None)
    item.update(Text='', Visible=False)


def identity(family, side, engineer=False, neighbour=False):
    k = 'H2H' + family + '.' + side
    name = ('RE.' if engineer else '') + k + '.Name'
    code = f"""var i=@{k}.CarIdx, key=@{k}.IdentityKey, no=@{k}.CarNumber, name=@{name};
var live=yes(@{k}.Valid) && num(i) && i>=0 && i===Math.floor(i) &&
  label(key) && label(no) && label(name);
"""
    if engineer:
        code += "live=live && yes(@RE.Driving);\n"
    # Opponents is the source of Race targets. OnTrackOpp is a physical card.
    # Only compare its occupant if the independently selected H2H car matches.
    if family == 'Race' or neighbour:
        other = 'Opp.' + side + '1' if family == 'Race' else 'Car.' + side + '01'
        code += f"live=live && i===@{other}.CarIdx && no===@{other}.CarNumber"
        code += f" && yes(@{other}.IsValid)"
        if neighbour or not engineer:
            code += f" && name===@{other}.Name"
        if family == 'Track':
            code += f" && yes(@{other}.IsOnTrack)"
        code += ";\n"
    return code


def stable(family, side, engineer=False, neighbour=False):
    k = 'H2H' + family + '.' + side
    name = ('RE.' if engineer else '') + k + '.Name'
    code = f"live && i===@{k}.CarIdx && key===@{k}.IdentityKey && no===@{k}.CarNumber && name===@{name} && yes(@{k}.Valid)"
    if family == 'Race' or neighbour:
        other = 'Opp.' + side + '1' if family == 'Race' else 'Car.' + side + '01'
        code += f" && i===@{other}.CarIdx && no===@{other}.CarNumber"
        code += f" && yes(@{other}.IsValid)"
        if neighbour or not engineer:
            code += f" && name===@{other}.Name"
    if engineer:
        code += " && yes(@RE.Driving)"
    if neighbour and family == 'Track':
        code += f" && yes(@{other}.IsOnTrack)"
    return code


def gap(family, side, engineer=False, neighbour=False):
    code = identity(family, side, engineer, neighbour)
    code += f"var x=@H2H{family}.{side}.LiveGapSec;\n"
    if family == 'Track':
        # On pre-031A DEV a selected car can publish 0 for a missing measurement.
        # Require positive evidence ONLY at this ambiguous boundary, never source
        # the value from a different slot or perform a second target selection.
        witnesses = []
        for n in range(1, 6):
            p = f'Car.{side}{n:02}'
            witnesses.append(f"(i===@{p}.CarIdx && no===@{p}.CarNumber && yes(@{p}.IsValid) && "
                             f"yes(@{p}.IsOnTrack) && @{p}.Gap.TrackSec===0 && "
                             f"i===@{p}.CarIdx && no===@{p}.CarNumber)")
        code += "if(x===0 && live) live=(\n  " + " ||\n  ".join(witnesses) + ");\n"
    return code + "if(!(" + stable(family, side, engineer, neighbour) + ")) return '--';\n"


def fit_clock(item, source):
    # Preserve short values at full size. Size can evaluate independently of Text.
    size, width = int(item['FontSize']), int(item['Width']) - 12
    bind(item, 'FontSize', f"""var t=clock(@{source});
return t.length<=4?{size}:Math.min({size},Math.floor({width}/(t.length*0.59)));""", str(size))


def metric(item, code, digits=1, sign='', colour='TextColor', invert_colour=False):
    # The Driver mini cards have black backgrounds. Keep zero and -- legible.
    bind(item, 'Text', code + f"return ok?({sign}x).toFixed({digits}):'--';")
    if colour in item['Bindings']:
        assert item['Bindings'][colour]['Mode'] == 4
        if colour == 'TextColor' and item['Bindings'][colour].get('MiddleColor') == '#FF000000':
            item['Bindings'][colour].update(EnableMiddleColor=True, MiddleColor='#FFFFFFFF')
        bind(item, colour, code + "return ok?" + ('-' if invert_colour else '') + "x:0;", '0', True)


def lap_delta(family, side, engineer=False, neighbour=False):
    k = 'H2H' + family + '.' + side
    return identity(family, side, engineer, neighbour) + f"""var l=@{k}.LastLapSec, p=@H2H{family}.Player.LastLapSec, x=@{k}.LastLapDeltaToPlayerSec;
var ok=num(l) && l>0 && num(p) && p>0 && num(x) && {stable(family,side,engineer,neighbour)};
"""


def rank(item, prop, guard='', suffix=''):
    bind(item, 'Text', guard + f"var x=@{prop}.PositionInClass;\nreturn {suffix}num(x) && x>0 && x===Math.floor(x)?String(x):'--';")


def rival(item, path, family, engineer):
    name = item['Name']
    player = 'H2H' + family + '.Player'
    if name == 'PlayerPos':
        rank(item, player)
    elif name == 'PlayerLastLap':
        bind(item, 'Text', f"return lap(@{player}.LastLapSec);")
    for s in ('Ahead', 'Behind'):
        k = 'H2H' + family + '.' + s
        start = identity(family, s, engineer)
        same = stable(family, s, engineer)
        if name == s + 'RelativeMins':
            retire(item)
        elif name == s + 'RelativeSecs':
            item['Bindings'].pop('Visible')
            item['Visible'] = True
            bind(item, 'Text', gap(family, s, engineer) + 'return clock(x);')
            fit_clock(item, k + '.LiveGapSec')
        elif name == s + 'LastLap':
            bind(item, 'Text', start + f"var x=@{k}.LastLapSec;\nreturn {same}?lap(x):'--';")
        elif name == s + 'Pos':
            rank(item, k, start, same + ' && ')
        elif name in ('NoCar' + s, 'Driver' + s):
            # Qualified held Race cosmetics are independent of the live comparison.
            held = ''
            if family == 'Race' and not engineer:
                held = f" || (@{k}.Valid===false && i===-1 && label(key) && label(no) && label(name))"
            valid = '(' + same + ')' + held
            if name.startswith('NoCar'):
                bind(item, 'Visible', start + 'return !(' + valid + ');', 'true')
            else:
                bind(item, 'Text', start + "return " + valid + "?name:'--';")
        elif name == s + 'DeltaMeLL':
            metric(item, lap_delta(family, s, engineer), sign='-')
        elif s + 'Sectors/' in path and re.fullmatch('ADS[1-6]', name):
            sector = k + '.S' + name[-1]
            code = start + f"var x=@{sector}DeltaSec;\nvar ok=@{sector}State===2 && num(x) && {same};\n"
            metric(item, code, sign='-', colour='BackgroundColor')


def reference(item, path):
    name = item['Name']
    if name == 'AheadClass':
        # A PB stripe must not inherit a nearby driver's class.
        bind(item, 'BackgroundColor', "var c=@Car.Player.ClassColorHex;return label(c)?c:'#FF000000';", "'#FF000000'")
    if name == 'PlayerLastLap':
        bind(item, 'Text', "return yes(@LapRef.Player.Valid)?lap(@LapRef.Player.LapTimeSec):'--';")
    for side, short, ref in [('Ahead', 'AB', 'ProfileBest'), ('Behind', 'SB', 'SessionBest')]:
        if name == side + 'LastLap':
            bind(item, 'Text', f"return yes(@LapRef.{ref}.Valid)?lap(@LapRef.{ref}.LapTimeSec):'--';")
        elif name == side + 'RelativeSecs':
            item['Bindings'].pop('Visible', None)
            item['Visible'] = True
            metric(item, f"var x=@LapRef.DeltaTo{ref}Sec;var ok=yes(@LapRef.DeltaTo{ref}Valid) && num(x);\n", invert_colour=True)
        elif name == short + 'DeltaMeLL':
            item['Bindings'].pop('Visible', None)
            item['Visible'] = True
            metric(item, f"""var a=@LapRef.Player.LapTimeSec,b=@LapRef.{ref}.LapTimeSec,x=a-b;
var ok=yes(@LapRef.Player.Valid) && yes(@LapRef.{ref}.Valid) && num(a) && a>0 && num(b) && b>0 && num(x);
""")
        elif short + 'Sectors/' in path and re.fullmatch('ADS[1-6]', name):
            p = f'LapRef.Compare.{ref}.S' + name[-1]
            metric(item, f"var x=@{p}DeltaSec;var ok=@{p}State===2 && num(x);\n",
                   colour='BackgroundColor', invert_colour=True)


def driver(item, path, physical, screen):
    name = item['Name']
    if name == 'PlayerPosLap':
        player = 'Car.Player' if physical else 'H2HRace.Player'
        sep = ' Lap ' if physical else ('  Lap ' if screen == 'Main' else '  L')
        bind(item, 'Text', f"""var r=@{player}.PositionInClass,l=$prop('DataCorePlugin.GameData.CurrentLap');
return (num(r) && r>0?'P'+r:'--')+'{sep}'+(num(l) && l>0?l:'--');""")
    for s in ('Ahead', 'Behind'):
        if name == 'Driver ' + s:
            other = 'Car.' + s + '01' if physical else 'Opp.' + s + '1'
            if 'Visible' in item.get('Bindings', {}):
                bind(item, 'Visible', f"return yes(@{other}.IsValid) && label(@{other}.CarNumber);", 'false')
        if 'Driver ' + s + '/' not in path:
            continue
        if physical:
            car = 'Car.' + s + '01'
            if name in ('LLDA', 'LLDB'):
                metric(item, lap_delta('Track', s, neighbour=True))
            if name == 'PBAlert' and s == 'Behind':
                for field in ('Text', 'BackgroundColor'):
                    form = item['Bindings'][field]['Formula']
                    form['Expression'] = form['Expression'].replace('Car.Ahead01.', 'Car.Behind01.')
            if name not in (s + ' GapReal', s + ' Gap', 'Blue'):
                continue
            # These physical-only labels stay with the displayed physical driver,
            # including when the same-class H2H selector chooses a different car.
            source = car + ('P.Gap.Sec' if screen == 'Main' else '.Gap.RelativeSec')
            digits = 2 if screen == 'Ahead' else 1
            sign = '-' if s == 'Behind' else ''
            code = f"""var i=@{car}.CarIdx,no=@{car}.CarNumber,name=@{car}.Name;
var pit=@{car}.IsOnPitRoad,x=@{source};
var ok=num(i) && i>=0 && i===Math.floor(i) && label(no) && label(name) && yes(@{car}.IsValid)
 && i===@{car}.CarIdx && no===@{car}.CarNumber && name===@{car}.Name;
"""
            if name == 'Blue':
                bind(item['BorderStyle'], 'BorderColor', code + f"""return ok && yes(@{car}.IsOnTrack) && !yes(pit)
 && num(x) && Math.abs(x)<1 && $prop('SessionTypeName')==='Race'?'Red':'Gray';""", "'Gray'")
                continue
            if screen != 'Main':
                code += "if(ok && yes(pit)) return 'Pit';\n"
            bind(item, 'Text', code + f"return ok && yes(@{car}.IsOnTrack) && !yes(pit) && num(x) && Math.abs(x)<922337203685.4775?({sign}x).toFixed({digits}):'--';")
            if 'TextColor' in item['Bindings']:
                colour = code.replace("if(ok && yes(pit)) return 'Pit';", "")
                bind(item, 'TextColor', colour + f"""return ok && yes(@{car}.IsOnTrack) && !yes(pit) && num(x) && Math.abs(x)<1
 && $prop('SessionTypeName')==='Race'?'Red':'White';""", "'White'")
            continue

        k = 'H2HRace.' + s
        opp = 'Opp.' + s + '1'
        if name == s + 'Pitting':
            bind(item, 'Visible', f"return yes(@{opp}.IsValid) && yes(@{opp}.IsOnPitRoad);", 'false')
        elif name in ('Friend', 'Driver'):
            # Opp does not export BorderHex/Mode. Never borrow another car's tag.
            car = 'Car.' + s + '01'
            match = f"""var i=@{opp}.CarIdx,n=@{opp}.CarNumber,d=@{opp}.Name;
var ok=yes(@{opp}.IsValid) && yes(@{car}.IsValid) && num(i) && i>=0 && i===@{car}.CarIdx
 && label(n) && n===@{car}.CarNumber && label(d) && d===@{car}.Name;
var mode=ok?@{car}.BorderMode:'',c=ok?@{car}.BorderHex:'';
ok=ok && i===@{opp}.CarIdx && i===@{car}.CarIdx && n===@{opp}.CarNumber && n===@{car}.CarNumber;
"""
            if name == 'Driver':
                bind(item, 'TextColor', match+"return ok && label(c)?c:'White';", "'White'")
            else:
                bind(item, 'Visible', match+"return ok && (mode==='TEAM'||mode==='FRIEND'||mode==='BAD');", "false")
                bind(item, 'Text', match+"return ok && label(mode)?mode:'--';")
                bind(item, 'BackgroundColor', match+"return ok && label(c)?c:'Transparent';", "'Transparent'")
                bind(item, 'TextColor', match+"return ok && mode==='FRIEND'?'#4B0082':'#FFFF00';", "'#FFFF00'")
        elif name in ('BehindPace2', 'OvertakeBehind2'):
            form = item['Bindings']['TextColor']['Formula']
            form['Expression'] = form['Expression'].replace('Opp.Ahead1.', 'Opp.Behind1.')
        elif name == s + ' Gap Time':
            # Keep the larger time face in this panel. Its seconds sibling can
            # be narrower than the clock. Keep the short-gap highlight.
            item['Visible'] = True
            item['Bindings'].pop('Visible')
            code = gap('Race', s, neighbour=True)
            bind(item, 'Text', code + 'return clock(x);')
            fit_clock(item, k + '.LiveGapSec')
            if s == 'Behind':
                bind(item, 'TextColor', code.replace("return '--';", "return 'White';") +
                     "return num(x) && Math.abs(x)<1?'Red':'White';", "'White'")
                if screen == 'Behind':
                    # The original border looked up a different physical car.
                    border = item['BorderStyle']
                    border.update(BorderTop=5, BorderBottom=5, BorderLeft=5, BorderRight=5)
                    border_code = code.replace("return '--';", "return 'Transparent';")
                    bind(border, 'BorderColor', border_code +
                         "return num(x) && Math.abs(x)<1 && Math.abs(x)>0.01?'Red':'Transparent';", "'Transparent'")
        elif name == s + ' Gap Sec':
            if 'BorderStyle' in item:
                item['BorderStyle'].pop('Bindings', None)
            retire(item)
        elif name == 'ChgAhdLL':
            item['Bindings'].pop('Visible')
            metric(item, lap_delta('Race', s, neighbour=True), sign='-' if screen == 'Ahead' else '')
        elif name == 'DeltaLastBest':
            item['Bindings'].pop('Visible')
            code = identity('Race', s, neighbour=True) + f"""var l=@{k}.LastLapSec,b=@{k}.BestLapSec,x=l-b;
var ok=num(l) && l>0 && num(b) && b>0 && num(x) && {stable('Race',s,neighbour=True)};
"""
            metric(item, code)
        elif name == 'PBAlert' + s:
            # A change of occupant alone is not a PB.
            base = 'LalaLaunch.' + k
            form = item['Bindings']['Visible']['Formula']
            form['Expression'] = (f"isnull([{base}.Valid],false) and isnull([{base}.BestLapSec],0)>0 "
                                  f"and [{base}.CarIdx]=[LalaLaunch.{opp}.CarIdx] and [{base}.Name]=[LalaLaunch.{opp}.Name] "
                                  f"and [{base}.CarNumber]=[LalaLaunch.{opp}.CarNumber] and isnull([LalaLaunch.{opp}.IsValid],false) "
                                  f"and not changed(6000,[{base}.IdentityKey]) and "
                                  f"not changed(6000,[{base}.Name]) and " + form['Expression'])


def qualify(item, screen):
    side = item['Name'][5:]
    k = 'H2HRace.' + side
    code = identity('Race', side) + f"""var b=@{k}.BestLapSec,p=@H2HRace.Player.BestLapSec;
var ok=num(b) && b>0 && num(p) && p>0 && {stable('Race',side)};
"""
    prefix = "'Δ AHD '+" if screen == 'MainScreen-Basic' else ''
    bind(item, 'Text', code + f"return ok?{prefix}(b-p).toFixed(2):'--';")
    bind(item, 'Visible', code + 'return ok;', 'false')


def observer(item, family):
    for s in ('Ahead', 'Behind'):
        if item['Name'] == s + 'RelativeSecs':
            k = 'RE.' + family + '.' + s
            # The owner already supplies signed seconds, minute or lap strings.
            bind(item, 'Text', f"""var name=@{k}.Name, x=@{k}.Gap;
if(!yes(@RE.Observer) || yes(@RE.Driving) || !label(name) || name!==@{k}.Name || !label(x)) return '--';
if(/^-- [+-][0-9]+L$/.test(x)) return x.slice(3);
return /^[+-]?(?:[0-9]+\\.[0-9]+s|[0-9]+:[0-5][0-9]|[0-9]+L)(?: [+-]?[0-9]+L)?$/.test(x)?x:'--';""")


def apply(key, file, screen, path, item):
    f = file.lower()
    if f in ('h2hrace.djson', 'h2htrack.djson'):
        rival(item, path, 'Track' if 'track' in f else 'Race',
              key.startswith('Engineer ') and key != 'Engineer Original')
    elif f == 'h2hdelta.djson':
        reference(item, path)
    elif file == 'DashMain.djson' and screen in ('Timing', 'Practice') and item['Name'] == 'LastLap':
        # The two player-only labels that also consume H2H Track lap colour.
        bind(item, 'Text', """var x=$prop('GameRawData.Telemetry.LapLastLapTime');
if(!num(x) || x<=0 || x>=922337203685.4775) return '--';
var ms=Math.round(x*1000);
if(!ms) return '--';
return Math.floor(ms/60000)+':'+('0'+Math.floor(ms/1000)%60).slice(-2)+'.'+('00'+ms%1000).slice(-3);""")
    elif file in ('OnTrackOpp.djson', 'Racing AHD BHD.djson'):
        driver(item, path, file == 'OnTrackOpp.djson', screen)
    elif file in ('EngineerObserverRace.djson', 'EngineerObserverPhysical.djson'):
        observer(item, 'Physical' if 'Physical' in file else 'Race')
    elif file == 'Lala-Strategy Dash.djson' and 'Qualifying/' in path and item['Name'] in ('DeltaAhead','DeltaBehind'):
        qualify(item, screen)
