"""Optional .NET SDK 8 parity experiment using untouched planner methods."""
from pathlib import Path
import subprocess
import tempfile
import os
from dataclasses import replace
from windows import Plan, schedules, losses
from oracle import brute

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]


def rows():
    source = (ROOT/'FuelCalcs.cs').read_text(encoding='utf-8-sig')
    def part(start,end):
        if source.count(start)!=1 or source.count(end)!=1:
            raise RuntimeError('review changed anchors '+start)
        return source[source.index(start):source.index(end)]
    code='\n'.join([
        part('    private struct Visit','    internal int FundedRaceLaps'),
        part('    private double ComputeRefuelSeconds(double fuelToAdd)', '        // --- REWIRED "What-If" Properties'),
        part('    private sealed class RaceReference','    // Presentation snapshots are local WPF bindings'),
        part('    private static bool SameInstant(', '    private void ApplyStrategyDriveTimeAfterZero'),
        part('    private static int DepartureLaps(', '    private static string DescribeStops(')])
    with tempfile.TemporaryDirectory() as tmp:
        root=Path(tmp)
        (root/'Probe.cs').write_text((HERE/'probe.txt').read_text().replace('// SOURCE',code),encoding='utf-8')
        (root/'PitServiceTimeModel.cs').write_bytes((ROOT/'PitServiceTimeModel.cs').read_bytes())
        (root/'NuGet.Config').write_text('<configuration><packageSources><clear/></packageSources></configuration>')
        (root/'Probe.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework>
<LangVersion>7.3</LangVersion></PropertyGroup>
<ItemGroup><Reference Include="Newtonsoft.Json" HintPath="$(MSBuildBinPath)/Newtonsoft.Json.dll"/></ItemGroup></Project>""")
        env=dict(os.environ,DOTNET_CLI_HOME=tmp,DOTNET_NOLOGO='1',DOTNET_CLI_TELEMETRY_OPTOUT='1')
        subprocess.run(['dotnet','build','--disable-build-servers','-c','Release'],cwd=root,env=env,check=True)
        return subprocess.check_output(['dotnet','bin/Release/net8.0/Probe.dll'],cwd=root,env=env,text=True).splitlines()


def check():
    tests=conditional=uncertain=rejected=0
    data=rows()
    for line in data:
        if line.startswith("ERROR"):
            _,rule,tank,g,r,pace,q,clock,end,error,n,k,f,j,later=line.split('|')
            assert error=="Error: Planned stop would follow the finish.",line
            n,k,f,j=map(int,(n,k,f,j))
            assert (int(tank),int(r),int(pace),int(end),int(clock))==(10,1,100,n*100,n*100)
            assert n==10-int(g) and k==5 and f==n+1 and j==n,line
            p=Plan(n,1,10,10,formation=int(g),reserve=1,extra=1,pace=100,
                   base=1,lane=2,tyres=7,square=int(q),rule=('Default','IMSA','NEC')[int(rule)],
                   nec=50,leader=tuple(range(100,n*100+1,100)),clock=int(clock),later=int(later))
            possible=schedules(p)
            assert possible==brute(p) and (k,) in possible,line
            assert possible[(k,)][0][0][2]==2 and (j,) not in possible
            rejected+=1
            continue
        fields=line.split('|')
        rule,tank,g,r,q,clock,n,f,start=map(int,fields[:9])
        times=tuple(map(int,fields[9].split(',')))
        service=[tuple(map(int,s.split(':'))) for s in fields[11].split(',') if s]
        path=tuple(item[0] for item in service)
        p=Plan(n,len(path),tank,start,formation=g,reserve=r,extra=f-n,pace=100,base=1,
               lane=2,tyres=7,square=q,rule=('Default','IMSA','NEC')[rule],nec=50,
               leader=times,clock=clock,later=int(fields[10]))
        got=schedules(p)
        assert got==brute(p),line
        if int(fields[13]):
            if fields[13]=='1':
                conditional+=1
            else:
                assert fields[13]=='2' and n==9 and times[-1]==int(fields[-1])
                uncertain+=1
                fixed=replace(p,extra=1)
                assert schedules(fixed)==brute(fixed) and path in brute(fixed),line
            # The extra-visit alternative is separate. Check the nominal ledger
            # without imposing same-count funding of that conditional finish.
            assert path not in got,line
            got=schedules(replace(p,leader=(),clock=0,later=0))
        assert path in got,line
        ledger,_,delay=got[path]
        assert [(k,a,t) for k,_,a,t in ledger]==service,line
        assert n*100+delay==int(fields[14]),line
        events=losses(p,ledger)
        assert fields[12]==(', '.join('L'+str(i) for i in events) or 'None'),line
        tests+=1
    assert (tests,conditional,uncertain,rejected)==(1140,39,6,12)
    print(tests,'nominal ledgers incl.',conditional,'conditional and',uncertain,'uncertain;',rejected,'separate timed rejections')


if __name__=='__main__':
    if not __debug__:
        raise RuntimeError('assertions required')
    check()
