"""Check one isolated 002D/E trace offline. Never assign a getter to a presented frame."""
import argparse
import collections
import datetime
import pathlib


def inspect(path, windows):
    events = collections.Counter()
    previous_tick = previous_seq = -1
    measured = matched = pending = leaking = 0
    groups = [collections.Counter() for _ in windows]
    fields = {"RE.Fuel", "RE.Overview.Box", "RE.Overview.FuelLine", "RE.Overview.FuelDetail"}
    calls = 0
    with path.open(encoding="utf-8-sig") as stream:
        for calls, line in enumerate(stream, 1):
            row = line.rstrip("\r\n").split("\t")
            if len(row) != 14 or int(row[0]) != calls:
                raise ValueError(f"Trace width or call discontinuity at row {calls}")
            stamp = datetime.datetime.fromisoformat(row[1].replace("Z", "+00:00"))
            if stamp.utcoffset() != datetime.timedelta(0):
                raise ValueError(f"Expected UTC at row {calls}")
            tick, seq = map(int, row[2:4])
            if tick < previous_tick or seq < previous_seq:
                raise ValueError(f"Clock or publication reversal at row {calls}")
            previous_tick, previous_seq = tick, seq
            key, value = row[12:]
            events[key] += 1
            if key == "RE.Fuel" and row[9]:
                measured += 1
                matched += row[9] == row[11] == value
            if key in fields and row[7] == "True":
                pending += 1
                leaking += value != "-"
            # Aggregate only allowlisted properties, never roster text.
            for (start, stop), group in zip(windows, groups):
                if start <= stamp < stop and key in fields | {"RE.PreviewFuel", "RE.PitPopup", "RE.ClassRankState"}:
                    group[(key, value)] += 1
    if not calls or calls >= 130000:
        raise ValueError("Empty trace or possible diagnostic cap")
    print("calls", calls, "publish", events["publish"], "withdraw", events["withdraw"])
    print("measured/balance/result exact", matched, "of", measured, "pending non-null", leaking, "of", pending)
    for (start, stop), group in zip(windows, groups):
        print(start.isoformat(), stop.isoformat(), sorted(group.items()))
    if leaking or matched != measured:
        raise SystemExit("Inspect mismatches before drawing conclusions")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("trace", type=pathlib.Path)
    parser.add_argument("--window", nargs=2, action="append", default=[], metavar=("START", "END"),
                        help="ISO-8601 UTC start inclusive and end exclusive, repeatable")
    args = parser.parse_args()
    ranges = []
    for pair in args.window:
        start, stop = (datetime.datetime.fromisoformat(s.replace("Z", "+00:00")) for s in pair)
        if any(t.utcoffset() != datetime.timedelta(0) for t in (start, stop)) or stop <= start:
            parser.error("Each interval must be ordered and UTC")
        ranges.append((start, stop))
    inspect(args.trace, ranges)
