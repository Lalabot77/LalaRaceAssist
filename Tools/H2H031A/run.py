"""Disposable C# 7.3 characterization. Run from any directory with a .NET 8 SDK."""
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
METHODS = """
SafeReadInt SafeReadBool TryCoerceBool SafeReadIntProperty SafeReadStringProperty
IsDriversRowPaceCar GetNativePlayerClassDriverCount BuildRaceContextLeagueClassMatchDelegate
GetEffectivePositionInClassForPublishedContext ResolveRaceFinishLiveClassPosition ResolveRaceFinishLiveOverallPosition
GetH2HTrackPlayerColor ReadCarIdxInt TryGetCarIdentityFromSessionInfo TryGetCarIdentityFromDriversTable
GetInt GetString GetCarClassColorHex FormatCarClassColor FormatCsvDouble SnapshotValueToString ResolvePropertySnapshotGroup
BuildH2HRaceSelector BuildH2HTrackSelector MakeH2HIdentityKey AttachH2HTargetExports
NormalizeH2HClassColor NormalizeClassColorHex FormatCarClassColorHex
""".split()


def members(source):
    for name in METHODS:
        pattern = rf'^        private [\w. ]+ {name}\([^{{;]*?\)\n        {{\n[\s\S]*?^        }}$'
        matches = re.findall(pattern, source, re.M)
        if len(matches) != 1:
            raise ValueError(f"Review {name} source boundary")
        yield matches[0]


def catalogue():
    # Aggregate only. Rows can mix JSON integers, strings and null placeholders.
    data = json.loads((ROOT / "Resources/SimHub-property-catalog.json").read_text())
    prefix = "DataCorePlugin.GameRawData."
    props = {p["name"][len(prefix):]: p.get("value") for p in data["properties"]
             if p["name"].startswith(prefix)}
    rows = [k.rsplit(".", 1)[0] for k in props if re.fullmatch(
        r"SessionData.DriverInfo.Drivers\d\d\.CarIdx", k) and props[k] is not None]
    entrants = [r for r in rows if not any(int(props[r+"."+flag]) for flag in
                                           ("CarIsAI", "CarIsPaceCar", "IsSpectator"))]
    ids = props["Telemetry.CarIdxClass"]
    positions = props["Telemetry.CarIdxPosition"]
    ranks = props["Telemetry.CarIdxClassPosition"]
    indices = {int(props[r+".CarIdx"]) for r in entrants}
    assert len(entrants) == len(indices) == 26 and len(rows) == 27
    assert all(int(props[r+".CarClassID"]) == ids[int(props[r+".CarIdx"])] == 4113
               for r in entrants)
    assert all(positions[i] == ranks[i] > 0 for i in indices)
    assert props["Telemetry.PlayerCarClass"] == ids[props["Telemetry.PlayerCarIdx"]]
    assert not {"Telemetry.PlayerCarClassID", "SessionData.DriverInfo.DriverCarClassID"} & props.keys()
    assert props["SessionData.WeekendInfo.WeekendOptions.NumStarters"] == 32
    results = "SessionData.SessionInfo.Sessions03.ResultsPositions01."
    assert (props[results+"Position"], props[results+"ClassPosition"]) == ("1", "0")
    print(f"SimHub {data['simHubVersion']} catalogue: {len(indices)} non-AI competing rows agree, "
          f"{len(ids)} indexed slots, NumStarters 32, first result 1/0", flush=True)


def main():
    if not __debug__:
        raise RuntimeError("Catalogue checks require assertions")
    catalogue()
    with tempfile.TemporaryDirectory() as temp:
        path = Path(temp)
        for name in ("CarSASlot.cs", "CarSAEngine.cs", "CarSAStyleResolver.cs", "H2HEngine.cs", "Opponents.cs", "LalaLaunch.cs"):
            source = (ROOT / name).read_text(encoding="utf-8-sig")
            if name == "LalaLaunch.cs":
                source = (HERE / "Fixture.cs").read_text().replace(
                    "// PRODUCTION MEMBERS", "\n".join(members(source)))
            (path / name).write_text(source)
        (path / "Cases.cs").write_text((HERE / "Cases.cs").read_text())
        (path / "Probe.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType>
<LangVersion>7.3</LangVersion><RestoreSources>$(MSBuildProjectDirectory)</RestoreSources>
</PropertyGroup></Project>""")
        env = dict(os.environ, DOTNET_CLI_HOME=temp, DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1", NUGET_PACKAGES=str(path / "packages"))
        subprocess.run(["dotnet", "build", "-v:q", "--nologo"], cwd=path, env=env, check=True)
        subprocess.run(["dotnet", "bin/Debug/net8.0/Probe.dll"], cwd=path, env=env, check=True)


if __name__ == "__main__":
    main()
