"""From repository root, redirect stdout outside the tree. No package code is run."""
import collections
import hashlib
import json
from pathlib import Path, PurePosixPath
import re
import subprocess
from urllib.parse import unquote
import xml.etree.ElementTree as ET
from zipfile import ZipFile


def emit(kind, **data):
    print(json.dumps(dict(kind=kind, **data), ensure_ascii=True))


def walk(obj, path="", screen="", item=""):
    if isinstance(obj, list):
        for index, value in enumerate(obj):
            yield from walk(value, f"{path}/{index}", screen, item)
    if isinstance(obj, dict):
        if "Items" in obj and "ScreenId" in obj:
            screen = obj.get("Name")
        if "$type" in obj and "Name" in obj:
            item = obj["Name"]
        yield path, screen, item, obj
        for key, value in obj.items():
            yield from walk(value, path + "/" + key, screen, item)


def refs(expr, js):
    if js:
        return re.findall(r"""\$prop\(\s*['"]([^'"]+)['"]\s*\)""", expr, re.I)
    return re.findall(r"\[([^\]]+)\]", expr)


def packages():
    manifest = json.loads(Path("LalaRaceAssist.VersionManifest.json").read_bytes())
    assets = {a["releaseAudit"]["package"]: a for a in manifest["assets"].values()}
    for file in sorted(Path("Dash Files").glob("*.simhubdash")):
        spec = assets.pop(file.as_posix(), None)
        package = file.stem
        with ZipFile(file) as archive:
            if archive.testzip():
                raise ValueError(file)
            for member in archive.namelist():
                name = PurePosixPath(member.replace("\\", "/"))
                raw = archive.read(member)
                if name.suffix.lower() != ".djson":
                    emit("asset", package=package, file=member, bytes=len(raw),
                         sha256=hashlib.sha256(raw).hexdigest())
                    continue
                doc = json.loads(raw.decode("utf-8-sig"))
                root = name.parent.name == name.stem
                meta = doc.get("Metadata") or {}
                version = meta.get("DashboardVersion")
                if root and spec:
                    if (name.name != spec["releaseAudit"]["rootFile"] or
                            name.name != spec["file"] or (version or "").lstrip("vV") != spec["latest"]):
                        raise ValueError((file, member, version))
                emit("document", package=package, file=member, root=root, version=version,
                     overlay=doc.get("IsOverlay"), title=meta.get("Title"),
                     size=[doc.get("BaseWidth"), doc.get("BaseHeight")],
                     count=meta.get("ScreenCount"), screens=len(doc["Screens"]))
                for path, screen, item, obj in walk(doc):
                    loc = dict(package=package, file=member, path=path, screen=screen, item=item)
                    if "ScreenId" in obj and "Items" in obj:
                        emit("screen", **loc, settings={k: v for k, v in obj.items() if k != "Items"})
                    if "/Items/" in path and "$type" in obj and "Name" in obj:
                        emit("item", **loc, model=obj["$type"].split(",")[0],
                             attributes={k: v for k, v in obj.items() if k in
                                         ("Left", "Top", "Width", "Height", "Visible", "FileName",
                                          "Behavior", "TriggerAction", "SimulatedKey", "IsEnabled", "TextColor")},
                             bindings=list(obj.get("Bindings") or {}))
                    if obj.get("TriggerAction"):
                        emit("action", **loc, action=obj["TriggerAction"])
                    if obj.get("Expression"):
                        expr = obj["Expression"]
                        js = obj.get("Interpreter") == 1
                        emit("expr", **loc, js=js, expr=expr, refs=refs(expr, js))
    if assets:
        raise ValueError(list(assets))


def contracts():
    source = Path("LalaLaunch.cs").read_text(encoding="utf-8-sig")
    inventory = Path("Docs/Internal/SimHubParameterInventory.md").read_text(encoding="utf-8-sig")
    for line, s in enumerate(source.splitlines(), 1):
        for kind, name in re.findall(r'^\s*(?:this\.)?(AttachCore|AttachVerbose|AddAction)\("([^"]+)"\s*,', s):
            emit("registration", mode=kind, name=name, line=line, mentioned=name in inventory)
        for name in re.findall(r'AttachCore\(\$"([^"]+{label}[^"]+)"', s):
            for slot in range(1, 6):
                emit("expanded", name=name.replace("{label}", f"{slot:02}"), line=line)
        for side, suffix in re.findall(r'AttachCore\((ahead|behind)Prefix \+ "([^"]+)"', s):
            for slot in range(1, 6):
                emit("expanded", name=f"Opp.{side.title()}{slot}{suffix}", line=line)
        if 7948 <= line <= 8007:
            for key, suffix in re.findall(r'AttachCore\((prefix|baseName) \+ "([^"]+)"\s*,', s):
                for family in ["H2HRace", "H2HTrack"]:
                    for side in ([""] if key == "prefix" else [".Ahead", ".Behind"]):
                        emit("expanded", name=family + side + suffix, line=line)
            for suffix in re.findall(r'segmentLabel \+ "([^"]+)"', s):
                for family in ["H2HRace", "H2HTrack"]:
                    for side in [".Ahead", ".Behind"]:
                        for i in range(1, 7):
                            emit("expanded", name=f"{family}{side}.S{i}{suffix}", line=line)
        if 8027 <= line <= 8065:
            for side in ["Player", "SessionBest", "ProfileBest"]:
                for suffix in re.findall(r'AttachCore\(prefix \+ "([^"]+)"\s*,', s):
                    if side == "Player" or suffix != ".ActiveSegment":
                        emit("expanded", name="LapRef." + side + suffix, line=line)
                for suffix in re.findall(r'segmentLabel \+ "([^"]+)"', s):
                    if line >= 8050 and side == "Player":
                        continue
                    prefix = "LapRef.Compare." if line >= 8050 else "LapRef."
                    for i in range(1, 7):
                        emit("expanded", name=f"{prefix}{side}.S{i}{suffix}", line=line)
    for line, s in enumerate(Path("EngineerContext.cs").read_text().splitlines(), 1):
        for name in re.findall(r'attach\("([^"]+)"\s*,', s):
            emit("expanded", name=name, line=line, file="EngineerContext.cs")
    actions = Path("EngineerOperations.cs").read_text().split("LocalActions =", 1)[1].split("}", 1)[0]
    for action in re.findall(r'"(\w+)"', actions):
        emit("expanded", name="RE." + action, mode="AddAction", line=8141)
    body = source.split("public void DataUpdate(", 1)[1].split("private void TriggerShiftAssistTestBeep", 1)[0]
    for key, count in collections.Counter(re.findall(r'"(DataCorePlugin\.[^"]+)"', body)).most_common():
        emit("tickLiteral", key=key, sites=count)


def documents():
    files = subprocess.check_output(["git", "ls-files", "-z"]).decode().strip("\0").split("\0")
    for file in files:
        p = Path(file)
        if p.suffix == ".json":
            json.loads(p.read_bytes())
            emit("json", file=file)
        if p.suffix in (".xaml", ".csproj", ".xml", ".resx"):
            tree = ET.parse(p)
            emit("xml", file=file)
            if p.suffix == ".csproj":
                for element in tree.iter():
                    name = element.get("Include")
                    if name:
                        emit("project", tag=element.tag.split("}")[-1], name=name,
                             exists=Path(name.replace("\\", "/")).exists())
        if p.suffix != ".md" or p.name == "Code_Snapshot.md":
            continue
        for n, line in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            for link in re.findall(r'\]\(([^)\s]+)\)', line):
                target = unquote(link.split("#")[0])
                if target and ":" not in target and not (p.parent / target).exists():
                    emit("linkCandidate", file=file, line=n, target=target)


def diagnostics():
    """Literal Info/Warn tag comparison and first-column documentation candidates."""
    logs = Path("Docs/Internal/SimHubLogMessages.md").read_text(encoding="utf-8-sig")
    inventory = Path("Docs/Internal/SimHubParameterInventory.md").read_text(encoding="utf-8-sig")
    source = Path("LalaLaunch.cs").read_text(encoding="utf-8-sig")
    for element in ET.parse("LaunchPlugin.csproj").iter():
        if not element.tag.endswith("}Compile"):
            continue
        file = Path(element.get("Include").replace("\\", "/"))
        try:
            lines = file.read_text(encoding="utf-8-sig")
        except UnicodeDecodeError:
            lines = file.read_text(encoding="cp1252")
            emit("encodingFallback", file=file.as_posix())
        for n, line in enumerate(lines.splitlines(), 1):
            for level, tag in re.findall(r'Logging\.Current\.(Info|Warn)\(\$?"(\[LalaPlugin[^]]*\])', line):
                emit("log", file=file.as_posix(), line=n, level=level, tag=tag, mentioned=tag in logs)
    for n, line in enumerate(inventory.splitlines(), 1):
        if line.startswith("|"):
            name = line.split("|")[1].strip().strip(chr(96))
            if re.fullmatch(r"[A-Za-z]\w*(?:\.\w+)+", name) and name not in source:
                emit("docCandidate", line=n, name=name)


if __name__ == "__main__":
    packages()
    contracts()
    documents()
    diagnostics()
