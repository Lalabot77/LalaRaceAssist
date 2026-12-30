"""For a separately allocated Windows run. Keep synthetic evidence outside the checkout."""
import argparse
import importlib.util
import os
import runpy
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent


def stop_child(child, executable, before_stop=None):
    """Validate the live creation handle, never reopen a process by numeric PID."""
    import ctypes as c
    kernel = c.WinDLL("kernel32", use_last_error=True)
    handle = c.c_void_p(int(child._handle))
    image, size = c.create_unicode_buffer(32768), c.c_ulong(32768)
    if child.poll() is not None:
        return False
    if (kernel.GetProcessId(handle) != child.pid or
            not kernel.QueryFullProcessImageNameW(handle, 0, image, c.byref(size)) or
            Path(image.value) != executable or Path(child.args[0]) != executable):
        if child.poll() is not None:
            return False
        raise RuntimeError("Unverified fixture child")
    if before_stop:
        before_stop()
    child.kill()
    return True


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
 <TargetFrameworkVersion>v4.8</TargetFrameworkVersion><LangVersion>7.3</LangVersion>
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
    # The main regression enters RecoveryCases without a phase. Exercise that
    # null dispatch before any explicit process mode.
    subprocess.run([exe], cwd=out, check=True, timeout=120)
    for group in ("save return receipt", "replace replacement-return", "failure failure-return",
                  "materiality", "admission", "queued", "working", "keypad-advice",
                  "reserve-save reserve-read reserve-expire reserve-reset", "reserve-advice"):
        phases = group.split()
        for phase in phases:
            subprocess.run([exe, out / ("control-" + phases[0]), phase], cwd=out, check=True, timeout=120)
    runpy.run_path(str(HERE.parent / "Test-EngineerCloud.py"))["check_bindings"](out)
    campaign.exercise(out, [exe], False, stop_child)


if __name__ == "__main__":
    main()
