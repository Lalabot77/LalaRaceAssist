"""Offline review of the native package. Requires Python 3 and Node. No host I/O."""
import json
from pathlib import Path
from zipfile import ZipFile
import subprocess

root = Path(__file__).parent
name = "Lala-Strategy-DEV-002C"
with ZipFile(root / (name + ".simhubdash")) as package:
    assert package.testzip() is None
    assert all(path.startswith(name + "/") and ".." not in path for path in package.namelist())
    docs = [json.loads(package.read(p).decode("utf-8-sig")) for p in package.namelist() if p.endswith(".djson")]
    dash = next(d for d in docs if d["Metadata"]["Title"] == name)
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
