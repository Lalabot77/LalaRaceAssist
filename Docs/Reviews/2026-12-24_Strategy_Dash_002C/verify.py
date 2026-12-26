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


# The two definitions are pinned to the editable copies left on UKSIM.
assert dash["Id"] == "c322d0d4-c982-47b6-a798-d31eeee1b79e"
with ZipFile(root / (name + ".simhubdash")) as package:
    definition = package.read(f"{name}/{name}.djson")
    assert sha256(definition).hexdigest() == "84e2e41fa63c6a2952f9bf52db1db87271d3a054f321ab742e78b1bef349e29f"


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


assert Counter(expression_languages(docs)) == {0: 490, 1: 702}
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
assert demo["Metadata"]["DashboardVersion"] == dash["Metadata"]["DashboardVersion"] == "v0.2.1"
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
assert sha256(definition).hexdigest() == "1b4fd3f117799d31dec1e2b6015bc5a4a57a83f7b463dfc82f967948f7683a67"
assert sha256(archive.read_bytes()).hexdigest() == "2afd038c51c0a6252dfb7c951a55d6f8193fd71ccc2784d021bf7547ef949dd2"
print("PREVIEW verified against installed source, 54 screens, 214 local routes, zero operational actions")
