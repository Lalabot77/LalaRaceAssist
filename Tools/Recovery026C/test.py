"""Build the working CORE sources against disposable copies of the accepted 004A evidence."""
from pathlib import Path
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
fixture = runpy.run_path(str(HERE.parent / "Recovery026/test.py"))
change = fixture["change"]


def instrument(out):
    session = out / "EngineerSession.cs"
    recovery = out / "EngineerRecovery.cs"
    # Route only the disposable writer through the qualification adapter. Keep the
    # ordered queue, snapshot construction, checkpoint rules and disk codec.
    change(session,
           ("file.Flush(true);", 'Probe.Hit("writing"); file.Flush(true);'),
           ("private string _pendingIdentity;", """private string _pendingIdentity;
        internal void VerifyFiles(string payload)
        {
            if (File.ReadAllText(_path + ".tmp") != payload ||
                (_identity == null ? File.Exists(_path) || File.Exists(_path + ".bak") : Identity() != _identity))
                throw new InvalidDataException("Unexpected writer input");
        }"""),
           ('if (File.Exists(_path)) File.Replace(tmp, _path, _path + ".bak");',
            'Probe.Hit("replace"); if (_identity != null) File.Replace(tmp, _path, _path + ".bak");'),
           ("var snapshot = Record.Snapshot();", """var snapshot = Record.Snapshot();
            var proposal = new Proposal(this, snapshot, retired);"""),
           ("""if (snapshot.Recovery == null) store.Save(snapshot.Encode());
                    else
                    {
                        snapshot.Recovery.Validate(snapshot);
                        store.Prepare(snapshot.Encode(), true);
                        if (retired == null) store.Commit(snapshot.Recovery);
                        else lock (Sync)
                        {
                            EngineerPlan.Require(_store == store && epoch.HasValue && QualifiedEpoch() == epoch,
                                "Authority changed while replacing the checkpoint.");
                            store.Commit(snapshot.Recovery, retired);
                        }
                    }""", "proposal.Write();"))
    change(recovery,
           ("internal EngineerFrame Frame;", """internal EngineerFrame Frame;
        internal RecoveryPreview Freeze() => (RecoveryPreview)MemberwiseClone();
        internal LaunchPlugin.RecoveryAuthority.Observation Origin;"""),
           ("Source = c, Frame = f,", "Source = c, Frame = f, Origin = Gate.ReadFor(f),"),
           ("snapshot.Recovery = c;", """snapshot.Recovery = c;
                var proposal = new Proposal(this, snapshot, null, p, acknowledged);"""),
           ("""c.Validate(snapshot);
                        store.Prepare(snapshot.Encode(), true);""", "proposal.Write();"),
           ("store.Commit(c);", """if (Gate.ReadFor(_lastObservation).Interval != p.Origin.Interval) return;"""),
           ("_fixedSchedule = !p.Undo;", "_fixedSchedule = false;"),
           ("_followingEpoch = p.Undo ? null : p.Epoch;", "_followingEpoch = null;"),
           ("FollowKey = p.Undo ? null : c.Key;", "FollowKey = null;"))
    for name in ("RecoveryAuthority.cs", "RecoveryCommit.cs", "EngineerContext.cs"):
        (out / name).write_bytes((ROOT / name).read_bytes())
    # Only the legacy freshness getter needs the same deterministic tick as the publisher.
    change(out / "EngineerContext.cs", ("Stopwatch.GetTimestamp() - Received", "Trials.Ticks - Received"))
    for name in HERE.glob("*.cs.txt"):
        (out / name.stem).write_bytes(name.read_bytes())
    change(out / "Regression.csproj", ("<OutputType>Exe", "<StartupObject>Trials</StartupObject><OutputType>Exe"))
    subprocess.run(["dotnet", "build", "-c", "Release", "--no-restore", "--nologo", "-v:q"],
                   cwd=out, check=True, timeout=120)
    subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll"], cwd=out, check=True, timeout=120)


if __name__ == "__main__":
    if not __debug__ or fixture["PIN"] != "7145d3e11ecff49ad847b064c2023405f91d0a43":
        raise SystemExit("Review fixture pin and enable Python assertions")
    assert (ROOT / "LaunchPlugin.csproj").read_text().count('<Compile Include="RecoveryCommit.cs"') == 1
    assert not any(b"TryEnterCommit(" in file.read_bytes()
                   for file in ROOT.glob("*.cs") if file.name != "RecoveryCommit.cs")
    code = (ROOT / "RecoveryCommit.cs").read_text()
    assert not any(word in code for word in ("System.IO", "EngineerStore", "EngineerSession", "DriverAuthority"))
    with tempfile.TemporaryDirectory(prefix="recovery026c-") as tmp:
        root = Path(tmp)
        out = root / "build"
        out.mkdir()
        fixture["baseline"](root, out)
        subprocess.run(["dotnet", "bin/Release/net8.0/Regression.dll", str(out / "seed"), "save"],
                       cwd=out, check=True, timeout=60)
        instrument(out)
