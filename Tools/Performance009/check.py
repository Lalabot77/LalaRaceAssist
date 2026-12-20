"""D source sentinels + C independent models. Run normally, without -O."""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]


def source(name):
    return (ROOT / (name + ".cs")).read_text(encoding="utf-8-sig")


def sentinels():
    host = source("LalaLaunch")
    assert len(re.findall(r'_opponentsEngine\??\.Update\(', host)) == 2
    assert host.count("UpdateOpponentsAndPitExit(") == 3  # includes declaration
    cursor = host.index("public void DataUpdate(")
    for marker in ("_opponentsEngine?.Update(", "_carSaEngine?.Update(",
                   "TryCaptureRaceFinishClassSnapshot(", "_h2hEngine.Update(",
                   "_poll250ms.Restart()", "_msgV1Engine?.Tick(",
                   "_poll500ms.Restart()", "UpdateOpponentsAndPitExit(",
                   "if (pitRoadChanged)", "UpdateOpponentsAndPitExit("):
        cursor = host.index(marker, cursor) + len(marker)
    opp = source("Opponents")
    assert "i <= 64" in opp and "BuildSkippedPaceCarIdentityKey(pluginManager" in opp
    for start, end in ((1229, 1242), (1291, 1304)):
        block = "\n".join(opp.splitlines()[start-1:end])
        for key in ("CarNumber", "CarNumberRaw", "CarClassColor"):
            assert block.count('".' + key + '"') == 1
    def reads(start, end):
        lines = "\n".join(opp.splitlines()[start-1:end])
        return len(re.findall(r'Read\w+\(pluginManager,', lines))
    # No pace-car flags, all candidates retained, both raw fallbacks excluded.
    assert reads(1086, 1106) == 10
    normal = reads(912, 955) + reads(1229, 1242) + reads(1282, 1311) + reads(1170, 1175) - 2
    assert normal == 20
    assert [74 + normal*n for n in (1, 20, 60, 64)] == [94, 474, 1274, 1354]
    loop = source("RejoinAssistEngine").split("for (int idx = 0; idx < slotCount; idx++)")[1].split("double oppPct")[0]
    assert loop.count("GetPropertyValue(") == 2
    assert loop.index("idx == playerIdx") < loop.index("CarIdxTrackSurface") < loop.index("CarIdxOnPitRoad")
    keys = re.findall(r'\{ "([^"]+)", \(\) =>', source("Messaging/SignalProvider"))
    assert len(keys) == len(set(keys)) == 26
    assert "new SignalProvider(" in source("Messaging/MessageEngine").split("public void Tick(")[1]
    wide = host.split("private void WriteSnapshotRollingWide(")[1].split("private static string")[0]
    assert wide.index("history.Length >= RollingMaxBytes") < wide.index("MergeRollingRows(") < wide.index("File.Replace(")
    assert "File.ReadAllLines" not in wide and "File.WriteAllText" not in wide
    return len(keys)


def scan(cache, lap=None, est=None, surface=None, pit=None, player=0, me=.5, speed=20):
    # Model through the accepted slots and raw minima, before time-based guards.
    calls = [0, 0]
    held = {}

    def read(k):
        if k not in held or not cache:
            calls[k] += 1
            value = (surface, pit)[k]
            held[k] = value(calls[k]) if callable(value) else value
        return held[k] or []

    accepted = []
    n = len(lap or [])
    for i in range(n if est is None else min(n, len(est))):
        if i == player:
            continue
        s = read(0)
        if i < len(s) and s[i] < 0:
            continue
        p = read(1)
        if i < len(p) and p[i]:
            continue
        if not lap[i] > 0:
            continue
        gap = me - lap[i]
        if gap < 0:
            gap += 1
        if not 0 < gap <= .6:
            continue
        distance = gap * 5000
        fallback = distance / max(1, speed * .5) if speed > .5 else 99
        ttc = est[i] if est and est[i] > 0 else fallback
        accepted.append((i, distance, ttc))
    return (accepted, min((r[1] for r in accepted), default=None),
            min([99] + [r[2] for r in accepted])), calls


def controls():
    lap = [.5, .499, .48]
    cases = [
        ({}, [], 0), (dict(lap=[]), [], 0), (dict(lap=[.5]), [], 0),
        (dict(lap=lap, est=[]), [], 0), (dict(lap=lap, est=[0, 2]), [1], 2),
        (dict(lap=lap, surface=[0, -1], pit=[False]), [2], 3),
        (dict(lap=lap, pit=[False, True, True]), [], 4),
        (dict(lap=lap, surface=[0, -1, -1]), [], 2),
        (dict(lap=lap, est=[0, 3, 1]), [1, 2], 4),
        (dict(lap=lap, player=99, speed=0), [1, 2], 6),
        (dict(lap=[.01, .99, 0, .01, .3], me=.01), [1], 8),
        (dict(lap=lap, surface=[0]*3, pit=[False]*3), [1, 2], 4)]
    for args, ids, count in cases:
        old, calls = scan(False, **args)
        new, fewer = scan(True, **args)
        assert old == new and [r[0] for r in old[0]] == ids
        assert sum(calls) == count and fewer == [int(x > 0) for x in calls]
    assert scan(False, lap=lap, est=[0, 3, 1])[0][2] == 1
    # Replacement after first request breaks reference reuse.
    changing = dict(lap=lap, surface=lambda n: [0, 0, -1 if n > 1 else 0])
    assert scan(False, **changing)[0] != scan(True, **changing)[0]
    for n in (1, 20, 60, 64):
        args = dict(lap=[.49]*n, surface=[0]*n, pit=[False]*n)
        a, b = (scan(flag, **args) for flag in (False, True))
        assert a[0] == b[0] and a[1] == [n-1]*2 and b[1] == [int(n > 1)]*2
    # Compare identity inputs only, including missing value and raw fallback.
    def identity(pair, reuse):
        def resolve(row):
            number, raw, color = row
            blank = not (number or "").strip()
            return ((str(raw) if blank and raw is not None else number, color), 2 + blank)
        key, reads = resolve(pair[0])
        row, extra = (key, 0) if reuse else resolve(pair[1])
        return (key, row), reads + extra
    for row in (("01", 1, "red"), ("", 1, None), (None, None, None)):
        old, new = (identity([row, row], flag) for flag in (False, True))
        assert old[0] == new[0] and old[1] == 2 * new[1]
    swap = [("01", 1, "red"), ("02", 2, "blue")]
    assert identity(swap, False)[0] != identity(swap, True)[0]


def matrix(entries):
    # Integer tick grid, both clocks start at zero. No catch-up.
    for scene, n in (("idle", 0), ("practice", 1), ("qualifying", 20),
                     ("small", 8), ("large", 60), ("multiclass", 64),
                     ("pit-entry", 60), ("pit-exit", 60), ("reset", 20),
                     ("missing", 0), ("seek", 20), ("history", 60)):
        for hz in (20, 30, 60):
            ticks = 0 if scene == "idle" else hz * 10
            polls = [ticks // ((hz * ms + 999)//1000) for ms in (250, 500)]
            edge = int(scene.startswith("pit-"))  # final tick coincides with poll
            invocations = ticks + polls[1] + edge
            yield dict(scene=scene, hz=hz, rows=n, callbacks=hz*10, connected=ticks,
                       message_entries=entries*polls[0], opponent_calls=invocations,
                       duplicate_identity_ceiling=2*n*invocations,
                       filter_requests_per_full_scan=2*max(n-1, 0))


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Assertions required")
    controls()
    rows = list(matrix(sentinels()))
    assert len(rows) == 36 and rows[20]["opponent_calls"] == 621
    print(json.dumps(rows, indent=2))
