"""Offline comparison of qualified PER LAP snapshots and a private raw frame CSV.
Use a single driver session, consecutive lap crossings and one extract at a time.
Reports candidates at sampled clocks only. Never fills gaps or chooses duplicates.
"""
import argparse
import bisect
import csv
import struct
from pathlib import Path


def gauge(value):
    return struct.unpack("<f", struct.pack("<f", float(value)))[0]


def inspect(source, session, player, extract, skip):
    with extract.open(encoding="utf-8-sig", newline="") as f:
        data = {row[0]: row[1 + skip:] for row in csv.reader(f) if row}
    clocks = list(map(float, data["Car.Debug.SessionTimeSec"]))
    if not clocks or any(a >= b for a, b in zip(clocks, clocks[1:])):
        raise ValueError("Select consecutive crossings in one session")
    matches = [[] for _ in clocks]
    with source.open(encoding="utf-8-sig", newline="") as f:
        for row in csv.DictReader(f):
            if int(row["num"]) != session or int(row["player"]) != player:
                continue
            t = float(row["time"])
            i = bisect.bisect_left(clocks, t - 1e-7)
            if i < len(clocks) and abs(t - clocks[i]) <= 1e-7:
                matches[i].append((int(row["frame"]), gauge(row["fuel"])))
    counts = list(map(int, data["Fuel.Burn.Analysis.SessionSampleCount"]))
    burns = list(map(float, data["Fuel.Burn.Analysis.LastLap"]))
    print("crossing raw-frames count next-last-lap clock-delta result")
    for i, group in enumerate(matches):
        print(i + 1, [x[0] for x in group], counts[i], end=" ")
        if not i or i + 1 == len(matches) or counts[i + 1] != counts[i] + 1:
            print("- - no-pair")
        elif not group or not matches[i - 1]:
            print(burns[i + 1], "- unresolved")
        else:
            deltas = sorted({a - b for _, a in matches[i - 1] for _, b in group})
            compatible = any(abs(d - burns[i + 1]) < 1e-10 for d in deltas)
            print(burns[i + 1], deltas, ("match" if len(deltas) == 1 else "ambiguous")
                  if compatible else "different")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("session", type=int)
    parser.add_argument("player", type=int)
    parser.add_argument("extract", type=Path)
    parser.add_argument("skip", type=int)
    inspect(**vars(parser.parse_args()))
