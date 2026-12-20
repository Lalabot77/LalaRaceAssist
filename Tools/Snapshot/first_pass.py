"""Extract only first-pass columns from a private, single-run SimHub capture."""
import argparse
import csv
from datetime import datetime, timezone
from pathlib import Path


def first_pass(log, source, destination):
    # SimHub log uses local time. Run on the recording host without a clock change.
    def times(marker):
        with log.open(encoding="utf-8-sig", errors="replace") as lines:
            return [datetime.strptime(line[1:24], "%Y-%m-%d %H:%M:%S,%f").astimezone(timezone.utc)
                    for line in lines if marker in line]

    start, = times("] INFO - Replay mode : Replay")
    # Prefer an intentional return to Live. Reject multiple or ambiguous boundaries.
    boundary, = times("] INFO - Replay restarted") + times("] INFO - Replay mode : Live")
    end, = times("] INFO - Final Exit")
    if not start < boundary < end:
        raise ValueError("Require one guarded playback with a single Live or restart boundary and exit")
    if source.stat().st_size > 8 * 1024 * 1024:
        raise ValueError("Use a bounded capture")
    csv.field_size_limit(8 * 1024 * 1024)
    with source.open(encoding="utf-8-sig", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        header = next(reader)
        if header[0] != "SimHubProperty":
            raise ValueError("Expected a wide Property Snapshot CSV")
        stamps = [datetime.strptime(t, "%Y-%m-%d_%H-%M-%S-%f").replace(tzinfo=timezone.utc)
                  for t in header[1:]]
        selected = [i for i, t in enumerate(stamps, 1) if start <= t < boundary]
        if not selected:
            raise ValueError("No first-pass samples")
        with destination.open("x", encoding="utf-8", newline="") as output:
            writer = csv.writer(output)
            writer.writerow([header[0]] + [header[i] for i in selected])
            for row in reader:
                if len(row) != len(header):
                    raise ValueError("Bad row width. Discard partial extract.")
                writer.writerow([row[0]] + [row[i] for i in selected])
        print(f"{len(selected)} first-pass samples, {sum(t >= boundary for t in stamps)} at or after boundary")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("log", "source", "destination"):
        parser.add_argument(name, type=Path)
    first_pass(**vars(parser.parse_args()))
