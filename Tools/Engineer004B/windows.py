"""For a separately allocated Windows run. Keep synthetic evidence outside the checkout."""
import argparse
import importlib.util
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent


def main():
    if sys.platform != "win32" or not __debug__ or not sys.flags.utf8_mode:
        raise SystemExit("Requires Windows, python -X utf8 and assertions enabled")
    parser = argparse.ArgumentParser()
    parser.add_argument("msbuild", type=Path)
    parser.add_argument("newtonsoft", type=Path)
    parser.add_argument("scratch", type=Path)
    args = parser.parse_args()
    spec = importlib.util.spec_from_file_location("campaign", HERE / "test.py")
    campaign = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(campaign)
    out = Path(tempfile.mkdtemp(dir=args.scratch.resolve(strict=True), prefix="004B-"))
    print("Preserve", out, flush=True)
    os.environ.update(TMP=str(out), TEMP=str(out))
    campaign.project(out)
    shutil.copy2(args.newtonsoft, out / "Newtonsoft.Json.dll")
    (out / "Qualification.csproj").write_text(r"""<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
<PropertyGroup>
 <DefineConstants>ENGINEER_FIXTURE</DefineConstants><TargetFrameworkVersion>v4.8</TargetFrameworkVersion><LangVersion>7.3</LangVersion>
 <PlatformTarget>x86</PlatformTarget><OutputType>Exe</OutputType><Optimize>true</Optimize>
 <AssemblyName>Qualification</AssemblyName><StartupObject>EngineerRegression</StartupObject>
 <OutputPath>out\</OutputPath><TreatWarningsAsErrors>true</TreatWarningsAsErrors>
</PropertyGroup>
<ItemGroup>
 <Reference Include="System"/><Reference Include="System.Core"/>
 <Reference Include="System.Xml"/><Reference Include="System.Runtime.Serialization"/>
 <Reference Include="Newtonsoft.Json"><HintPath>Newtonsoft.Json.dll</HintPath></Reference>
 <Compile Include="*.cs"/>
</ItemGroup>
<Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets"/>
</Project>""")
    subprocess.run([args.msbuild.resolve(strict=True), "Qualification.csproj", "/t:Rebuild", "/nr:false",
                    "/p:UseSharedCompilation=false", "/p:Configuration=Release", "/p:Platform=AnyCPU",
                    "/v:minimal"], cwd=out, check=True, timeout=120)
    exe = out / "out/Qualification.exe"
    subprocess.run([exe], cwd=out, check=True, timeout=120)
    campaign.exercise(out, [exe], False)


if __name__ == "__main__":
    main()
