"""Offline review of the native package. Requires Python 3 and Node. No host I/O."""
from collections import Counter
from hashlib import sha256
import io
import json
import re
from pathlib import Path
from zipfile import ZipFile
import subprocess

root = Path(__file__).parent
name = "Lala-Strategy Dash DEV"
with ZipFile(root / (name + ".simhubdash")) as package:
    assert package.testzip() is None
    assert all(path.startswith(name + "/") and ".." not in path for path in package.namelist())
    docs = [json.loads(package.read(p).decode("utf-8-sig")) for p in package.namelist() if p.endswith(".djson")]
    dash = next(d for d in docs if d["Metadata"].get("Title") == name)
    assert (dash["BaseWidth"], dash["BaseHeight"]) == (1060, 540)
    assert len([p for p in package.namelist() if p.endswith(".ttf")]) == 2
    assert package.read(name + "/NOTICE.txt") and package.read(name + "/LICENSE-2.0.txt")

screens = {s["ScreenId"]: s["Name"] for s in dash["Screens"]}
assert len(set(screens.values())) == len(screens) == len(dash["Screens"])
source = (root.parents[2] / "LalaLaunch.cs").read_text("utf-8-sig")
actions = set()


def traverse(nodes, w=1060, h=540):
    for item in nodes:
        kind = item["$type"].split(",")[0].split(".")[-1]
        if kind != "Layer":
            assert 0 <= item["Top"] <= h - item["Height"], item["Name"]
            assert 0 <= item["Left"] <= w - item["Width"], item["Name"]
        if kind == "ButtonItem":
            assert not item["SimulateKey"]
            action = item.get("TriggerAction")
            go = item.get("Behavior")
            assert bool(action) != bool(go)
            if go:
                assert go["Settings"]["ScreenId"] in screens
            if action:
                assert action.startswith("LalaLaunch.") and '"' + action[11:] + '"' in source, action
                actions.add(action)
        if "Text" in item.get("Bindings", {}):
            assert item["Text"] in ("--", "GRIDDING"), item["Name"]
        yield item
        yield from traverse(item.get("Childrens", []), item.get("Width", w), item.get("Height", h))


gates = {}
for screen in dash["Screens"]:
    mode = screen["Name"].split()[0]
    if mode not in ("Basic", "Advanced"):
        continue
    home = screen["Name"] == mode
    other = "Advanced" if mode == "Basic" else "Basic"
    assert screens[screen["BackgroundLayerScreenId"]] == ("Shared idle" if home else "Shared configuration")
    items = list(traverse(screen["Items"]))
    routes = {i["Name"]: screens[i["Behavior"]["Settings"]["ScreenId"]] for i in items if i.get("Behavior")}
    assert routes["View." + other + ".Tap"] == other + ("" if home else " menu")
    if not home:
        assert routes["Return.Tap"] == mode
        continue
    assert routes["Settings.Tap"] == mode + " menu"
    assert all(v == other or v.startswith(mode + " ") for v in routes.values())
    gates[mode] = {}
    for layer in screen["Items"][:-2]:
        key = layer["Name"]
        gates[mode][key] = layer["Bindings"]["Visible"]["Formula"]["Expression"]
        children = layer["Childrens"]
        view = list(traverse(children))
        if key not in ("Observer", "Unavailable"):
            assert sum("GroupItem," in i["$type"] for i in children) == (4 if mode == "Basic" else 9)
        if key in ("Observer", "Unavailable", "Finish", "SessionEnd") or mode == "Basic":
            assert not any(i.get("TriggerAction") for i in view)
        else:
            ops = [i["TriggerAction"].split(".")[-1] for i in view if i.get("TriggerAction")]
            assert ops.count("ModeCycle") == 2 and "CycleData" in ops and "SourceCycle" in ops
        if key in ("Solo", "QualOut", "PracticeGarage", "QualGarage"):
            assert "Car.Ahead" not in str(view) and "Car.Behind" not in str(view)
        if key in ("Open", "OpenOut"):
            assert "Car.Ahead01P" in str(view) and "Car.Behind01P" in str(view)
assert gates["Basic"] == gates["Advanced"]
assert "StrategyDash.AdvancedMode" not in str(dash) and "StrategyDash.Mode" not in str(dash)
assert all(i["IsOverlayLayer"] for i in dash["Screens"][-2:])
print(len(screens), "root screens,", len(gates["Basic"]), "paired layers,", len(actions), "home actions")
subprocess.run(["node", str(root / "verify.cjs")], input=json.dumps(docs).encode(), check=True)


# Pin the saved DEV and the action-free PREVIEW to the verified installation.
assert sha256((root / (name + ".simhubdash")).read_bytes()).hexdigest() == "2cdf2152a501f3983bda96526d0063325ce9c171e2572900084216ebd68579d1"
assert dash["Id"] == "217e7680-75d2-4f5a-b2c7-1e12dab0cdfd"
with ZipFile(root / (name + ".simhubdash")) as package:
    definition = package.read(f"{name}/{name}.djson")
    assert sha256(definition).hexdigest() == "9618bb38a0f01c8c0c408ed5fe8dddbe34415f2ba53e58202849e8834eff84c1"


def walk(nodes):
    for item in nodes:
        yield item
        yield from walk(item.get("Childrens", []))


def expression_languages(value):
    """Include nested component styles as well as top-level bindings and triggers."""
    if isinstance(value, dict):
        if value.get("Expression"):
            yield value.get("Interpreter", 0)
        for child in value.values():
            yield from expression_languages(child)
    elif isinstance(value, list):
        for child in value:
            yield from expression_languages(child)


assert Counter(expression_languages(docs)) == {0: 487, 1: 799}
preview = "Lala-Strategy Dash PREVIEW"
archive = root / (preview + ".simhubdash")
with ZipFile(archive) as package:
    assert package.testzip() is None
    main = preview + ".djson"
    assets = {main, main + ".metadata", main + ".ressources", "NOTICE.txt", "LICENSE-2.0.txt",
              "_SHFonts/Roboto-Regular.ttf", "_SHFonts/Roboto-Bold.ttf", "svg/Return.svg", "svg/Settings.svg"}
    assert sorted(package.namelist()) == sorted(preview + "/" + f for f in assets)
    for path in package.namelist():
        if path.endswith(".svg"):
            assert not re.search(rb"script|href=|onload|onclick", package.read(path), re.I)
        if path.endswith(".ressources"):
            with ZipFile(io.BytesIO(package.read(path))) as resources:
                assert not resources.namelist()
    definition = package.read(preview + "/" + main)
    demo = json.loads(definition.decode("utf-8-sig"))
    assert json.loads(package.read(preview + "/" + main + ".metadata")) == demo["Metadata"]

assert not list(expression_languages(demo))
assert demo["Id"] == "62ae84cc-aaee-51eb-ae25-59824ccada19"
assert demo["Metadata"]["Title"] == preview
assert demo["Metadata"]["DashboardVersion"] == dash["Metadata"]["DashboardVersion"] == "v0.2.2"
assert not any(demo.get(k) for k in ("Variables", "EnableOnDashboardMessaging", "IsOverlay", "Images"))
assert not re.search(rb"LalaLaunch\.|\$prop\(|[a-z]:\\|https?://", definition, re.I)
ids = [s["ScreenId"] for s in demo["Screens"]]
assert len(ids) == len(set(ids)) == 54
count = 0
for i, screen in enumerate(demo["Screens"]):
    assert not screen["IsOverlayLayer"]
    for key in ("OverlayTriggerExpression", "ScreenEnabledExpression"):
        assert not screen[key].get("Expression")
    expected = {"Review.Next": (i+1) % 54, "Review.Previous": (i-1) % 54}
    expected.update({"Review.Return": 0} if i == 1 else {"Review.Menu": 1})
    if i >= 2:
        expected["Review.Mode"] = i ^ 1
    nodes = list(walk(screen["Items"]))
    assert any(t.get("Text") == "PREVIEW" for t in nodes)
    for item in nodes:
        kind = item["$type"].split(",")[0].split(".")[-1]
        assert kind in {"Layer", "RectangleItem", "TextItem", "GroupItem", "SVGItem", "ButtonItem"}
        for key in ("Bindings", "TriggerAction", "TriggerSimHubInputName", "TriggerControlMapperRoleName",
                    "SimulateKey", "SimulatedKey"):
            assert not item.get(key), (screen["Name"], item["Name"], key)
        assert not any(item.get("SimulatedKeyV2", {}).values())
        if kind != "ButtonItem":
            assert not item.get("Behavior")
            continue
        behavior = item["Behavior"]
        assert behavior["$type"] == "SimHub.Plugins.OutputPlugins.GraphicalDash.Behaviors.Buttons.GotoScreenBehavior, SimHub.Plugins"
        assert behavior["Settings"]["ScreenId"] == ids[expected.pop(item["Name"])]
        count += 1
    assert not expected
assert count == 214
assert sha256(definition).hexdigest() == "893e021ece1a7a766c4e51a903b6b138302b180e69346ef47137744eb271d5c4"
assert sha256(archive.read_bytes()).hexdigest() == "2214c83b3724413a875ca45a012af94c1dbaa64f79bdfe273c77ad0c7774e8b9"
print("PREVIEW verified against native export, 54 screens, 214 local routes, zero operational actions")


prior = root.parent / "2026-12-24_Strategy_Dash_002C"


def ncalc(value):
    if isinstance(value, dict):
        if value.get("Expression") and not value.get("Interpreter"):
            yield value["Expression"]
        for child in value.values():
            yield from ncalc(child)
    if isinstance(value, list):
        for child in value:
            yield from ncalc(child)


def targets(screen):
    return Counter((item["Name"], item.get("TriggerAction"), json.dumps(item.get("Behavior"), sort_keys=True),
                    json.dumps(item.get("Bindings"), sort_keys=True))
                   for item in walk(screen["Items"]) if item["$type"].split(",")[0].endswith("ButtonItem")
                   and (item.get("TriggerAction") or item["Name"].startswith(("Settings", "View.", "Return."))))


def geometry(nodes, w=1060, h=540, top=0):
    for item in nodes:
        kind = item["$type"].split(",")[0].split(".")[-1]
        if kind == "Layer":
            geometry(item["Childrens"], w, h, top)
            continue
        x, y = item["Left"], item["Top"]
        width, height = item["Width"], item["Height"]
        assert 0 <= x <= w-width and 0 <= y <= h-height, (item["Name"], x, y, width, height, w, h)
        if kind == "ButtonItem":
            assert top+y >= 44 and height >= 44, (item["Name"], top+y, height)
        geometry(item.get("Childrens", []), width, height, top+y)


with ZipFile(prior / (name + ".simhubdash")) as old, ZipFile(root / (name + ".simhubdash")) as new:
    key = f"{name}/{name}.djson"
    before = json.loads(old.read(key).decode("utf-8-sig"))
    # SimHub 9.13.11 includes two explicit nulls in the exported sidecar.
    sidecar = json.loads(new.read(key + ".metadata").decode("utf-8-sig"))
    assert sidecar.pop("Category") is None
    assert sidecar["SettingsBuilder"].pop("Prefix") is None
    assert sidecar == dash["Metadata"]
    for path in old.namelist():
        if path not in (key, key + ".metadata") and not path.endswith(".png"):
            assert old.read(path) == new.read(path), path
    assert set(ncalc(dash)) <= set(ncalc(before))
    assert before["Screens"][-2:] == dash["Screens"][-2:]
    assert len(before["Screens"]) == len(dash["Screens"]) == 20
    for a, b in zip(before["Screens"], dash["Screens"]):
        assert a["ScreenId"] == b["ScreenId"] and a["Name"] == b["Name"]
        assert targets(a) == targets(b), b["Name"]
        if not b["IsOverlayLayer"]:
            geometry(b["Items"])
    for a, b in zip(before["Screens"][:2], dash["Screens"][:2]):
        for x, y in zip(a["Items"][:-2], b["Items"][:-2]):
            assert (x["Name"], x["Bindings"]) == (y["Name"], y["Bindings"])
            names = [t["Name"] for t in walk(y["Childrens"])]
            active = y["Name"] not in ("Finish", "SessionEnd", "Unavailable", "Observer")
            assert names.count("Session.Left") == names.count("Session.Limit") == int(active)
            if y["Name"] in ("Entry", "Lane", "Approach", "Service", "Departure", "Exit"):
                content = str(y)
                assert all(k not in content for k in ["BrakeNow", "EntryBrakeCue", "BRAKE", "LapLastLapTime"])
            if y["Name"] in ("QualOut", "OpenOut", "OutLap"):
                assert "SessionTrackRubberState" in str(y) and "LapCurrentLapTime" not in str(y)
            if y["Name"] in ("Solo", "Open", "QualGarage", "QualOut", "OpenOut"):
                assert "ClassBest.BestLapTimeSec" in str(y) and "Car.Player.PositionInClass" in str(y)
                assert "PlayerCarPosition" not in str(y) and "ClassBest.GapToPlayerSec" not in str(y)
with ZipFile(prior / (preview + ".simhubdash")) as old:
    previous = json.loads(old.read(f"{preview}/{preview}.djson"))
    assert ids == [s["ScreenId"] for s in previous["Screens"]]
for screen in demo["Screens"]:
    geometry(screen["Items"])
    assert all("undefined" not in str(i.get("Text")) for i in walk(screen["Items"]))
print("Unchanged selection, actions, mode routes, automatic overlays, widgets and NCalc vocabulary. Bounds passed.")
