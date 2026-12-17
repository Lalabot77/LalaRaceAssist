"""Classify individual raw runs. Only an exact historical failure trace is KNOWN."""
import argparse
import hashlib
from pathlib import Path
import subprocess
import sys

from run import resolve

HERE = Path(__file__).resolve().parent
PROFILES = ("main", "countdown", "driver", "summary", "shadow")
TIMING = {
    "main": (119, 11, 7727, "c08b6ff7312483e0acf5e9ebd49652711000a99c08b28807a1ab686e05b51c0e"),
    "countdown": (0, 11, 5102, "4f3de8f664aefec6655ddbc2a8d5f7b0278be144bddee4500fd18631bc2194a7")
}
WRITER = ["FAIL separate trace per key", "FAIL green fuel, elapsed and plan",
          "FAIL finish lap present once", "FAIL late entry excluded",
          "FAIL no re-emission after duplicate start"]
DEBUG = ["PASS Timed race projection should include after-zero lap",
         "PASS Projected seconds should include extra drive time",
         "PASS Projection should fall back to sim laps when pace missing",
         "PASS Strategy projection should drive after-zero",
         "FAIL Zero strategy projection should return zero"]


def classify(mode, profile, code, lines):
    red = [x for x in lines if x.startswith("FAIL ")]
    known = False
    if mode == "timing":
        c, d, l, digest = TIMING.get(profile, (0, 0, 0, None))
        count = c + d + l
        known = bool(count)
        required = [f"countdown: 247 assertions, {c} failed", f"driver: 17 assertions, {d} failed",
                    "lifecycle variations: 480", f"lifecycle: 39641 assertions, {l} failed",
                    f"39905 assertions, {count} failed"]
        actual = hashlib.sha256("".join(x+"\n" for x in red).encode()).hexdigest()
        match = len(red) == count and (not digest or actual == digest) and all(
            lines.count(x) == 1 for x in required)
    elif mode == "debug-probe":
        known = True
        match = [x for x in lines if x.startswith(("PASS ", "FAIL "))] == DEBUG
    elif mode == "strict" and profile in PROFILES[:3]:
        known = True
        match = red == WRITER
    else:
        expected = {
            "engineer": "PASS 51 Engineer checks",
            "pure": "pure: 9 assertions, 0 failed",
            "shadow": "shadow: %d assertions, 0 failed" % (24321 if profile == "shadow" else 12171),
            "legacy": "Reproduced current Summary behaviour, including unresolved defects",
            "strict": "PASS exact v2 rows, elapsed, mass balance, nullable fields, plan and trace isolation",
            "live": "live: 47 assertions, 0 failed",
            "parity": "parent parity: 4620 assertions, 0 failed",
            "release": "release: 46696 assertions, 0 failed"
        }
        match = not red and lines[-1:] == [expected[mode]]
        if mode == "strict":
            match &= [x for x in lines if x.startswith("PASS ")] == [
                x.replace("FAIL ", "PASS ") for x in WRITER] + [expected[mode]]
    if known and code == 0 and not red:
        return "XPASS"
    if not match or code != int(known):
        return "FAIL"
    return "KNOWN" if known else "PASS"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--profile", choices=PROFILES, default="main")
    parser.add_argument("--revision", help="trusted local commit, default working tree")
    parser.add_argument("--parent", help="independent parent for shadow parity")
    a = parser.parse_args()
    if not __debug__:
        parser.error("disable Python optimisation")
    if bool(a.parent) != (a.profile == "shadow"):
        parser.error("--parent is required exclusively for the shadow profile")
    revision = resolve(a.revision) if a.revision else None
    parent = resolve(a.parent) if a.parent else None
    modes = ["timing", "engineer", "pure", "shadow", "strict", "debug-probe"]
    if a.profile in PROFILES[:3]:
        modes.append("legacy")
    if parent:
        modes += ["live", "release", "parity"]
    print("SOURCE-BASED EXECUTION", a.profile, revision or "working tree", parent or "", sep="\t")
    failed = False
    for mode in modes:
        flags = {"timing": [], "strict": ["--summary", "--strict"], "legacy": ["--summary"]}
        command = [sys.executable, "-B", str(HERE/"run.py"), *flags.get(mode, ["--"+mode])]
        if revision:
            command += ["--revision", revision]
        if mode == "parity":
            command += ["--parent", parent]
        r = subprocess.run(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                           text=True, encoding="utf-8", errors="replace")
        lines = r.stdout.splitlines()
        status = classify(mode, a.profile, r.returncode, lines)
        print(mode, status, "raw exit "+str(r.returncode), *lines[-1:], sep="\t", flush=True)
        if status in ("FAIL", "XPASS"):
            failed = True
            print(r.stdout, file=sys.stderr)
    return int(failed)


if __name__ == "__main__":
    sys.exit(main())
