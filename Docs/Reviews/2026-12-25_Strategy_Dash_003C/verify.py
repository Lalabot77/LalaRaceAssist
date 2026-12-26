"""Run with Python 3 and Node from a trusted checkout. No simulator or command transport."""
from pathlib import Path
import json
from hashlib import sha256
import re
import io
import subprocess
from zipfile import ZipFile

root = Path(__file__).resolve().parent
previous = root.parent / "2026-12-24_Strategy_Dash_002D"
source = (root.parents[2] / "LalaLaunch.cs").read_text("utf-8-sig")
engineer = (root.parents[2] / "EngineerContext.cs").read_text("utf-8-sig")


package_hashes = {
    "DEV": "ddaaa76ec057417f3f4b81638921606dd8f991d5d6832c3cc49359bd6495dbc3",
    "PREVIEW": "64ffac6b56d7e3912d59a587ac022c70f5bfa4ecbdbd61ec184030e125fc7040",
}


def read(folder, variant):
    name = "Lala-Strategy Dash " + variant
    package = folder / (name + ".simhubdash")
    if folder == root:
        assert sha256(package.read_bytes()).hexdigest() == package_hashes[variant]
    with ZipFile(package) as z:
        assert z.testzip() is None
        assert len(z.namelist()) == len(set(k.lower() for k in z.namelist()))
        assert all(k.startswith(name + "/") and ".." not in k for k in z.namelist())
        data = {k: z.read(k) for k in z.namelist()}
    stem = name + "/" + name + ".djson"
    doc = json.loads(data.pop(stem).decode("utf-8-sig"))
    meta = json.loads(data.pop(stem + ".metadata").decode("utf-8-sig"))
    if folder == root:
        if meta.get("Category") is None and "Category" not in doc["Metadata"]:
            meta.pop("Category", None)
        if meta.get("SettingsBuilder", {}).get("Prefix") is None and "Prefix" not in doc["Metadata"].get("SettingsBuilder", {}):
            meta.get("SettingsBuilder", {}).pop("Prefix", None)
        assert meta == doc["Metadata"] and meta["DashboardVersion"] == "v0.3.1"
        assert meta["Title"] == name and (doc["BaseWidth"], doc["BaseHeight"]) == (1060, 540)
        assert meta["ScreenCount"] == len(doc["Screens"])
        for role in ["Idle", "InGame", "Pit"]:
            assert meta[role + "ScreensIndexs"] == [i for i, s in enumerate(doc["Screens"]) if s[role + "Screen"]]
    return doc, {k: v for k, v in data.items() if not k.endswith(".png")}


def walk(items):
    for a in items:
        yield a
        yield from walk(a.get("Childrens", []))


def edges(s):
    return {i["Name"]: i["Behavior"]["Settings"]["ScreenId"] for i in walk(s["Items"]) if i.get("Behavior")}


def geometry(items, width=1060, height=540):
    for a in items:
        if ".Layer," in a["$type"]:
            geometry(a["Childrens"], width, height)
        else:
            assert 0 <= a["Left"] <= width - a["Width"] and 0 <= a["Top"] <= height - a["Height"], a["Name"]
            geometry(a.get("Childrens", []), a["Width"], a["Height"])


def no_overlap(items):
    buttons = [a for a in items if ".ButtonItem," in a["$type"]]
    for j, a in enumerate(buttons):
        assert a["Top"] >= 44 and a["Height"] >= 50 and a["Width"] >= 100
        for b in buttons[:j]:
            assert any(a[k] >= b[k] + b[size] or b[k] >= a[k] + a[size]
                       for k, size in [("Left", "Width"), ("Top", "Height")]), (a["Name"], b["Name"])


dev, assets = read(root, "DEV")
old, old_assets = read(previous, "DEV")
widget = json.loads(assets.pop("Lala-Strategy Dash DEV/StrategyFuelTank.djson").decode("utf-8-sig"))
assert (widget["BaseWidth"], widget["BaseHeight"]) == (112, 484)
assert len(widget["Screens"]) == 1 and not widget.get("EnableOnDashboardMessaging")
gauge = widget["Screens"][0]["Items"]
geometry(gauge, 112, 484)
assert len(gauge) == 28 and len({a["Name"] for a in gauge}) == len(gauge)
raw_widget = json.dumps(widget)
assert not re.search(r"TriggerAction|\.ButtonItem,|\.WidgetItem,|setvariable|setprop|BurnDisplayToggle|\.Delta\.|TotalNeededToEnd", raw_widget, re.I)
gauge_keys = set(re.findall(r"\$prop\('LalaLaunch\.([^']+)'\)", raw_widget))
assert len(gauge_keys) == 25
for key in gauge_keys:
    assert 'AttachCore("' + key + '"' in source or 'attach("' + key + '"' in engineer, key

for a in walk(gauge):
    assert not any(a.get(key) for key in ("TriggerAction", "Behavior", "TriggerSimHubInputName",
                                          "TriggerControlMapperRoleName", "SimulateKey", "SimulatedKey"))
    assert a["$type"].split(",")[0].split(".")[-1] in ("RectangleItem", "TextItem")
assert assets == old_assets and dev["Id"] == "612702d8-d9f8-447d-823e-7e8d66007998"
screens = {s["Name"]: s for s in dev["Screens"]}
ids = {s["ScreenId"]: s["Name"] for s in dev["Screens"]}
assert len(screens) == len(ids) == 28
for s in old["Screens"]:
    if s["Name"] not in ("Basic fuel", "Advanced fuel", "Shared configuration"):
        assert s == screens[s["Name"]], s["Name"]
for s in screens.values():
    if s["Name"] in ("Basic", "Advanced"):
        continue
    if s["Name"].endswith((" fuel", " burn", "fuel settings", "burn settings")):
        assert s["Items"][-1] == screens[s["Name"].split()[0]]["Items"][-1]
for s in screens.values():
    assert all(k in ids for k in edges(s).values())
    if s.get("BackgroundLayerScreenId"):
        assert screens[ids[s["BackgroundLayerScreenId"]]]["IsBackgroundLayer"]
details = [s for n, s in screens.items() if "fuel" in n.lower() or "burn" in n.lower()]
actions = set()
properties = set()
for s in details:
    geometry(s["Items"])
    no_overlap(list(walk(s["Items"])))
    for a in walk(s["Items"]):
        if ".ButtonItem," in a["$type"]:
            assert not any(a.get(k) for k in ["SimulateKey", "TriggerControlMapperRoleName", "TriggerSimHubInputName"])
            if a.get("Behavior"):
                assert not a.get("TriggerAction") and not a.get("Bindings")
                assert ".GotoScreenBehavior," in a["Behavior"]["$type"]
            else:
                assert not a["Visible"] and not a["IsEnabled"]
                assert set(a["Bindings"]) == {"Visible", "IsEnabled"}
                assert a["Bindings"]["IsEnabled"] == a["Bindings"]["Visible"]
                act = a["TriggerAction"]
                assert act.startswith("LalaLaunch.") and 'AddAction("' + act[11:] + '"' in source, act
                actions.add(act)
        if "Text" in a.get("Bindings", {}):
            assert a["Text"] == "--"
    raw = json.dumps(s)
    assert not re.search(r"BurnDisplayToggle|DisplayAnalysis|DeltaAfterStop|VertTraffic|StrategyDash\.Mode|pit fuel\.djson", raw)
    properties.update(re.findall(r"\$prop\('LalaLaunch\.([^']+)'\)", raw))
for key in sorted(properties):
    assert 'AttachCore("' + key + '"' in source or 'attach("' + key + '"' in engineer, key
assert len(actions) == 16, actions
rail = [a for a in walk(screens["Shared Fuel detail"]["Items"]) if a.get("FileName") == "StrategyFuelTank.djson"]
assert len(rail) == 1 and [rail[0][k] for k in ("Left","Top","Width","Height")] == [941,47,112,484]
assert rail[0]["AutoSize"] and rail[0].get("AutoSizeScale", 1) == 1
assert not any(a.get("Name","").startswith("Reserve.") for a in walk(screens["Shared Fuel detail"]["Items"]))

for page in ("Basic", "Advanced"):
    for suffix, expected in [
        (" fuel", dict(zip(["Data", "SetPush", "SetNorm", "SetSave", "Control.0", "Control.1", "Control.2",
                            "FuelRemove1", "FuelAdd1", "FuelSetMax", "FuelSetZero"],
                           ["FuelControl.CycleData", "FuelControl.SetPush", "FuelControl.SetNorm",
                            "FuelControl.SetSave", "ToggleFuel", "FuelControl.ModeCycle", "FuelControl.SourceCycle",
                            "FuelRemove1", "FuelAdd1", "FuelSetMax", "FuelSetZero"]))),
        (" burn", {"Reset." + key: "BurnAnalysisReset" + key for key in
                   ("CurrentStint", "SessionAverage", "Averages", "MaxObserved", "MinObserved")})
    ]:
        active = [a for a in walk(screens[page + suffix]["Items"]) if a.get("TriggerAction")]
        assert len(active) == len(expected)
        for a in active:
            key = expected[a["Name"][:-4]]
            assert a["TriggerAction"] == "LalaLaunch." + ("Pit." if suffix == " fuel" else "") + key
            assert a["Left"] + a["Width"] <= (930 if suffix == " fuel" else 1060)

for mode in ("Basic", "Advanced"):
    fuel = mode + " fuel"
    burn = mode + " burn"
    assert screens[fuel]["ScreenId"] in edges(screens[mode]).values()
    for page, parent, shared in [(fuel, mode, "Shared Fuel detail"), (burn, fuel, "Shared Burn Analysis")]:
        shell = screens[page]
        assert ids[shell["BackgroundLayerScreenId"]] == shared
        assert ids[edges(shell)["Return.Tap"]] == parent
        setting = ids[edges(shell)["Settings.Tap"]]
        assert ids[edges(screens[setting])["Return.Tap"]] == page
        assert not any(".ButtonItem," in a["$type"] for a in walk(screens[shared]["Items"]))
    assert ids[edges(screens[fuel])["Analysis.Tap"]] == burn

demo, preview_assets = read(root, "PREVIEW")
prior, reference = read(previous, "PREVIEW")
assert demo["Id"] == prior["Id"] and preview_assets == reference and len(reference) == 7
for path, blob in preview_assets.items():
    if path.endswith(".ressources"):
        with ZipFile(io.BytesIO(blob)) as resources:
            assert not resources.namelist()
    if path.endswith(".svg"):
        assert not re.search(rb"script|href=|onload|onclick", blob, re.I)
assert not re.search(r'LalaLaunch\.|\$prop\(|"Expression":\s*"[^"]|https?://', json.dumps(demo))
assert not any(demo.get(k) for k in ["Variables", "Images", "EnableOnDashboardMessaging", "IsOverlay"])
preview = {s["ScreenId"]: s for s in demo["Screens"]}
assert len(preview) == len(demo["Screens"]) == 102
for i, s in enumerate(preview.values()):
    assert not s["IsOverlayLayer"]
    if i >= 54:
        geometry(s["Items"])
        no_overlap(s["Items"])
    for a in walk(s["Items"]):
        assert not any(a.get(k) for k in ("Bindings", "TriggerAction", "TriggerSimHubInputName",
                                          "TriggerControlMapperRoleName", "SimulateKey", "SimulatedKey"))
        if ".ButtonItem," in a["$type"]:
            assert ".GotoScreenBehavior," in a["Behavior"]["$type"]
            assert a["Behavior"]["Settings"]["ScreenId"] in preview
    if s["Name"].startswith("Detail "):
        assert edges(preview[edges(s)["Analysis.Tap"]])["Return.Tap"] == s["ScreenId"]
seen = set()
todo = [demo["Screens"][0]["ScreenId"]]
while todo:
    current = todo.pop()
    if current not in seen:
        seen.add(current)
        todo.extend(edges(preview[current]).values())
assert seen == set(preview)
assert sum(len(edges(s)) for s in preview.values()) == 406

print("DEV", len(screens), "screens,", len(properties), "detail keys,", len(actions), "registered actions. PREVIEW", len(seen), "reachable, navigation only.")
for script, payload in [(previous / "verify.cjs", [dev]), (root / "verify.cjs", [details, demo["Screens"][54:], gauge])]:
    subprocess.run(["node", str(script)], input=json.dumps(payload).encode(), check=True)
