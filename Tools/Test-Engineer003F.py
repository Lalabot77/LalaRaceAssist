"""Offline package fixture. Enumerate touch intersections in source coordinates.
Use node for the JavaScript assertions. No renderer or installed files are read.
"""
from pathlib import Path
import csv
import io
import json
import re
import subprocess
import sys
import zipfile

root = Path(__file__).resolve().parents[1]
main = "Lala-Race Engineer"
with zipfile.ZipFile(root / "Dash Files" / (main + ".simhubdash")) as archive:
    assert not archive.testzip()
    assert len(set(archive.namelist())) == len(archive.namelist())
    docs = {Path(k).stem: json.loads(archive.read(k)) for k in archive.namelist() if k.endswith(".djson")}
dashboard = docs[main]
hosts = {"Overview", "Detail navigation", "Automatic pit"}
scripts = {}
touches = []
targets = set()


def walk(items):
    for item in items:
        yield item
        yield from walk(item.get("Childrens", []))


def collect(items, path, x=0, y=0, scale=1):
    for t in items:
        left = x + scale * t.get("Left", 0)
        top = y + scale * t.get("Top", 0)
        route = path + "/" + t["Name"]
        if t["$type"].split(",")[0].endswith("ButtonItem"):
            right = left + scale * t["Width"]
            bottom = top + scale * t["Height"]
            x1, y1 = max(left, 68), max(top, 145)
            x2, y2 = min(right, 1133), min(bottom, 745)
            if x2 > x1 and y2 > y1:
                targets.add(t["Name"])
                touches.append([route, round((x1+x2)/2, 2), round((y1+y2)/2, 2), "pass", "shield"])
        collect(t.get("Childrens", []), route, left, top, scale)
        if t.get("FileName") and t["FileName"] != "EngineerAssist.djson":
            for nested in docs[Path(t["FileName"]).stem]["Screens"]:
                collect(nested["Items"], route+"/"+nested["Name"], left, top, scale*t.get("AutoSizeScale", 1))


for key, doc in docs.items():
    if key.startswith("EngineerObserver"):
        assert not re.search(r"GameData\.|GameRawData\.|\.LapRef\.|\.H2H|Car\.Player|Camera", json.dumps(doc))
        sector = [t["Name"] for t in walk(doc["Screens"][0]["Items"]) if ".Sector" in t["Name"]]
        assert sorted(sector) == [side+".Sector"+str(i) for side in ("Ahead", "Behind") for i in range(1, 7)]
    for v in doc.get("Variables", {}).get("DashboardVariables", []):
        if v["ValueExpression"].get("Interpreter") == 1:
            scripts[v["VariableName"]] = v["ValueExpression"]["Expression"]
    for page in doc["Screens"]:
        if key == main:
            group = [t for t in page["Items"] if t.get("FileName") == "EngineerAssist.djson"]
            assert len(group) == int(page["Name"] in hosts)
            if group:
                host = group[0]
                assert (host["Left"], host["Top"], host["Width"], host["Height"]) == (68,145,1065,600)
                assert host["Bindings"]["Visible"]["Formula"]["Expression"] == "isnull([variable.RERejoinActive],false)"
            collect(page["Items"], page["Name"])
        for t in walk(page["Items"]):
            for name, binding in t.get("Bindings", {}).items():
                formula = binding.get("Formula", {})
                if formula.get("Interpreter") == 1:
                    path = "/".join((key, page["Name"], t["Name"], name))
                    assert path not in scripts, path
                    scripts[path] = formula["Expression"]
assert {"Ahead.Tap","Behind.Tap","Leader.Tap","Team.Tap","Fuel.Tap","Pit.Tap","Traffic.Gallery.Tap"} <= targets
assert json.dumps(docs).count("changed(20000, [LalaLaunch.MsgCxPressed])") == 1
assert len([name for name in docs if name.startswith("EngineerObserver")]) == 3
if "--csv" in sys.argv:
    result = io.StringIO()
    out = csv.writer(result, lineterminator="\n")
    out.writerow(["Screen and control","X","Y","Inactive host","Active host"])
    out.writerows(touches)
    print(result.getvalue(), end="")
else:
    print("PASS", len(touches), "source intersections with one shared activation gate")
    subprocess.run(["node", str(Path(__file__).with_name("Engineer003F.cjs"))],
                   input=json.dumps(scripts), text=True, check=True)
