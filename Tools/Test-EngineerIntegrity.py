"""Read-only semantic review of the Package 2 delta against the accepted #956 archive."""
import io
import json
from pathlib import Path
import subprocess
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
DASH = "Lala-Race Engineer"
PACKAGE = f"Dash Files/{DASH}.simhubdash"
BASE = "5575937347bf88490e4b579d8d591f9fbec125e7"


def nodes(items):
    for item in items:
        yield item
        yield from nodes(item.get("Childrens") or [])


def changes(before, after, path=()):
    if type(before) != type(after):
        raise ValueError(path)
    if isinstance(before, dict):
        if before.keys() != after.keys():
            raise ValueError(path)
        for key in before:
            yield from changes(before[key], after[key], path + (key,))
    elif isinstance(before, list):
        if len(before) != len(after):
            raise ValueError(path)
        for i, value in enumerate(before):
            yield from changes(value, after[i], path + (i,))
    elif before != after:
        yield path, after


def expected():
    # Exact replacement values. No geometry, routes, linked layers or font edits.
    values = {}

    def text(screen, item, formula):
        values[screen, item, "Bindings.Text.Formula.Expression"] = formula.replace("[RE.", "[LalaLaunch.RE.")

    text("Our car", "Ourcar.Lane.Value", "if(isnull([RE.Lane],true),if(isnull([RE.Lane],false),'ON','--'),'OFF')")
    text("Our car", "Ourcar.Driver.Value", "isnull([RE.Overview.Driver],'--')")
    text("Our car", "Ourcar.Status.Value",
         "if(isnull([RE.RoleKnown],false) and isnull([RE.Team],'')<>'',isnull([RE.Status],'--'),'--')")
    for key in ("AirC", "TrackC"):
        text("Weather", f"Weather.{key}.Value", f"if(isnull([RE.{key}],-999)=-999,'--',format([RE.{key}],'0.0')+' C')")
    for side in ("Ahead", "Behind"):
        text(side, f"{side}.{side}.LastLapSec.Value", f"isnull([RE.{side}.LastLap],'--')")
        pace = f"[RE.{side}.PaceDeltaSec]"
        text(side, f"{side}.{side}.PaceDeltaSec.Value",
             f"if(isnull({pace},9999)=9999,'--',format({pace},'+0.000;-0.000;0.000')+' s/lap')")
    values["Confirm", "Traffic.Gallery.Tap", "TriggerAction"] = "LalaLaunch.RE.Cancel"
    values["Race Plan", "RacePlan.FULL.TANK.SCHEDULE.NO.FINISH.PREDICTION.Caption", "Text"] = (
        "LOCAL SCHEDULE    /    NO FINISH PREDICTION")
    for page, item in (("Racing", "RaceH2H"), ("Track", "H2HTrack"), ("Delta", "H2HDelta")):
        values[page, item, "FileName"] = "h2h" + page.lower().replace("racing", "race") + ".djson"
    for family in ("Race", "Track"):
        for side in ("Ahead", "Behind"):
            text("h2h" + family.lower() + ".djson/Screen", "Driver" + side,
                 f"if(isnull([LalaLaunch.H2H{family}.{side}.Valid],false),isnull([RE.H2H{family}.{side}.Name],'--'),'--')")
    # Preserve the native numeric/time formats on valid values. A valid car alone
    # cannot qualify any lap, rank or sector, including a zero delta.
    def positive(field):
        return f"isnull([{field}],0)>0"

    def sectors(group, prefix, sign):
        for n in range(1, 7):
            key = f"{prefix}.S{n}"
            delta = f"[{key}DeltaSec]"
            if sign:
                delta = f"-({delta})"
            text(page, f"{group}Sectors/ADS{n}", f"if(isnull([{key}State],0)=2,{delta},'--')")

    visible = "Bindings.Visible.Formula.Expression"
    for family in ("Race", "Track"):
        page = f"h2h{family.lower()}.djson/Screen"
        base = f"LalaLaunch.H2H{family}"
        player = positive(base + ".Player.LastLapSec")
        text(page, "PlayerLastLap", f"if({player},[DataCorePlugin.GameData.LastLapTime],'--')")
        for side in ("Player", "Ahead", "Behind"):
            rank = f"{base}.{side}.PositionInClass"
            text(page, side + "Pos", f"if({positive(rank)},[{rank}],'--')")
        for side in ("Ahead", "Behind"):
            ref = f"{base}.{side}"
            lap = ref + ".LastLapSec"
            text(page, side + "LastLap", f"if({positive(lap)},secondstotimespan([{lap}]),'--')")
            text(page, side + "DeltaMeLL",
                 f"if({positive(lap)} and {player},-([{ref}.LastLapDeltaToPlayerSec]),'--')")
            values[page, "NoCar" + side, visible] = (
                f"isnull([{ref}.CarNumber],'')='' or not isnull([{ref}.Valid],false) or "
                f"isnull([LalaLaunch.RE.H2H{family}.{side}.Name],'')=''")
            sectors(side, ref, True)

    page = "h2hdelta.djson/Delta"
    base = "LalaLaunch.LapRef"
    for side, subject in (("Player", "Player"), ("Ahead", "ProfileBest"), ("Behind", "SessionBest")):
        lap = f"{base}.{subject}.LapTimeSec"
        ok = f"isnull([{base}.{subject}.Valid],false) and {positive(lap)}"
        text(page, side + "LastLap", f"if({ok},secondstotimespan([{lap}]),'--')")
        if side == "Player":
            player = ok
        else:
            group = "AB" if side == "Ahead" else "SB"
            values[page, group + "DeltaMeLL", visible] = f"{player} and {ok}"
            sectors(group, f"{base}.Compare.{subject}", False)
    return values


def audit():
    data = subprocess.check_output(["git", "show", f"{BASE}:{PACKAGE}"], cwd=ROOT)
    wanted = expected()
    count = 0
    with ZipFile(io.BytesIO(data)) as old, ZipFile(ROOT / PACKAGE) as new:
        if new.testzip() or old.namelist() != new.namelist():
            raise ValueError("Archive membership or CRC")
        for member in new.namelist():
            before, after = old.read(member), new.read(member)
            if member not in (f"{DASH}/{DASH}.djson", f"{DASH}/H2HStratDash.djson",
                              f"{DASH}/h2hrace.djson", f"{DASH}/h2htrack.djson", f"{DASH}/h2hdelta.djson"):
                if before != after:
                    raise ValueError(member)
            if not member.endswith(".djson"):
                continue
            definition = json.loads(after)
            for screen in definition["Screens"]:
                for item in nodes(screen["Items"]):
                    widget = item.get("FileName")
                    if widget and f"{DASH}/{widget}" not in new.namelist():
                        raise ValueError(f"Unresolved resource {widget}")
                    if screen["Name"] == "Confirm" and item.get("Behavior"):
                        if item.get("TriggerAction") != "LalaLaunch.RE.Cancel":
                            raise ValueError("Uncancelled Confirm exit")
            for path, value in changes(json.loads(before), definition):
                if path[0] != "Screens":
                    raise ValueError(path)
                screen = node = definition["Screens"][path[1]]
                i = 2
                while path[i] in ("Items", "Childrens"):
                    parent, node = node, node[path[i]][path[i + 1]]
                    i += 2
                page = screen["Name"]
                if page == "Screen" or member.endswith("/h2hdelta.djson"):
                    page = member.split("/")[-1] + "/" + page
                name = node["Name"]
                if name.startswith("ADS") and parent["Name"].endswith("Sectors"):
                    name = parent["Name"] + "/" + name
                key = page, name, ".".join(path[i:])
                if key not in wanted or wanted.pop(key) != value:
                    raise ValueError((key, value))
                count += 1
                print(*key, "=>", value)
    if wanted:
        raise ValueError(list(wanted))
    print(f"PASS {count} reviewed leaves, all other JSON and resources preserved")


if __name__ == "__main__":
    audit()
