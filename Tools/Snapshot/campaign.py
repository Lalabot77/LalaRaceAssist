"""Split one supervised ReplayGuard run on its recording host. Keep the inputs private."""
import argparse
import csv
import json
import re
import tempfile
from datetime import datetime, timedelta, timezone
from pathlib import Path

UTC = timezone.utc
LIMIT = 8 * 1024 * 1024
ORDER = ("Start", "Replay", "Finish", "Stop", "Live")
MARKERS = {
    "Start": "[LalaPlugin:Debug] Property snapshot rolling automation START ",
    "Replay": "Replay mode : Replay",
    "Finish": "[LalaPlugin:Finish] finish_latch trigger=driver_checkered",
    "Stop": "[LalaPlugin:Debug] Property snapshot rolling automation STOP.",
    "Live": "Replay mode : Live",
    "Exit": "Final Exit",
}
FAULT = re.compile(r"Replay restarted|OutOfMemoryException|Property snapshot .*?"
                   r"(failed|ignored|reset|archived)|DataUpdate.*exception", re.I)


def timeline(log, plan):
    """Reconstruct the journal independently. Never span a missing or unexpected edge."""
    started = datetime.fromisoformat(plan["utc"])
    deadline = started + timedelta(seconds=plan["seconds"])
    events, races = [], []
    previous = started
    exited = False
    fault = None
    spans = []
    with log.open("rb") as stream:
        prefix = stream.read(plan["offset"])
        if (len(prefix) != plan["offset"] or prefix.count(b"] INFO - Starting SimHub v") != 1
                or prefix.count(b"] INFO - Initializing LaunchPlugin.LalaLaunch plugin") != 1
                or re.search(rb"Replay mode|Replay restarted|rolling automation|Final Exit", prefix)):
            raise ValueError("Require the original, fresh Live host log")
        for raw in stream:
            line = raw.decode("utf-8", errors="replace").rstrip("\r\n")
            message = line.partition("] INFO - ")[2]
            kind = next((k for k, marker in MARKERS.items() if
                         (message.startswith(marker) if k in ("Start", "Finish", "Exit") else message == marker)), None)
            if "Starting SimHub v" in line or "Initializing LaunchPlugin.LalaLaunch plugin" in line:
                raise ValueError("Host or plugin restarted")
            if FAULT.search(line):
                kind = "Fault"
            if not kind:
                if re.search("Replay mode|rolling automation|finish_latch|Final Exit", line, re.I):
                    kind = "Invalid"
                else:
                    continue
            stamp = line[1:24]
            when = datetime.strptime(stamp, "%Y-%m-%d %H:%M:%S,%f").astimezone(UTC)
            if when < previous or exited:
                raise ValueError("Reversed clock or event after exit")
            if kind == "Exit":
                exited = True
                if when == previous:
                    raise ValueError("Ambiguous exit")
                continue
            if when == previous or when >= deadline:
                fault = "ambiguous time or deadline"
                break
            previous = when
            if kind != ORDER[len(events) % len(ORDER)] or len(events) >= plan["maximum"] * len(ORDER):
                fault = f"unexpected {kind} at {stamp}"
                break
            if kind == "Start":
                races.append({})
                spans.append([stream.tell() - len(raw), None])
            if kind == "Live":
                if plan.get("termination") == "018E" and (
                        when - races[-1]["Finish"] >= timedelta(seconds=25)
                        or when - races[-1]["Stop"] >= timedelta(seconds=15)):
                    fault = f"Live timeout at {stamp}"
                    break
                spans[-1][1] = stream.tell()
            races[-1][kind] = when
            events.append(f"{len(races)}|{kind}|{stamp}")
        if spans and spans[-1][1] is None:
            spans[-1][1] = stream.tell()
    if races and "Replay" in races[-1] and "Stop" not in races[-1]:
        # An observed fault, wrap, early STOP/Live or exit bounds a partial race.
        # No end record means no defensible final sample.
        if fault or exited:
            races[-1]["Interrupted"] = min(when, deadline)
    if not exited or len(events) != plan["maximum"] * len(ORDER):
        fault = fault or "incomplete timeline"
    return races, events, spans, fault


def verify_workers(guard, plan, events):
    workers = set()
    for name in ("primary", "reserve"):
        worker, host, started, offset = (guard / f"{name}.ready").read_text().split()
        workers.add(worker)
        if (int(host), started, int(offset)) != (plan["hostId"], plan["started"], plan["offset"]):
            raise ValueError("Guard process identity or log offset mismatch")
        if (guard / f"{name}.events").read_text().splitlines() != events:
            raise ValueError("Guard journal mismatch")
        previous = datetime.fromisoformat(plan["utc"])
        with (guard / f"{name}.csv").open(encoding="utf-8-sig") as samples:
            for stamp, private, working in csv.reader(samples):
                now = datetime.fromisoformat(stamp)
                if not 0 < (now - previous).total_seconds() < 5 or min(int(private), int(working)) <= 0:
                    raise ValueError("Invalid or discontinuous guard samples")
                previous = now
        if events:
            last = datetime.strptime(events[-1].split("|")[-1], "%Y-%m-%d %H:%M:%S,%f").astimezone(UTC)
            if previous < last:
                raise ValueError("Monitoring ended early")
        if (guard / f"{name}.err").stat().st_size:
            raise ValueError("Worker stderr")
        if not (guard / f"{name}.result").read_text().strip().endswith(" campaign complete exit=True"):
            raise ValueError("Guard did not confirm completion and exit")
    if len(workers) != 2:
        raise ValueError("Require two distinct guards")


def read_capture(source):
    if source.stat().st_size > LIMIT:
        raise ValueError("Oversized Snapshot")
    csv.field_size_limit(LIMIT)
    with source.open(encoding="utf-8-sig", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        header = next(reader, [])
        if not header or header[0] != "SimHubProperty" or not 1 <= len(header)-1 <= 8192:
            raise ValueError("Invalid Snapshot header or timestamp count")
        stamps = [datetime.strptime(t, "%Y-%m-%d_%H-%M-%S-%f").replace(tzinfo=UTC) for t in header[1:]]
        if any(a >= b for a, b in zip(stamps, stamps[1:])):
            raise ValueError("Duplicate or reversed sample time")
        rows = list(reader)
        if not rows or any(len(row) != len(header) or not row[0] for row in rows):
            raise ValueError("Missing data or invalid row width")
    return stamps, [header, *rows]


def extract(guard, log, source, destination):
    plan = json.loads((guard / "plan.json").read_text())
    if "termination" in plan and plan["termination"] != "018E":
        raise ValueError("Unknown termination policy")
    if plan["maximum"] < 2 or not 10 <= plan["seconds"] <= 7200 or plan["offset"] < 0:
        raise ValueError("Invalid guard plan")
    races, events, spans, fault = timeline(log, plan)
    try:
        verify_workers(guard, plan, events)
    except (ValueError, OSError) as error:
        fault = fault or str(error)
    stamps, rows = read_capture(source)
    report = {"plan": plan, "races": [], "fault": fault}
    if destination.exists():
        raise FileExistsError(destination)
    with tempfile.TemporaryDirectory(dir=destination.parent) as scratch:
        out = Path(scratch) / "epochs"
        out.mkdir()
        for number, race in enumerate(races, 1):
            # Never include columns on or beyond a stop or interruption.
            selected = []
            end = race.get("Stop", race.get("Interrupted"))
            if end:
                selected = [i for i, t in enumerate(stamps, 1) if race["Replay"] <= t < end]
            status = "complete" if selected and "Live" in race else "interrupted"
            if status == "interrupted":
                report["fault"] = report["fault"] or "missing capture or boundary"
            entry = {key: value.isoformat() for key, value in race.items()}
            entry.update(race=number, status=status, samples=len(selected))
            report["races"].append(entry)
            stem = f"race-{number:02}-{status}"
            begin, boundary = spans[number-1]
            with log.open("rb") as stream:
                stream.seek(begin)
                (out / f"{stem}.log").write_bytes(stream.read(boundary - begin))
            if selected:
                with (out / f"{stem}.csv").open("x", encoding="utf-8", newline="") as stream:
                    writer = csv.writer(stream)
                    for row in rows:
                        writer.writerow([row[0]] + [row[i] for i in selected])
        (out / "manifest.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
        out.rename(destination)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ("guard", "log", "source", "destination"):
        parser.add_argument(arg, type=Path)
    result = extract(**vars(parser.parse_args()))
    print(json.dumps(result, indent=2))
    if result["fault"]:
        raise SystemExit("Campaign invalid. Retain for investigation only.")
