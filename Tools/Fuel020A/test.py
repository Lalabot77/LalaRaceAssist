"""Run extracted production methods with Roslyn, no SimHub or command host."""
from pathlib import Path
import subprocess, tempfile, sys
here = Path(__file__).resolve().parent
root = here.parents[1]
baseline = '--baseline' in sys.argv
ref = "a0c7a37041b4a420c2621bf3f466c76e8a8524d4"
def source(path):
    if baseline:
        return subprocess.check_output(['git','show',ref+':'+path],cwd=root).decode('utf-8-sig')
    return (root/path).read_text(encoding='utf-8-sig')
s = source("LalaLaunch.cs")
def cut(a,b):
    i=s.index(a)
    return s[i:s.index(b,i)]
def method(name):
    return cut(name,'\n        }')+'\n        }\n'
code = ''.join(method('private '+x+'(') for x in [
    'void UpdateStableFuelPerLap', 'double GetProfileAvgLapSeconds',
    '(double dry, double wet) GetProfileFuelBaselines',
    'bool TryGetProfilePushSaveBurnsForCurrentCondition',
    'static bool IsFinitePositive', 'static bool IsFiniteNonNegative',
    'bool TryNormalizeDriverCarMaxFuelPct','double ComputeLiveMaxFuelFromSimhub',
    'double ResolveRuntimeLiveMaxTankCapacity','static bool TryResolveDataGovernedProjectedLapsRemaining'])
code += cut('private static bool IsFuelStableSourceLive(', 'private PlannerLiveSessionMatchSnapshot BuildLiveSessionMatchSnapshot(')
code += 'double Push(double Pit_FuelOnExit,double pushFuel,double LiveLapsRemainingInRace_Stable){ double '+cut('Pit_PushDeltaAfterStop = (Pit_FuelOnExit', ';')+';return Pit_PushDeltaAfterStop;}'
with tempfile.TemporaryDirectory() as temp:
    p=Path(temp)
    (p/'Test.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><LangVersion>7.3</LangVersion><DefineConstants>'+('BASELINE' if baseline else 'CANDIDATE')+'</DefineConstants></PropertyGroup></Project>')
    (p/'FuelProjectionMath.cs').write_text(source('FuelProjectionMath.cs'))
    if not baseline:
        (p/'FuelGuidance.cs').write_text(source('FuelGuidance.cs'))
    (p/'Test.cs').write_text((here/'Cases.cs.txt').read_text().replace('// METHODS',code))
    subprocess.run(['dotnet','run','-c','Release'],cwd=p,check=True)
