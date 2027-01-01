// Build separately from LaunchPlugin.sln. Run the resulting console program in a fresh process.
using LaunchPlugin;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

internal static class StrategyRegression
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static int passed;

    private static void Set(object obj, string name, object value)
    {
        var field = obj.GetType().GetField(name, Private);
        if (field == null) throw new MissingFieldException(name);
        field.SetValue(obj, value);
    }

    private static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
        ++passed;
    }

    [STAThread]
    private static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string host = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            string path = Path.Combine(host, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            bool timedOnly = args.Length > 1 && args[1] == "--timed-only";
            string root = RedirectStorage();
            if (!timedOnly) CheckBestLapOwnership();
            if (!timedOnly) Run(root);
            int original = passed;
            CheckCrossings();
            CheckTimedControls(timedOnly);
            CheckLapping();
            CheckTimedGrid();
            int timed = passed - original;
            if (timedOnly)
            {
                Console.WriteLine("PASS {0} timed checks", timed);
                return 0;
            }
            CheckStints();
            CheckLapFinishes();
            CheckLapGrid();
            Console.WriteLine("PASS {0} checks ({1} original, {2} stint, {3} timed)", passed, original, passed - original - timed, timed);
            CheckMinimumStops();
            CheckSimulator();
            CheckPaceRetention();
            CheckProjectionParsing();
            CheckWetSources();
            CheckFuelEditor();
            CheckStintPresentation();
            CheckRaceDistance();
            CheckPitTiming();
            CheckObservedSession();
            if (args.Length == 3 && args[1] == "--timing") CheckTiming(args[2]);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    // Exercise the compiled production selector, catalogue, LIVE binding, calculations and
    // JSON writer against redirected storage. No SimHub instance or game command transport.
    private static void CheckBestLapOwnership()
    {
        var t = new TrackStats { BestLapMsDry = 90000, BestLapMsWet = 96000 };
        int?[] Splits(int ms) => new int?[] { ms, ms, ms, ms, ms, ms };
        t.SetBestLapSectorsForCondition(true, Splits(16000));
        t.SetBestLapSectorsForCondition(false, Splits(15000));
        t.BestLapMsDry = 90000;
        Check(t.HasDryBestLapSectorData, "equal score preserves verified set");
        t.BestLapMsDry = 88000;
        t.SetBestLapSectorsForCondition(false, null);
        Check(!t.HasDryBestLapSectorData && t.BestLapSector1DryMs == null && t.HasWetBestLapSectorData,
              "new score cannot inherit old sectors");
        t.SetBestLapSectorsForCondition(false, new int?[] { 14000 });
        Check(t.BestLapSector1DryMs == null, "no partial replacement");
        t.SetBestLapSectorsForCondition(false, Splits(15000));
        Check(!t.HasDryBestLapSectorData, "mismatched total");
        t.BestLapMsDry = 84000;
        t.SetBestLapSectorsForCondition(false, Splits(14000));
        Check(t.HasDryBestLapSectorData && t.BestLapSector6DryMs == 14000, "complete replacement");
        t.BestLapMsWet = 93000;
        Check(!t.HasWetBestLapSectorData && t.HasDryBestLapSectorData, "condition isolation");
    }

    private static void CheckPitTiming()
    {
        var cycle = new PitCycleLite(null);
        cycle.Update(false, 1, 0, 80, false, 60);
        cycle.Update(true, 1, 0, 80, false, 60);
        cycle.Update(true, 2, 0, 80, false, 60);
        Check(cycle.InLapSec==0, "wait for pit lap");
        cycle.Update(false, 2, 90, 80, false, 60);
        Check(cycle.InLapSec==90 && cycle.OutLapSec==0, "delayed pit lap with next exit");
        cycle.Update(false, 3, 90, 80, false, 60);
        Check(cycle.OutLapSec==90, "identical out lap");
        cycle.ResetCycle();
        cycle.Update(false, 4, 0, 80, false, 60);
        cycle.Update(true, 4, 0, 80, false, 60);
        cycle.Update(true, 5, 0, 80, false, 60);
        cycle.Update(true, 6, 88, 80, false, 60);
        Check(cycle.InLapSec==0, "missing result cannot inherit entry");
    }

    private static void CheckRaceDistance()
    {
        int before = passed;
        var math = typeof(LalaLaunch).Assembly.GetType("LaunchPlugin.FuelProjectionMath", true);
        var resolve = math.GetMethod("ResolveRaceDistance", BindingFlags.Static | BindingFlags.NonPublic);
        void Verify(string name, int? count, bool clock, double native = 19, double seconds = 86000,
            bool race = true, int state = 4, bool done = false, bool byLap = true, long laps = 26,
            bool timed = true, double duration = 86400, double normal = 0, bool expired = false,
            double pace = 50, double extra = 20)
        {
            var result = resolve.Invoke(null, new object[] { race, state, done, byLap, laps, timed,
                duration, native, normal, seconds, expired });
            var type = result.GetType();
            var remaining = (int?)type.GetField("Laps", Private).GetValue(result);
            var useClock = (bool)type.GetMethod("UsesClock", Private).Invoke(result, new object[] { pace, extra });
            Check(remaining == count && useClock == clock, name);
        }
        Verify("grid count", 26, false, -1, -1, state:1);
        Verify("formation", 26, false, 0, 10, state:3);
        Verify("green sentinel", 26, false, 26, -1);
        for (int i=26; i>=0; --i) Verify("leader laps " + i, i, false, i);
        Verify("lap only", 19, false, timed:false);
        Verify("finish pending for lapped driver", 1, false, 1, state:5);
        Verify("driver flag", 0, false, done:true);
        Verify("finish", 0, false, state:6);
        Verify("normalized positive fallback", 17, false, double.NaN, normal:17);
        Verify("missing both", null, false, double.NaN);
        Verify("count conflict", null, false, 27, normal:19);
        Verify("unlimited", null, false, 32767, laps:32767);
        Verify("no lap declaration", null, false, laps:0);
        Verify("nonrace", null, false, race:false);
        Verify("disconnect", null, false, state:0);
        Verify("time only", null, true, 32767, 500, byLap:false);
        Verify("unknown", null, false, byLap:false, timed:false);
        Verify("no clock", null, false, seconds:-1, byLap:false);
        Verify("initial zero", null, false, seconds:0, byLap:false);
        Verify("real zero", null, true, seconds:0, byLap:false, expired:true);
        Verify("dual time binds", 19, true, seconds:500, duration:600);
        Verify("dual lap binds", 19, false, seconds:940, duration:1000);
        Verify("no pace", 19, false, seconds:500, pace:0);
        Verify("dual timer expiry", 1, true, 1, 0, expired:true);
        Verify("lap zero wins", 0, false, 0, 0, expired:true);
        double? RaceClock(int state, bool expired, bool byLap, double left, bool finished = false)
        {
            var horizon = resolve.Invoke(null, new object[] {true, state, finished, byLap, 12L,
                true, 900d, 2d, 0d, left, expired});
            return (double?)horizon.GetType().GetField("Clock", Private).GetValue(horizon);
        }
        Check(RaceClock(4, false, false, 70) == 70, "real running clock");
        Check(RaceClock(5, true, false, 70) == 0, "post-flag countdown cannot extend timed race");
        Check(RaceClock(5, true, true, 70) == 0, "expired dual limit rejects post-flag clock");
        Check(RaceClock(5, false, false, 70) == null, "unknown zero origin at post-flag join");
        Check(RaceClock(5, false, true, 70) == null, "lap flag with another countdown");
        Check(RaceClock(4, true, false, 70) == 0, "verified expiry takes precedence");
        Check(RaceClock(5, true, false, 70, true) == null, "no timer after driver finish");
        Check(RaceClock(3, false, false, 70) == 900, "grid still uses declaration");
        var owner = new LalaLaunch();
        Set(owner, "_measuredFuelAvailable", true);
        var publish = typeof(LalaLaunch).GetMethod("PublishRaceDistance", Private);
        var fuel = typeof(LalaLaunch).GetMethod("PublishFuelRequirement", Private);
        void Project(double left, double seconds, double pace, double burn, double onboard,
            double lapsExpected, int stops, bool valid)
        {
            var result = resolve.Invoke(null, new object[]{true,4,false,true,26L,true,86400d,left,0d,seconds,false});
            publish.Invoke(owner, new object[]{result,pace,200d});
            fuel.Invoke(owner, new object[]{onboard,burn,33d});
            Check(Math.Abs(owner.LiveLapsRemainingInRace_Stable-lapsExpected)<1e-9 &&
                Math.Abs(owner.Pit_TotalNeededToEnd-lapsExpected*burn)<1e-9 &&
                Math.Abs(owner.Pit_NeedToAdd-Math.Max(0,lapsExpected*burn-onboard))<1e-9 &&
                owner.PitStopsRequiredByFuel==stops && owner.PitStopsRequiredByPlan==0 &&
                (bool)typeof(LalaLaunch).GetField("_pitStopsRequiredByFuelValid",Private).GetValue(owner)==valid,
                "published distance, fuel, deficit and stop ownership");
        }
        Project(26,86395,50,1.4,32,26,1,true);
        Project(26,-1,0,1.1,32,26,0,true);
        Project(25,86345,50,1,25,25,0,true);
        Project(19,86000,50,1.3,22.5,19,1,true);
        Project(19,86000,50,1.25,22.25,19,1,true);
        Project(19,500,50,1,11,10,0,true);
        Project(0,86000,50,1,11,0,0,false);
        Project(double.NaN,86000,50,1,11,0,0,false);
        Console.WriteLine("PASS {0} race distance checks", passed-before);
    }

    private static void CheckObservedSession()
    {
        int before = passed;
        const string car = "McLaren 720S GT3 EVO", key = "limerock 2019 classic", label = "Lime Rock Park";
        string expected = null;
        foreach (string mode in new[] { "Replay", "Live", "Record" })
        {
            var root = RedirectStorage();
            var owner = new LalaLaunch { CurrentCarModel = car };
            Set(owner, "<Settings>k__BackingField", new LaunchPluginSettings());
            Set(owner, "<CurrentTrackKey>k__BackingField", key);
            Set(owner, "<CurrentTrackName>k__BackingField", label);
            var ctor = typeof(ProfilesManagerViewModel).GetConstructors()[0];
            var args = new object[ctor.GetParameters().Length];
            args[2] = new Func<string>(() => car);
            args[3] = new Func<string>(() => key);
            var vm = (ProfilesManagerViewModel)ctor.Invoke(args);
            Set(owner, "<ProfilesViewModel>k__BackingField", vm);
            vm.LoadProfiles();
            var p = new FuelCalcs(owner);
            Set(owner, "<FuelCalculator>k__BackingField", p);
            p.SelectedPlanningMode = FuelCalcs.PlanningMode.Live;
            var path = Path.Combine(root, "LalaPlugin", "CarProfiles.json");
            var ctx = typeof(LalaLaunch).GetField("_engineer", Private).GetValue(owner);
            var authority = typeof(LalaLaunch).GetField("_driverAuthority", Private).GetValue(owner);
            object Call(object target, string name, params object[] values) =>
                target.GetType().GetMethod(name, Private).Invoke(target, values);
            void Observe(string host, bool seated)
            {
                const string g="DataCorePlugin.GameData.", t="DataCorePlugin.GameRawData.Telemetry.",
                    y="DataCorePlugin.GameRawData.SessionData.", d=y+"DriverInfo.";
                var map = new System.Collections.Generic.Dictionary<string, object> {
                    [g+"ReplayMode"]=host, [g+"Spectating"]=false, [g+"IsGameReplay"]=false,
                    [g+"CarModel"]=car, [g+"TrackCode"]=key, [g+"TrackNameWithConfig"]=label, [t+"IsReplayPlaying"]=!seated,
                    [t+"SessionState"]=seated?4:1, [t+"SessionTime"]=seated?2:1, [t+"SessionNum"]=0,
                    [y+"WeekendInfo.SessionID"]=0, [y+"WeekendInfo.SubSessionID"]=0, [y+"WeekendInfo.TeamRacing"]=0,
                    [t+"PlayerCarIdx"]=0, [d+"DriverCarIdx"]=0, [d+"DriverUserID"]=1,
                    [d+"Drivers01.CarIdx"]=0, [d+"Drivers01.UserID"]=1, [d+"Drivers01.CarNumber"]="7",
                    [t+"IsOnTrack"]=seated, [t+"IsOnTrackCar"]=seated
                };
                Call(ctx, "Update", new Func<string,object>(k => map.TryGetValue(k,out var v)?v:null), null);
                var frame = ctx.GetType().GetField("Current",Private).GetValue(ctx);
                Call(authority, "Observe", frame);
                Check(Call(authority,"CommandGeneration")==null, "no operational authority");
                Call(owner,"PublishObservedIdentity",frame,true,"0:0",false,"",false,seated?4:1);
                Check(p.IsLiveSessionActive && p.LiveCarName==car && p.LiveTrackName==label &&
                    owner.ActiveProfile.ProfileName==car && p.SelectedCarProfile==owner.ActiveProfile &&
                    p.SelectedTrackStats?.Key==key, $"compiled identity {host} {seated} {p.IsLiveSessionActive} {p.LiveCarName} {p.LiveTrackName} {owner.ActiveProfile?.ProfileName} {p.SelectedCarProfile?.ProfileName} {p.SelectedTrackStats?.Key}");
            }
            var original = File.ReadAllText(path);
            Observe(mode,false);
            Check(vm.GetProfileForCar(car)==null && File.ReadAllText(path)==original, "temporary missing car");
            var matched = vm.EnsureCar(car);
            matched.RefuelRate = 2.75;
            vm.SaveProfiles();
            original = File.ReadAllText(path);
            Set(owner, "_lastSeenCar", "");
            Observe(mode,false);
            Check(owner.ActiveProfile==matched && matched.FindTrack(key)==null && File.ReadAllText(path)==original,
                "existing car, pre-grid lookup");
            Observe(mode,true);
            Check((matched.FindTrack(key)==null)==(mode=="Replay"), "track creation "+mode);
            Check((File.ReadAllText(path)==original)==(mode=="Replay"), "track persistence "+mode);
            var track = vm.EnsureCarTrack(car,key,label);
            vm.SaveProfiles();
            original = File.ReadAllText(path);
            Set(owner, "_lastSeenCar", "");
            Set(owner, "_profileReadyForLearning", false);
            Observe(mode,true);
            Check(p.SelectedTrackStats==track && vm.SelectedTrack==track, "existing track lookup");
            p.UpdateLiveDetectedRaceDefinition("Race",true,20,false,null);
            // No host raw capacity in this process. The existing explicit preset is the only permitted alternative.
            Set(p, "_appliedPreset", new RacePreset { Type=RacePresetType.LapLimited, RaceLaps=20, LegacyMaxFuelLitres=110 });
            p.SelectedRaceBasisMode=FuelCalcs.RaceBasisMode.LapLimited;
            p.UpdateLiveDisplay(110);
            p.SelectedPlanningSourceMode = FuelCalcs.PlanningSourceMode.LiveSnapshot;
            p.SetLiveSurfaceSummary(false, "Dry");
            Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
            p.SetLiveFuelPerLap(2.2);
            p.SetLiveFuelWindowStats(2.2,2,2.4,3,0,0,0,0);
            p.SetLiveLapPaceEstimate(87,2,false);
            Check(!p.IsLiveLapPaceAvailable, "wait two laps");
            p.SetLiveLapPaceEstimate(87,3,false);
            Check(p.IsLiveLapPaceAvailable && p.LiveLapPaceInfo=="1:27.000", "three-lap pace");
            p.UseLiveLapPace();
            p.RaceLaps=20;
            p.CalculateStrategy();
            string actual = p.LiveLapPaceInfo+"|"+p.FuelPerLap+"|"+p.TotalFuelNeeded+"|"+p.RequiredPitStops;
            if (expected==null) expected=actual;
            Check(actual==expected && p.TotalFuelNeeded>0, "strategy outputs "+mode+" "+actual+" "+p.ValidationMessage);
            if (mode=="Replay")
            {
                Call(owner,"SaveTireChangeTimeToActiveProfile",33d,0d);
                Call(owner,"LearnShiftAssistMaxForwardGearsHint",7);
                Check(!((bool)Call(owner,"TrySavePitLaneLoss",21d,"test")), "pit protection");
                Check(File.ReadAllText(path)==original, "no automatic file mutation");
                vm.SaveProfiles();
                Check(File.ReadAllText(path)==original, "no latent in-memory mutation");
            }
            Set(owner,"_propertySnapshotLastLapCaptured",3);
            Set(owner,"_lastCompletedFuelLap",3);
            Set(owner,"_seedDryFuelPerLap",2.2d);
            Set(owner,"_lastSeenBestLap",TimeSpan.FromSeconds(87));
            Call(owner,"RetireObservedSession");
            object Get(string name) => typeof(LalaLaunch).GetField(name,Private).GetValue(owner);
            Check((int)Get("_propertySnapshotLastLapCaptured")==-1 && (int)Get("_lastCompletedFuelLap")==-1 &&
                (double)Get("_seedDryFuelPerLap")==0 && (TimeSpan)Get("_lastSeenBestLap")==TimeSpan.Zero &&
                !p.IsLiveLapPaceAvailable, "no stale detector, capture or pace after zero reset");
            p.SelectedPlanningMode=FuelCalcs.PlanningMode.Manual;
            var manual = p.SelectedTrackStats;
            p.SetLiveSession("Other","Other");
            Check(p.SelectedTrackStats==manual && p.LiveCarName=="Other","manual independent");
            p.SetLiveSession("","");
            Check(!p.IsLiveSessionActive, "clear at disconnect");
        }
        Console.WriteLine("PASS {0} compiled observation and persistence checks, {1}",passed-before,expected);
    }

    private static void CheckTiming(string folder)
    {
        var meta = File.ReadAllLines(Path.Combine(folder,"Fixture.txt"));
        string car=meta[0], key=meta[1], label=meta[2];
        double start=double.Parse(meta[3]), end=double.Parse(meta[4]);
        int priorAverage=int.Parse(meta[5]);
        const string g="DataCorePlugin.GameData.", t="DataCorePlugin.GameRawData.Telemetry.",
            y="DataCorePlugin.GameRawData.SessionData.", d=y+"DriverInfo.";
        var lines = File.ReadAllLines(Path.Combine(folder,"Checks.csv"));
        if (lines.Length!=7) throw new InvalidDataException("Expected seven scored lines");
        double At(int lap,int column) => double.Parse(lines[lap-1].Split(',')[column]);
        double mean=0, best=double.MaxValue;
        for(int lap=2;lap<=7;lap++)
        {
            mean+=At(lap,1)/6;
            best=Math.Min(best,At(lap,1));
        }
        foreach (string mode in new[] { "Replay", "Live", "Record" })
        foreach (bool existing in new[] { false, true })
        {
            var root = RedirectStorage();
            var owner = new LalaLaunch { CurrentCarModel = car };
            Set(owner, "<Settings>k__BackingField", new LaunchPluginSettings());
            Set(owner, "<CurrentTrackKey>k__BackingField", key);
            Set(owner, "<CurrentTrackName>k__BackingField", label);
            var ctor = typeof(ProfilesManagerViewModel).GetConstructors()[0];
            var args = new object[ctor.GetParameters().Length];
            args[2] = new Func<string>(() => car);
            args[3] = new Func<string>(() => key);
            var vm = (ProfilesManagerViewModel)ctor.Invoke(args);
            Set(owner, "<ProfilesViewModel>k__BackingField", vm);

            var path = Path.Combine(root, "LalaPlugin", "CarProfiles.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            if (existing) File.Copy(Path.Combine(folder,"connected","plugin","CarProfiles.json"), path);
            vm.LoadProfiles();
            if (!existing)
            {
                vm.EnsureCarTrack(car,key,label);
                vm.SaveProfiles();
            }
            string original = File.ReadAllText(path);
            var p = new FuelCalcs(owner);
            Set(owner, "<FuelCalculator>k__BackingField", p);
            p.SelectedPlanningMode = FuelCalcs.PlanningMode.Live;
            var ctx = typeof(LalaLaunch).GetField("_engineer", Private).GetValue(owner);
            var authority = typeof(LalaLaunch).GetField("_driverAuthority", Private).GetValue(owner);
            object Call(object target, string name, params object[] values) =>
                target.GetType().GetMethod(name, Private).Invoke(target, values);

            var map = new System.Collections.Generic.Dictionary<string, object> {
                [g+"ReplayMode"]=mode, [g+"Spectating"]=false, [g+"IsGameReplay"]=false,
                [g+"CarModel"]=car, [g+"TrackCode"]=key, [g+"TrackNameWithConfig"]=label, [t+"IsReplayPlaying"]=false,
                [t+"SessionState"]=4, [t+"SessionNum"]=0,
                [y+"WeekendInfo.SessionID"]=0, [y+"WeekendInfo.SubSessionID"]=0, [y+"WeekendInfo.TeamRacing"]=0,
                [t+"PlayerCarIdx"]=0, [d+"DriverCarIdx"]=0, [d+"DriverUserID"]=1,
                [d+"Drivers01.CarIdx"]=0, [d+"Drivers01.UserID"]=1, [d+"Drivers01.CarNumber"]="7",
                [t+"IsOnTrack"]=true, [t+"IsOnTrackCar"]=true
            };
            Func<string,object> read = k => map.TryGetValue(k,out var v)?v:null;
            int count=0, submitted=0, row=0;
            double fuel=33, next=0;
            foreach (var line in File.ReadLines(Path.Combine(folder,mode=="Replay" ? "SimHub.csv" : "Native.csv")))
            {
                var a=line.Split(',');
                double now=double.Parse(a[0]);
                if (now<start || row++%6!=0) continue;
                if (now>end) break;
                int lap=int.Parse(a[2]);
                map[t+"SessionTime"]=now;
                map[t+"LapCompleted"]=lap;
                map[t+"LapCurrentLapTime"]=double.Parse(a[3]);
                map[t+"LapLastLapTime"]=double.Parse(a[4]);
                Call(ctx, "Update", read, null);
                var f = ctx.GetType().GetField("Current",Private).GetValue(ctx);
                Call(authority, "Observe", f);
                if (row==1)
                {
                    Call(owner,"PublishObservedIdentity",f,true,"0:0",false,"",false,4);
                    Set(owner, "_lapReferenceEngine", Activator.CreateInstance(
                        typeof(LalaLaunch).Assembly.GetType("LaunchPlugin.LapReferenceEngine",true),true));
                    p.UpdateLiveDetectedRaceDefinition("Race",true,26,false,null);
                    p.SelectedPlanningSourceMode=FuelCalcs.PlanningSourceMode.LiveSnapshot;
                    p.SetLiveSurfaceSummary(false,"Dry");
                    Check(p.SelectedTrackStats != null && owner.ActiveProfile.ProfileName==car, "observed profile");
                }
                if (lap<1 || now<next) continue;
                var check=lines[lap-1].Split(',');
                int col=mode=="Replay" ? 5 : 2;
                if (now<double.Parse(check[col])) continue;
                if (submitted!=lap)
                {
                    var math = typeof(LalaLaunch).Assembly.GetType("LaunchPlugin.FuelProjectionMath",true);
                    var horizon = math.GetMethod("ResolveRaceDistance",BindingFlags.Static|BindingFlags.NonPublic)
                        .Invoke(null,new object[]{true,4,false,true,26L,true,86400d,double.Parse(a[5]),0d,86400-now,false});
                    Call(owner,"PublishRaceDistance",horizon,50.6d,now);
                    Set(owner, "_measuredFuelAvailable", true);
                    Call(owner,"PublishFuelRequirement",double.Parse(check[col+1]),double.Parse(check[col+2]),33d);
                    Check(owner.LiveLapsRemainingInRace_Stable==double.Parse(check[8]),"observed native laps");
                    Console.WriteLine("line {0} left={1} litres={2:F5} short={3:F5} stops={4}",
                        lap,owner.LiveLapsRemainingInRace_Stable,owner.Pit_TotalNeededToEnd,owner.Pit_NeedToAdd,owner.PitStopsRequiredByFuel);
                    next=now+.45;
                    Set(owner, "_lapStartFuel", fuel);
                    fuel=double.Parse(check[col+1]);
                    Call(owner,"CapturePendingLap",lap,now,86000d,fuel,33d,0d,false,true,label);
                    submitted=lap;
                }
                var result=Call(owner,"ResolvePendingLap",now,lap);
                if (result==null) continue;
                ++count;
                var sec=(double)result.GetType().GetField("Seconds",Private).GetValue(result);
                Check(Math.Abs(sec-double.Parse(check[1]))<.0001 && count==lap, "line attribution "+lap);
                Check(Call(owner,"ResolvePendingLap",now,lap)==null, "single result");
                Check(p.IsLiveLapPaceAvailable==(lap>=4), "three accepted laps "+lap);
                Check(Call(authority,"CommandGeneration")==null,"no command generation");
            }
            var track=vm.GetProfileForCar(car).FindTrack(key);
            Console.WriteLine("{0} existing={1} matched={2} mean={3:F6} live={4} burn={5:F6} saved={6} pb={7}",
                mode,existing,count,owner.Pace_StintAvgLapTimeSec,p.LiveLapPaceInfo,owner.LiveFuelPerLap,
                track.AvgLapTimeDry,track.BestLapMsDry);
            int fuelColumn=mode=="Replay" ? 6 : 3;
            double burn=(At(2,fuelColumn)-At(7,fuelColumn))/5;
            Check(count==7 && Math.Abs(owner.Pace_StintAvgLapTimeSec-mean)<.0001 &&
                Math.Abs(owner.LiveFuelPerLap-burn)<.0002,"grade");
            if (mode=="Replay")
            {
                Check(File.ReadAllText(path)==original && (existing ? track.AvgLapTimeDry==priorAverage :
                    !(track.AvgLapTimeDry>0)), "replay preserves saved history");
                vm.SaveProfiles();
                Check(File.ReadAllText(path)==original, "no latent replay learning");
            }
            else Check(track.AvgLapTimeDry==Math.Round(mean*1000) && track.BestLapMsDry==Math.Round(best*1000) &&
                track.DryLapTimeSampleCount==6 && track.DryFuelSampleCount==5, "connected copy");
        }
    }

    private static void CheckStintPresentation()
    {
        int before = passed;
        var p = Timed(41 * 60, tank: 78, reserve: 4.5, formation: 1.5);
        Check(p.StintSummary.StartsWith("Summary:  25 Laps | 1 stop" + Environment.NewLine) &&
            p.StintSummary.Contains("P1 2500.000s (0 stops)") && p.StintSummary.Contains("After zero"),
            "player and leader use independent counts");
        Check(!p.StintSummary.Contains("STINT") && p.StintDetails.StartsWith("STINT 1:") &&
            p.StintDetails.Contains("STOP 1:") && p.StintDetails.Contains("STINT 2:") &&
            p.StintBreakdown == p.StintSummary + Environment.NewLine + Environment.NewLine + p.StintDetails,
            "all service and stint rows below the summary");
        Set(p, "_raceLaps", 25d);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        p.CalculateStrategy();
        Check(!p.StintSummary.Contains("After zero") && p.StintSummary.Contains("1 stop" + Environment.NewLine) &&
            p.RequiredPitStops == 1 && p.TotalFuelNeeded == 81 && p.StintDetails.Contains("Add 3.0 litres"),
            "25-lap switch retains service and replaces timed summary");
        p.FuelPerLapText = "";
        Check(p.StintSummary == "" && p.StintDetails == "" && p.StintBreakdown == "", "withdraw both sections");

        var tie = Timed(2400, tank: 78, reserve: 4.5, formation: 1.5);
        Check(tie.StintSummary.StartsWith("Summary:  24 Laps | 0 stops" + Environment.NewLine) &&
            tie.StintSummary.EndsWith("Conditional if extended: 25 laps, 81.00 L total, 1 stop") &&
            !tie.StintDetails.Contains("STOP"), "conditional stop stays out of the nominal schedule");
        Check(tie.StandardScenario.Notes.EndsWith("81 L, 1 stop"), "simulator conditional singular");
        var multiple = Plan(21, 3);
        Check(multiple.StintSummary.StartsWith("Summary:  21 Laps | 2 stops" + Environment.NewLine) &&
            multiple.StintSummary.Contains("(2 stops)") && multiple.StintDetails.Contains("STOP 2:") &&
            multiple.StintDetails.Contains("STINT 3:"), "plural player and leader");
        Check(Timed(2015, tank: 30).StintSummary.EndsWith("21 laps, 63.00 L total, 2 stops"),
            "plural conditional extension");
        Check(Plan(11, 3, saving: 0.3).SimulatorSummary.Contains("1 fewer stop\n"), "simulator singular difference");
        Console.WriteLine("PASS {0} stint presentation checks", passed - before);
    }

    private static void CheckFuelEditor()
    {
        int before = passed;
        var p = Timed(2400, 5, 30, lane: 26, formation: 1.5);
        p.FuelSaveTarget = 0.1;
        p.FuelPerLapText = "3.1";
        int Laps(string name) => (int)typeof(FuelCalcs).GetProperty(name, Private).GetValue(p);
        string Results() => string.Join("|", p.TotalFuelNeeded, p.RequiredPitStops, p.FirstStintFuel,
            p.PlannerNextAddLitres, p.FirstStopTimeLoss, p.LastLapsLappedExpected, p.StintBreakdown,
            Laps("FundedRaceLaps"), Laps("TimedFuelLaps"), p.StrategyLeaderExtraSecondsAfterZero,
            p.StrategyDriverExtraSecondsAfterZero, p.LiveDriverExtraSecondsAfterZero, p.ExtraTimeAfterLeader,
            p.StandardScenario?.Supplied, p.SavingScenario?.Supplied, p.NetSeconds, p.BreakEvenSeconds);
        string baseline = Results();
        Check(!p.IsValidationMessageVisible && p.FuelPerLap == 3.1 && p.TotalFuelNeeded > 60 &&
            p.RequiredPitStops == 2 && p.FirstStopTimeLoss > 0 && p.PlannerNextAddLitres > 0 &&
            p.StandardScenario != null && p.SavingScenario != null, "valid typed baseline");

        var t = new TrackStats { AvgFuelPerLapDry = 3.06 };
        var save = typeof(FuelCalcs).GetMethod("SaveManualAverages", Private);
        void Withdrawn(string text)
        {
            Check(p.FuelPerLapText == text && p.IsFuelPerLapManual && p.IsPlannerDirty &&
                p.FuelPerLap == 0 && p.ValidationMessage.Contains("Fuel per Lap"), "invalid text " + text);
            Check(p.TotalFuelNeeded == 0 && p.RequiredPitStops == 0 && p.FirstStintFuel == 0 &&
                p.PlannerNextAddLitres == 0 && p.FirstStopTimeLoss == 0 && p.PlannerTankBasisLitres == 0 &&
                p.LastLapsLappedExpected == null && p.StintBreakdown == "" && Laps("FundedRaceLaps") == 0 &&
                Laps("TimedFuelLaps") == 0 && p.StrategyLeaderExtraSecondsAfterZero == 0 &&
                p.StrategyDriverExtraSecondsAfterZero == 0 && p.LiveDriverExtraSecondsAfterZero == 0 &&
                p.ExtraTimeAfterLeader == "N/A", "withdraw Standard " + text);
            Check(p.StandardScenario == null && p.SavingScenario == null && p.NetSeconds == null &&
                p.BreakEvenSeconds == null, "withdraw simulator " + text);
            save.Invoke(p, new object[] { t, false });
            Check(t.AvgFuelPerLapDry == 3.06, "protect saved burn " + text);
        }
        foreach (string text in new[] { "0", "", "  ", "bad", "-3", "NaN", "Infinity", "-Infinity",
            "1e999", "50.00001", ".", ",", "3.", "3,", "3.1.2" })
        {
            p.FuelPerLapText = text;
            Withdrawn(text);
            // PropertyChanged has already committed the text. Exercise a subsequent calculation
            // from a different field, then Refresh. Actual keyboard focus is checked in SimHub.
            p.RaceMinutes = 41;
            p.RaceMinutes = 40;
            p.RefreshPlannerView();
            Withdrawn(text);
            p.FuelPerLapText = "3.1";
            Check(!p.IsValidationMessageVisible && Results() == baseline, "recover without refresh " + text);
        }
        p.FuelPerLapText = "";
        p.FuelPerLapText = "3";
        Check(p.FuelPerLap == 3 && p.TotalFuelNeeded > 0, "intermediate integer");
        p.FuelPerLapText = "3,";
        Withdrawn("3,");
        p.FuelPerLapText = "3,1";
        Check(p.FuelPerLapText == "3,1" && Results() == baseline, "comma decimal");
        p.FuelPerLapText = ".8";
        Check(p.FuelPerLap == 0.8 && p.FuelPerLapText == ".8", "leading decimal");
        var limit = Plan(1, 3, tank: 60);
        limit.FuelPerLapText = "50";
        Check(limit.TotalFuelNeeded == 50 && !limit.IsValidationMessageVisible, "inclusive fuel limit");
        limit.FuelPerLapText = "50.0000000001";
        Check(limit.TotalFuelNeeded == 0 && limit.IsValidationMessageVisible, "above fuel limit");

        var car = new CarProfile { ProfileName = "Editor", BaseTankLitres = 30 };
        var track = car.EnsureTrack("test", "Test");
        track.AvgLapTimeDry = 100000;
        track.AvgFuelPerLapDry = 3.064;
        track.AvgFuelPerLapWet = 2.854;
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(p);
        owner.ProfilesViewModel.CarProfiles.Add(car);
        p.AvailableTracks = new ObservableCollection<string>();
        p.AvailableTrackStats = new ObservableCollection<TrackStats>();
        p.FuelPerLapText = "0";
        p.SelectedCarProfile = car;
        Check(!p.IsFuelPerLapManual && p.FuelPerLap == 3.064 && !p.IsPlannerDirty, "profile selection");
        p.FuelPerLapText = "";
        p.SetLiveFuelPerLap(3.45);
        Check(p.IsFuelPerLapManual && p.FuelPerLapText == "" && p.TotalFuelNeeded == 0, "ignore telemetry");
        p.IsTrackConditionManualWet = true;
        Check(!p.IsFuelPerLapManual && p.FuelPerLap == 2.854 && p.FuelPerLapText == "2.85", "wet precision");
        p.FuelPerLapText = "3.";
        p.LoadProfileData();
        Check(!p.IsFuelPerLapManual && p.FuelPerLap == 2.854 && !p.IsPlannerDirty, "explicit reload");
        p.FuelPerLapText = "0";
        p.IsPlanningModeLive = true;
        Check(!p.IsFuelPerLapManual && p.FuelPerLap > 0, "LIVE reselects profile");
        p.IsPlanningModeManual = true;
        Check(p.IsDry && !p.IsFuelPerLapManual && p.FuelPerLap == 3.064, "MANUAL returns dry");
        Console.WriteLine("PASS {0} fuel editor checks", passed - before);
    }

    private static void CheckProjectionParsing()
    {
        var parser = typeof(LalaLaunch).GetMethod("ParseProjectionLapSeconds",
            BindingFlags.Static | BindingFlags.NonPublic);
        double Seconds(string text) => (double)parser.Invoke(null, new object[] { text });
        var plan = Plan(12, 2.5);
        foreach (var mode in new[] { FuelCalcs.PlanningMode.Manual, FuelCalcs.PlanningMode.Live, FuelCalcs.PlanningMode.Manual })
        {
            plan.SelectedPlanningMode = mode;
            foreach (var text in new[] { "1:26", "01:26", " 1:26,5 ", "1:26.05", "1:26.125", "0:59.999", "1:", "1:2", "1:26.", "1:26,",
                                         "1:60", "-1:26", "1:26.1234", "", null })
                Check(Seconds(text) == plan.ParseLapTime(text), "runtime matches planner " + mode + " " + text);
        }
        Check(Seconds("1:26") == 86 && Seconds("01:26") == 86, "planner minutes");
        Check(Seconds("1:26,5") == 86.5 && Seconds("1:26.125") == 86.125, "planner fractions");
        Check(Seconds("00:01:26") == 86 && Seconds("1:02:03.500") == 3723.5, "duration preserved");
        Check(Seconds("1:60") == 0 && Seconds("1:") == 0 && Seconds("") == 0, "invalid pace");
    }

    private static void CheckPaceRetention()
    {
        var track = new TrackStats();
        track.AvgLapTimeDryText = "1:";
        Check(track.AvgLapTimeDry == null, "no manufactured pace");
        track.AvgLapTimeDryText = "1:26";
        track.AvgLapTimeWetText = "1:36,125";
        foreach (var input in new[] { "", "1:", "1:28.", "1:60", "0:00", "16:00", "invalid" })
        {
            track.AvgLapTimeDryText = track.AvgLapTimeWetText = input;
            Check(track.AvgLapTimeDry == 86000 && track.AvgLapTimeWet == 96125, "preserve averages " + input);
        }
        var json = Type.GetType("Newtonsoft.Json.JsonConvert, Newtonsoft.Json", true);
        var write = json.GetMethod("SerializeObject", new[] { typeof(object) });
        var read = json.GetMethod("DeserializeObject", new[] { typeof(string), typeof(Type) });
        TrackStats Reload() => (TrackStats)read.Invoke(null, new[] { write.Invoke(null, new object[] { track }), typeof(TrackStats) });
        track = Reload();
        Check(track.AvgLapTimeDryText == "1:26.000" && track.AvgLapTimeWetText == "1:36.125", "manual restart");
        var p = Plan(30, 2.2, tank: 100);
        Set(p, "_isEstimatedLapTimeManual", true);
        var save = typeof(FuelCalcs).GetMethod("SaveManualAverages", Private);
        foreach (var text in new[] { "1:26,5", "1:", "0:05", "22:00" })
        {
            Set(p, "_estimatedLapTime", text);
            save.Invoke(p, new object[] { track, false });
            Check(Reload().AvgLapTimeDry == 86500, "manual planner edit " + text);
        }
        track.AvgLapTimeDryText = "1:26";
        track.AvgFuelPerLapDry = 2.2;
        track = Reload();
        Set(p, "_selectedTrackStats", track);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(p, "_isLiveSessionActive", true);
        Set(p, "_isEstimatedLapTimeManual", false);
        p.SetLiveSurfaceSummary(false, "Dry");
        p.SetLiveLapPaceEstimate(87, 1, false);
        Check(p.EstimatedLapTime == "1:26.000" && !p.IsLiveLapPaceAvailable, "dry fallback");
        track.AvgLapTimeDry = 87250;
        p.SetLiveLapPaceEstimate(87.25, 2, false);
        Check(!p.IsLiveLapPaceAvailable && Reload().AvgLapTimeDry == 87250, "later learned average retained");
        p.SetLiveLapPaceEstimate(87.5, 3, false);
        Check(p.IsLiveLapPaceAvailable && p.LiveAverageLapTimeDisplay.Contains("(live)"), "third lap ready");
        Console.WriteLine("PASS profile edit, restart, fallback and learning");
    }

    private static void CheckWetSources()
    {
        int before = passed;
        var p = Plan(10, 3);
        var t = new TrackStats { AvgLapTimeDry = 103800, AvgFuelPerLapDry = 3.06 };
        Set(p, "_selectedTrackStats", t);
        Set(p, "_wetFactorPercent", 90d);
        var pace = typeof(FuelCalcs).GetMethod("GetProfileLapTimeForCondition", Private);
        var burn = typeof(FuelCalcs).GetMethod("TryGetProfileFuelForCondition", Private);
        for (int i = 0; i < 4; ++i)
        {
            t.AvgLapTimeWet = (i & 1) == 0 ? 0 : 131895;
            t.AvgFuelPerLapWet = i < 2 ? 0 : 2.8;
            object[] fuel = { true, null, null };
            var lap = (TimeSpan)pace.Invoke(p, new object[] { true, null });
            Check(lap.TotalMilliseconds == ((i & 1) == 0 ? 119370 : 131895), "wet pace " + i);
            Check((bool)burn.Invoke(p, fuel) && Math.Abs((double)fuel[1] - (i < 2 ? 2.754 : 2.8)) < 1e-9, "wet burn " + i);
        }
        t.AvgLapTimeWet = null;
        t.AvgFuelPerLapWet = null;
        t.WetPaceMultiplier = 120;
        Set(p, "_wetFactorPercent", 80d);
        Set(p, "_selectedTrackCondition", FuelCalcs.TrackCondition.Wet);
        var apply = typeof(FuelCalcs).GetMethod("ApplyPlanningSourceToAutoFields", Private);
        Action refresh = () => apply.Invoke(p, new object[] { true, true });
        refresh();
        Check(p.EstimatedLapTime == "2:04.560" && p.LapTimeSourceInfo == "wet estimate", "custom pace");
        Check(Math.Abs(p.FuelPerLap - 2.448) < 1e-9, "custom burn");
        Set(p, "_wetFactorPercent", 90d);
        refresh();
        Check(p.EstimatedLapTime == "2:04.560" && Math.Abs(p.FuelPerLap - 2.754) < 1e-9, "burn independence");
        var save = typeof(FuelCalcs).GetMethod("SaveManualAverages", Private);
        Action saveWet = () => save.Invoke(p, new object[] { t, true });
        saveWet();
        Check(!(t.AvgLapTimeWet > 0) && !(t.AvgFuelPerLapWet > 0), "never save estimates");
        foreach (double invalid in new[] { 0d, 99d, 201d, double.NaN, double.PositiveInfinity })
        {
            t.WetPaceMultiplier = invalid;
            p.WetPaceMultiplier = invalid;
            Check(t.WetPaceMultiplier == 120 && p.WetPaceMultiplier == 120, "invalid edit " + invalid);
        }

        var json = Type.GetType("Newtonsoft.Json.JsonConvert, Newtonsoft.Json", true);
        var read = json.GetMethod("DeserializeObject", new[] { typeof(string), typeof(Type) });
        Func<string, TrackStats> load = s => (TrackStats)read.Invoke(null, new object[] { s, typeof(TrackStats) });
        Check(load("{}").WetPaceMultiplier == 115, "legacy profile");
        foreach (string bad in new[] { "99", "201", "null", "'abc'", "'NaN'", "{}" })
            Check(load("{'WetPaceMultiplier':" + bad + "}").WetPaceMultiplier == 115, "bad storage " + bad);
        t.WetFuelMultiplier = 90;
        string stored = (string)json.GetMethod("SerializeObject", new[] { typeof(object) }).Invoke(null, new object[] { t });
        var restored = load(stored);
        Check(restored.WetPaceMultiplier == 120 && restored.WetFuelMultiplier == 90, "restart factors");
        Check(!(restored.AvgLapTimeWet > 0) && !(restored.AvgFuelPerLapWet > 0), "restart no invented averages");
        var car = new CarProfile();
        car.EnsureTrack("default", "Default").WetPaceMultiplier = 120;
        var created = car.EnsureTrack("test", "Test");
        Check(created.WetPaceMultiplier == 120, "new track template");
        var copy = new CarProfile();
        typeof(ProfilesManagerViewModel).GetMethod("CopyTrackPlannerSettings", BindingFlags.NonPublic | BindingFlags.Static)
            .Invoke(null, new object[] { car, copy });
        Check(copy.FindTrack("test").WetPaceMultiplier == 120, "profile copy");

        p.EstimatedLapTime = "2:05.000";
        p.FuelPerLapText = "3.20";
        refresh();
        Check(p.IsEstimatedLapTimeManual && p.IsFuelPerLapManual && p.EstimatedLapTime == "2:05.000"
            && p.FuelPerLap == 3.2, "independent manual overrides");
        t.WetConditionsLocked = true;
        saveWet();
        Check(!(t.AvgLapTimeWet > 0) && !(t.AvgFuelPerLapWet > 0), "locked averages");
        t.WetConditionsLocked = false;
        saveWet();
        Check(t.AvgLapTimeWet == 125000 && t.AvgFuelPerLapWet == 3.2, "manual save");
        t.AvgLapTimeDry = null;
        t.AvgFuelPerLapDry = null;
        Check(pace.Invoke(p, new object[] { false, null }) == null, "no inverse pace");
        Check(!(bool)burn.Invoke(p, new object[] { false, null, null }), "no inverse burn");
        Set(p, "_isEstimatedLapTimeManual", false);
        Set(p, "_isFuelPerLapManual", false);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(p, "_isLiveSessionActive", true);
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(p);
        Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
        Set(p, "<LiveFuelPerLap>k__BackingField", 3.294d);
        refresh();
        Check(p.FuelPerLap == 3.2 && p.FuelPerLapSourceInfo == "Profile avg (wet)", "profile before carry");
        t.AvgFuelPerLapWet = null;
        refresh();
        Check(p.FuelPerLapSourceInfo == "Fallback live avg (wet pending)", "pending AVG");
        saveWet();
        Check(!(t.AvgFuelPerLapWet > 0), "carry not saved");
        Set(p, "_liveWetFuelAvg", 3.294d);
        refresh();
        Check(p.FuelPerLapSourceInfo == "Live avg (wet)" && p.LapTimeSourceInfo == "wet profile", "same burn, new authority");
        Set(p, "_liveWetFuelAvg", 0d);
        Set(p, "_paceConditionWet", true);
        Set(p, "_isLiveLapPaceAvailable", true);
        Set(p, "_liveAvgLapSeconds", 125d);
        refresh();
        Check(p.LiveAverageLapTimeDisplay == "2:05.000 (live)" && p.FuelPerLapSourceInfo.Contains("pending"), "equal pace only");
        Set(p, "_selectedTrackCondition", FuelCalcs.TrackCondition.Dry);
        Check(!p.IsLiveLapPaceAvailable, "opposite pace withdrawn");

        // Exercise the actual publication and reset paths as well as the resolver.
        p.SetLiveLapPaceEstimate(0, 0);
        t.AvgLapTimeDry = 103800;
        t.AvgFuelPerLapDry = 3.06;
        t.AvgLapTimeWet = null;
        t.AvgFuelPerLapWet = 2.8;
        p.SetLiveSurfaceSummary(true, "Wet");
        Check(p.IsWet && p.EstimatedLapTime == "2:04.560" && p.FuelPerLap == 2.8, "auto wet from dry");
        p.SetLiveLapPaceEstimate(131.895, 1, true);
        Check(!p.IsLiveLapPaceAvailable && p.EstimatedLapTime == "2:04.560", "first wet pace remains provisional");
        t.AvgLapTimeWet = 131895;
        p.SetLiveLapPaceEstimate(131.895, 2, true);
        Check(!p.IsLiveLapPaceAvailable && p.LiveAverageLapTimeDisplay == "2:11.895 (wet profile)", "persisted before live");
        p.SetLiveLapPaceEstimate(131.895, 3, true);
        Check(p.IsLiveLapPaceAvailable && p.LiveAverageLapTimeDisplay == "2:11.895 (live)", "three matching entries");
        p.SetLiveLapPaceEstimate(0, 0);
        p.SetLiveSurfaceSummary(false, "Dry");
        Check(!p.IsWet && p.EstimatedLapTime == "1:43.800" && p.FuelPerLap == 3.06, "return dry");
        p.SetLiveSurfaceSummary(true, "Wet");
        Check(!p.IsLiveLapPaceAvailable && p.LapTimeSourceInfo == "wet profile", "return retains profile only");
        p.IsTrackConditionManualDry = true;
        p.SetLiveSurfaceSummary(true, "Wet");
        Check(p.IsDry, "forced dry");
        p.IsTrackConditionAuto = true;
        Check(p.IsWet && p.IsTrackConditionAuto, "return to auto");
        p.SetLiveLapPaceEstimate(131.895, 3, true);
        typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private).Invoke(p, null);
        Check(!p.IsLiveSessionActive && !p.IsLiveLapPaceAvailable && !p.LiveAverageLapTimeDisplay.Contains("(live)"), "session clears live pace");

        var type = typeof(LalaLaunch).GetNestedType("ConditionPace", BindingFlags.NonPublic);
        object windows = Activator.CreateInstance(type, true);
        Action<bool, double> accept = (wet, sec) => type.GetMethod("Accept", Private).Invoke(windows, new object[] { wet, sec, true });
        Func<int> fresh = () => (int)type.GetField("Fresh", Private).GetValue(windows);
        Func<bool, System.Collections.Generic.List<double>> laps = wet =>
            (System.Collections.Generic.List<double>)type.GetMethod("Window", Private).Invoke(windows, new object[] { wet });
        Func<bool, double> baseline = wet => (double)type.GetMethod("Baseline", Private).Invoke(windows, new object[] { wet });
        Func<bool, bool, double, string> reject = (known, wet, delta) => (string)type.GetMethod("Rejection", Private)
            .Invoke(windows, new object[] { known, wet, delta, null });
        Func<bool, int> persist = locked => (int)type.GetMethod("ProfileMilliseconds", Private)
            .Invoke(windows, new object[] { true, locked });
        var eligible = typeof(LalaLaunch).GetMethod("HasFreshBurn", BindingFlags.Static | BindingFlags.NonPublic);
        Check(!(bool)eligible.Invoke(null, new object[] { true, true, 0 }), "seed is not fresh");
        Check(!(bool)eligible.Invoke(null, new object[] { true, false, 3 }), "retained opposite burn");
        Check((bool)eligible.Invoke(null, new object[] { true, true, 1 }), "fresh matching burn");
        for (int i = 0; i < 3; i++) accept(false, 103.8);
        Check(reject(true, false, 6) == null && reject(true, false, 6.1) == "slow-outlier", "slow threshold");
        Check(reject(true, false, -21) == "gross-outlier", "gross threshold");
        Check(reject(false, false, 0) != null, "unknown tyres");
        Check(fresh() == 3 && laps(true).Count == 0, "dry ready");
        type.GetMethod("Transition", Private).Invoke(windows, null);
        Check(fresh() == 0 && (bool)type.GetField("ChangedThisLap", Private).GetValue(windows), "transition flagged");
        Check(reject(true, true, 0) != null, "transition excluded");
        type.GetField("ChangedThisLap", Private).SetValue(windows, false);
        Check(baseline(true) == 0 && reject(true, true, 28.095) == null, "first wet lap has no dry bracket");
        accept(true, 131.895);
        Check(persist(false) == 0, "one lap insufficient");
        accept(true, 130.001);
        Check(persist(false) == 130948 && persist(true) == 0, "matching average and lock");
        Check(laps(true).Count == 2 && fresh() == 2 && laps(true)[0] == 131.895 && laps(false).Count == 3, "wet only persistence window");
        accept(true, 129);
        Check(fresh() == 3, "three wet samples");
        type.GetMethod("Transition", Private).Invoke(windows, null);
        Check(fresh() == 0 && laps(false).Count == 3, "retained dry is not fresh");
        type.GetMethod("Reset", Private).Invoke(windows, null);
        Check(fresh() == 0 && laps(true).Count == 0 && laps(false).Count == 0, "combination reset");
        Console.WriteLine("PASS {0} condition checks", passed - before);
    }

    private static string RedirectStorage()
    {
        // Redirect storage before calling any plugin path or loading any fixtures.
        string root = Path.Combine(Path.GetTempPath(), "LalaTests-" + Guid.NewGuid());
        typeof(PluginStorage).GetField("_commonBase", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, root);
        return root;
    }

    private static void Run(string root)
    {
        string file = RacePresetStore.GetFilePath();
        Check(file == Path.Combine(root, "LalaPlugin", "RacePresets.json"), "test root");
        try
        {
            var rows = new[] {
                @"{""PreRaceMode"":0,""MandatoryStopRequired"":false}",
                @"{""MandatoryStopRequired"":false,""PreRaceMode"":0}",
                @"{""PreRaceMode"":1,""PitStrategyMode"":2}",
                @"{""PreRaceMode"":3,""MandatoryStopRequired"":true}",
                @"{""MandatoryStopRequired"":true}",
                @"{""MandatoryStopRequired"":false}",
                @"{""PitStrategyMode"":0}"
            };
            int[] expected = { 0, 0, 1, 3, 1, 2, 0 };
            for (int i = 0; i < rows.Length; ++i)
            {
                string list = "[" + rows[i] + "]";
                foreach (string json in new[] { list, "{\"Presets\":" + list + "}" })
                {
                    File.WriteAllText(file, json);
                    var presets = RacePresetStore.LoadAll();
                    Check(presets.Count == 1 && presets[0].PreRaceMode == expected[i], json);
                    Check(File.ReadAllText(file) == json, "load changed file");
                }
            }
        }
        finally
        {
            File.Delete(file);
            Directory.Delete(Path.GetDirectoryName(file));
            Directory.Delete(root);
        }

        var converter = new PlannerSourceConverter();
        foreach (var source in new[] { "Live avg (dry)", "Live max (detected)", "Live save (wet)" })
            Check((bool)converter.Convert(source, typeof(bool), "LiveFuel", null), source);
        foreach (var source in new[] { "Waiting for live or profile fuel data", "SimHub computed", "Profile avg (dry)", "Manual" })
            Check(!(bool)converter.Convert(source, typeof(bool), "LiveFuel", null), source);

        foreach (var input in new[] { "0.0 s (live)", "1:40.123 (live)", "1.0 s (profile)", "Waiting for live or profile pace" })
        {
            string suffix = (string)converter.Convert(input, typeof(string), "Suffix", null);
            Check(suffix == (input.Contains("(live)") ? " (live)" : ""), "suffix " + input);
            Check((string)converter.Convert(input, typeof(string), null, null) + suffix == input, "text " + input);
        }

        // Inert owners for these calculation paths only. Skip devices, timers and plugin initialization.
        var owner = (LalaLaunch)FormatterServices.GetUninitializedObject(typeof(LalaLaunch));
        var profiles = (ProfilesManagerViewModel)FormatterServices.GetUninitializedObject(typeof(ProfilesManagerViewModel));
        profiles.CarProfiles = new ObservableCollection<CarProfile>();
        Set(owner, "<ProfilesViewModel>k__BackingField", profiles);
        var p = (FuelCalcs)FormatterServices.GetUninitializedObject(typeof(FuelCalcs));
        Set(p, "_plugin", owner);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Manual);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.Profile);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_raceLaps", 10d);
        Set(p, "_estimatedLapTime", "1:40.000");
        Set(p, "_fuelPerLap", 3d);
        Set(p, "_maxFuelOverride", 30d);
        Set(p, "_refuelRate", 2d);
        bool notified = false;
        p.PropertyChanged += (sender, e) => { if (e.PropertyName == "IsPitstopRequired") notified = true; };
        foreach (int laps in new[] { 10, 11, 21, 19, 20 })
        {
            Set(p, "_raceLaps", (double)laps);
            p.CalculateStrategy();
            Check(p.RequiredPitStops == (laps - 1) / 10, "stops " + laps);
            Check(p.TotalFuelNeeded == laps * 3 && p.FirstStintFuel == 30, "fuel " + laps);
            Check(StintSum(p) == laps, "whole stints " + laps);
        }
        Set(p, "_formationLapFuelLiters", 1d);
        Set(p, "_isContingencyInLaps", true);
        Set(p, "_contingencyValue", 1d);
        Set(p, "_raceLaps", 11d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 37 && p.PlannerNextAddLitres == 7, "formation + extra lap once");
        Set(p, "_isContingencyInLaps", false);
        Set(p, "_contingencyValue", 3d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 37 && p.PlannerNextAddLitres == 7, "litres equivalent");
        foreach (var invalid in new[] { "_fuelPerLap", "_raceLaps" })
        {
            p.CalculateStrategy();
            Check(p.FirstStopTimeLoss > 0 && p.IsPitstopRequired, "valid required stop");
            notified = false;
            Set(p, invalid, 0d);
            p.CalculateStrategy();
            Check(notified && !p.IsPitstopRequired && p.FirstStopTimeLoss == 0 && p.TotalFuelNeeded == 0, "invalidate " + invalid);
            Set(p, invalid, invalid == "_fuelPerLap" ? 3d : 11d);
        }
        Set(p, "_formationLapFuelLiters", 0d);
        Set(p, "_contingencyValue", 0d);
        Set(p, "_fuelSaveTarget", 0.30d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.250");
        p.CalculateStrategy();
        Check(p.StopsSaved == 1 && p.TotalTimeDifference == "1.25 s lost", "save simulator " + p.TotalTimeDifference);
        Set(p, "_fuelSaveTarget", 0d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.000");
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(p, "_maxFuelOverride", 75d);
        Set(p, "_raceMinutes", 20d);
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 39 && StintSum(p) == 12 && p.StrategyDriverExtraSecondsAfterZero == 0, "nominal tie with coverage");
        Check(p.StopsSaved == 0 && p.TotalTimeDifference == "No time difference", "identical strategies");
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_maxFuelOverride", 30d);
        Set(p, "_fuelPerLap", 3.1d);

        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(p, "_isLiveSessionActive", true);
        Set(p, "_hasStoredLeaderDelta", true);
        Set(p, "_storedLeaderDeltaSeconds", 3d);
        Set(p, "_hasLiveLeaderDelta", true);
        Set(p, "_liveLeaderDeltaSeconds", 0d);
        Check(p.LivePaceVersusLeaderDisplay == "0.0 s (live)", "zero live leader");
        Set(p, "_hasLiveLeaderDelta", false);
        Check(p.LivePaceVersusLeaderDisplay == "3.0 s (profile)", "stored leader");
        Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
        Set(p, "_liveDryFuelAvg", 3d);
        Set(p, "_liveDryFuelMin", 2.9d);
        Set(p, "_liveDryFuelMax", 3.2d);
        var resolve = typeof(FuelCalcs).GetMethod("ResolveFuelChoice", Private);
        var basis = resolve.GetParameters()[0].ParameterType;
        int index = 0;
        foreach (string name in new[] { "Average", "Eco", "Max" })
        {
            object choice = Enum.Parse(basis, name);
            var pair = ((double? value, string source))resolve.Invoke(p, new[] { choice });
            Check(pair.value == new[] { 3d, 2.9d, 3.2d }[index++] && pair.source.StartsWith("Live "), name);
            Set(p, "_selectedFuelChoiceBasis", choice);
            Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Profile");
            var fallback = ((double? value, string source))resolve.Invoke(p, new[] { choice });
            Check(fallback.source == null || !fallback.source.StartsWith("Live "), name + " lost authority");
            Set(owner, "<LiveFuelPerLap_StableSource>k__BackingField", "Live");
        }
        Check(p.IsLiveMaxFuelChoiceActive, "MAX basis before reset");
        Set(p, "_hasLiveLeaderDelta", true);
        var avgChoice = new[] { Enum.Parse(basis, "Average") };
        foreach (bool wet in new[] { true, false })
        {
            Set(p, "_selectedTrackCondition", wet ? FuelCalcs.TrackCondition.Wet : FuelCalcs.TrackCondition.Dry);
            string field = wet ? "_liveWetFuelAvg" : "_liveDryFuelAvg";
            Set(p, field, 0d);
            Set(p, "<LiveFuelPerLap>k__BackingField", 3.294d);
            var pending = ((double? value, string source))resolve.Invoke(p, avgChoice);
            Check(pending.value == 3.294 && pending.source == (wet ? "Fallback live avg (wet pending)" :
                "Fallback live avg (dry pending)"), "preserve fallback");
            Check(!(bool)converter.Convert(pending.source, typeof(bool), "LiveFuel", null), "neutral fallback");
            Set(p, field, 3.10d);
            var learned = ((double? value, string source))resolve.Invoke(p, avgChoice);
            Check(learned.value == 3.10 && learned.source == (wet ? "Live avg (wet)" : "Live avg (dry)"), "matching window");
            Check((bool)converter.Convert(learned.source, typeof(bool), "LiveFuel", null), "green matching sample");
        }
        typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private).Invoke(p, null);
        Check(!p.IsLiveSessionActive && p.IsLiveMaxFuelChoiceActive, "basis on reset");
        Check(p.LivePaceVersusLeaderDisplay != "0.0 s (live)", "delta cleared");
        foreach (string field in new[] { "_liveDryFuelAvg", "_liveWetFuelAvg", "_liveDryFuelMin", "_liveDryFuelMax" })
            Check((double)typeof(FuelCalcs).GetField(field, Private).GetValue(p) == 0, "clear " + field);
    }

    private static FuelCalcs Plan(double laps, double burn, double reserve = 0, double formation = 0,
        double tank = 30, bool reserveLaps = false, PitServiceRegulation regulation = PitServiceRegulation.DefaultSequential,
        double tyres = 0, double saving = 0, int intent = 1)
    {
        var owner = (LalaLaunch)FormatterServices.GetUninitializedObject(typeof(LalaLaunch));
        var profiles = (ProfilesManagerViewModel)FormatterServices.GetUninitializedObject(typeof(ProfilesManagerViewModel));
        profiles.CarProfiles = new ObservableCollection<CarProfile>();
        Set(owner, "<ProfilesViewModel>k__BackingField", profiles);
        var p = (FuelCalcs)FormatterServices.GetUninitializedObject(typeof(FuelCalcs));
        Set(p, "_plugin", owner);
        Set(p, "_planningMode", FuelCalcs.PlanningMode.Manual);
        Set(p, "_planningSourceMode", FuelCalcs.PlanningSourceMode.Profile);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
        Set(p, "_estimatedLapTime", "1:40.000");
        Set(p, "_raceLaps", laps);
        Set(p, "_fuelPerLap", burn);
        Set(p, "_maxFuelOverride", tank);
        Set(p, "_refuelRate", 2d);
        Set(p, "_formationLapFuelLiters", formation);
        Set(p, "_contingencyValue", reserve);
        Set(p, "_isContingencyInLaps", reserveLaps);
        Set(p, "_selectedPitServiceRegulation", regulation);
        Set(p, "_strategyTyresExpected", tyres > 0);
        Set(p, "_tireChangeTime", tyres);
        Set(p, "_fuelSaveTarget", saving);
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.000");
        Set(p, "_selectedPreRaceMode", intent);
        if (regulation == PitServiceRegulation.NecSimultaneous)
            Set(p, "_selectedCarProfile", new CarProfile { NecRefuelRatePercent = 50 });
        p.CalculateStrategy();
        return p;
    }

    // Independent crossing and fuel examples. Equality is a planner policy, not an SDK assertion.
    private static FuelCalcs Timed(double clock, double delta = 0, double tank = 75,
        double lane = 0, double reserve = 0, double formation = 0, string pace = "1:40.000")
    {
        var p = Plan(10, 3, reserve, formation, tank);
        Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(p, "_raceMinutes", clock / 60);
        Set(p, "_leaderDeltaSeconds", delta);
        Set(p, "_pitLaneTimeLoss", lane);
        Set(p, "_estimatedLapTime", pace);
        p.CalculateStrategy();
        return p;
    }

    private static void CheckCrossings()
    {
        foreach (double offset in new[] { -0.6, -0.000001, 0, 0.000001, 0.6 })
        {
            var p = Timed(1200 + offset);
            int laps = offset > 0 ? 13 : 12;
            double extra = laps * 100 - (1200 + offset);
            Check(StintSum(p) == laps && p.RequiredPitStops == 0 &&
                p.StintBreakdown.Contains("Race " + laps * 3 + ".00 L"), "nominal distance " + offset);
            Check(p.TotalFuelNeeded == (offset < 0 ? 36 : 39) && p.FirstStintFuel == p.TotalFuelNeeded &&
                p.StintBreakdown.Contains("Finish " + (offset == 0 ? "3.00" : "0.00") + " L"), "coverage " + offset);
            Check(Math.Abs(p.StrategyDriverExtraSecondsAfterZero - extra) < 1e-8 &&
                Math.Abs(p.StrategyLeaderExtraSecondsAfterZero - extra) < 1e-8, "clock " + offset);
        }
        var tie = Timed(1200, reserve: 3, formation: 1);
        Check(tie.TotalFuelNeeded == 43 && tie.StintBreakdown.Contains("Finish 6.00 L") &&
            tie.StintBreakdown.Contains("reserve 3.00 L") && tie.StintBreakdown.Contains("coverage 3.00 L"), "separate reserve");
        var tight = Timed(1200, tank: 36);
        Check(tight.RequiredPitStops == 0 && tight.TotalFuelNeeded == 36 &&
            tight.StintBreakdown.Contains("Conditional") && tight.StintBreakdown.Contains("39.00 L"), "no post-finish stop");
        var oscillation = Timed(1200.6, tank: 36, lane: 10);
        Ledger(oscillation, 3m, "12+1", "3", tank: 36, lane: 10);
        Check(Math.Abs(oscillation.StrategyLeaderExtraSecondsAfterZero - 110.9) < 1e-8 &&
            Math.Abs(oscillation.StrategyDriverExtraSecondsAfterZero - 100) < 1e-8 &&
            oscillation.StintBreakdown.Contains("1311.500"), "service across zero");
        var cycle = Timed(1300, 19, 30, 10);
        Check(cycle.StrategyLeaderExtraSecondsAfterZero == 15 && StintSum(cycle) == 13 &&
            cycle.TotalFuelNeeded == 42 && cycle.PlannerNextAddLitres == 12 && cycle.RequiredPitStops == 1 &&
            cycle.StrategyDriverExtraSecondsAfterZero == 16 && cycle.StintBreakdown.Contains("Finish 3.00 L") &&
            cycle.TotalTimeDifference == "No time difference", "1314.5 too early, 1316 qualifies with surplus");
        var close = Timed(1188.1, 8.24, pace: "1:47.240");
        Check(StintSum(close) == 13 && Math.Abs(close.StrategyDriverExtraSecondsAfterZero - 206.02) < 1e-8,
            "player crosses 0.12 s before P1");
        foreach (var c in new[] { (5d, 1235, 0), (10d, 1260, 1), (18d, 1230, 2) })
        {
            var p = Timed(1199.4, c.Item1);
            Check(StintSum(p) == 13 && p.TotalFuelNeeded == 39 &&
                Math.Abs(p.StrategyLeaderExtraSecondsAfterZero + 1199.4 - c.Item2) < 1e-8 &&
                Math.Abs(p.StrategyDriverExtraSecondsAfterZero - 100.6) < 1e-8 &&
                p.LastLapsLappedExpected == c.Item3 && HasEvents(p, new[] { "None", "L9", "L5, L10" }[c.Item3]), "independent P1 " + c.Item1);
        }
        Check(StintSum(Timed(1199.4, -5, pace: "1:35.000")) == 13, "faster player governs");
        Check(StintSum(Timed(1199.4)) == 12, "missing leader uses player");
        var bad = Timed(1199.4, 90);
        Check(bad.IsValidationMessageVisible && bad.TotalFuelNeeded == 0, "invalid leader");
        Set(bad, "_leaderDeltaSeconds", 0d);
        bad.CalculateStrategy();
        Check(bad.TotalFuelNeeded == 36, "recovered pace");
        Ledger(Timed(999, tank: 30, reserve: 3), 3m, "5+5", "3", 3);
        Ledger(Timed(1050, tank: 30, formation: 1), 3m, "9+2", "4", formation: 1);
        Check(Timed(1050, tank: 30, reserve: 28).IsValidationMessageVisible, "reserve infeasible");
        CheckPreRaceFormation(tie, 42);
        Ledger(Timed(150, tank: 6, reserve: 1, formation: 3), 3m, "1+1", "4", 1, 3, 6);
        var different = Timed(1100.6, 20, 36, 10);
        // P1 needs lap 14 (1120 + 10 + 6/2). Player finishes on 12 without stopping.
        Check(different.StintBreakdown.Contains("P1 1133.000s (1 stop)") &&
            different.RequiredPitStops == 0 && StintSum(different) == 12, "independent leader stop");
        var longLoss = Timed(1200.6, tank: 36, lane: 250);
        Check(Math.Abs(longLoss.StrategyLeaderExtraSecondsAfterZero - 350.9) < 1e-8 &&
            longLoss.StrategyDriverExtraSecondsAfterZero == 100, "uncapped elapsed and stationary overlap");
        var near = Timed(1200 + 2.3e-13);
        Check(StintSum(near) == 12 && near.StrategyDriverExtraSecondsAfterZero == 0, "double noise");
        var provisional = typeof(FuelCalcs).GetMethod("SolveCrossing", Private);
        Set(tie, "<LastLapsLappedExpected>k__BackingField", 7);
        provisional.Invoke(tie, new object[] { 1800d, 100d, 3d, 0d, 30d, 10d, false, 0 });
        Check(tie.LastLapsLappedExpected == 7, "candidate publication");
        Set(tie, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(tie, "_hasStoredLeaderDelta", true);
        Set(tie, "_storedLeaderDeltaSeconds", 5d);
        Set(tie, "_hasLiveLeaderDelta", true);
        Set(tie, "_liveLeaderDeltaSeconds", 0d);
        tie.CalculateStrategy();
        Check(StintSum(tie) == 12, "live zero takes priority over stored leader");
        Set(tie, "_hasLiveLeaderDelta", false);
        tie.CalculateStrategy();
        Check(StintSum(tie) == 13, "stored leader fallback");

        var fallback = typeof(LalaLaunch).GetMethod("PreRaceTimedLaps", BindingFlags.NonPublic | BindingFlags.Static);
        Check((double)fallback.Invoke(null, new object[] { 1199.4, 0.6, 100d }) == 12 &&
            (double)fallback.Invoke(null, new object[] { 1200.6, 0d, 100d }) == 13, "unmatched pre-grid full laps");
    }

    private static void CheckTimedControls(bool verbose)
    {
        // 2250s: 22 laps. P1 adds 28.9 + 10.3 L, player adds 28.9 + 12.3.
        // 3630s: P1 needs 37 laps (38 IMSA). 36 player laps cost 114.15 L.
        // IMSA needs lap 37, including a fourth 25s loss after expiry.
        var controls = new[] {
            (rule: PitServiceRegulation.DefaultSequential, first: 39.45, shortDelta: "2.20 s lost", longDelta: "30.525 s lost",
                shortLeader: 19.6, shortPlayer: 20.6, longLeader: 27.85, longPlayer: 87.075),
            (rule: PitServiceRegulation.ImsaSimultaneous, first: 29.45, shortDelta: "5.55 s lost", longDelta: "8.15 s lost",
                shortLeader: 4.45, shortPlayer: 4.45, longLeader: 92.35, longPlayer: 157.35),
            (rule: PitServiceRegulation.NecSimultaneous, first: 43.90, shortDelta: "3.30 s lost", longDelta: "25.05 s lost",
                shortLeader: 19.2, shortPlayer: 21.2, longLeader: 39.7, longPlayer: 99.15)
        };
        foreach (var control in controls)
        foreach (bool fractional in new[] { false, true })
        {
            var rule = control.rule;
            var p = Plan(10, 3.1, reserve: fractional ? 0.5 : 2, formation: 1,
                reserveLaps: fractional, regulation: rule, tyres: 10, saving: 0.3);
            Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
            Set(p, "_raceMinutes", fractional ? 60.5d : 37.5d);
            Set(p, "_pitLaneTimeLoss", 15d);
            Set(p, "_leaderDeltaSeconds", fractional ? 5d : 0d);
            Set(p, "_timeLossPerLapOfFuelSave", fractional ? "0:01.000" : "0:00.250");
            p.CalculateStrategy();
            if (verbose)
            {
                Console.WriteLine($"{rule} fractional={fractional} fuel={p.TotalFuelNeeded:R} start={p.FirstStintFuel:R} " +
                    $"stops={p.RequiredPitStops} add={p.PlannerNextAddLitres:R} loss={p.FirstStopTimeLoss:R} " +
                    $"leader={p.StrategyLeaderExtraSecondsAfterZero:R} driver={p.StrategyDriverExtraSecondsAfterZero:R} " +
                    $"saved={p.StopsSaved} delta={p.TotalTimeDifference} lapped={p.LastLapsLappedExpected}");
                Console.WriteLine(p.StintBreakdown);
            }
            bool extraStop = fractional && rule == PitServiceRegulation.ImsaSimultaneous;
            string label = rule + (fractional ? " 60.5 min" : " 37.5 min");
            Check(!p.IsValidationMessageVisible && p.RequiredPitStops == (extraStop ? 4 : fractional ? 3 : 2)
                && StintSum(p) == (extraStop ? 37 : fractional ? 36 : 22), label + " distance");
            Check(Math.Abs(p.TotalFuelNeeded - (extraStop ? 117.25 : fractional ? 114.15 : 71.2)) < 1e-9
                && p.FirstStintFuel == 30 && Math.Abs(p.PlannerNextAddLitres - 28.9) < 1e-9, label + " fuel");
            Check(Math.Abs(p.FirstStopTimeLoss - control.first) < 1e-9, label + " service");
            Check(Math.Abs(p.StrategyLeaderExtraSecondsAfterZero - (fractional ? control.longLeader : control.shortLeader)) < 1e-9
                && Math.Abs(p.StrategyDriverExtraSecondsAfterZero - (fractional ? control.longPlayer : control.shortPlayer)) < 1e-9,
                label + " after zero");
            Check(p.StopsSaved == (extraStop ? 1 : 0) && p.TotalTimeDifference == (fractional ? control.longDelta : control.shortDelta),
                label + " comparison");
            // Under NEC the leader's third visit gives back the lap at player L27.
            string events = !fractional ? "None" : rule == PitServiceRegulation.NecSimultaneous ? "L28" : "L19";
            Check(p.LastLapsLappedExpected == (fractional ? 1 : 0) && HasEvents(p, events), label + " lapping");
            Set(p, "_fuelPerLap", 0d);
            p.CalculateStrategy();
            Check(p.IsValidationMessageVisible && p.LastLapsLappedExpected == null, label + " invalidation");
        }
    }

    // Independent linear scan for 1 L/lap, no reserve and 6 s tyres. Clocks end in
    // .25 so half-second crossing times cannot trigger conditional tie coverage.
    private static void CheckTimedGrid()
    {
        int cases = 0;
        foreach (int seconds in new[] { 499, 900, 1199, 1501, 1800, 2400, 3599, 5400 })
        foreach (int delta in new[] { 0, 1, 5, 10, 15, 20 })
        foreach (int tank in new[] { 6, 10, 15, 30 })
        foreach (int lane in new[] { 0, 10, 30, 110 })
        foreach (PitServiceRegulation rule in Enum.GetValues(typeof(PitServiceRegulation)))
        foreach (int formation in new[] { 0, 1 })
        {
            double clock = seconds + 0.25;
            double Service(int litres)
            {
                double fuel = litres / (rule == PitServiceRegulation.NecSimultaneous ? 1d : 2d);
                return lane + (rule == PitServiceRegulation.DefaultSequential ? fuel + 6 : Math.Max(fuel, 6));
            }

            // For each possible distance price full fills plus the last partial fill.
            // An increased last fill can make the previous crossing sufficient.
            (int laps, double finish, int stops, int supply) Scan(int pace, double target)
            {
                for (int n = 1; n <= Math.Ceiling(target / pace); n++)
                {
                    int add = Math.Max(0, n + formation - tank);
                    int full = add / tank, last = add % tank;
                    double time = n * pace + full * Service(tank) + (last == 0 ? 0 : Service(last));
                    if (time < target) continue;
                    bool earlier = last != 1 && time - pace >= target;
                    return (earlier ? n - 1 : n, earlier ? time - pace : time, full + (last > 0 ? 1 : 0), n + formation);
                }
                throw new InvalidOperationException("unreachable scan target");
            }

            var leader = Scan(100 - delta, clock);
            var driver = Scan(100, leader.finish);
            var p = Plan(10, 1, formation: formation, tank: tank, regulation: rule, tyres: 6);
            Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
            Set(p, "_raceMinutes", clock / 60);
            Set(p, "_leaderDeltaSeconds", (double)delta);
            Set(p, "_pitLaneTimeLoss", (double)lane);
            p.CalculateStrategy();
            if (p.IsValidationMessageVisible || StintSum(p) != driver.laps || p.TotalFuelNeeded != driver.supply ||
                p.RequiredPitStops != driver.stops || p.LastLapsLappedExpected != Math.Max(0, leader.laps - driver.laps) ||
                Math.Abs(clock + p.StrategyLeaderExtraSecondsAfterZero - leader.finish) > 1e-7 ||
                !p.StintBreakdown.Contains($"Player {driver.finish:F3}s"))
                throw new InvalidOperationException($"timed grid {clock} {delta} {tank} {lane} {rule} {formation} {p.StintBreakdown}");
            cases++;
        }
        Console.WriteLine("PASS {0} independent timed crossing cases", cases);
    }

    private static void CheckLapping()
    {
        var p = Timed(1800, 5, tank: 100, pace: "1:35.000");
        Set(p, "_fuelSaveTarget", 0.3d);
        Set(p, "_timeLossPerLapOfFuelSave", "0:05.000");
        p.CalculateStrategy();
        Check(p.TotalFuelNeeded == 60 && StintSum(p) == 19 && p.LastLapsLappedExpected == 1 &&
            p.StintBreakdown.Contains("Leader distance: 20 laps | Player distance: 19 laps | Expected laps down: 1") &&
            HasEvents(p, "L18"), "saving overcount and exact timer coverage");
        Set(p, "_timeLossPerLapOfFuelSave", "0:00.000");
        foreach (double saving in new[] { 0.3, 0, 4 })
        {
            Set(p, "_fuelSaveTarget", saving);
            p.CalculateStrategy();
            Check(p.LastLapsLappedExpected == 1 && (p.TotalTimeDifference == "N/A") == (saving == 4),
                "equal, disabled and invalid comparisons " + saving);
        }
        CheckSummary(p);

        var under = Timed(1199.4, 10);
        Check(under.LastLapsLappedExpected == 1 && HasEvents(under, "L9"), "saving undercount");
        Set(under, "_fuelPerLap", 0d);
        under.CalculateStrategy();
        Check(under.LastLapsLappedExpected == null && under.StintBreakdown == "", "clear invalid base");
        Set(under, "_fuelPerLap", 3d);
        Set(under, "_leaderDeltaSeconds", 0d);
        under.CalculateStrategy();
        Check(under.LastLapsLappedExpected == 0 && HasEvents(under, "None"), "recover valid zero");
        Check(Timed(1200, tank: 36).LastLapsLappedExpected == 0, "conditional visit excluded");
        Check(Timed(1050, tank: 30, reserve: 28).LastLapsLappedExpected == null, "failed ledger");
        Check(HasEvents(Timed(2699, 10, tank: 100), "L9, L18, L27"), "three losses");
        Check(HasEvents(Timed(1100.6, 20, 36, 10), "L4, L8"), "leader stops, player does not");

        // Equal pace. Reserve forces a player visit after 10 or 9 laps with a 1 L shortfall.
        var single = Timed(1990, tank: 60, lane: 109.5, reserve: 4);
        var pair = Timed(1990, tank: 60, lane: 209.5, reserve: 7);
        Check(single.LastLapsLappedExpected == 1 && HasEvents(single, "L11"), "service loss");
        Check(pair.LastLapsLappedExpected == 2 && HasEvents(pair, "L10, L10"), "same-lap losses");

        var shortRace = Timed(2400, 6, 15, 20);
        Set(shortRace, "_fuelPerLap", 1d);
        shortRace.CalculateStrategy();
        Check(shortRace.RequiredPitStops == 1 && StintSum(shortRace) == 25 &&
            shortRace.LastLapsLappedExpected == 1 && HasEvents(shortRace, "L16"), "40 minutes");
        var endurance = Plan(10, 1, tank: 40);
        Set(endurance, "_raceBasisMode", FuelCalcs.RaceBasisMode.TimeLimited);
        Set(endurance, "_raceMinutes", 1440d);
        Set(endurance, "_pitLaneTimeLoss", 20d);
        Set(endurance, "_leaderDeltaSeconds", 5d);
        endurance.CalculateStrategy();
        // P1 reaches 40 at player L38 but stops. The deficit returns to one on L39.
        Check(endurance.RequiredPitStops == 21 && StintSum(endurance) == 857 &&
            endurance.LastLapsLappedExpected == 44 && endurance.StintBreakdown.Contains("Leader distance: 901 laps") &&
            HasEvents(endurance, "L19, L41, L57 (+41 further)"), "24h recovered pit-cycle deficit");

        var reset = typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private);
        var scenario = Timed(1199.4, 10);
        Set(scenario, "_storedLeaderDeltaSeconds", 10d);
        reset.Invoke(scenario, null);
        Check(scenario.LastLapsLappedExpected == 1 && scenario.SavingScenario.Down == 1 && HasEvents(scenario, "L9"), "MANUAL survives disconnect");
        Set(scenario, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(scenario, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(scenario, "_isLiveSessionActive", true);
        typeof(FuelCalcs).GetMethod("ClearLiveSnapshotForNewCombination", Private).Invoke(scenario, null);
        Check(scenario.LastLapsLappedExpected == null && scenario.StintBreakdown == "" && scenario.SavingScenario == null, "superseded LIVE combination");

        // A forced refresh can keep exactly the same effective inputs, so no setter triggers a calculation.
        var fallback = Timed(1200);
        Set(fallback, "_planningMode", FuelCalcs.PlanningMode.Live);
        Set(fallback, "_planningSourceMode", FuelCalcs.PlanningSourceMode.LiveSnapshot);
        Set(fallback, "_isLiveSessionActive", true);
        Set(fallback, "_isEstimatedLapTimeManual", true);
        Set(fallback, "_isFuelPerLapManual", true);
        Set(fallback, "_appliedPreset", new RacePreset { RaceMinutes = 20, LegacyMaxFuelLitres = 75 });
        fallback.CalculateStrategy();
        Check(fallback.LastLapsLappedExpected == 0, "valid LIVE preset");
        var refresh = typeof(FuelCalcs).GetMethod("ClearLiveSnapshotForNewCombination", Private);
        refresh.Invoke(fallback, null);
        Check(fallback.LastLapsLappedExpected == 0 && fallback.SavingScenario.Down == 0 && HasEvents(fallback, "None"), "unchanged LIVE fallback");
        Set(fallback, "_appliedPreset", new RacePreset { Type = RacePresetType.LapLimited, RaceLaps = 19, LegacyMaxFuelLitres = 75 });
        fallback.CalculateStrategy();
        refresh.Invoke(fallback, null);
        Check(fallback.LastLapsLappedExpected == 0 && HasEvents(fallback, "None") &&
            fallback.TotalFuelNeeded == 57, "unchanged lap LIVE fallback");
        Set(fallback, "_appliedPreset", null);
        refresh.Invoke(fallback, null);
        Check(fallback.LastLapsLappedExpected == null && fallback.StintBreakdown == "", "lost LIVE fallback");
    }

    private static bool HasEvents(FuelCalcs p, string expected) =>
        p.StintBreakdown.Contains("Predicted laps lost (indicative, completed player laps): " + expected + Environment.NewLine);

    private static void CheckSummary(FuelCalcs p)
    {
        // Exercise the low-level planner snapshot after admission. Direct the writer to a new temporary folder only.
        var runtime = typeof(FuelCalcs).Assembly.GetType("LaunchPlugin.SessionSummaryRuntime");
        var start = runtime.GetMethod("OnRaceSessionStart");
        var field = runtime.GetField("_summary", BindingFlags.NonPublic | BindingFlags.Static);
        var logger = new SessionSummaryLogger(new SessionFileManager());
        string folder = Path.Combine(Path.GetTempPath(), "LalaSummary-" + Guid.NewGuid());
        string file = logger.BuildSummaryFilename(folder);
        try
        {
            foreach (string key in new[] { "positive", "zero", "lap-zero", "lap-positive", "unavailable" })
            {
                object[] args = { key, "Race", "car", "track", "track", "preset", p, true, 30d, 0d };
                start.Invoke(null, args);
                if (key == "positive")
                {
                    Set(p, "_leaderDeltaSeconds", 0d);
                    p.CalculateStrategy();
                    start.Invoke(null, args);
                    Check(p.LastLapsLappedExpected == 0, "planner changed after capture");
                }
                else if (key == "zero")
                {
                    Set(p, "_leaderDeltaSeconds", 5d);
                    Set(p, "_estimatedLapTime", "1:40.000");
                    Set(p, "_raceBasisMode", FuelCalcs.RaceBasisMode.LapLimited);
                    Set(p, "_raceLaps", 19d);
                    p.CalculateStrategy();
                    Check(p.LastLapsLappedExpected == 0 && StintSum(p) == 19 && p.TotalFuelNeeded == 57 &&
                        HasEvents(p, "None"), "correct lap-limited allocation");
                }
                else if (key == "lap-zero")
                {
                    Set(p, "_leaderDeltaSeconds", 10d);
                    p.CalculateStrategy();
                    Check(p.LastLapsLappedExpected == 1, "lap positive CSV input");
                }
                else if (key == "lap-positive")
                {
                    Set(p, "_raceLaps", 0d);
                    p.CalculateStrategy();
                    Check(p.LastLapsLappedExpected == null && p.StintBreakdown == "", "invalid lap CSV input");
                }
                p.FuelSaveTarget = 0.4;
                p.TimeLossPerLapOfFuelSave = "0:04";
                var captured = (SessionSummaryModel)field.GetValue(null);
                captured.CheckeredSeen = true;
                logger.AppendSummaryRow(captured, folder);
            }
            var lines = File.ReadAllLines(file);
            Check(lines.Length == 6 && lines[0].Split(',').Length == 30 &&
                lines[0].Split(',')[11] == "Planner_LapsLappedExpected", "CSV v2 header");
            int row = 1;
            foreach (string value in new[] { "1", "0", "0", "1", "" })
            {
                var cells = lines[row++].Split(',');
                Check(cells.Length == 30 && cells[0] == "v2" && cells[11] == value, "retained CSV [" + value + "]");
            }
        }
        finally
        {
            if (File.Exists(file)) File.Delete(file);
            if (Directory.Exists(folder)) Directory.Delete(folder);
        }
    }

    // Independent integral-litre oracle. With 1 L/lap and no formation, every
    // intermediate add is a full tank. Price the last partial add directly.
    private static void CheckLapGrid()
    {
        int cases = 0;
        foreach (int n in new[] { 5, 9, 10, 11, 19, 37 })
        foreach (int pace in new[] { 60, 80, 90, 95, 99, 100 })
        foreach (int tank in new[] { 4, 9, 10, 20 })
        foreach (int reserve in new[] { 0, 1, 3 })
        foreach (int lane in new[] { 0, 20, 110 })
        foreach (PitServiceRegulation rule in Enum.GetValues(typeof(PitServiceRegulation)))
        {
            double Service(int litres)
            {
                double fuel = litres / (rule == PitServiceRegulation.NecSimultaneous ? 1d : 2d);
                return lane + (rule == PitServiceRegulation.DefaultSequential ? fuel + 6 : Math.Max(fuel, 6));
            }
            int Visits(int supply) => (supply - 1) / tank;
            double Delay(int supply)
            {
                int count = Visits(supply);
                return count == 0 ? 0 : (count - 1) * Service(tank) + Service(supply - count * tank);
            }
            double target = n * pace + Delay(n);
            // Linear search, followed by the first eligible crossing after the last visit.
            int funded = 1;
            while (funded < n && funded * 100 + Delay(funded + reserve) < target) funded++;
            int stops = Visits(funded + reserve);
            int First(int distance)
            {
                int last = stops * tank;
                if (stops > 0 && distance <= last)
                    last = distance - Math.Min((distance - last + tank) / 2, tank - reserve);
                return Math.Max(last + 1, (int)Math.Ceiling((target - Delay(distance + reserve)) / 100));
            }
            int laps = First(funded);
            bool conditional = false;
            if (laps < n && laps * 100 + Delay(funded + reserve) == target && laps == funded)
            {
                conditional = Visits(funded + reserve + 1) > stops;
                if (!conditional && First(funded + 1) == laps) funded++;
            }
            var p = Plan(n, 1, reserve, tank: tank, regulation: rule, tyres: 6);
            Set(p, "_leaderDeltaSeconds", 100d - pace);
            Set(p, "_pitLaneTimeLoss", (double)lane);
            p.CalculateStrategy();
            if (p.IsValidationMessageVisible || StintSum(p) != laps || p.TotalFuelNeeded != funded + reserve ||
                p.RequiredPitStops != stops || p.LastLapsLappedExpected != n - laps ||
                p.StintBreakdown.Contains("Conditional") != conditional ||
                !p.StintBreakdown.Contains($"P1 {target:F3}s") ||
                !p.StintBreakdown.Contains($"Player {laps * 100 + Delay(funded + reserve):F3}s"))
                throw new InvalidOperationException($"lap grid {n} {pace} {tank} {reserve} {lane} {rule} expected {laps}/{funded}/{stops} {p.ValidationMessage} {p.StintBreakdown}");
            cases++;
        }
        Console.WriteLine("PASS {0} independent lap-limited crossing cases", cases);
    }

    private static void CheckLapFinishes()
    {
        // Independently priced Task 008 controls. All times are seconds, player pace 100.
        FuelCalcs Race(int n, double leader, int laps, double total, int stops, double tank = 75,
            double reserve = 0, double lane = 0, double burn = 3, double formation = 0,
            PitServiceRegulation rule = PitServiceRegulation.DefaultSequential, double tyres = 0)
        {
            var p = Plan(n, burn, reserve, formation, tank, regulation: rule, tyres: tyres, saving: 0.3);
            Set(p, "_leaderDeltaSeconds", 100 - leader);
            Set(p, "_pitLaneTimeLoss", lane);
            p.CalculateStrategy();
            string label = $"N{n} P1 {leader} tank {tank} {rule}";
            Check(!p.IsValidationMessageVisible && StintSum(p) == laps && p.LastLapsLappedExpected == n - laps &&
                Math.Abs(p.TotalFuelNeeded - total) < 1e-8 && p.RequiredPitStops == stops &&
                p.FirstStintFuel == Math.Min(total, tank), label + " " + p.ValidationMessage);
            Check(p.StrategyLeaderExtraSecondsAfterZero == 0 && p.StrategyDriverExtraSecondsAfterZero == 0 &&
                p.LiveDriverExtraSecondsAfterZero == 0 && p.ExtraTimeAfterLeader == "N/A" &&
                !p.StintBreakdown.Contains("After zero") &&
                (int)typeof(FuelCalcs).GetProperty("TimedFuelLaps", Private).GetValue(p) == 0, label + " timed leakage");
            return p;
        }

        Race(19, 100, 19, 57, 0);
        Race(19, 99, 19, 57, 0);
        var defect = Race(19, 95, 19, 57, 0);
        Check(HasEvents(defect, "None") && defect.StintBreakdown.Contains("P1 1805.000s") &&
            defect.StintBreakdown.Contains("Player 1900.000s"), "19 lap reproduction");
        var down = Race(19, 90, 18, 54, 0);
        Check(HasEvents(down, "L9"), "one loss");
        Check(HasEvents(Race(19, 80, 16, 48, 0), "L4, L8, L12"), "three losses");
        Race(19, 105, 19, 57, 0);
        Race(1, 50, 1, 3, 0);
        Check(HasEvents(Race(100, 80, 81, 243, 8, 30), "L4, L8, L12 (+16 further)"), "long losses");
        Race(100, 60, 61, 183, 6, 30);
        Check(HasEvents(Race(500, 95, 476, 1428, 47, 30), "L21, L41, L60 (+21 further)"), "endurance");
        Check(HasEvents(Race(901, 95, 857, 857, 21, 40, lane: 20, burn: 1),
            "L19, L41, L57 (+41 further)"), "temporary L38 loss recovered");
        Check(HasEvents(Race(20, 100, 18, 61, 1, 60, 7, 209.5), "L10, L10"), "two losses together");

        // Synthetic later P1 service. The player wins at N even if the target remains ahead.
        var capped = typeof(FuelCalcs).GetMethod("SolveCrossing", Private).Invoke(defect,
            new object[] { 1010d, 100d, 3d, 0d, 30d, 0d, false, 10 });
        Check((int)capped.GetType().GetField("PlayerLaps").GetValue(capped) == 10 &&
            (double)capped.GetType().GetField("TotalTime").GetValue(capped) == 1000, "winning cap");

        Check(!Race(10, 100, 10, 30, 0, 30).StintBreakdown.Contains("Conditional"), "no N+1");
        var tie = Race(10, 90, 9, 30, 0, 30);
        Check(tie.StintBreakdown.Contains("Funded distance: 10 laps") && HasEvents(tie, "L9"), "lapped tie");
        Race(10, 90.001, 10, 30, 0);
        Race(10, 89.999, 9, 27, 0);
        Race(10, 90.00000000005, 9, 30, 0);
        Race(10, 90.0000000002, 10, 30, 0);
        Race(10, 89.9999999998, 9, 27, 0);
        var conditional = Race(10, 89.85, 9, 27, 0, 27);
        Check(conditional.StintBreakdown.Contains("Conditional if extended: 10 laps, 30.00 L total, 1 stop" + Environment.NewLine) &&
            conditional.PlannerNextAddLitres == 0 && conditional.FirstStopTimeLoss == 0, "conditional only");
        Race(10, 90, 10, 30, 1, 27);
        Race(20, 95, 19, 60, 1, 30);
        var surplus = Race(16, 81, 13, 42, 1, 30);
        Check(surplus.PlannerNextAddLitres == 12 && surplus.StintBreakdown.Contains("Player 1306.000s") &&
            surplus.StintBreakdown.Contains("coverage 3.00 L") && surplus.SavingScenario.Laps == 14 && surplus.NetSeconds == null,
            "larger fill and saving replay");

        Race(19, 95, 19, 57, 0, 57);
        var single = Race(19, 95, 19, 57, 1, 54);
        Check(single.PlannerNextAddLitres == 3 && single.FirstStopTimeLoss == 1.5, "one extra visit");
        var two = Race(19, 95, 19, 57, 2, 27);
        Ledger(Race(19, 95, 19, 58.9, 2, 30, burn: 3.1), 3.1m, "9+9+1", "27.9,1");
        Ledger(Race(19, 95, 19, 58, 1, 30, formation: 1), 3m, "9+10", "28", formation: 1);
        Check(HasEvents(Race(19, 96, 18, 60, 1, 57, 6, 30), "L17"), "reserve delay");
        var one = Race(19, 95.1, 18, 72, 1, 36, 18);
        Check(HasEvents(one, "L18") && one.PlannerNextAddLitres == 36, "remove excessive stop");
        CheckOverrides(one, two);
        CheckLapAdvice(Race(19, 90, 18, 55, 1, 30, formation: 1), 18);
        // P1 1305.5 s, player L13 1306.5 s after the 13 L fill. Advice must fund L14.
        CheckLapAdvice(Race(16, 81, 13, 43, 1, 30, formation: 1), 14);
        Race(12, 90, 11, 33, 0, 33, lane: 15);
        foreach (var item in new[] {
            (PitServiceRegulation.DefaultSequential, 39.45, "3657.850", "L19"),
            (PitServiceRegulation.ImsaSimultaneous, 29.45, "3627.350", "L19"),
            (PitServiceRegulation.NecSimultaneous, 43.90, "3669.700", "L28") })
        {
            var p = Race(37, 95, 36, 114.15, 3, 30, 1.55, 15, 3.1, 1, item.Item1, 10);
            Check(Math.Abs(p.FirstStopTimeLoss - item.Item2) < 1e-8 && HasEvents(p, item.Item4) &&
                p.StintBreakdown.Contains("P1 " + item.Item3 + "s (4 stops)"), "independent service " + item.Item1);
        }

        foreach (double save in new[] { 0, 0.3, 4 })
        {
            Set(down, "_fuelSaveTarget", save);
            down.CalculateStrategy();
            Check(down.LastLapsLappedExpected == 1 && HasEvents(down, "L9") &&
                (down.TotalTimeDifference == "N/A") == (save == 4), "base ownership");
        }
        Set(down, "_storedLeaderDeltaSeconds", 10d);
        typeof(FuelCalcs).GetMethod("ResetSnapshotDisplays", Private).Invoke(down, null);
        Check(down.LastLapsLappedExpected == 1 && down.TotalFuelNeeded == 54, "MANUAL lap retention");
        foreach (double invalid in new[] { -1, 0, 19.5, double.NaN, double.NegativeInfinity, double.PositiveInfinity, 100001, 1e20 })
        {
            Set(defect, "_raceLaps", invalid);
            defect.CalculateStrategy();
            Check(defect.IsValidationMessageVisible && defect.TotalFuelNeeded == 0 && defect.RequiredPitStops == 0 &&
                defect.LastLapsLappedExpected == null && defect.StintBreakdown == "" &&
                (int)typeof(FuelCalcs).GetProperty("FundedRaceLaps", Private).GetValue(defect) == 0, "reject " + invalid);
        }
        Set(defect, "_raceLaps", 19d);
        defect.CalculateStrategy();
        Check(defect.LastLapsLappedExpected == 0 && defect.TotalFuelNeeded == 57, "recovered lap plan");
        CheckPreRaceFormation(Race(19, 90, 18, 55, 0, formation: 1), 54, 18);
        CheckPreRaceFormation(Race(10, 90, 9, 31, 0, formation: 1), 30, 10);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var limit = Plan(100000, 3, tank: 30);
        watch.Stop();
        Check(limit.TotalFuelNeeded == 300000 && limit.RequiredPitStops == 9999 && limit.LastLapsLappedExpected == 0,
            "100,000 lap boundary");
        Console.WriteLine("100,000 laps / 9,999 visits: {0} ms", watch.ElapsedMilliseconds);
    }

    private static void CheckLapAdvice(FuelCalcs p, int funded)
    {
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(p);
        Set(owner, "<FuelCalculator>k__BackingField", p);
        Set(p, "_selectedCarProfile", new CarProfile { ProfileName = "test car" });
        Set(p, "_lastLoadedTrackKey", "track");
        var update = typeof(LalaLaunch).GetMethod("UpdatePreRaceOutputs", Private);
        var snapshotType = update.GetParameters()[16].ParameterType;
        var live = Activator.CreateInstance(snapshotType);
        void Live(string name, object value) => snapshotType.GetField(name).SetValue(live, value);
        Set(p, "_isTrackConditionManualOverride", true);
        Live("LiveCar", "test car");
        Live("LiveTrack", "track");
        Live("HasLiveBasis", true);
        Live("HasLiveRaceLength", true);
        Live("LiveRaceLengthValue", p.RaceLaps);
        var engineType = typeof(FuelCalcs).Assembly.GetType("LaunchPlugin.PitFuelControlEngine");
        var engine = FormatterServices.GetUninitializedObject(engineType);
        Set(owner, "_pitFuelControlEngine", engine);
        foreach (string source in new[] { "Norm", "Push", "Save" })
        {
            var prop = engineType.GetProperty("Source");
            prop.SetValue(engine, Enum.Parse(prop.PropertyType, source));
            double burn = source == "Norm" ? 3 : source == "Push" ? 3.06 : 2.91;
            void Verify(int distance, bool wet = false)
            {
                update.Invoke(owner, new object[] { null, 30d, 0d, 0d, (long)p.RaceLaps, 0d, 3d, 30d, 30d,
                    false, false, true, false, 2, true, wet, live });
                Check(owner.PreRace_TotalFuelNeeded == distance * 3 + 1 &&
                    Math.Abs(owner.StrategyDash_NextRefuelTargetLitres - (distance * burn + 1 - 30)) < 1e-8,
                    $"PreRace {source} {distance} {owner.PreRace_TotalFuelNeeded} {owner.StrategyDash_NextRefuelTargetLitres}");
            }
            Verify(funded);
            p.FuelSaveTarget = 0.25;
            p.TimeLossPerLapOfFuelSave = source == "Push" ? "invalid" : "0:00.400";
            Verify((int)p.RaceLaps, wet: true);
            Live("LiveCar", "other");
            Verify((int)p.RaceLaps);
            Live("LiveCar", "test car");
            Live("LiveBasisIsTimeLimited", true);
            Verify((int)p.RaceLaps);
            Live("LiveBasisIsTimeLimited", false);
            Live("LiveTrack", "other");
            Verify((int)p.RaceLaps);
            Live("LiveTrack", "track");
            Live("LiveRaceLengthValue", p.RaceLaps + 0.5);
            Verify((int)p.RaceLaps);
            Live("LiveRaceLengthValue", p.RaceLaps);
            Verify(funded);
            p.FuelPerLapText = "0";
            Verify((int)p.RaceLaps);
            p.FuelPerLapText = "3";
            Verify(funded);
        }
    }

    private static void CheckOverrides(FuelCalcs one, FuelCalcs two)
    {
        // Supply an isolated snapshot to the real engine. No command sender or SimHub access.
        var assembly = typeof(FuelCalcs).Assembly;
        var type = assembly.GetType("LaunchPlugin.PitFuelControlEngine");
        var snapshotType = assembly.GetType("LaunchPlugin.PitFuelControlSnapshot");
        var snapshot = Activator.CreateInstance(snapshotType);
        var provider = System.Linq.Expressions.Expression.Lambda(
            System.Linq.Expressions.Expression.Constant(snapshot, snapshotType)).Compile();
        foreach (string source in new[] { "Push", "Norm", "Save" })
        {
            var engine = Activator.CreateInstance(type, provider, null, null, null, null);
            type.GetProperty("Source").SetValue(engine, Enum.Parse(type.GetProperty("Source").PropertyType, source));
            snapshotType.GetField("MaxTankLitres").SetValue(snapshot, 30d);
            snapshotType.GetField("TankSpaceLitres").SetValue(snapshot, 22d);
            snapshotType.GetField("Target" + source + "Litres").SetValue(snapshot, 4d);
            foreach (var plan in new[] { one, two, one })
            {
                snapshotType.GetField("StopsRequiredToEnd").SetValue(snapshot, (double)plan.RequiredPitStops);
                int target = (int)type.GetMethod("ComputeRoundedTargetLitres", Private).Invoke(engine, null);
                Check((bool)type.GetProperty("OverrideActive").GetValue(engine) == (plan == two) &&
                    target == (plan == two ? 22 : 4), source + " override " + target);
            }
        }
    }

    private static void CheckSimulator()
    {
        int before = passed;
        bool Near(double? value, double expected) => value.HasValue && Math.Abs(value.Value - expected) < 1e-7;
        var p = Plan(11, 3, saving: 0.30);
        var first = p.StandardScenario;
        p.TimeLossPerLapOfFuelSave = "0:00.250";
        Check(first.Supplied == 33 && first.Stops == 1 && Near(p.SavingScenario.Start, 29.7)
            && p.SavingScenario.Stops == 0 && Near(p.SavingScenario.Drive - first.Drive, 2.75)
            && Near(first.Pit - p.SavingScenario.Pit, 1.5) && Near(p.NetSeconds, 1.25)
            && Near(p.BreakEvenSeconds, 1.5 / 11) && p.SimulatorSummary.Contains("1 fewer stop"), "11 lap verdict");
        p.TimeLossPerLapOfFuelSave = "0:00,136";
        Check(Near(p.NetSeconds, -0.004), "just below break-even");
        p.TimeLossPerLapOfFuelSave = "0:00.137";
        Check(Near(p.NetSeconds, 0.007), "just above break-even");
        p.TimeLossPerLapOfFuelSave = "0:00";
        Check(Near(p.NetSeconds, -1.5), "explicit zero");
        foreach (var input in new[] { "", " ", "0:", "-0:00.100", "0:60", "0:00.", "NaN", "Infinity", "999:99", null })
        {
            p.TimeLossPerLapOfFuelSave = input;
            Check(p.SavingScenario == null && p.StandardScenario == first && p.NetSeconds == null &&
                p.BreakEvenSeconds == null && p.SimulatorNotice.Length > 0, "withdraw penalty " + input);
        }
        p.TimeLossPerLapOfFuelSave = "0:00.000";
        foreach (double invalid in new[] { -1, double.NaN, double.PositiveInfinity, 1.1 })
        {
            p.FuelSaveTarget = invalid;
            Check(p.SavingScenario == null && p.StandardScenario == first, "invalid saving " + invalid);
        }
        foreach (double target in new[] { 0.5, 0.6 })
            Check(Plan(11, 0.5, saving: target).SavingScenario == null, "nonpositive burn");
        Set(p, "_raceLaps", 0d);
        p.CalculateStrategy();
        Check(p.StandardScenario == null && p.SavingScenario == null && !p.NetSeconds.HasValue, "invalid base");

        foreach (double tank in new[] { 29.69, 29.70, 29.71, 29.99, 30, 30.01, 32.99, 33, 33.01 })
        {
            var t = Plan(11, 3, tank: tank, saving: 0.3);
            Check(Near(t.StandardScenario.Pit, Math.Max(0, 33 - tank) / 2) &&
                Near(t.SavingScenario.Pit, Math.Max(0, 29.7 - tank) / 2) &&
                t.SavingScenario.Stops == (tank < 29.7 ? 1 : 0), "adjacent capacity " + tank);
        }
        var multi = Plan(21, 3, saving: 0.3);
        Check(multi.StopsSaved == 1 && Near(multi.StandardScenario.Pit, 16.5) &&
            Near(multi.SavingScenario.Pit, 13.35) && Near(multi.NetSeconds, -3.15), "carry 0.3 then add 26.7");
        var reserve = Plan(11, 3, 1, 1, reserveLaps: true, saving: 0.3);
        Check(Near(reserve.StandardScenario.Supplied, 37) && Near(reserve.SavingScenario.Supplied, 33.4) &&
            Near(reserve.SavingScenario.Pit, 1.7) && Near(reserve.SavingScenario.Reserve, 2.7), "converted reserve and formation");
        Check(Near(Plan(11, 3, 3, 1, saving: 0.3).SavingScenario.Supplied, 33.7), "fixed reserve");

        foreach (var control in new[] {
            (PitServiceRegulation.DefaultSequential, 2d, 10d, 8.2),
            (PitServiceRegulation.ImsaSimultaneous, 2d, 8d, 7d),
            (PitServiceRegulation.ImsaSimultaneous, 4d, 9d, 9d),
            (PitServiceRegulation.NecSimultaneous, 2d, 11d, 7.4) })
        {
            var service = Plan(12, 3, regulation: control.Item1, tyres: control.Item2, saving: 0.3);
            Set(service, "_pitLaneTimeLoss", 5d);
            service.CalculateStrategy();
            Check(Near(service.StandardScenario.Pit, control.Item3) && Near(service.SavingScenario.Pit, control.Item4),
                "overlap " + control.Item1);
            Set(service, "_pitLaneTimeLoss", 0d);
            Set(service, "_strategyTyresExpected", false);
            Set(service, "_conditionRefuelBaseSeconds", 1d);
            Set(service, "_conditionRefuelSecondsPerLiter", 0.5d);
            Set(service, "_conditionRefuelSecondsPerSquare", 0.01d);
            service.CalculateStrategy();
            int factor = control.Item1 == PitServiceRegulation.NecSimultaneous ? 2 : 1;
            Check(Near(service.StandardScenario.Pit, 1 + factor * 3.36) &&
                Near(service.SavingScenario.Pit, 1 + factor * 1.2576), "nonlinear " + control.Item1);
        }

        FuelCalcs Alternative(double expiry, double delta = 0, double tank = 30)
        {
            var result = Timed(expiry, delta, tank);
            result.FuelSaveTarget = 0.3;
            return result;
        }
        var early = Alternative(1099);
        Check(early.StandardScenario.Elapsed == 1101.5 && early.SavingScenario.Elapsed == 1100 &&
            early.SavingScenario.Laps == 11 && Near(early.NetSeconds, -1.5), "effective P1");
        Check(Alternative(1101).SavingScenario.Laps == 12, "pre-zero does not win");
        foreach (double offset in new[] { -0.000001, 0, 5e-10, 0.000001 })
        {
            var boundary = Alternative(1100 + offset);
            Check(boundary.SavingScenario.Laps == (offset > 1e-9 ? 12 : 11) &&
                (boundary.SavingScenario.Notes.Contains("If extended") == (Math.Abs(offset) < 1e-9)),
                "effective expiry " + offset);
        }
        var uncertain = Alternative(1100);
        Check(uncertain.SavingScenario.Laps == 11 && uncertain.NetSeconds == null &&
            uncertain.BreakEvenSeconds == null && uncertain.SimulatorNotice.Contains("uncertain"), "disputed extension");
        var behind = Alternative(1199, 5, 75);
        Check(behind.SavingScenario.Laps == 13 && behind.SavingScenario.Down == 0,
            "L12 at 1200 after expiry cannot beat P1 L13 at 1235");
        behind.TimeLossPerLapOfFuelSave = "0:03";
        Check(behind.SavingScenario.Laps == 12 && behind.SavingScenario.Down == 1 &&
            behind.NetSeconds == null && behind.BreakEvenSeconds == null, "timed loss");
        var expiryTie = Alternative(1200, tank: 36);
        expiryTie.TimeLossPerLapOfFuelSave = "0:00.250";
        Check(expiryTie.StandardScenario.Funded == 12 && expiryTie.StandardScenario.Notes.Contains("39 L") &&
            expiryTie.SavingScenario.Funded == 13 && Near(expiryTie.SavingScenario.Supplied, 35.1) &&
            Near(expiryTie.NetSeconds, 3) && expiryTie.SimulatorNotice.Contains("Nominal"), "different timed cover");
        var tied = Plan(10, 3, tank: 27, saving: 0.3);
        Set(tied, "_leaderDeltaSeconds", 10.15);
        tied.CalculateStrategy();
        Check(tied.StandardScenario.Laps == 9 && tied.StandardScenario.Funded == 9 &&
            tied.SavingScenario.Laps == 9 && tied.SavingScenario.Funded == 10 &&
            tied.SavingScenario.Notes.Contains("L9") && tied.StandardScenario.Notes.Contains("1 stop"), "lapped tie");
        var lost = Plan(19, 3, tank: 75, saving: 0.3);
        Set(lost, "_leaderDeltaSeconds", 5d);
        lost.CalculateStrategy();
        lost.TimeLossPerLapOfFuelSave = "0:00.300";
        Check(lost.SavingScenario.Down == 1 && lost.StandardScenario.Down == 0 && lost.NetSeconds == null &&
            lost.BreakEvenSeconds == null && lost.SimulatorSummary.Contains("5.40 L") &&
            lost.SimulatorSummary.Contains("3.00 L") && lost.SimulatorNotice.Contains("1 fewer lap"), "distance attribution");
        var gained = Plan(16, 3, saving: 0.3);
        Set(gained, "_leaderDeltaSeconds", 19d);
        gained.CalculateStrategy();
        Check(gained.StandardScenario.Down == 3 && gained.SavingScenario.Down == 2 &&
            gained.SavingScenario.Laps == 14 && gained.NetSeconds == null && gained.BreakEvenSeconds == null &&
            gained.SimulatorNotice.Contains("1 additional lap"), "prevented deficit");

        // Compare real handoff values and require no Standard publication on simulator edits.
        var stable = Timed(1200.6, tank: 36, lane: 10);
        string Authoritative() => string.Join("|", stable.TotalFuelNeeded, stable.RequiredPitStops, stable.FirstStintFuel,
            stable.PlannerNextAddLitres, stable.FirstStopTimeLoss, stable.LastLapsLappedExpected, stable.StintBreakdown,
            stable.StrategyLeaderExtraSecondsAfterZero, stable.StrategyDriverExtraSecondsAfterZero, stable.LiveDriverExtraSecondsAfterZero,
            stable.ExtraTimeAfterLeader, stable.IsPlannerDirty,
            typeof(FuelCalcs).GetProperty("FundedRaceLaps", Private).GetValue(stable),
            typeof(FuelCalcs).GetProperty("TimedFuelLaps", Private).GetValue(stable));
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(stable);
        var read = typeof(LalaLaunch).GetMethod("LoadSettings", Private);
        var write = typeof(LalaLaunch).GetMethod("SaveSettings", Private);
        Set(owner, "_settingsGate", new object());
        string path = PluginStorage.GetPluginFilePath("GlobalSettings.json");
        try
        {
            File.WriteAllText(path, "{\"SchemaVersion\":2}");
            void Reload() => Set(owner, "<Settings>k__BackingField", read.Invoke(owner, null));
            Reload();
            Check(!stable.IsSimulatorExpanded, "existing configuration starts collapsed");
            foreach (bool expanded in new[] { true, false })
            {
                stable.IsSimulatorExpanded = expanded;
                stable.FuelSaveTarget = 0.45;
                stable.TimeLossPerLapOfFuelSave = "0:01.234";
                stable.RefreshPlannerView();
                write.Invoke(owner, null);
                Reload();
                var json = File.ReadAllText(path);
                Check(stable.IsSimulatorExpanded == expanded && !stable.IsPlannerDirty &&
                    json.Contains("FuelSimulatorExpanded") && !json.Contains("FuelSaveTarget") &&
                    !json.Contains("TimeLossPerLapOfFuelSave") && !json.Contains("SavingScenario") &&
                    !json.Contains("0:01.234"), "global preference only " + expanded);
            }
        }
        finally { File.Delete(path); }
        string baseline = Authoritative();
        var standard = stable.StandardScenario;
        bool published = false;
        stable.PropertyChanged += (s, e) => published |= e.PropertyName == "TotalFuelNeeded" ||
            e.PropertyName == "RequiredPitStops" || e.PropertyName == "StintBreakdown";
        for (int i = 0; i < 15; i++)
        {
            stable.FuelSaveTarget = i * 0.05;
            stable.TimeLossPerLapOfFuelSave = i % 2 == 0 ? "0:00.500" : "invalid";
            stable.IsSimulatorExpanded = !stable.IsSimulatorExpanded;
            Check(!published && standard == stable.StandardScenario && baseline == Authoritative(), "passive edit " + i);
        }
        var endurance = Plan(100000, 3, tank: 30);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 1; i <= 5; i++) endurance.FuelSaveTarget = i * 0.05;
        watch.Stop();
        Check(endurance.RequiredPitStops == 9999 && endurance.SavingScenario.ElapsedTime.StartsWith("2815:") &&
            endurance.SavingScenario.Laps == 100000, "endurance hours and isolation");
        Console.WriteLine("100,000 laps / five simulator edits: {0} ms", watch.ElapsedMilliseconds);
        Console.WriteLine("PASS {0} simulator checks", passed - before);

        // Independent equal-pace oracle. Small penalties cannot cost a lap
        // over this range. Whole stints determine visits, then price each fill.
        int cases = 0;
        foreach (int laps in new[] { 1, 10, 11, 12, 19, 21, 25, 37 })
        foreach (int tank in new[] { 27, 30, 33, 60 })
        foreach (int reduction in new[] { 0, 1, 3, 5, 10 })
        foreach (int ms in new[] { 0, 250, 500 })
        foreach (PitServiceRegulation rule in Enum.GetValues(typeof(PitServiceRegulation)))
        {
            (int visits, double pit) Price(int tenths)
            {
                int full = tank * 10 / tenths;
                int visits = (laps - 1) / full;
                double pit = 0;
                for (int i = 1; i <= visits; i++)
                {
                    int add = i < visits ? full * tenths : laps * tenths - tank * 10 - (i - 1) * full * tenths;
                    double pour = add / (rule == PitServiceRegulation.NecSimultaneous ? 10d : 20d);
                    pit += rule == PitServiceRegulation.DefaultSequential ? pour + 4 : Math.Max(pour, 4);
                }
                return (visits, pit);
            }
            var a = Price(30);
            var b = Price(30 - reduction);
            var result = Plan(laps, 3, tank: tank, regulation: rule, tyres: 4, saving: reduction / 10d);
            result.TimeLossPerLapOfFuelSave = "0:00." + ms.ToString("000");
            if (result.SavingScenario.Laps != laps || result.SavingScenario.Funded != laps ||
                !Near(result.SavingScenario.Supplied, laps * (30 - reduction) / 10d) ||
                result.StopsSaved != a.visits - b.visits || !Near(result.SavingScenario.Pit, b.pit) ||
                !Near(result.NetSeconds, laps * ms / 1000d + b.pit - a.pit) ||
                !Near(result.BreakEvenSeconds, (a.pit - b.pit) / laps))
                throw new InvalidOperationException($"simulator grid {laps}/{tank}/{reduction}/{ms}/{rule}");
            cases++;
        }
        Console.WriteLine("PASS {0} independent simulator comparisons", cases);
    }

    private static void CheckStints()
    {
        var shortPlan = Plan(19, 3.1);
        var excess = Plan(21, 3.1);
        decimal supplied = (decimal)excess.FirstStintFuel;
        foreach (Match m in Regex.Matches(excess.StintBreakdown, @"Add ([\d.]+) litres"))
            supplied += decimal.Parse(m.Groups[1].Value);
        Console.WriteLine("19-lap coverage {0}, 21-lap supply {1} L", StintSum(shortPlan), supplied);
        Check(supplied == 65.1m, "excess supply");
        Check(StintSum(shortPlan) == 19, "missing lap");

        Ledger(Plan(10, 3), 3m, "10", "");
        Ledger(Plan(11, 3), 3m, "10+1", "3");
        Ledger(Plan(19, 3), 3m, "10+9", "27");
        Ledger(Plan(20, 3), 3m, "10+10", "30");
        Ledger(Plan(21, 3), 3m, "10+10+1", "30,3");
        Ledger(shortPlan, 3.1m, "9+9+1", "27.9,1");
        Ledger(excess, 3.1m, "9+9+3", "27.9,7.2");
        Ledger(Plan(10, 2.999), 2.999m, "10", "");
        Ledger(Plan(10, 3.001), 3.001m, "9+1", "0.01");
        Ledger(Plan(11, 3, 3, 1), 3m, "9+2", "7", 3, 1);
        Ledger(Plan(11, 3, 1, 1, reserveLaps: true), 3m, "9+2", "7", 3, 1);
        Ledger(Plan(19, 3, 6), 3m, "10+5+4", "30,3", 6);
        Ledger(Plan(18, 3, 9), 3m, "10+4+4", "30,3", 9);
        Ledger(Plan(19, 3, 24), 3m, "10+7+2", "30,21", 24);
        Ledger(Plan(10, 3, 3), 3m, "5+5", "3", 3);
        Ledger(Plan(11, 3, 27), 3m, "10+1", "30", 27);
        Ledger(Plan(9, 3, 3, 1), 3m, "5+4", "1", 3, 1);
        Ledger(Plan(28, 3.1), 3.1m, "9+9+9+1", "27.9,27.9,1");
        Ledger(Plan(27, 3.1), 3.1m, "9+9+9", "27.9,25.8");
        Ledger(Plan(19, 3.1, 3.1), 3.1m, "9+9+1", "27.9,4.1", 3.1m);
        Ledger(Plan(10, 3, formation: 27), 3m, "1+9", "27", formation: 27);
        Ledger(Plan(8, 3, 3, 1), 3m, "8", "", 3, 1);
        Ledger(Plan(2, 3, tank: 3), 3m, "1+1", "3", tank: 3);
        Ledger(Plan(2, 3, intent: 2), 3m, "2", ""); // Intent does not force a stop.
        Ledger(Plan(10, 3, tank: 29.99), 3m, "9+1", "0.01", tank: 29.99m);
        Ledger(Plan(20, 2.9, tank: 29), 2.9m, "10+10", "29", tank: 29);

        foreach (var invalid in new[] { Plan(3, 3, tank: 2.999), Plan(11, 3, 27.001),
            Plan(11, 3, formation: 27.001), Plan(10.5, 3), Plan(1, 3, 1, 27) })
            Check(invalid.IsValidationMessageVisible && invalid.TotalFuelNeeded == 0 &&
                invalid.RequiredPitStops == 0 && invalid.FirstStopTimeLoss == 0 &&
                invalid.PlannerNextAddLitres == 0 && invalid.FirstStintFuel == 0 &&
                invalid.StintBreakdown == "" && invalid.TotalTimeDifference == "N/A", "infeasible plan");
        Set(shortPlan, "_raceLaps", 19.5);
        shortPlan.CalculateStrategy();
        Check(shortPlan.IsValidationMessageVisible && !shortPlan.IsPitstopRequired &&
            shortPlan.FirstStopTimeLoss == 0 && shortPlan.StintBreakdown == "", "stale output");
        Set(shortPlan, "_raceLaps", 19d);
        shortPlan.CalculateStrategy();
        Check(!shortPlan.IsValidationMessageVisible && shortPlan.RequiredPitStops == 2, "recovery");

        var saving = Plan(19, 3.1, saving: 0.1);
        Check(saving.StopsSaved == 1 && saving.TotalTimeDifference == "0.95 s saved",
            "saving crosses capacity " + saving.TotalTimeDifference);
        Check(excess.StopsSaved == 0 && excess.TotalTimeDifference == "No time difference", "identical plans");
        var savingReserve = Plan(19, 3, 2, reserveLaps: true, saving: 0.2);
        // At 2.8 L/lap the last nine laps plus two reserve laps still need 30.8 L.
        Check(savingReserve.StopsSaved == 0 && savingReserve.TotalTimeDifference == "2.10 s saved",
            "reserve conversion per plan " + savingReserve.TotalTimeDifference);
        CheckPreRaceFormation();
        foreach (var rule in new[] { PitServiceRegulation.DefaultSequential,
            PitServiceRegulation.ImsaSimultaneous, PitServiceRegulation.NecSimultaneous })
        {
            var p = Plan(21, 3.1, regulation: rule, tyres: 10);
            double first = rule == PitServiceRegulation.DefaultSequential ? 23.95 :
                rule == PitServiceRegulation.ImsaSimultaneous ? 13.95 : 27.9;
            string second = rule == PitServiceRegulation.DefaultSequential ? "13.6" : "10.0";
            Check(Math.Abs(p.FirstStopTimeLoss - first) < 1e-9 &&
                p.StintBreakdown.Contains("STOP 2:   Est " + second + "s"), rule + " " + p.StintBreakdown);
        }
    }

    // Independent shortest path over possible pit laps, in integer millilitres.
    // A direct edge from start to finish must pay both allowances.
    private static void CheckMinimumStops()
    {
        int cases = 0, feasible = 0;
        foreach (int burn in new[] { 2999, 3000, 3001, 3100, 30000, 31000 })
        foreach (int formation in new[] { 0, 1000, 27000, 30000 })
        foreach (int reserve in new[] { 0, 1000, 3000, 6000, 27000, 27001 })
        for (int laps = 1; laps <= 35; laps++)
        {
            var stints = new int[laps + 1];
            for (int end = 1; end <= laps; end++)
            {
                stints[end] = laps + 1;
                for (int start = 0; start < end; start++)
                {
                    int load = (end - start) * burn + (start == 0 ? formation : 0) + (end == laps ? reserve : 0);
                    if (load <= 30000)
                        stints[end] = Math.Min(stints[end], stints[start] + 1);
                }
            }
            var p = Plan(laps, burn / 1000d, reserve / 1000d, formation / 1000d);
            bool possible = stints[laps] <= laps;
            if (possible) feasible++;
            if (p.IsValidationMessageVisible == possible ||
                (possible && (p.RequiredPitStops != stints[laps] - 1 || StintSum(p) != laps)))
                throw new InvalidOperationException($"Distance {laps}, burn {burn}, formation {formation}, reserve {reserve}: {p.ValidationMessage} {p.StintBreakdown}");
            cases++;
        }
        Console.WriteLine("PASS {0} minimum-stop cases ({1} feasible, {2} infeasible)", cases, feasible, cases - feasible);
    }

    private static void CheckPreRaceFormation(FuelCalcs planner = null, double withoutFormation = 36, int funded = 11)
    {
        planner = planner ?? Plan(11, 3, 3, 1);
        var owner = (LalaLaunch)typeof(FuelCalcs).GetField("_plugin", Private).GetValue(planner);
        Set(owner, "<FuelCalculator>k__BackingField", planner);
        var resolve = typeof(LalaLaunch).GetMethod("TryResolvePlannerAuthoritativePreRaceTotal", Private);
        var parameters = resolve.GetParameters();
        var snapshot = Activator.CreateInstance(parameters[0].ParameterType);
        var match = Activator.CreateInstance(parameters[1].ParameterType);
        snapshot.GetType().GetField("LiveBasisIsTimeLimited").SetValue(snapshot, withoutFormation == 42);
        snapshot.GetType().GetField("LiveRaceLengthValue").SetValue(snapshot, 11d);
        snapshot.GetType().GetField("PlannerRaceLengthValue").SetValue(snapshot, 11d);
        object[] fallback = { snapshot, match, 1d, 1d, true, false, 0d, 27d };
        Check(!(bool)resolve.Invoke(owner, fallback) && (double)fallback[7] == 27, "unmatched retains session distance");
        match.GetType().GetField("IsMatch").SetValue(match, true);
        foreach (double remaining in new[] { 1d, 0.5d, 0d })
        {
            object[] args = { snapshot, match, 1d, remaining, true, false, 0d, 27d };
            Check((bool)resolve.Invoke(owner, args) && (double)args[6] == withoutFormation + remaining &&
                (double)args[7] == (withoutFormation == 42 ? 13 : funded),
                "matched PreRace formation remaining " + remaining);
        }
    }

    // Replay independently specified decimal amounts. Check numeric properties
    // before comparing the one-decimal breakdown, which can hide a 0.01 L add.
    private static void Ledger(FuelCalcs p, decimal burn, string split, string additions,
        decimal reserve = 0, decimal formation = 0, decimal tank = 30, double lane = 0)
    {
        int[] lengths = Array.ConvertAll(split.Split('+'), int.Parse);
        decimal[] adds = additions == "" ? new decimal[0] : Array.ConvertAll(additions.Split(','), decimal.Parse);
        int laps = 0;
        foreach (int n in lengths) laps += n;
        decimal required = laps * burn + formation + reserve;
        decimal start = adds.Length == 0 ? required : tank;
        string label = split + " " + p.ValidationMessage + " " + p.StintBreakdown;
        Check(!p.IsValidationMessageVisible && p.RequiredPitStops == adds.Length &&
            StintSum(p) == laps && p.StintBreakdown.StartsWith("Summary:  " + laps + " Laps" +
                " | " + adds.Length + (adds.Length == 1 ? " stop" : " stops") + Environment.NewLine) &&
            Regex.Matches(p.StintBreakdown, @"STOP \d+:").Count == adds.Length, label);
        Check((decimal)p.TotalFuelNeeded == required && (decimal)p.FirstStintFuel == start &&
            Math.Abs(p.PlannerNextAddLitres - (adds.Length == 0 ? 0 : (double)adds[0])) < 1e-9 &&
            Math.Abs(p.FirstStopTimeLoss - lane - p.PlannerNextAddLitres / 2) < 1e-9, label);
        decimal fuel = start - formation;
        for (int i = 0; i < lengths.Length; i++)
        {
            decimal load = i == 0 ? start : adds[i - 1];
            if (i > 0) fuel += load;
            string row = "STINT " + (i + 1) + ":  " + lengths[i] + " Laps";
            string action = (i == 0 ? "Start " : "Add ") + load.ToString("F1") + " litres";
            Check(fuel <= tank && fuel >= lengths[i] * burn && lengths[i] > 0 && load > 0 &&
                Regex.IsMatch(p.StintBreakdown, Regex.Escape(row) + ".*" + Regex.Escape(action)), label);
            fuel -= lengths[i] * burn;
        }
        Check(fuel == reserve, label);
    }

    private static int StintSum(FuelCalcs p)
    {
        int laps = 0;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
            p.StintBreakdown, @"STINT \d+:\s+(\d+) Laps"))
            laps += int.Parse(m.Groups[1].Value);
        return laps;
    }
}
