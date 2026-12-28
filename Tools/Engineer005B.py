"""Screen 10 only. Compare the four native report objects with the approved 005A package."""
from copy import deepcopy
from itertools import product
from io import BytesIO
import json
import subprocess
from zipfile import ZipFile

from Engineer005A import ARCHIVE, DOC, MAIN, ROOT, evaluate, example, walk

BASE = "ae95df974e7f16a38d009f1e7735fac3202b309e"
DASH = "Dash Files/Lala-Race Engineer.simhubdash"
GREY, AMBER, CYAN = "#FF92A9BC", "#FFFFC247", "#FF35D4E8"
LOCKED, CONFIRM = "REPORT LOCKED", "CONFIRM FUEL"
BURN = (False, GREY, "ENTER BURN FIRST", "TAP WORKING BURN")
FUEL = (False, GREY, "ENTER FUEL QUANTITY", "TAP FUEL QUANTITY TO ENTER LITRES")
MEASURED = (False, GREY, LOCKED, "MEASURED FUEL")
PROTECTED = (False, GREY, LOCKED, "EDIT LOCKED")
RECORDED = (False, GREY, LOCKED, "REPORT RECORDED")
DIRTY = (True, AMBER, CONFIRM, "UNCONFIRMED CHANGES")
DUE = (True, AMBER, CONFIRM, "FUEL UPDATE REQUIRED")
NORMAL = (True, CYAN, CONFIRM, "WORKING ESTIMATE")


def cases():
    working = example("10-working")
    clean = dict(working, FuelSource="EST", FuelDirty=False, Burn=3.2, Reserve=.64,
                 Reach=14, PitLap=333, PitDuration="23:20")
    return [
        ("10-start", example("10-start"), BURN),
        ("10-first", example("10-first"), FUEL),
        ("10-measured", example("10-measured"), MEASURED),
        ("10-working", working, DIRTY),
        ("10-overdue", dict(clean, Reminder=True, ReportDuration="20:00"), DUE),
        ("10-normal", clean, NORMAL),
        ("10-stale", dict(working, TabletCanConfirm=False, FuelEditorReady=False, PadReady=False, Reminder=True), PROTECTED),
        ("10-recorded", dict(clean, TabletCanConfirm=False, Confirmed=48, ReportDuration="00:00"), RECORDED),
    ]


def controls(doc):
    page, = [s for s in doc["Screens"] if s["Name"] == "Confirm"]
    return {i["Name"].split(".")[-1]: i for i in walk(page["Items"]) if i["Name"].startswith("Confirm.Report.")}


def read(items, state):
    def value(part, key):
        item = items[part]
        binding = item.get("Bindings", {}).get(key)
        if not binding:
            return item[key]
        assert binding["Mode"] == 2 and not binding["Formula"].get("Interpreter")
        return evaluate(binding["Formula"]["Expression"], state)
    return value("Tap", "IsEnabled"), value("Surface", "BackgroundColor"), value("Title", "Text"), value("Note", "Text")


def baseline():
    with ZipFile(BytesIO(subprocess.check_output(["git", "show", BASE + ":" + DASH], cwd=ROOT))) as parent:
        assert parent.namelist() == ARCHIVE.namelist() and not ARCHIVE.testzip()
        assert all(parent.read(k) == ARCHIVE.read(k) for k in parent.namelist() if k != MAIN)
        return json.loads(parent.read(MAIN))


def audit():
    previous = baseline()
    old, new = controls(previous), controls(DOC)
    for name, state, expected in cases()[:2]:
        before = read(old, state)
        assert before[:3] == (False, AMBER, CONFIRM), before
        print("005A reproduced", name, before)
    # Remove only the three permitted presentation bindings before deep comparison.
    copies = [deepcopy(d) for d in (previous, DOC)]
    for doc in copies:
        for part, key in (("Title", "Text"), ("Note", "Text"), ("Surface", "BackgroundColor")):
            item = controls(doc)[part]
            if key in item.get("Bindings", {}):
                del item["Bindings"][key]
                if not item["Bindings"]:
                    del item["Bindings"]
    assert copies[0] == copies[1], "Unexpected dashboard change outside the three report bindings"
    display = cases()
    tests = display + [
        ("measured positive", dict(example("10-measured"), Fuel=25, Reminder=True), MEASURED),
        ("recorded while overdue", dict(display[-1][1], Reminder=True), RECORDED),
        ("measured before burn", dict(example("10-measured"), Burn=None, FuelDirty=True, Reminder=True), MEASURED),
        ("dirty and overdue", dict(example("10-working"), Reminder=True), DIRTY),
        ("burn below minimum", dict(example("10-first"), Burn=.009), BURN),
        ("no properties", {}, PROTECTED),
        ("missing permission", dict(example("10-working"), TabletCanConfirm=None, Reminder=True), PROTECTED),
        ("missing values", dict(FuelEditorReady=True, TabletCanConfirm=False, Reminder=True), BURN),
        ("zero manual", dict(example("10-working"), Fuel=0), DIRTY),
        ("active entry", example("10-fuel"), PROTECTED),
        ("modal overrides permission", dict(example("10-working"), PadActive=True, Reminder=True), PROTECTED),
        ("protected edit", dict(example("10-working"), TabletCanConfirm=False), PROTECTED),
    ]
    for name, state, expected in tests:
        actual = read(new, state)
        assert actual == expected, (name, actual, expected)
        assert actual[0] == read(old, state)[0]
    for permission, modal, dirty, due in product((None, False, True), repeat=4):
        state = dict(example("10-working"), TabletCanConfirm=permission, PadActive=modal,
                     FuelDirty=dirty, Reminder=due)
        enabled, colour, title, note = read(new, state)
        assert enabled == read(old, state)[0] == (bool(permission) and not modal)
        if enabled:
            assert (enabled, colour, title, note) == (DIRTY if dirty else DUE if due else NORMAL)
        else:
            assert colour == GREY and title != CONFIRM and note not in (DIRTY[-1], DUE[-1])
    print(f"PASS 005B {len(tests)} states, 81 flag combinations, unchanged tap, all other definitions and assets")


def render(out, paint, chrome):
    from Engineer005A import briefing, render_screen
    # Read the native block's fonts, text and fill independently of the expected outcomes.
    # The condensed mobile sheet omits adjacent controls and the full-screen projection footer.
    labels = ("Both values unknown", "Burn set, fuel unknown", "Measured zero",
              "Unconfirmed changes", "Update overdue", "Working estimate",
              "Stale editor", "Report already recorded")
    items = controls(DOC)
    c, box, text, finish = paint(960, 1630)
    box(0, 0, 960, 1630, "#05141D", radius=0)
    text(36, 19, 888, 42, "ENGINEER 005B     /     SCREEN 10", 23, "#35D4E8", left=True)
    text(36, 60, 888, 65, "Fuel confirmation", 47, left=True)
    text(36, 130, 888, 38, "Offline projections   ·   Fictional inputs   ·   Native checks pending",
         24, "#ACC1CB", "Regular", True)
    for i, (name, state, _) in enumerate(cases()):
        render_screen(name, state, paint, chrome, "005B")
        enabled, colour, title, note = read(items, state)
        top = 196 + 176*i
        text(36, top, 680, 44, labels[i], 30, left=True)
        text(704, top, 220, 44, "ENABLED" if enabled else "DISABLED", 23, "#"+colour[-6:])
        surface = items["Surface"]
        border = surface["BorderStyle"]
        box(36, top+52, surface["Width"], surface["Height"], "#"+colour[-6:],
            "#"+border["BorderColor"][-6:], border["BorderLeft"], border["RadiusTopLeft"])
        for part, value in (("Title", title), ("Note", note)):
            item = items[part]
            text(36+item["Left"]-surface["Left"], top+52+item["Top"]-surface["Top"],
                 item["Width"], item["Height"], value, item["FontSize"], "#"+item["TextColor"][-6:])
    finish("10-comparison")
    briefing(out, "005B")
