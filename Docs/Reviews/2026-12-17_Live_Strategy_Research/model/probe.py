"""Run isolated source excerpts in a temporary .NET 8 console project."""
import csv
from pathlib import Path
import os
import subprocess
from tempfile import TemporaryDirectory

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
BASE = "82e5581e8e8d0bc0b721d8676001c3b5abed3e03"
if not __debug__:
    raise RuntimeError("enable assertions")


def source(filename):
    return subprocess.check_output(["git","show",BASE+":"+filename],
                                   cwd=ROOT).decode("utf-8-sig")


def main():
    lines = source("LalaLaunch.cs").splitlines(keepends=True)
    ranges = [(1132,1136),(1138,1141),(1146,1148),(1171,1178),(1180,1180),
              (1191,1191),(10354,10381),(22943,23054),(24495,24500),(25397,25878)]
    excerpt = "".join("".join(lines[start-1:end]) for start,end in ranges)
    with TemporaryDirectory(prefix="research013-") as work:
        path = Path(work)
        env = dict(os.environ, DOTNET_CLI_HOME=work, DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_SKIP_FIRST_TIME_EXPERIENCE="1")
        for stem in ("FuelProjectionMath", "StintFuelMath", "PitServiceTimeModel",
                     "SessionSummaryRuntime", "SessionSummaryLogger", "SessionSummaryModel",
                     "SessionFileManager", "SessionTraceLapRow", "SessionPlannerSnapshot"):
            (path/(stem+".cs")).write_text(source(stem+".cs"))
        (path/"Probe.cs").write_text((HERE/"Probe.cs.txt").read_text().replace("// SOURCE",excerpt))
        (path/"NuGet.Config").write_text(
            "<configuration><packageSources><clear /></packageSources></configuration>")
        (path/"Probe.csproj").write_text("""
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <LangVersion>7.3</LangVersion>
    <UseSharedCompilation>false</UseSharedCompilation>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Newtonsoft.Json" HintPath="$(MSBuildBinPath)/Newtonsoft.Json.dll" />
  </ItemGroup>
</Project>""")
        subprocess.run(["dotnet","build","-c","Release","--disable-build-servers"],
                       cwd=work,env=env,check=True)
        binary = path/"bin/Release/net8.0"
        subprocess.run(["dotnet",binary/"Probe.dll"],cwd=work,env=env,check=True)
        summary = binary/"Logs/LalaPluginData/LalaSessionSummaries"
        with (summary/"SessionSummary.csv").open() as f:
            header, *rows = csv.reader(f)
        assert len(header)==30 and all(len(row)==30 and row[0]=="v2" for row in rows)
        assert [row[11] for row in rows]==["1","0",""]
        assert [row[15] for row in rows]==["12","1","1"]
        assert all(row[27]=="" for row in rows)
        assert abs(float(rows[0][17])-44.2)<1e-6
        assert [float(rows[0][i]) for i in (19,20,21,22)]==[30,4,2,32]
        assert float(rows[0][18])==1244.2
        assert rows[0][16]=="1"
        traces = list((summary/"Traces").glob("*.csv"))
        assert len(traces)==1
        with traces[0].open() as f:
            logs = list(csv.reader(f))
        assert [row[0] for row in logs[1:]]==["11","1"]
        print("CSV baseline reproduced: 3 rows, first +44.2, 1 shared trace with laps 11 and 1")


if __name__ == "__main__":
    main()
