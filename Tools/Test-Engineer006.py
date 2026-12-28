"""Audit the candidate ZIP and project native objects with synthetic inputs. Never write dashboard definitions."""
from copy import deepcopy
from itertools import combinations
from pathlib import Path
from zipfile import ZipFile
import io
import json
import subprocess
import sys

from Engineer005A import ARCHIVE as parent, DOC as previous, MAIN, ROOT, evaluate, walk

# Preserve the historical illustration inputs when explicitly reproducing the 006 artwork.
path = "Dash Files/Lala-Race Engineer.simhubdash"
archive = ZipFile(io.BytesIO(subprocess.check_output(["git", "show",
    "ddfb34b8085778fb13b5d5a76f7ee1894f0a4f1a:" + path], cwd=ROOT))
    if "--art" in sys.argv else ROOT / path)
stop = "Lala-Race Engineer/EngineerStop.djson"
doc = json.loads(archive.read(MAIN))
pages = {s["Name"]:s for s in doc["Screens"]}
widget = json.loads(archive.read(stop))["Screens"][0]
out = ROOT / "Docs/Reviews/2026-12-28_Race_Engineer_006"
auto = "Automatic pit"
targets = ("Pit","Adjust",auto)


def verify_delta():
    assert archive.testzip() is None and parent.namelist() == archive.namelist()
    assert {k for k in archive.namelist() if archive.read(k) != parent.read(k)} == {MAIN,stop}
    assert [s["Name"] for s in previous["Screens"] if s != pages[s["Name"]]] == list(targets)
    assert dict(previous,Screens=[]) == dict(doc,Screens=[])
    assert [s["ScreenId"] for s in doc["Screens"]] == [s["ScreenId"] for s in previous["Screens"]]
    for name in targets:
        old = next(s for s in previous["Screens"] if s["Name"]==name)
        page = pages[name]
        for i in walk(page["Items"]):
            assert not i.get("SimulateKey") and not i.get("TriggerSimHubInputName")
            assert not i.get("TriggerAction") or i["TriggerAction"].startswith("LalaLaunch.RE.")
        if name != auto:
            def routes(screen):
                return {i["Name"]:i["Behavior"] for i in walk(screen["Items"]) if i.get("Behavior")}
            assert routes(page) == routes(old)
            assert page["Items"][1]["Childrens"][0] == old["Items"][1]["Childrens"][0]
        else:
            assert page["Items"][-2:] == old["Items"][-2:]
            assert all(not i.get("Behavior") and "Gallery" not in i["Name"] for i in walk(page["Items"]))
            for enabled in [False, True]:
                for popup,summary in [(False,False),(True,False),(False,True)]:
                    assert evaluate(page["OverlayTriggerExpression"]["Expression"],
                                    dict(AutoPit=enabled,PitPopup=popup,PitSummary=summary)) == (enabled and (popup or summary))
    assert len([i for i in walk(pages[auto]["Items"]) if i["Name"]=="Merge.ExitMarker"])==1
    assert len([i for i in walk(widget["Items"]) if i.get("TriggerAction")=="LalaLaunch.RE.ToggleServices"])==2
    print("PASS #1030 delta, 15 unchanged screens, routes, overlay priority, other widget and asset bytes")


def examples():
    plan = dict(PitReady=True, Revision=7, PitLap=314, PitDuration="03:20", ServiceRule="IMSA · SIMULTANEOUS",
                LaneLossSec=24, BoxSec=34, LossSec=58, FuelAdd="MAX", FitsText="EST. ADD 99 L",
                Tyres="DRY", ServiceAction="CLEAR ALL", Fitted="DRY", Surface="DRY", CanSubtract=True)
    fixed = dict(plan, BoxSec=27, LossSec=51, FuelAdd="20 L", FitsText="12 L FITS   ·   8 L OVER", Excess=8,
                 SpaceText="EST. SPACE 12 L AT PIT ENTRY   ·   8 L OVER", CanAdd=True, UpliftReady=True, UpliftLimit=60,
                 TearOff=True, RepairCount=1, RepairAvailable=True, TyreServiceSec=26, Limiting="TYRES",
                 RefuelSec=4, RefuelDetail="12 L AT 3.0 L/s", PitSpace=12)
    yield "11A", plan
    yield "11B", fixed
    yield "11C", dict(fixed, Setup=True)
    yield "12A", fixed
    yield "12B", dict(fixed, PitReady=False, UpliftActive=True, UpliftEntry="18", UpliftCanSet=True)
    yield "12C", dict(fixed, Surface="WET", CompoundWarning="WET TRACK")
    yield "12D", dict(fixed, FuelAdd="6 L", RefuelSec=2, RefuelDetail="6 L AT 3.0 L/s", Excess=0,
                      SpaceText="EST. SPACE 12 L AT PIT ENTRY", ExtraFuel=6)
    yield "12E", dict(PitReady=True, Revision=9, ServiceRule="NEC · SIMULTANEOUS", NecPercent=80,
                      ServiceAction="CLEAR ALL", Tyres="OFF", FuelAdd="MAX", Repair=True)
    live = dict(plan, PitPopup=True, Phase="PIT APPROACH", Lane=True, LaneElapsed=1.5, TeamFuel=1)
    for j, (number, label, distance) in enumerate([("18","GT3","+3.7s"),("62","LMP2","+1.5s"),
                                                    ("09","LMP2","-1.8s"),("84","GT3","-3.6s")]):
        key = "Track."+["Ahead2","Ahead1","Behind1","Behind2"][j]+"."
        live.update({key+"CarIdx":j+3,key+"Label":"#"+number+" "+label,key+"Distance":distance})
    yield "13A", live
    box = dict(live, Phase="IN BOX", LaneElapsed=39.2, BoxElapsed=18.4, ExitSeconds=26.6,
               TeamFuel=48.2, Changed=2, **{"Exit.Rank":7,"Exit.Change":"-1","Exit.Ahead":"#23",
               "Exit.Behind":"#44","Exit.BehindGap":"-3.8s","Exit.AheadGap":"+2.4s"})
    yield "13B", dict(box, NoRepairs=True, Mandatory=0, Optional=0)
    yield "13C", dict(plan, PitPopup=True, Phase="IN PIT LANE", Lane=True, LaneElapsed=12, Mandatory=0)
    yield "13D", dict(box, Mandatory=8, Optional=15)
    yield "13E", dict(box, LaneElapsed=54.8, BoxElapsed=34, TeamFuel=100, Changed=4, Complete=True,
                      Mandatory=0, Optional=0, NoRepairs=True, ExitSeconds=8)
    yield "13F", dict(PitSummary=True, NetAdded=99, Receipt="MEASURED NET", ActualBox=34.1, ActualLane=62.8,
                      PredictedRank=7, ActualRank=6)
    yield "13G", dict(PitSummary=True, Receipt="INTERRUPTED", ActualLane=54)


def project(page, state):
    fields = dict(state, REVisit=int(page==auto))
    objects = deepcopy(pages[page]["Items"])
    for item in walk(objects):
        if item.get("FileName")=="EngineerStop.djson":
            item["Childrens"]=deepcopy(widget["Items"])
    scripts = [v["Formula"]["Expression"] for i in walk(objects) for v in i.get("Bindings",{}).values()
               if v["Formula"].get("Interpreter")==1]
    runner = """let [scripts,fields]=JSON.parse(require('fs').readFileSync(0,'utf8'));
        console.log(JSON.stringify(scripts.map(s=>Function('$prop',s)(p=>fields[p.slice(14)]??null))));"""
    values = iter(json.loads(subprocess.check_output(["node","-e",runner],input=json.dumps([scripts,fields]),text=True)))

    def visit(items, x, y, visible):
        for i in items:
            for key,b in i.get("Bindings",{}).items():
                f=b["Formula"]
                i[key]=next(values) if f.get("Interpreter")==1 else evaluate(f["Expression"],fields)
            i["Left"]=x+i.get("Left",0)
            i["Top"]=y+i.get("Top",0)
            i["Visible"]=visible and i["Visible"]
            yield i
            yield from visit(i.get("Childrens",[]),i["Left"],i["Top"],i["Visible"])
    return list(visit(objects,0,0,True))


def checks(page, state):
    ui=project(page,state)
    names=[i["Name"] for i in ui]
    assert len(names)==len(set(names)), {n for n in names if names.count(n)>1}
    buttons=[]
    for i in ui:
        if "Width" not in i: continue
        l,t=i["Left"],i["Top"]
        r,b=l+i["Width"],t+i["Height"]
        assert 0<=l<r<=1200 and 0<=t<b<=800,(i["Name"],l,t,r,b)
        if not i["Visible"] or not i.get("IsEnabled"): continue
        if i["Name"].endswith(".Shield"):
            assert (l,t,r,b)==(0,0,1200,800) and not i.get("TriggerAction")
            continue
        buttons.append((l,t,r,b,i["Name"],i.get("TriggerAction","").split(".")[-1]))
    for (x,y,r,b,n,_),(u,v,s,t,m,_) in combinations(buttons,2):
        assert r<=u or s<=x or b<=v or t<=y,(n,m)
    return {i[-1] for i in buttons}, {i["Name"]:i for i in ui if i["Visible"]}


def audit():
    verify_delta()
    states=dict(examples())
    for name,state in states.items():
        page=targets[int(name[:2])-11]
        actions,items=checks(page,state)
        if name=="11B": assert items["Service.FuelAdd.Value"]["TextColor"]=="#FFFFC247"
        if name=="11C": assert "Car.Setup0" in items and "Car.Tyre0" not in items
        if name=="12C":
            assert items["Adjust.Tyres.Value"]["BackgroundColor"]=="#FFFFDF45"
            assert items["Adjust.Tyres.Value"]["TextColor"]=="#FFAF0718"
        if name=="12D": assert items["Adjust.TyreServiceSec.Note"]["Text"]=="+6 L NO EXTRA TIME"
        if name=="12E": assert "Zero" in actions and "AddDown" not in actions and "Repair" in actions
        if name=="13C": assert "Repairs" in items and items["Repairs.Optional.Value"]["Text"]=="—"
        if name=="13E": assert "Repairs" not in items and items["Visit.Work.Value"]["Text"]=="SERVICE COMPLETE"
        if name in ("13F","13G"): assert actions=={"CloseSummary"} and "Visit.PitExit" not in items
    keys={"Uplift"+k for k in [*'0123456789',"Back","Cancel"]}
    for page in ("Adjust",auto):
        state=dict(states["12B"],PitPopup=page==auto,VisitAdjust=page==auto)
        assert checks(page,state)[0]==keys|{"UpliftSet"}
        assert checks(page,dict(state,UpliftCanSet=False))[0]==keys
        assert not checks(page,dict(state,RERejoinActive=True))[0]
    assert "VisitAdjust" in checks(auto,states["13A"])[0]
    assert "ClosePit" in checks(auto,dict(states["13A"],VisitAdjust=True))[0]
    assert not (checks("Adjust",{})[0]-{"ClosePit"})
    print("PASS 15 projected states, touch bounds, disjoint controls, modal keys, Rejoin and visit return")



def render(art):
    import fitz
    import runpy
    from reportlab.pdfgen import canvas
    from reportlab.pdfbase import pdfmetrics
    from reportlab.pdfbase.ttfonts import TTFont
    from reportlab.lib.utils import ImageReader

    chrome=runpy.run_path(str(ROOT/"Tools/Test-Engineer005.py"))["chrome"]
    out.mkdir(exist_ok=True)
    for weight in ("Regular","Bold"):
        pdfmetrics.registerFont(TTFont(weight,io.BytesIO(archive.read(
            "Lala-Race Engineer/_SHFonts/Roboto-"+weight+".ttf"))))

    def paint(w,h):
        buf=io.BytesIO()
        c=canvas.Canvas(buf,pagesize=(w,h),invariant=True)
        def box(x,y,width,height,fill,edge=None,thickness=1,radius=6):
            if fill: c.setFillColor(fill)
            if edge:
                c.setStrokeColor(edge)
                c.setLineWidth(thickness)
            c.roundRect(x,h-y-height,width,height,min(radius,height/2,width/2),
                        fill=int(bool(fill)),stroke=int(bool(edge)))
        def text(x,y,width,height,title,size=21,colour="#FFFFFF",font="Bold",left=False):
            length=pdfmetrics.stringWidth(title,font,size)
            assert length<=width+1,(title,length,width)
            c.setFont(font,size)
            c.setFillColor(colour)
            c.drawString(x if left else x+(width-length)/2,h-y-height/2-size*.34,title)
        def finish(name):
            c.save()
            page=fitz.open(stream=buf.getvalue(),filetype="pdf")
            page[0].get_pixmap().save(out/(name+".png"))
        box(0,0,w,h,"#06151B",radius=0)
        return c,box,text,finish

    def draw(ui):
        for item in ui:
            if not item["Visible"] or "Width" not in item: continue
            x,y,w,h=(item[k] for k in ("Left","Top","Width","Height"))
            if item.get("FileName")=="EngineerClock.djson":
                for j,(label,clock) in enumerate((("REAL","1654Z"),("SIM","1912"))):
                    text(x+155*j,y,150,24,label,14,"#ACC1CB")
                    text(x+155*j,y+22,150,44,clock,26)
            fill=item.get("BackgroundColor","#00000000")
            if item.get("IsRectangleItem") or item.get("IsTextItem") and fill[1:3]!="00":
                border=item.get("BorderStyle",{})
                edge="#"+border["BorderColor"][-6:] if border.get("BorderLeft") else None
                c.saveState()
                c.setFillAlpha(int(fill[1:3],16)/255)
                box(x,y,w,h,"#"+fill[-6:] if fill[1:3]!="00" else None,edge,
                    border.get("BorderLeft",1),border.get("RadiusTopLeft",0))
                c.restoreState()
            if item.get("SVGFile"):
                svg=fitz.open(stream=archive.read("Lala-Race Engineer/svg/"+item["SVGFile"]),filetype="svg")
                png=svg[0].get_pixmap(matrix=fitz.Matrix(3,3),alpha=True).tobytes("png")
                c.drawImage(ImageReader(io.BytesIO(png)),x,844-y-h,w,h,mask="auto")
            if item.get("IsTextItem"):
                font="Bold" if item.get("FontWeight")=="Bold" else "Regular"
                align,size,title=item.get("HorizontalAlignment",0),item["FontSize"],item["Text"]
                if align==2: x+=w-pdfmetrics.stringWidth(title,font,size)
                text(x,y,w,h,title,size,"#"+item["TextColor"][-6:],font,align!=1)

    states=dict(examples())
    for name,state in states.items():
        c,box,text,finish=paint(1200,844)
        page=targets[int(name[:2])-11]
        if page!=auto or state.get("PitSummary"): chrome(c,box,text)
        if state.get("PitSummary"): draw(project("Pit",states["11B"]))
        draw(project(page,state))
        label="   /   SIMULATED EVIDENCE" if name in ["13B","13C","13D","13E"] else ""
        text(0,800,1200,44,"ENGINEER 006     /     "+name+"     ·     OFFLINE PROJECTION     /     FICTIONAL DATA"+label,17,"#ACC1CB")
        finish(name)
    for name,source in [("11A","11-Next-Pit"),("11B","11-Fixed-Request"),("12C","12-Adjust-Plan"),
                        ("13B","13-team"),("13C","13-observer"),("13E","13-completion-and-summary")]:
        folder="003H-existing-designs" if source in ("13-team","13-observer") else "006-designs"
        files=[art/folder/(source+".png"),out/(name+".png")]
        if name=="13E": files.append(out/"13F.png")
        h=80+882*len(files)
        c,box,text,finish=paint(1248,h)
        for j,path in enumerate(files):
            title=["APPROVED ARTWORK","CANDIDATE   /   "+name,"CANDIDATE   /   13F"][j]
            text(26,882*j+9,1192,55,title,25,"#35D4E8",left=True)
            c.drawImage(str(path),24,h-882*j-886,1200,822,preserveAspectRatio=True)
        finish("Compare-"+name)


if __name__=="__main__":
    audit()
    if "--art" in sys.argv:
        render(Path(sys.argv[sys.argv.index("--art")+1]))
