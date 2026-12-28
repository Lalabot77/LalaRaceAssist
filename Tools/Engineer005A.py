"""Exercise the packaged 09/10 bindings against fictional inputs. No host or private data."""
import ast
from itertools import combinations
import json
from pathlib import Path
import re
import subprocess
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
# The 005 delta audits compare whole archives. Keep their exact reviewed endpoint.
# Test-Engineer006.py independently checks every later change against that endpoint.
import io
ARCHIVE = ZipFile(io.BytesIO(subprocess.check_output(["git", "show",
    "7610a58e45d10063db2c736db2311f69dd7383f4:Dash Files/Lala-Race Engineer.simhubdash"], cwd=ROOT)))
MAIN = "Lala-Race Engineer/Lala-Race Engineer.djson"
DOC = json.loads(ARCHIVE.read(MAIN))
PAGES = {s["Name"]: s for s in DOC["Screens"]}


def walk(items):
    for item in items:
        yield item
        yield from walk(item.get("Childrens", []))


def evaluate(expression, fields):
    # Only the NCalc subset used by these two pages. Reject unknown syntax.
    code = re.sub(r"\[(?:LalaLaunch\.RE\.|variable\.)([\w.]+)\]", r"field('\1')", expression)
    code = re.sub(r"(?<![<>!])=", "==", code.replace("<>", "!=").replace("if(", "choose("))
    def read(node):
        if isinstance(node, ast.Constant):
            return node.value
        if isinstance(node, ast.Name):
            return {"true": True, "false": False}[node.id]
        if isinstance(node, ast.UnaryOp):
            value = read(node.operand)
            return {ast.Not: lambda: not value, ast.USub: lambda: -value}[type(node.op)]()
        if isinstance(node, ast.BinOp) and isinstance(node.op, ast.Add):
            return read(node.left) + read(node.right)
        if isinstance(node, ast.BoolOp):
            return (all if isinstance(node.op, ast.And) else any)(read(v) for v in node.values)
        if isinstance(node, ast.Compare):
            op, = node.ops
            a, b = read(node.left), read(node.comparators[0])
            return {ast.Eq: lambda: a == b, ast.NotEq: lambda: a != b, ast.Lt: lambda: a < b,
                    ast.Gt: lambda: a > b, ast.GtE: lambda: a >= b}[type(op)]()
        if isinstance(node, ast.Call):
            name = node.func.id
            a = read(node.args[0])
            if name == "field":
                return fields.get(a)
            if name == "choose":
                return read(node.args[1 if a else 2])
            if name == "isnull":
                return read(node.args[1]) if a is None else a
            if name == "format":
                pattern = read(node.args[1])
                digits = {"0": 0, "0.#": 1, "0.0": 1, "0.00": 2, "0.####": 4}[pattern]
                text = f"{a:.{digits}f}"
                return text.rstrip("0").rstrip(".") if "#" in pattern else text
        raise ValueError(expression)
    return read(ast.parse(code, mode="eval").body)


def project(page, fields, screens=PAGES):
    items = screens[page]["Items"]
    scripts = {i["Name"]: b["Formula"]["Expression"] for i in walk(items)
               for key,b in i.get("Bindings", {}).items() if b["Formula"].get("Interpreter") == 1 and key == "FontSize"}
    sizes = {}
    if scripts:
        runner = """const [scripts,props]=JSON.parse(require('fs').readFileSync(0,'utf8'));
        const sizes={};
        for (const [k,s] of Object.entries(scripts))
            sizes[k]=Function('$prop',s)(p=>props[p.replace('LalaLaunch.RE.', '')]);
        console.log(JSON.stringify(sizes));"""
        sizes = json.loads(subprocess.check_output(["node", "-e", runner], input=json.dumps([scripts, fields]), text=True))
    def visit(children, x, y, visible):
        for child in children:
            item = dict(child)
            for key,binding in child.get("Bindings", {}).items():
                formula = binding["Formula"]
                if formula.get("Interpreter") == 1:
                    assert key == "FontSize"
                    item[key] = sizes[item["Name"]]
                else:
                    item[key] = evaluate(formula["Expression"], fields)
            item["Left"] = x + item.get("Left", 0)
            item["Top"] = y + item.get("Top", 0)
            item["Visible"] = visible and item["Visible"]
            yield item["Name"], item
            yield from visit(item.get("Childrens", []), item["Left"], item["Top"], item["Visible"])
    return dict(visit(items, 0, 0, True))


def example(name):
    working = name == "10-working"
    burn = name == "10-burn"
    fuel = name in ("10-fuel", "10-invalid")
    first = name in ("10-start","10-first","10-entry")
    measured = name == "10-measured"
    nine = name.startswith("09")
    litres = 26.5 if nine else None if first else 0 if measured else 24.5 if fuel else 48
    rate = None if name == "10-start" else 3.15 if working else 3.2
    laps = None if first or measured else 15 if working else 14 if burn else 7 if fuel else 8
    state = dict(PadActive=fuel or burn or name == "10-entry", PadIsFuel=fuel or name == "10-entry", PadReady=True, FuelEditorReady=True,
                 PadEntry="3.15" if burn else "48.0", PadCanSet=name in ("10-fuel", "10-burn","10-entry"),
                 PadHint="Exceeds capacity (45 L)" if name == "10-invalid" else None,
                 FuelSource="MEASURED" if measured else "UNKNOWN" if first else "EST" if nine else "WORKING EST",
                 BurnSource="MANUAL" if rate else "--", Fuel=litres, Burn=rate, ReserveLocal=not nine,
                 ReservePercent=10 if nine else 20, Reserve=rate*(.1 if nine else .2) if rate else None,
                 FuelDirty=not nine and not measured and rate is not None, TabletCanConfirm=working or nine, Mode="NORMAL",
                 Reminder=first or name=="09-overdue", Confirmed=64.9 if name=="09-overdue" else 39.3,
                 ConfirmedLap=307 if name=="09-overdue" else 315, ReportDuration="20:00" if name=="09-overdue" else "06:40",
                 Normal=rate, Save=3.1, Push=3.4, Target=3.2, ReachPush=7, ReachNormal=8, ReachSave=8,
                 Reach=laps, PitLap=319+laps if laps else None,
                 PitDuration=f"{laps*100//60:02}:{laps*100%60:02}" if laps else None)
    state["Overview.Stint"] = "STINT 08"
    return state


def audit(parent):
    icons = ["Lala-Race Engineer/svg/Entry."+key+".svg" for key in ("Keypad", "Back")]
    assert ARCHIVE.namelist() == parent.namelist()+icons and not ARCHIVE.testzip()
    assert [k for k in parent.namelist() if parent.read(k) != ARCHIVE.read(k)] == [MAIN]
    old, current = json.loads(parent.read(MAIN)), dict(DOC)
    before, after = old.pop("Screens"), current.pop("Screens")
    assert old == current and len(before) == len(after) == 18
    assert [a["Name"] for a,b in zip(before,after) if a != b] == ["Fuel", "Confirm"]
    for page in ("Fuel", "Confirm"):
        original = next(p for p in before if p["Name"] == page)
        updated = dict(PAGES[page])
        left, right = original.pop("Items"), updated.pop("Items")
        assert original == updated
        names = [i["Name"] for i in walk(right)]
        assert len(names) == len(set(names))
        def routes(items):
            return {i["Name"]: (i.get("Behavior"), i.get("TriggerAction")) for i in walk(items) if i.get("Behavior")}
        assert routes(left) == routes(right)
        for i in walk(right):
            assert not i.get("SimulateKey") and not i.get("TriggerSimHubInputName")
            assert "RE.Preview" not in str(i.get("Bindings")) and "ACTUAL" not in i.get("Text", "")
            if "Text" in i.get("Bindings", {}):
                assert i["Text"].strip()
        if page == "Fuel":
            assert left[1:] == right[1:]
            assert sorted(i["TriggerAction"].split(".")[-1] for i in walk(right) if i.get("TriggerAction")) == sorted(
                ["OpenFuel"]*4 + ["Push","Normal","Save"])
        else:
            assert right[-1]["Name"] == "Keypad" and not right[-1]["Visible"]
            assert left[1]["Childrens"][0] == right[1]["Childrens"][0]
            assert [i.get("TriggerAction") for i in walk(right) if i.get("TriggerAction") and ".Pad" not in i["TriggerAction"]] == [
                i["TriggerAction"] for i in walk(left) if i.get("TriggerAction")]
    def area(i):
        x,y = i["Left"], i["Top"]
        return x,y,x+i["Width"],y+i["Height"]
    def enabled(state):
        ui = project("Confirm", state)
        buttons = []
        for name,i in ui.items():
            if "Width" in i:
                l,t,r,b = area(i)
                assert 0 <= l < r <= 1200 and 0 <= t < b <= 800, (name, area(i))
            if not (i["Visible"] and i.get("IsEnabled")):
                continue
            if name == "Keypad.Shield":
                assert area(i) == (0,0,1200,800) and not i["TriggerAction"] and not i.get("Behavior")
                continue
            buttons.append(i)
            if name.startswith("Keypad."):
                assert i["Width"] >= 138 and i["Height"] >= 87
                assert i["TriggerAction"] == "LalaLaunch.RE.Pad"+name.split(".")[1]
        for a,b in combinations(buttons,2):
            x,y,r,t = area(a)
            x2,y2,r2,t2 = area(b)
            assert r <= x2 or r2 <= x or t <= y2 or t2 <= y, (a["Name"],b["Name"])
        return {i["TriggerAction"].split(".")[-1] for i in buttons}
    keys = {"Pad"+n for n in list("0123456789")+["Point","Back","Cancel"]}
    for mode in ("Fuel","Burn"):
        state = example("10-"+mode.lower())
        assert enabled(state) == keys | {"PadSet"+mode}
        assert enabled(dict(state,PadCanSet=False)) == keys
        assert not enabled(dict(state,RERejoinActive=True))
    assert enabled(example("10-measured")) == {"CloseFuel","PadBurn","RatePlus","RateMinus","ReserveUp","ReserveDown","InheritReserve"}
    first = example("10-first")
    assert enabled(first) == enabled(example("10-measured")) | {"PadFuel"}
    assert enabled(dict(first,Burn=None)) == {"CloseFuel","PadBurn","ReserveUp","ReserveDown","InheritReserve"}
    assert enabled({}) == {"CloseFuel"}
    assert enabled(example("10-working")) == enabled(first) | {"FuelPlus","FuelMinus","ConfirmFuel"}
    assert project("Fuel",example("09-overdue"))["Fuel.Report.Age"]["TextColor"] == "#FFFFC247"
    assert project("Confirm",example("10-invalid"))["Entry.Help1"]["Text"] == "Exceeds capacity (45 L)"
    print("PASS 005A delta, routes, masks, disjoint active controls, packaged formulas and actions")


def render_screen(name, state, paint, chrome, revision, screens=PAGES):
    import io
    import fitz
    from reportlab.lib.utils import ImageReader
    from reportlab.pdfbase import pdfmetrics

    c, box, text, finish = paint(1200,844)
    box(0,0,1200,844,"#05141D",radius=0)
    chrome(c,box,text)
    screen = "Fuel" if name.startswith("09") else "Confirm"
    for key,item in project(screen, state, screens).items():
        if not item["Visible"] or "Width" not in item:
            continue
        x,y,w,h = (item[k] for k in ("Left","Top","Width","Height"))
        if key == "Fuel.Clock":
            for j,(label,value) in enumerate((("REAL","1740Z"),("SIM","1742"))):
                text(x+155*j,y,150,24,label,14,"#ACC1CB")
                text(x+155*j,y+22,150,44,value,26)
        if item.get("IsRectangleItem"):
            border = item.get("BorderStyle",{})
            fill = item["BackgroundColor"]
            edge = "#"+border["BorderColor"][-6:] if border.get("BorderLeft") else None
            if key == "Keypad.Dim":
                c.saveState()
                c.setFillColorRGB(0,0,0,alpha=int(fill[1:3],16)/255)
                c.rect(x,844-y-h,w,h,fill=1,stroke=0)
                c.restoreState()
            else:
                box(x,y,w,h,"#"+fill[-6:] if fill[1:3]!="00" else None,edge,
                    border.get("BorderLeft",1),border.get("RadiusTopLeft",0))
        if item.get("SVGFile"):
            svg = fitz.open(stream=ARCHIVE.read("Lala-Race Engineer/svg/"+item["SVGFile"]),filetype="svg")
            png = svg[0].get_pixmap(matrix=fitz.Matrix(3,3),alpha=True).tobytes("png")
            c.drawImage(ImageReader(io.BytesIO(png)),x,844-y-h,w,h,mask="auto")
        if item.get("IsTextItem"):
            font = "Bold" if item.get("FontWeight")=="Bold" else "Regular"
            align,size,title = item.get("HorizontalAlignment",0),item["FontSize"],item["Text"]
            if align == 2:
                x += w-pdfmetrics.stringWidth(title,font,size)
            text(x,y,w,h,title,size,"#"+item["TextColor"][-6:],font,align!=1)
    text(0,800,1200,44,"ENGINEER "+revision+"     /     OFFLINE PROJECTION     ·     FICTIONAL INPUTS     /     "+name.upper(),17,"#ACC1CB")
    finish(name)


def render(out, paint, chrome, original):
    screens = {s["Name"]: s for s in original["Screens"]}
    examples = ("10-working", "10-fuel", "10-burn", "10-start", "10-first", "10-entry", "10-invalid", "10-measured", "09-normal", "09-overdue")
    for name in examples:
        render_screen(name, example(name), paint, chrome, "005A", screens)

    for name in ("Working","Fuel","Burn","09"):
        nine = name=="09"
        reference = out.parent/"2026-12-26_Race_Engineer_005/09-normal.png" if nine else out/"Approved"/("Screen-10-"+name+".png")
        current = out/("09-normal.png" if nine else "10-"+name.lower()+".png")
        c,box,text,finish = paint(1264,1912)
        box(0,0,1264,1912,"#F1F6F7",radius=0)
        for j,source in enumerate((reference,current)):
            label = ("Previous 005 projection" if nine else "Owner-approved design") if not j else "005A offline projection"
            top = j*940
            text(32,top,1200,96,label+"    /    "+("09   ·   Fuel and stint" if nine else "10   ·   "+name),32,"#103443",left=True)
            c.drawImage(str(source),32,1912-top-940,1200,844)
        finish("compare-"+name.lower())

    briefing(out, "005A")


def briefing(out, revision):
    import io
    import fitz
    from reportlab.pdfgen import canvas
    from reportlab.pdfbase import pdfmetrics

    product = ROOT/"Docs/Product"
    pdf = fitz.open(product/"Race_Engineer_Dashboard_Briefing_v0.4_005.pdf")
    assert len(pdf) == 24
    pages = [
        ("10    /    Working values and first entry", "10-working", "10-first",
         "Tap the centre value. If both values are missing, set burn first. A dash means unknown.",
         "RESET RESERVE returns to the inherited percentage. A local zero remains an override."),
        ("10    /    When both values are unknown", "10-start", "10-entry",
         "Set the working burn first. The tank stays unknown until a qualified quantity is available.",
         "Check the digits and the units before SET. The first manual value needs no adjustment from an assumed starting point."),
        ("10    /    Replace fuel or burn", "10-fuel", "10-burn",
         "SET FUEL dates the working observation. SET BURN preserves consumption up to that point.",
         "CANCEL discards typing. CONFIRM FUEL records the driver report separately."),
        ("10    /    Check the source and entry", "10-invalid", "10-measured",
         "Check capacity. Use one decimal place for litres and up to two for burn. Correct a rejected key with backspace.",
         "Measured zero locks quantity and reporting. Burn remains available. Recheck the screen after any interruption."),
        ("09    /    Reach and report age", "09-normal", "09-overdue",
         "Compare reach across PUSH, NORMAL and SAVE. Under one hour the clocks show minutes and seconds.",
         "Ask for a new reading at the amber reminder. The actual burn comparison awaits comparable data.")
    ]
    if revision == "005B":
        pages.append(("10    /    Available confirmation", "10-overdue", "10-normal",
                      "Amber requests an update or marks unconfirmed changes. Cyan shows an available working estimate.",
                      "Grey blocks confirmation even during a reminder. Check the reason and act on global alerts separately."))
    for title,first,second,line1,line2 in pages:
        data=io.BytesIO()
        c=canvas.Canvas(data,pagesize=(1060,745),invariant=True)
        c.setFillColor("#0D2E3A")
        c.setFont("Bold",27)
        c.drawString(35,687,"ENGINEER "+revision+"    /    "+title)
        for i,name in enumerate((first,second)):
            # The keypad covers the report. These figures and Screen 09 are identical in both editions.
            source = out.parent/"2026-12-28_Race_Engineer_005A" if name in (
                "10-fuel", "10-burn", "10-entry", "10-invalid", "09-normal", "09-overdue") else out
            c.drawImage(str(source/(name+".png")),35+i*502,287,488,343)
        c.setFont("Regular",16)
        for i,line in enumerate((line1,line2)):
            assert pdfmetrics.stringWidth(line,"Regular",16)<990
            c.drawString(35,223-i*39,line)
        c.setFont("Bold",14)
        c.drawString(35,55,"v0.4     /     SUPERSEDES EARLIER 09 AND 10 FIGURES     ·     OFFLINE PROJECTIONS     ·     NATIVE ACCEPTANCE OPEN")
        c.save()
        pdf.insert_pdf(fitz.open(stream=data.getvalue(),filetype="pdf"))
    pdf.save(product/f"Race_Engineer_Dashboard_Briefing_v0.4_{revision}.pdf",no_new_id=True,deflate=True)
    print(f"Generated {revision} briefing with {len(pdf)} pages")
