"""Read-only structural audit for SimHub ZIP dashboards. Python 3 standard library."""
import argparse
import collections
import hashlib
import json
import re
from pathlib import Path, PurePosixPath
from zipfile import ZipFile


def nodes(items):
    for item in items:
        yield item
        yield from nodes(item.get("Childrens") or [])


def audit(path):
    with ZipFile(path) as package:
        entries = [f for f in package.namelist() if not f.endswith("/")]
        paths = {f.replace("\\", "/").casefold() for f in entries}
        failures = []
        if len(paths) != len(entries):
            failures.append("Duplicate archive path ignoring case")
        corrupt = package.testzip()
        if corrupt:
            failures.append("CRC failure " + corrupt)
        fonts = [f for f in entries if f.lower().endswith((".ttf", ".otf"))]
        unique = {hashlib.sha256(package.read(f)).digest() for f in fonts}
        print(f"{path.name} | {path.stat().st_size:,} bytes | {len(fonts)} fonts, {len(unique)} distinct binaries")
        documents = {f: json.loads(package.read(f).decode("utf-8-sig"))
                     for f in entries if f.lower().endswith(".djson")}
        root_ids = set()
        roots = 0
        for file, doc in documents.items():
            part = PurePosixPath(file.replace("\\", "/"))
            if part.stem.casefold() == part.parent.name.casefold():
                root_ids.update(s.get("ScreenId") for s in doc["Screens"])
        for file in entries:
            if not file.lower().endswith(".djson"):
                continue
            part = PurePosixPath(file.replace("\\", "/"))
            doc = documents[file]
            screens = doc["Screens"]
            ids = {s.get("ScreenId") for s in screens}
            if part.stem.casefold() == part.parent.name.casefold():
                roots += 1
            if not ids or len(ids) != len(screens) or not all(ids):
                failures.append(file + " missing or duplicate screen ID")
            counts = collections.Counter()
            repeated = collections.Counter()
            for screen in screens:
                where = file + " / " + screen["Name"]
                for role in ("Background", "Foreground"):
                    ref = screen.get(role + "LayerScreenId")
                    if ref and not any(s["ScreenId"] == ref and s.get("Is" + role + "Layer") for s in screens):
                        failures.append(where + " invalid " + role + " layer")
                for i in nodes(screen["Items"]):
                    counts["items"] += 1
                    name = i.get("Name", "")
                    kind = i["$type"].split(",")[0].split(".")[-1]
                    counts["generic"] += int(not name or bool(re.fullmatch(r"(Element|Text|Button|Rectangle|Group|Layer)\s*\d+", name, re.I)))
                    counts["containers"] += int(kind in ("GroupItem", "Layer"))
                    bindings = i.get("Bindings") or {}
                    if "Text" in bindings and not str(i.get("Text") or "").strip():
                        counts["blank bound text"] += 1
                    for binding in bindings.values():
                        expr = ((binding or {}).get("Formula") or {}).get("Expression")
                        if expr:
                            repeated[expr] += 1
                    if kind == "WidgetItem":
                        ref = (i.get("FileName") or "").replace("\\", "/")
                        if str(part.parent / ref).casefold() not in paths:
                            failures.append(where + " missing local widget " + ref)
                    action = i.get("Behavior") or {}
                    target = (action.get("Settings") or {}).get("ScreenId")
                    if "GotoScreenBehavior" in action.get("$type", "") and target not in ids | root_ids:
                        failures.append(where + " invalid destination on " + name)
            counts["formula sites"] = sum(repeated.values())
            counts["repeat sites"] = sum(repeated.values()) - len(repeated)
            print(" ", part.name, len(ids), "screens", dict(counts))
        if roots != 1:
            failures.append("Could not identify a folder-matched dashboard root")
        for failure in failures:
            print(" ERROR", failure)
        return failures


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("packages", nargs="+", type=Path)
    result = [audit(p) for p in parser.parse_args().packages]
    raise SystemExit(int(any(result)))
