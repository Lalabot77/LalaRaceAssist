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
code += 'double Push(double Pit_FuelOnExit,double pushFuel,double LiveLapsRemainingInRace_Stable){ double '+cut('Pit_PushDeltaAfterStop = (', ';')+';return Pit_PushDeltaAfterStop;}'
if not baseline:
    code += method('private double GetProjectionLapSeconds(')
    code += method('private static double ReadFuelNumber(')
    code += method('private static double FuelHalfStep(')
    code += method('private static bool HasMeasuredFuel(')
    code += cut('private const double FuelNoiseEps =', ';') + ';'
    code += method('private bool IsRefuelSelected(')
    code += method('private bool TryReadRawMfdSelectedFuelRequestLitres(')
    code += cut('private sealed class ConditionPace', 'private readonly List<double> _recentLapTimes')
    code += cut('private bool ResolveRuntimeRefuelBasis(', 'private void ResetRuntimeRefuelOutputsInvalid(')
    code += cut('private bool HasFuelAuthority()', 'private void AttachCore(')
    code += method('private static string ClassifyRefuelSourceToken(')
    code += method('private double ResolvePreRaceCurrentFuelLitres(')
    code += method('private void UpdateLiveMaxFuel(')
    code += method('private bool HasFreshLiveMaxFuelFallback(')
    code += cut('private struct RuntimeRefuelEvaluation','private static bool TryResolveDataGovernedProjectedLapsRemaining(')
    code += method('private static double ApplyEma(')
    code += method('private void ResetSmoothedOutputs(')
    code += method('private void UpdateSmoothedFuelOutputs(')
    code += cut('private bool? _stableBurnWet;', 'private double _stableFuelPerLapConfidence')
    code += '''void Calculate(double currentFuel, double request, double capacity, double laps, double contingency, bool lapReserve,
        bool enabled=true, bool missing=false){
        InvalidateGuidance("PENDING");
        PluginManager.Clear();
        if (!missing) PluginManager[EngineerContext.G+"Fuel"]=currentFuel;
        PluginManager[EngineerContext.G+"MaxFuel"]=capacity;
        PluginManager[EngineerContext.Y+"DriverInfo.DriverCarMaxFuelPct"]=1;
        PluginManager[EngineerContext.T+"dpFuelFill"]=enabled;
        PluginManager[EngineerContext.T+"PitSvFuel"]=request;
        UpdateLiveMaxFuel(PluginManager);
        _measuredFuelAvailable=HasFuelAuthority() && HasMeasuredFuel(PluginManager,currentFuel);
        bool _isRefuelSelected=IsRefuelSelected(PluginManager);
        double Pit_TankSpaceAvailable, Pit_WillAdd;

        double stableFuelPerLap=LiveFuelPerLap_Stable, stableLapsRemaining=laps, simLapsRemaining=laps, projectionLapSeconds=100,
            projectionSessionTimeRemain=0, LiveProjectedDriveTimeAfterZero=0, fallbackFuelPerLap=0;
        double Contingency_Laps=contingency, Contingency_Litres=contingency;
        string Contingency_Source="planner";
        var resolvedContingency=new {IsConfiguredInLaps=lapReserve};
        var data=new GameData();
        bool savedData=_pitFuelControlEngine.Data==PitFuelControlData.Plan;
        FuelBasis runtimeBasis, planBasis;
    ''' + cut('double requestedAddLitresForSmooth =', 'int strategyRequiredStops =') + '''
        double requestedAddLitres = pitWindowRequestedAdd;
    ''' + cut('FuelRate normalRate =','double fuelSaveRate =') + cut('bool inLaps = resolvedContingency.', '\n            }\n\n            // --- Pit window') + '''
        PublishFuelGuidance(currentFuel,maxTankCapacity,hasRawMfdSelectedFuelRequest,savedData,runtimeBasis,planBasis);
    }'''

with tempfile.TemporaryDirectory() as temp:
    p=Path(temp)
    (p/'Test.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><LangVersion>7.3</LangVersion><DefineConstants>'+('BASELINE' if baseline else 'CANDIDATE')+'</DefineConstants></PropertyGroup></Project>')
    (p/'FuelProjectionMath.cs').write_text(source('FuelProjectionMath.cs'))
    (p/'EngineerContext.cs').write_text(source('EngineerContext.cs'))
    if not baseline:
        (p/'FuelGuidance.cs').write_text(source('FuelGuidance.cs'))
    (p/'Test.cs').write_text((here/'Cases.cs.txt').read_text().replace('// METHODS',code))
    subprocess.run(['dotnet','run','-c','Release'],cwd=p,check=True)
