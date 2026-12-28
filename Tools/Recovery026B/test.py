"""Offline production-source checks. Python 3, .NET 8 SDK. No host or candidate checkout."""
from pathlib import Path
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]


def source(name):
    return (ROOT / name).read_text(encoding="utf-8-sig")


def host():
    launch = source("LalaLaunch.cs")

    def segment(start, end):
        if launch.count(start) != 1:
            raise ValueError(start)
        pos = launch.index(start)
        return launch[pos:launch.index(end, pos)]

    init = segment("_recoveryAuthority.Start(pluginManager);", "PluginStorage.Initialize(")
    end = segment("_recoveryAuthority.End();", "Engineer.Flush();")
    fields = segment("private readonly EngineerContext _engineer", "public void DataUpdate(")
    callback = segment("var callback = _recoveryAuthority.Begin(", "if (_driverAuthority.Revoked ||")
    if launch.count("_recoveryAuthority.") != 5 or launch.count("ReadRecoveryFor(") != 1:
        raise ValueError("review producer or consumer wiring")
    if source("LaunchPlugin.csproj").count('<Compile Include="RecoveryAuthority.cs"') != 1:
        raise ValueError("project registration")
    for token in ("TryEnterCommit", "System.IO", "EngineerSession", "DriverAuthority", "LalaDevelopmentTools"):
        if token in source("RecoveryAuthority.cs"):
            raise ValueError(token)
    # Compile the exact callback prefix with host doubles. Preserve driver observation order.
    return """
using System;
namespace LaunchPlugin
{
    internal sealed class Host
    {
        internal readonly DriverAuthority _driverAuthority = new DriverAuthority();
        internal EngineerFrame Frame => _engineer.Current;
        internal Host Engineer => this;
        internal int Suspensions;
        internal void Suspend() { Suspensions++; }
        """ + fields + """
        internal void Init(Manager pluginManager) { """ + init + """ }
        internal void End() { """ + end + """ }
        internal void Update(Manager pluginManager, Data data)
        {
            """ + callback + """
        }
    }
}
"""


with tempfile.TemporaryDirectory(prefix="core026b-") as work:
    out = Path(work)
    (out / "Host.cs").write_text(host())
    for name in ("RecoveryAuthority.cs", "EngineerContext.cs", "DriverAuthority.cs", "PitObservation.cs", "RecoveryCommit.cs"):
        (out / name).write_bytes((ROOT / name).read_bytes())
    (out / "Cases.cs").write_bytes((HERE / "Cases.cs.txt").read_bytes())
    (out / "Replay.cs").write_bytes((HERE / "Replay.cs.txt").read_bytes())
    (out / "Tests.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>7.3</LangVersion>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
</Project>""")
    (out / "NuGet.Config").write_text("<configuration><packageSources><clear/></packageSources></configuration>")
    subprocess.run(["dotnet", "run", "-c", "Release"], cwd=out, check=True, timeout=120)
