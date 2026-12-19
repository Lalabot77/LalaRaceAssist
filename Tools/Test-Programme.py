"""Advisory Cloud checks. Run from the trusted worktree under test."""
import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys

# Only the six reviewed diagnostic lines, in order, including LF.
DASH_ERRORS = "2bf300eabddce0e943dc981cd58612c3488014b3ed36b3b2551a1d439783911f"


def classify(name, code, output):
    if "XPASS" in output:
        return "XPASS"
    lines = output.splitlines()
    if name == "dashboard-contracts":
        errors = "".join(line + "\n" for line in lines if line.startswith("ERROR "))
        if code == 0 and not errors:
            return "XPASS"
        summary = "Finding groups {'ERROR': 6, 'WARNING': 23, 'INFORMATION': 16, 'UNRESOLVED': 0}"
        if code == 1 and lines[-1:] == [summary] and hashlib.sha256(errors.encode()).hexdigest() == DASH_ERRORS:
            return "KNOWN"
        return "FAIL"
    if code or not output.strip():
        return "FAIL"
    if name == "driver":
        rows = [line.split("\t") for line in lines if "\t" in line][1:]
        if len(rows) != 27 or any(len(row) < 3 for row in rows):
            return "FAIL"
        for _, key, status, *_ in rows:
            if key.startswith("R942.") and status == "PASS":
                return "XPASS"
            if status != ("KNOWN" if key.startswith("R942.") else "PASS"):
                return "FAIL"
        if len({row[1] for row in rows}) != 27 or sum(row[2] == "KNOWN" for row in rows) != 6:
            return "FAIL"
    if name == "messaging":
        rows = [line.split("\t")[-1] for line in lines if line.startswith("SOURCE-BASED EXECUTION\t")]
        if rows.count("PASS") > 10 and len(rows) == 20:
            return "XPASS"
        if len(rows) != 20 or rows.count("KNOWN") != 10 or rows.count("PASS") != 10:
            return "FAIL"
    if name == "summary-971" and sum(line.startswith("PASS #971 ") for line in lines) != 1:
        return "FAIL"
    if name in {"summary-010", "summary-971"} and sum(line.startswith("KNOWN ") for line in lines) != 2:
        return "FAIL"
    return "KNOWN" if "KNOWN" in output else "PASS"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--profile", choices=["main", "countdown", "driver", "summary", "shadow"], default="main")
    parser.add_argument("--parent", help="trusted independent Summary commit for shadow parity")
    args = parser.parse_args()
    if bool(args.parent) != (args.profile == "shadow"):
        parser.error("supply --parent only and always for shadow")
    if not __debug__ or os.environ.get("PYTHONOPTIMIZE") or not Path("LaunchPlugin.csproj").is_file():
        parser.error("use the repository root and enable assertions")
    py = [sys.executable, "-B"]
    jobs = [
        ("classifier", py + ["Tools/CloudFinish/test_campaign.py"]),
        ("finish", py + ["Tools/CloudFinish/campaign.py", "--profile", args.profile]
         + (["--parent", args.parent] if args.parent else [])),
        ("allowance", py + ["Tools/CloudFinish/run.py", "--allowance"]),
        ("driver", py + ["Tools/Test-Driver.py"]),
        ("dashboard-tests", py + ["Tools/test_dashboard_contracts.py"]),
        ("dashboard-contracts", py + ["Tools/Audit-Dashboard.py", "--contracts"]),
        ("manifest", py + ["Docs/Internal/VersionManifestAudit.py"]),
        ("archive", ["pwsh", "-NoProfile", "-File", "Tools/Test-EngineerDashboard.ps1"]),
        ("persistence", py + ["Docs/Internal/Audits/Persistence_Startup_006/probe.py"]),
        ("performance", py + ["Tools/Performance009/check.py"]),
        ("comparator", py + ["Tools/Performance009/compare.py"]),
    ]
    if args.profile in ("summary", "shadow"):
        # Run this tool from the register checkout against the frozen candidate cwd.
        adapter = Path(__file__).resolve().parent / "Summary010" / "run.py"
        jobs.append(("summary-971", py + [str(adapter), "--candidate-root", str(Path.cwd())]))
    else:
        jobs.append(("summary-010", py + ["Tools/Summary010/run.py"]))
    for suite, file in [("engineer", "Test-EngineerCloud.py"), ("integrity", "Test-EngineerIntegrity.py"),
                        ("messaging", "Test-Messaging.py")]:
        path = Path("Tools") / file
        if path.is_file():
            jobs.append((suite, py + [str(path)]))
        else:
            print("ABSENT", suite, "fixture outside this checkout")
    if Path("Tools/Test-EngineerCloud.py").is_file():
        jobs.append(("proposals", py + ["Docs/Reviews/2026-12-17_Race_Engineer_Cloud/scenarios.py"]))
    status = 0
    for name, command in jobs:
        dep = "dotnet" if name in {"finish", "driver", "summary-010", "summary-971", "allowance", "engineer", "messaging"} else command[0]
        if not shutil.which(dep):
            print("UNAVAILABLE", name, dep)
            status = 2
            continue
        print("RUN", name, *command, flush=True)
        result = subprocess.run(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        print(result.stdout, end="")
        verdict = classify(name, result.returncode, result.stdout)
        print("\nRESULT", name, verdict, "raw exit", result.returncode, flush=True)
        if verdict in {"FAIL", "XPASS"}:
            status = max(1, status)
    return status


if __name__ == "__main__":
    sys.exit(main())
