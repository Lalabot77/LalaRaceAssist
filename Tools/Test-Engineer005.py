"""Audit the fuel revisions. Render 005, 005A or 005B via --render, --review or --confirmation."""
from pathlib import Path
import io
import json
import subprocess
import sys
import zipfile

ROOT = Path(__file__).resolve().parents[1]
BASE = "7145d3e11ecff49ad847b064c2023405f91d0a43"
DASH = "Dash Files/Lala-Race Engineer.simhubdash"
MAIN = "Lala-Race Engineer/Lala-Race Engineer.djson"
OUT = ROOT / "Docs/Reviews/2026-12-26_Race_Engineer_005"
ROLLBACK = "72e75f5f56e35c9ce767e71fb20bc744ae517e5b"
PACKAGE = zipfile.ZipFile(io.BytesIO(subprocess.check_output(["git", "show", ROLLBACK + ":" + DASH], cwd=ROOT)))
DOC = json.loads(PACKAGE.read(MAIN))
PAGES = {s["Name"]: s for s in DOC["Screens"]}


def nodes(items):
    for item in items:
        yield item
        yield from nodes(item.get("Childrens", []))


def audit():
    with zipfile.ZipFile(io.BytesIO(subprocess.check_output(["git", "show", BASE + ":" + DASH], cwd=ROOT))) as parent:
        assert parent.namelist() == PACKAGE.namelist() and not PACKAGE.testzip()
        assert [k for k in parent.namelist() if parent.read(k) != PACKAGE.read(k)] == [MAIN]
        old = json.loads(parent.read(MAIN))
    before, after = old.pop("Screens"), dict(DOC)
    current = after.pop("Screens")
    assert old == after and len(before) == len(current) == 18
    assert [a["Name"] for a, b in zip(before, current) if a != b] == ["Fuel", "Confirm"]
    for a, b in zip(before, current):
        if a == b:
            continue
        b = dict(b)
        ai, bi = a.pop("Items"), b.pop("Items")
        assert a == b and len(ai) == len(bi)
        for left, right in zip(ai, bi):
            if not left["Name"].endswith(".Content"):
                for x in nodes([left]):
                    if x.get("TriggerAction") == "LalaLaunch.RE.Cancel":
                        x["TriggerAction"] = "LalaLaunch.RE.CloseFuel"
                assert left == right
        def destinations(items):
            return sorted(i["Behavior"]["Settings"]["ScreenId"] for i in nodes(items) if i.get("Behavior"))
        assert destinations(ai) == destinations(bi)
        names = [i["Name"] for i in nodes(bi)]
        assert len(names) == len(set(names))
        actions = sorted(i["TriggerAction"].split(".")[-1] for i in nodes(bi) if i.get("TriggerAction"))
        assert actions == sorted(["OpenFuel"]*4 + ["Push", "Normal", "Save"] if a["Name"] == "Fuel" else
                                 ["CloseFuel"]*2 + ["ConfirmFuel", "FuelPlus", "FuelMinus", "RatePlus", "RateMinus",
                                                    "ReserveUp", "ReserveDown", "InheritReserve"])
        for item in nodes(bi):
            assert not item.get("SimulateKey")
            if "Text" in item.get("Bindings", {}):
                assert item["Text"].strip()
            for binding in item.get("Bindings", {}).values():
                expr = binding["Formula"]["Expression"]
                assert expr.count("(") == expr.count(")") and expr.count("'") % 2 == 0
                assert "RE.Preview" not in expr
    print("PASS root only, 16 other screens, all widget bytes, routing, actions and editable labels")


def chrome(c, box, text):
    cyan = "#35D4E8"
    # Shared chrome is schematic. The native widget files are unchanged.
    box(905,6,290,82,"#0D232E",cyan,2)
    text(966,6,225,82,"RETURN",28)
    c.setStrokeColor(cyan)
    c.setLineWidth(4)
    c.setLineCap(1)
    for x1,y1,x2,y2 in [(936,46,956,28),(936,46,956,64),(936,46,985,46),(985,46,985,60),(985,60,969,60)]:
        c.line(x1,844-y1,x2,844-y2)
    box(905,97,290,693,"#0D232E","#1688A5")
    for y, label in [(103,"GAP TREND"), (742,"WIDGETS   ›")]:
        box(907,y,286,42,"#09333F")
        text(907,y,286,42,label,20,cyan)
    for y,label,gap,change,series in [(169,"AHEAD","+2.4 s","GAIN   0.90 s",[75,67,50,45,15]),
                                      (452,"BEHIND","−3.8 s","LOSS   0.40 s",[10,40,45,58,80])]:
        text(905,y,290,30,label,17,cyan)
        text(905,y+38,290,42,gap,30)
        points=[(938+i*56, y+98+n) for i,n in enumerate(series)]
        c.setLineWidth(2)
        c.setStrokeColor(cyan)
        for a,b in zip(points,points[1:]):
            c.line(a[0],844-a[1],b[0],844-b[1])
        for px,py in points:
            box(px-4,py-4,8,8,cyan,radius=1)
        text(905,y+196,290,34,change,19,"#35E879" if label=="AHEAD" else "#FF4545")


def render(revision="005"):
    import fitz
    from reportlab.pdfgen import canvas
    from reportlab.pdfbase import pdfmetrics
    from reportlab.pdfbase.ttfonts import TTFont

    destination = OUT if revision == "005" else OUT.parent/("2026-12-28_Race_Engineer_" + revision)
    destination.mkdir(exist_ok=True)
    for weight in ("Regular", "Bold"):
        data = PACKAGE.read("Lala-Race Engineer/_SHFonts/Roboto-" + weight + ".ttf")
        pdfmetrics.registerFont(TTFont(weight, io.BytesIO(data)))

    def paint(width, height):
        pdf = io.BytesIO()
        c = canvas.Canvas(pdf, pagesize=(width, height), invariant=True)
        def box(x, y, w, h, fill, edge=None, thickness=1, radius=6):
            if fill:
                c.setFillColor(fill)
            if edge:
                c.setStrokeColor(edge)
                c.setLineWidth(thickness)
            c.roundRect(x, height-y-h, w, h, radius, fill=int(bool(fill)), stroke=int(bool(edge)))
        def text(x, y, w, h, title, size=21, colour="#FFFFFF", font="Bold", left=False):
            c.setFont(font, size)
            c.setFillColor(colour)
            length = pdfmetrics.stringWidth(title, font, size)
            assert length <= w, (title, length, w)
            c.drawString(x if left else x+(w-length)/2, height-y-h/2-size*.34, title)
        def finish(name):
            c.save()
            doc = fitz.open(stream=pdf.getvalue(), filetype="pdf")
            doc[0].get_pixmap().save(destination / (name+".png"))
        return c, box, text, finish

    if revision == "005A":
        return Engineer005A.render(destination, paint, chrome, Engineer005B.baseline())
    if revision == "005B":
        return Engineer005B.render(destination, paint, chrome)
    cyan, amber, grey = "#35D4E8", "#FFC247", "#ACC1CB"
    # Fictional text substitutions. Layout and fonts come from the archive. No host expression interpreter.
    for name in ("09-normal", "09-overdue", "10-inherited", "10-local", "10-dirty", "10-restricted"):
        fuel = name.startswith("09")
        late, dirty = name == "09-overdue", name == "10-dirty"
        local, locked = name in ("10-local", "10-dirty"), name == "10-restricted"
        c, box, text, finish = paint(1200, 844)
        box(0, 0, 1200, 844, "#05141D", radius=0)
        values = {
            "Fuel.Fuel.Value":"26.5 L", "Fuel.Burn.Value":"3.20 L/lap", "Target.Burn":"3.20 L/lap",
            "Fuel.Report.Source":"LAP 307 · MANUAL" if late else "LAP 315 · MANUAL",
            "Fuel.Report.Value":"64.9 L" if late else "39.3 L",
            "Fuel.Report.Age":"AGE  00:20:00" if late else "AGE  00:06:40",
            "Fuel.Edit.Context":"FUEL UPDATE REQUIRED" if late else "WORKING ESTIMATE",
            "Mode.Normal.Title":"NORMAL  ●", "Mode.Normal.Burn":"3.20 L/lap",
            "Mode.Push.Burn":"3.40 L/lap", "Mode.Save.Burn":"3.10 L/lap",
            "Mode.Push.Reach":"7.0 LAPS", "Mode.Normal.Reach":"8.0 LAPS", "Mode.Save.Reach":"8.0 LAPS",
            "Confirm.Caption":"EDIT LOCKED  ·  CHECK ROLE / PROGRESS AND REOPEN" if locked else
                              ("WORKING EST" if dirty else "EST")+"  ·  MANUAL BURN",
            "Confirm.Report.Note":"EDIT LOCKED" if locked else "UNCONFIRMED CHANGES" if dirty else "WORKING ESTIMATE",
            "Confirm.Litre.Working":"--" if locked else "24.5 L" if dirty else "26.5 L",
            "Confirm.Burn.Working":"3.15 L/lap" if dirty else "3.20 L/lap",
            "Confirm.Reserve.Title":"PIT RESERVE  ·  LOCAL OVERRIDE" if local else "PIT RESERVE  ·  INHERITED",
            "Confirm.Reserve.Working":"20%   /   0.63 L" if dirty else "20%   /   0.64 L" if local else "10%   /   0.32 L"
        }
        stem = "Fuel." if fuel else "Prediction."
        for field, value in zip(("TargetLap", "Reach", "Duration"),
                                (("326","7.0","00:11:40") if dirty else ("327","8.0","00:13:20"))):
            values[stem+field+".Value"] = "--" if locked else value
        def draw(items, x=0, y=0):
            for item in items:
                k = item["Name"]
                l, t = x+item.get("Left",0), y+item.get("Top",0)
                w, h = item.get("Width",0), item.get("Height",0)
                if k == "Fuel.Clock":
                    for index, (key, value) in enumerate((("REAL","1740Z"),("SIM","1742"))):
                        text(l+155*index,t,150,24,key,14,grey)
                        text(l+155*index,t+22,150,44,value,26)
                if item.get("IsRectangleItem"):
                    if k.endswith(".Highlight") and k != "Mode.Normal.Highlight":
                        continue
                    border = item.get("BorderStyle",{})
                    fill = item.get("BackgroundColor","#00000000")
                    fill = "#"+fill[-6:] if fill[1:3]!="00" else None
                    if k == "Mode.Normal.Band":
                        fill = "#155664"
                    if k == "Confirm.Report.Surface":
                        fill = amber if dirty else grey if locked else cyan
                    edge = "#"+border["BorderColor"][-6:] if border.get("BorderLeft") else None
                    box(l,t,w,h,fill,edge,border.get("BorderLeft",1),border.get("RadiusTopLeft",0))
                if item.get("IsTextItem"):
                    colour = "#"+item["TextColor"][-6:]
                    if late and k in ("Fuel.Report.Age","Fuel.Edit.Label","Fuel.Edit.Context"):
                        colour = amber
                    if k=="Fuel.Report.Age" and not late:
                        colour=grey
                    if k=="Fuel.Fuel.Value":
                        colour="#A99AFF"
                    if k=="Fuel.Burn.Value":
                        colour=cyan
                    if k.endswith(".Caption") and (locked or (k=="Confirm.Inherit.Caption" and not local)):
                        colour="#92A9BC"
                    text(l,t,w,h,values.get(k,item["Text"]),item["FontSize"],colour,
                         "Bold" if item.get("FontWeight")=="Bold" else "Regular",item.get("HorizontalAlignment",0)==0)
                draw(item.get("Childrens",[]),l,t)
        draw(PAGES["Fuel" if fuel else "Confirm"]["Items"])
        chrome(c, box, text)
        text(0,800,1200,44,"ENGINEER 005     /     OFFLINE PROJECTION     ·     FICTIONAL INPUTS     /     "+name.upper(),17,grey)
        finish(name)
    base = ROOT/"Docs/Reviews/2026-12-24_Race_Engineer_003G"
    for screen, states in [("09",["normal","overdue"]), ("10",["inherited","local","dirty","restricted"])]:
        height = 920+936*len(states)
        c, box, text, finish = paint(1280,height)
        box(0,0,1280,height,"#F1F6F7",radius=0)
        text(40,5,1200,90,screen+"    /    v0.4 reference    ·    003G historical illustration",34,"#103443",left=True)
        c.drawImage(str(base/(screen+".jpg")),40,height-895,1200,800)
        for j,state in enumerate(states):
            top=920+j*936
            text(40,top,1200,70,"005    /    "+state.upper()+"    ·    OFFLINE PROJECTION",32,"#126271",left=True)
            c.drawImage(str(OUT/(screen+"-"+state+".png")),40,height-top-914,1200,844)
        finish(screen+"-compare")
    # Leave the 003H design record byte-for-byte intact. Extend it with a reproducible candidate edition.
    original = ROOT/"Docs/Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf"
    pdf = fitz.open(original)
    for screen, states, notes in [
        ("09",["normal","overdue"],["Three reach bands retain one decimal place. The report keeps its original lap and clock.",
            "At 20 minutes without measurement, check the driver report. The actual burn delta awaits comparable evidence."]),
        ("10",["inherited","local"],["Adjust by 1 L, 0.05 L/lap or five percentage points. INHERIT % restores the plugin value.",
            "The local percentage applies once to adopted burn. Operational restart persistence awaits CORE admission."]),
        ("10",["dirty","restricted"],["Working edits survive both exits. CONFIRM FUEL records the observation. The corrected balance continues moving.",
            "A stale editor needs a new qualified entry. A measured tank has priority, including a genuine zero."])]:
        data=io.BytesIO()
        c=canvas.Canvas(data,pagesize=(1060,745),invariant=True)
        c.setFillColor("#0D2E3A")
        c.setFont("Bold",27)
        c.drawString(35,687,"ENGINEER 005    /    "+screen+"    ·    "+ " and ".join(states).title())
        for i,state in enumerate(states):
            c.drawImage(str(OUT/(screen+"-"+state+".png")),35+i*502,287,488,343)
        c.setFont("Regular",16)
        for i,note in enumerate(notes):
            assert pdfmetrics.stringWidth(note,"Regular",16)<990
            c.drawString(35,223-i*39,note)
        c.setFont("Bold",14)
        c.drawString(35,55,"v0.4     /     CANDIDATE ADDENDUM     ·     OFFLINE PROJECTIONS     ·     NATIVE ACCEPTANCE OPEN")
        c.save()
        pdf.insert_pdf(fitz.open(stream=data.getvalue(),filetype="pdf"))
    pdf.save(original.with_name("Race_Engineer_Dashboard_Briefing_v0.4_005.pdf"),no_new_id=True,deflate=True)
    print("Generated six projections, two vertical comparisons and 24-page briefing")


if __name__ == "__main__":
    import Engineer005A, Engineer005B
    audit()
    Engineer005A.audit(PACKAGE)
    Engineer005B.audit()
    if "--confirmation" in sys.argv:
        render("005B")
    if "--review" in sys.argv:
        render("005A")
    if "--render" in sys.argv:
        render()
