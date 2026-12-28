"""Join synthetic EngineerSession publications to the packaged NCalc subset. Run via Test-EngineerCloud.py."""
from copy import deepcopy
import io
import json
from pathlib import Path
import runpy
import subprocess
import sys
from zipfile import ZipFile

from Engineer005A import MAIN, ROOT, evaluate, walk

base = "ddfb34b8085778fb13b5d5a76f7ee1894f0a4f1a"
review = ROOT / "Docs/Reviews/2026-12-28_Race_Engineer_006A"
pit = runpy.run_path(str(ROOT / "Tools/Test-Engineer006.py"))
auto = pit["auto"]
old = ZipFile(io.BytesIO(subprocess.check_output(["git", "show", base + ":" + pit["path"]], cwd=ROOT)))
original = json.loads(old.read(MAIN))


def check_delta():
    current = pit["archive"]
    assert current.testzip() is None and current.namelist() == old.namelist()
    assert [k for k in old.namelist() if current.read(k) != old.read(k)] == [MAIN]
    # Restore only the expected binding keys. Geometry, initial values, routes and all other data must match.
    restored = deepcopy(pit["doc"])
    changes = 0
    for page, prior in zip(restored["Screens"], original["Screens"]):
        for item, was in zip(walk(page["Items"]), walk(prior["Items"])):
            if item.get("Bindings") == was.get("Bindings"):
                continue
            name = item["Name"]
            if name in ("Uplift.Entry.Space.Value", "Uplift.Entry.Help1"):
                assert page["Name"] in ("Adjust", auto) and set(item["Bindings"]) == {"Text", "TextColor"}
            else:
                assert page["Name"] in ("Pit", "Adjust") and set(item["Bindings"]) == {"IsEnabled"}
                assert name in ("Traffic.Gallery.Tap", "Pit.GoTo.Overview.Tap", "Adjust.GoTo.Pit.Tap")
            item["Bindings"] = was["Bindings"]
            changes += 1
    assert changes == 8 and restored == original


def binding(item, key, state):
    if key not in item.get("Bindings", {}):
        return item[key]
    return evaluate(item["Bindings"][key]["Formula"]["Expression"], state)


def navigation(pages, state):
    overlay = pages[auto]
    trigger = evaluate(overlay["OverlayTriggerExpression"]["Expression"], state)
    summary = next(i for i in overlay["Items"] if i["Name"] == "Pit stop summary")
    visible = trigger and binding(summary, "Visible", state)
    enabled = []
    for page, back in (("Pit", "Overview"), ("Adjust", "Pit")):
        for group, destination in (("Return", back), ("Traffic", "Traffic")):
            layer = next(i for i in pages[page]["Items"] if i["Name"] == group)
            button, = [i for i in layer["Childrens"] if i.get("Behavior")]
            assert button["Behavior"]["Settings"]["ScreenId"] == pages[destination]["ScreenId"]
            enabled.append(binding(layer, "Visible", state) and binding(button, "Visible", state)
                           and binding(button, "IsEnabled", state))
    return trigger, visible, sum(enabled)


def check_sessions(states):
    before = json.loads((review / "Before.json").read_text())
    prior = {s["Name"]: s for s in original["Screens"]}
    old_space = next(i for i in walk(prior["Adjust"]["Items"]) if i["Name"] == "Uplift.Entry.Space.Value")
    assert before["entry"]["UpliftEntry"] == "18"
    assert binding(old_space, "Text", before["entry"]) == "12 L FITS   ·   8 L OVER"
    pages = pit["pages"]
    for name in ("disabled", "disabled+9", "disabled+10", "enabled", "closed"):
        visible = name == "enabled"
        blocked = name in ("disabled", "disabled+9")
        assert before[name]["PitSummary"] == (blocked or visible)
        assert navigation(prior, before[name]) == (visible, visible, 0 if visible or blocked else 4)
        assert states[name]["AutoPit"] == before[name]["AutoPit"] and not states[name]["PitPopup"]
        assert states[name]["PitSummary"] == visible
        assert navigation(pages, states[name]) == (visible, visible, 0 if visible else 4)
    for name in ("expired", "dismissed", "midVisit", "atExit", "reenabled", "alert"):
        assert not states[name]["PitSummary"] and navigation(pages, states[name]) == (False, False, 4), name
    # The setting can be visible to Dash Studio before the next Engineer callback.
    assert navigation(pages, dict(states["enabled"], AutoPit=False)) == (False, False, 4)
    assert navigation(pages, dict(states["disabled"], RERejoinActive=True)) == (False, False, 0)
    assert navigation(pages, states["over"]) == (False, False, 0)
    assert pit["checks"](auto, states["enabled"])[0] == {"CloseSummary"}
    assert navigation(pages, states["visit"]) == (True, False, 0)
    print("PASS 006A exit at 0/9/10 s, disabled and enabled controls, setting change, dismissal and masks")

    cyan, amber, grey = "#FF35D4E8", "#FFFFC247", "#FF929CA8"
    expected = {"over": ("12 L FITS   ·   6 L OVER", amber), "within": ("8 L FITS", cyan),
                "exact": ("12 L FITS", cyan), "zero": ("0 L FITS", cyan),
                "invalid": ("EXCEEDS REQUEST LIMIT", grey), "empty": ("ENTER WHOLE LITRES", grey),
                "unknown": ("FIT UNKNOWN", grey)}
    for name, (text, colour) in expected.items():
        for page in ("Adjust", auto):
            # Exercise the identical copies with the same inputs. Live in-lane evidence is tested below.
            state = dict(states[name], PitPopup=page == auto, VisitAdjust=page == auto)
            actions, items = pit["checks"](page, state)
            assert ("UpliftSet" in actions) == (name not in ("empty", "invalid"))
            assert items["Uplift.Entry.Intent.Value"]["Text"] == "20 L"
            assert items["Uplift.Entry.Value"]["Text"] == state["UpliftEntry"]
            assert items["Uplift.Entry.Space.Value"]["Text"] == ("—" if name == "unknown" else "12 L")
            assert items["Uplift.Entry.Limit.Value"]["Text"] == "60 L"
            hint = items["Uplift.Entry.Help1"]
            assert (hint["Text"], hint["TextColor"]) == (text, colour), (page, name, hint["Text"])
    visit = pit["checks"](auto, states["visit"])[1]
    assert visit["Uplift.Entry.Help1"]["Text"] == "FIT UNKNOWN"
    assert visit["Uplift.Entry.Space.Value"]["Text"] == "—"
    print("PASS 006A dashboard delta, 7 keypad states on both copies and actual in-lane withdrawal")


if __name__ == "__main__":
    check_delta()
    check_sessions(json.loads(Path(sys.argv[1]).read_text()))
