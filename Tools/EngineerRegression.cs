using System;
using System.Linq;
using System.Collections.Generic;
using LaunchPlugin;

internal static class EngineerRegression
{
    static int checks;
    static void Check(bool ok, string scenario)
    {
        if (!ok) throw new Exception(scenario);
        checks++;
    }

    static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            string path = System.IO.Path.Combine(args[0], new System.Reflection.AssemblyName(e.Name).Name + ".dll");
            return System.IO.File.Exists(path) ? System.Reflection.Assembly.LoadFrom(path) : null;
        };
        try
        {
            Run();
            EngineerBindings.Check();
            if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1])) EngineerRecording.Check(args[1]);
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.Message); return 1; }
    }

    // One synthetic sample per event second. This exercises state transitions, not host endurance.
    static void LongEvent(string folder)
    {
        var session = new EngineerSession();
        var frame = new EngineerFrame { Event = "long", Entry = "team", TeamRace = true, Player = 0,
            Replay = true, Active = 1, Driver = "A", Time = 0, SessionState = 3 };
        var values = new Dictionary<string,object>();
        const string t = EngineerContext.T;
        var laps = new int[1];
        var fraction = new double[1];
        values[t+"CarIdxLapCompleted"] = laps;
        values[t+"CarIdxLapDistPct"] = fraction;
        values[t+"CarIdxLastLapTime"] = new[] { 96.0 };
        values[t+"CarIdxTrackSurface"] = new[] { 3 };
        object Read(string name) => values.TryGetValue(name, out var value) ? value : null;
        void Sample(bool lane)
        {
            frame.Received = System.Diagnostics.Stopwatch.GetTimestamp();
            session.Update(frame,folder,Read,lane);
        }
        Sample(false);
        frame.SessionState = 4;
        int points = 0;
        for (int second = 0; second <= 86400; second++)
        {
            // 24 laps followed by 96 seconds in lane. Switch seats once in each visit.
            int offset = second % 2400;
            frame.Time = second;
            frame.Camera = second % 64;
            if (offset == 2352)
            {
                frame.Active = frame.Active == 1 ? 2 : 1;
                frame.Driver = frame.Active == 1 ? "A" : "B";
            }
            if (offset == 480 || (offset == 2304 && second < 2400)) points++;
            values[t+"PlayerCarTeamIncidentCount"] = points;
            laps[0] = second / 96;
            fraction[0] = (second % 96) / 96.0;
            Sample(offset >= 2304);
            if (offset == 2304 || offset == 0) Sample(offset >= 2304);
        }
        var e = session.Record;
        Check(e.FromStart && e.Trips == 36 && e.Actual.Count == 36 && e.Drivers.Count == 37,
            "24h fixture keeps distinct trips and substitutions");
        Check(e.Total == 37 && !e.Actual[0].Points.HasValue && e.Actual[0].CounterGap,
            "incident on entry unassigned");
        Check(e.Actual.TrueForAll(s => !s.Partial && !s.Mixed && s.LaneSeconds == 96 &&
            s.End - s.Start == 2304 && s.LastLap - s.FirstLap == 24 && s.Average == 96 &&
            s.LastThree == 96 && s.Best == 96 && (s.Start == 0 || s.Points == 1)),
            "24h fixture retains eligible pace, times and team points");
        Check(session.Storage == "Replay" && !System.IO.Directory.Exists(folder),
            "long replay never creates live history");

        // Seed an independent synthetic store, then simulate a restart at the same frame.
        var store = new EngineerStore(folder,e.Key);
        store.Save(Newtonsoft.Json.JsonConvert.SerializeObject(e.Snapshot()));
        session = new EngineerSession();
        frame.Replay = false;
        frame.Generation++;
        Sample(false);
        session.Flush();
        Sample(false);
        session.Flush();
        var saved = store.Read(e.Key);
        Check(session.Storage == "Local" && saved.Actual.Count == 36 && saved.Drivers.Count == 37 &&
            saved.Current.Partial && saved.Current.TimingGap && saved.Through == 86400 && saved.Total == 37, "restart after long history");
        frame.Replay = true;
        frame.Generation++;
        frame.Time = 10;
        Sample(true);
        session.Flush();
        Check(session.Storage == "Replay" && session.Record.Actual.Count == 0 &&
            store.Read(e.Key).Actual.Count == 36, "rewound replay cannot change recovered history");
    }

    static void ConfirmationAge(string folder)
    {
        const string t = EngineerContext.T;
        const string roster = EngineerContext.Y + "DriverInfo.Drivers03.";
        var values = new Dictionary<string, object>
        {
            [t + "CarIdxOnPitRoad"] = new[] { false },
            [roster + "CarIdx"] = 0, [roster + "TeamID"] = 5, [roster + "UserID"] = 1, [roster + "CarNumber"] = "07",
            [t + "CarIdxLapCompleted"] = new[] { 2 }, [t + "CarIdxLapDistPct"] = new[] { 0.1 },
            [t + "PlayerCarTeamIncidentCount"] = 0, [t + "CarIdxTrackSurface"] = new[] { 3 }
        };
        object Read(string key) => values.TryGetValue(key, out var value) ? value : null;
        var session = new EngineerSession();
        var cars = new CarSAOutputs(5, 5) { Valid = true };
        cars.PlayerSlot.CarIdx = 0;
        cars.PlayerSlot.CarNumber = "07";
        var inputs = new EngineerInputs { Capacity = 80, Normal = 3, Pace = 90, Pit = 0.6 };
        string Message(double now, string line = null)
        {
            var frame = new EngineerFrame { Event = "age", Entry = "team", Number = "07",
                Player = 0, TeamRace = true, Team = 5, Active = 1, Replay = true, Time = now, SessionState = 4,
                Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(frame, folder, Read, false);
            session.SetInputs(inputs);
            session.Project(frame, Read, cars, null, line, null, true);
            return session.Read("Message") as string;
        }
        // Constant progress isolates elapsed session seconds from consumption.
        Message(0);
        Check(session.Confirm(session.EditToken, 3, 3), "start confirmation age at zero");
        Check(session.Act("Preview") && !session.Act("LitreUp") && session.Act("Cancel") &&
            session.Operation("PreviewFuel")==null && !session.Act("Apply") && Equals(session.Operation("Fuel"),3d),
            "old dashboard cannot change working fuel");
        for (int second = 1; second < 1200; second++) Message(second);
        Check(Message(1199.75) == "BOX THIS LAP" && Equals(session.Operation("Reminder"), false),
            "manual report still in date immediately before 20 minutes");
        const string traffic = "P4 GT 3.0s";
        Check(Message(1200, traffic) == "BOX THIS LAP" && Equals(session.Read("Overview.FuelDue"), true),
            "box outranks exactly due fuel and traffic");
        session.Acknowledge();
        Check(Message(1200.25, traffic) == "FUEL UPDATE REQUIRED", "acknowledge box reveals fuel");
        session.Acknowledge();
        Check(Message(1200.5, traffic) == traffic && Equals(session.Read("Overview.Box"), true),
            "traffic after both acknowledgements preserves the box cue");
        inputs.Measured = 50;
        Check(Message(1201) == "" && Equals(session.Operation("Reminder"), false),
            "current measurement resolves both warnings");
        inputs.Measured = null;
        Check(Message(1202) == "FUEL UPDATE REQUIRED", "a cleared fuel reminder can recur");
        Check(session.Confirm(session.EditToken, 3, 3) && Message(1203) == "BOX THIS LAP",
            "new confirmation clears age and restores box warning");
    }

    static void SilentExpiry(string folder)
    {
        var session = new EngineerSession();
        var exports = new Dictionary<string, Func<object>>();
        session.Register((name, getter) => exports.Add(name, getter));
        object Read(string name)
        {
            if (name == EngineerContext.T + "CarIdxLapCompleted") return new[] { 1 };
            if (name == EngineerContext.T + "CarIdxLapDistPct") return new[] { 0.2 };
            if (name == EngineerContext.T + "PlayerCarTeamIncidentCount") return 4;
            return null;
        }
        int tick = 0;
        EngineerFrame Tick(bool lane, bool publish = true)
        {
            var f = new EngineerFrame { Event = "silence", Entry = "team", Player = 0, Number = "07",
                Active = 1, Replay = true, SessionState = 4, Time = ++tick,
                Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, lane);
            if (publish)
            {
                session.SetInputs(new EngineerInputs { Capacity = 80, Normal = 3 });
                session.Project(f, Read, null, null, null, null, true);
            }
            return f;
        }
        void Expire(EngineerFrame frame) => frame.Received -= 3 * System.Diagnostics.Stopwatch.Frequency;
        var start = Tick(false);
        Check(Equals(session.Read("Message"), "FUEL UPDATE REQUIRED") && session.Act("Preview"), "silent fixture");
        var token = session.EditToken;
        Expire(start);
        session.Acknowledge();
        Check(session.EditToken == "" && !session.Act("Apply"), "expired controls unavailable");
        Tick(false);
        Check(!session.Confirm(token, 20, 3) && session.Operation("PreviewBurn") == null,
            "resumed progress without frozen callback cannot revive a draft");
        Check(Equals(session.Read("Message"), "FUEL UPDATE REQUIRED"), "withdrawn alert cannot be acknowledged");
        Check(session.Record.Current.TimingGap && session.Record.Current.Points == null, "silence breaks elapsed and points");
        var beforeLane = Tick(false);
        Expire(beforeLane);
        var inLane = Tick(true);
        Check(session.Record.Trips == 0 && Equals(exports["RE.PitPopup"](), true), "silent entry cannot invent trip");
        Expire(inLane);
        session.DismissPit();
        Tick(true);
        Check(Equals(exports["RE.PitPopup"](), true), "withdrawn pit cannot be dismissed");
        Tick(false);
        var display = Tick(false);
        token = session.EditToken;
        Tick(false, false);
        Expire(display);
        Tick(false);
        Check(!session.Confirm(token, 21, 3) && !session.Record.Current.TimingGap,
            "expired display invalidates editor without breaking ongoing observation");
    }

    static void RoleBoundary(string folder)
    {
        var session = new EngineerSession();
        object Read(string name)
        {
            if (name == EngineerContext.T + "CarIdxLapCompleted") return new[] { 0 };
            if (name == EngineerContext.T + "CarIdxLapDistPct") return new[] { 0.1 };
            return null;
        }
        int frame = 0;
        void Tick(bool? driving, int? active, int camera, bool publish, double? measured = null)
        {
            var f = new EngineerFrame { Event = "role", Entry = "team", TeamRace = true, Player = 0,
                Number = "07", Replay = true, Active = active, Driving = driving, Camera = camera,
                Time = ++frame / 60d, SessionState = 4, Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, false);
            if (!publish) return;
            session.SetInputs(new EngineerInputs { Capacity = 80, Normal = 4, Measured = measured });
            if (frame > 1)
                Check(session.Operation("Fuel") == null && session.Read("Overview.FuelDetail") == null,
                    "authority recovery waits for projection");
            session.Project(f, Read, null, null, null, null, true);
        }
        Tick(true, 1, 0, true, 20);
        Check(session.Confirm(session.EditToken, 19, 3) && session.Act("Preview"), "role fixture opens draft");
        string token = session.EditToken;
        Tick(true, 1, 6, false);
        Check(Equals(session.Operation("PreviewFuel"), 20d) && session.EditToken == token, "camera alone preserves draft");
        Tick(false, 1, 6, false);
        Check(session.Operation("Fuel") == null && session.Operation("FuelSource") == null &&
            session.Read("Overview.FuelDetail") == null && session.Read("Message") == null &&
            session.EditToken == "", "observer cannot inherit measured driver fuel between publications");
        Tick(true, 1, 0, false);
        Check(session.Operation("Fuel") == null, "brief role recovery cannot revive measurement");
        Tick(false, 1, 0, true);
        Check(Equals(session.Operation("FuelSource"), "EST") && Equals(session.Operation("Fuel"), 19d) &&
            Equals(session.Operation("Burn"), 3d) && Equals(session.Operation("Confirmed"), 19d) &&
            !session.Act("Apply") && !session.Confirm(token, 21, 3), "preserve pair and anchor but reject stale edits");
        Tick(false, 2, 0, false);
        Check(session.EditToken == "" && session.Read("Stops") == null, "substitution withdraws prior occupant");
        Tick(false, 2, 0, true);
        Tick(null, null, 0, false);
        Check(session.EditToken == "", "unresolved occupant withdraws prior publication");
        Tick(false, 1, 0, true);
        Tick(true, 1, 0, false);
        Check(session.Operation("Fuel") == null, "driver recovery waits for measurement");
        Tick(true, 1, 0, true, 0);
        Check(Equals(session.Operation("FuelSource"), "MEASURED") && Equals(session.Operation("Fuel"), 0d) &&
            session.Record.Trips == 0, "fresh measured zero after recovery");
    }

    static void RollingStart(string folder)
    {
        // Sebring rolls through green before the player reaches the timing line.
        foreach (string variant in new[] { "continuous", "late", "off", "lane", "stale", "grid gap", "grid stale",
            "missing", "missing position", "bad lap", "bad crossing", "skipped", "new generation" })
        {
            var s = new EngineerSession();
            const string t = EngineerContext.T;
            int generation = 1;
            EngineerFrame Tick(int state, int? complete, int lap, double pct, double time, bool lane = false)
            {
                var f = new EngineerFrame { Event = "rolling", Entry = "car", Generation = generation,
                    Player = 0, Replay = true, Active = 1, SessionState = state, Time = time,
                    Received = System.Diagnostics.Stopwatch.GetTimestamp() };
                object Read(string k)
                {
                    if (k == t + "CarIdxLapCompleted") return complete.HasValue ? new[] { complete.Value } : null;
                    if (k == t + "CarIdxLap") return new[] { lap };
                    if (k == t + "CarIdxLapDistPct") return new[] { pct };
                    return null;
                }
                s.Update(f, folder, Read, lane);
                return f;
            }

            if (variant != "late")
            {
                var grid = Tick(3, -1, 0, .9611, 357.36);
                if (variant == "grid stale") grid.Received -= 3 * System.Diagnostics.Stopwatch.Frequency;
            }
            if (variant == "grid gap") s.Suspend();
            var start = Tick(4, -1, 0, .9613, 357.4);
            Check(!s.Record.FromStart && s.Record.Current.FirstLap == null, "wait for first line " + variant);
            if (variant == "off") s.Suspend();
            if (variant == "stale") start.Received -= 3 * System.Diagnostics.Stopwatch.Frequency;
            if (variant == "new generation") generation++;
            Tick(4, variant == "missing" ? (int?)null : -1, variant == "bad lap" ? 3 : 0,
                variant == "missing position" ? -1 : .999, 362.4, variant == "lane");
            Tick(4, variant == "skipped" ? 1 : 0, variant == "bad crossing" ? 0 : 1, .000045, 362.48);
            Tick(4, 0, 1, .001, 362.6);
            var stint = s.Record.Current;
            Check(s.Record.FromStart == (variant == "continuous"), "qualify only the observed first line " + variant);
            if (variant == "continuous")
                Check(stint.FirstLap == 0 && stint.Start == 357.4 && !stint.Partial && stint.Pace.Count == 0 &&
                    s.Record.Trips == 0, "keep green clock without inventing a lap, pace or trip");
        }
    }

    static readonly Dictionary<string, Dictionary<string, object>> PitCases =
        new Dictionary<string, Dictionary<string, object>>();

    static void LocalPit(string folder)
    {
        var session = new EngineerSession();
        var publish = new Dictionary<string, Func<object>>();
        session.Register(publish.Add);
        object Get(string field) => publish["RE." + field]();
        bool Act(string action) => session.Act(action);
        bool Flag(string key) => Equals(Get(key), true);
        int time = 0;
        int driver = 7;
        var sample = new EngineerPitSample();
        var model = new EngineerInputs { Measured = 58, Pit = .75, Normal = 40, Margin = .25, Capacity = 60,
            Permitted = 60, AutoPit = true, LaneLoss = 24, TyreSeconds = 26, NecPercent = 50, Fitted = "DRY",
            Regulation = PitServiceRegulation.ImsaSimultaneous, PitSample = sample };
        model.Service = (l,t) => PitServiceTimeModel.Calculate(model.Regulation,l,3,t,1,model.NecPercent);
        object Read(string key)
        {
            if (key == EngineerContext.T + "CarIdxLapCompleted") return new[] { 11 };
            if (key == EngineerContext.T + "CarIdxLapDistPct") return new[] { .5 };
            if (key == EngineerContext.T + "CarIdxOnPitRoad") return new[] { false };
            return null;
        }
        EngineerFrame Tick(bool lane=false, bool? stall=false, double elapsed=0, string traffic=null, bool display=true)
        {
            var frame = new EngineerFrame { Entry="team", Event="local", Number="07", Player=0, Active=driver,
                Local=7, Spectating=driver!=7, Driving=driver==7, TeamRace=true, Generation=1, Replay=true,
                SessionState=time==0?3:4, Time=time++, Rank=6, Camera=time%3,
                Received=System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(frame,folder,Read,lane,model.AutoPit);
            if (!display) return frame;
            session.ObserveBox(frame,stall,stall==true,elapsed);
            session.SetInputs(model);
            session.Project(frame,Read,null,null,traffic,null,true);
            return frame;
        }
        void Type(string s)
        {
            Check(Act("UpliftOpen"),"open uplift");
            foreach (char digit in s) Check(Act("Uplift"+digit),"whole digit "+digit);
        }
        void Set(string s)
        {
            Type(s);
            Check(Act("UpliftSet") && !Act("UpliftSet") && !Flag("UpliftActive"),"single SET "+s);
        }
        Tick(); Tick();
        session.Acknowledge();
        Check(Equals(Get("PitSpace"),12d) && Equals(Get("Fuel"),58d),"predicted entry differs from now");
        int rev = (int)Get("Revision");
        Type("");
        Check(!Act("UpliftSet") && !Act("UpliftPoint") && !Act("Pad1") && !Act("AddUp"),"modal protects edits");
        Check(Act("UpliftCancel") && Equals(Get("Revision"),rev),"cancel preserves request");
        Type("61");
        Check(!Act("UpliftSet") && Act("UpliftBack") && Act("Uplift0") && Act("UpliftSet"),"repair excessive request");
        Check(Equals(Get("FuelAdd"),"60 L") && !Act("AddUp") && Equals(Get("Revision"),rev+1),"request ceiling");
        Check(Act("Zero") && Act("Zero") && Equals(Get("Revision"),rev+2),"direct ZERO once");
        Check(Act("Max") && Act("Max") && Equals(Get("Revision"),rev+3) && !Act("AddUp"),"MAX once");
        Check(Act("Zero") && Act("ZeroMax") && Act("ZeroMax") && Equals(Get("FuelAdd"),"0 L"),"ZERO MAX cycling");
        Set("20");
        Check(Act("ZeroMax") && Equals(Get("FuelAdd"),"MAX"),"custom toggles to MAX");
        Set("20");
        Check(Act("Max") && Act("AddDown") && Equals(Get("FuelAdd"),"11 L"),"step from entry headroom");
        Set("20");
        Check(Act("Tyres") && Equals(Get("Tyres"),"DRY") && Equals(Get("Fitted"),"DRY"),"immediate selection");
        Check(Equals(Get("FitsText"),"12 L FITS   ·   8 L OVER") && Equals(Get("Excess"),8d),"fixed excess");
        Check(Equals(Get("RefuelSec"),4d) && Equals(Get("BoxSec"),27d) && Equals(Get("LossSec"),51d) &&
            Equals(Get("Limiting"),"TYRES") && Get("ExtraFuel")==null,"parallel overhead once and full");
        // Capture actual registered publications for the packaged dashboard regression.
        void Capture(string name)
        {
            var fields = new Dictionary<string, object> { ["AutoPit"] = model.AutoPit };
            foreach (var key in new[] { "PitPopup", "PitSummary", "VisitAdjust", "Message", "UpliftActive", "UpliftCanSet",
                "UpliftEntry", "UpliftLimit", "UpliftHint", "UpliftSpaceText", "UpliftFitsText", "UpliftExcess",
                "PitSpace", "FuelAdd", "FitsText", "ActualLane", "ActualBox", "Receipt", "NetAdded", "ActualRank" })
                fields[key] = Get(key);
            PitCases.Add(name, fields);
        }
        void Preview(string digits, string fits, double? over, string name)
        {
            Type(digits);
            Check(Equals(Get("UpliftFitsText"),fits) && Equals(Get("UpliftExcess"),over),name);
            Capture(name);
        }
        int saved = (int)Get("Revision");
        Type("");
        Check(Get("UpliftFitsText")==null && Get("UpliftExcess")==null && Equals(Get("UpliftSpaceText"),"12 L"),
            "empty editor keeps space without reusing plan feedback");
        Act("UpliftCancel");
        Preview("18","12 L FITS   ·   6 L OVER",6,"over");
        Check(Equals(Get("UpliftSpaceText"),"12 L") && Equals(Get("FuelAdd"),"20 L") &&
            Equals(Get("Excess"),8d) && Equals(Get("RefuelSec"),4d) && Equals(Get("Revision"),saved),"plan unaffected");
        Check(Act("UpliftBack") && Equals(Get("UpliftFitsText"),"1 L FITS") &&
            Equals(Get("UpliftExcess"),0d),"backspace retires excess");
        Check(Act("UpliftBack") && Get("UpliftFitsText")==null && Get("UpliftExcess")==null &&
            !Flag("UpliftCanSet"),"cleared preview");
        Capture("empty");
        Act("UpliftCancel");
        Preview("8","8 L FITS",0,"within");
        Check(!Act("OpenFuel") && !Act("PadBurn") && Equals(Get("UpliftEntry"),"8"),"independent report editor");
        Check(Equals(Get("RefuelSec"),4d) && Equals(Get("Tyres"),"DRY") && Equals(Get("Fuel"),58d) &&
            Equals(Get("Burn"),40d) && Equals(Get("Reserve"),10d) && Get("Confirmed")==null,"read-only preview");
        Act("UpliftCancel");
        Preview("0","0 L FITS",0,"zero");
        Act("UpliftCancel");
        Preview("12","12 L FITS",0,"exact");
        model.Permitted=59.75;
        Check(Equals(Get("UpliftSpaceText"),"11.7 L") && Equals(Get("UpliftFitsText"),"11.7 L FITS   ·   0.3 L OVER") &&
            Equals(Get("UpliftExcess"),.25d),"conservative fractional preview");
        model.Permitted=null;
        Check(Get("UpliftSpaceText")==null && Get("UpliftFitsText")==null && Get("UpliftExcess")==null &&
            Flag("UpliftCanSet"),"lost headroom preserves valid intent");
        model.Permitted=60;
        Check(Equals(Get("UpliftFitsText"),"12 L FITS"),"restored space recomputes");
        Act("UpliftCancel");
        model.Permitted=null;
        Preview("18",null,null,"unknown");
        Act("UpliftCancel");
        model.Permitted=60;
        Preview("61",null,null,"invalid");
        Check(!Act("UpliftSet") && Act("UpliftCancel") && Equals(Get("Revision"),saved) &&
            Equals(Get("FuelAdd"),"20 L"),"cancelled previews preserve revision and intent");
        Type("18");
        session.Record.Operations.Revision++; // Simulate a concurrent writer with an outstanding token.
        Check(Get("UpliftFitsText")==null && !Act("UpliftSet") && Equals(Get("FuelAdd"),"20 L"),"stale editor refused");
        Set("18");
        Check(Equals(Get("Revision"),saved+2) && Equals(Get("FuelAdd"),"18 L") && Equals(Get("Excess"),6d),
            "SET alone commits full request once");
        Set("20");
        model.Regulation=PitServiceRegulation.DefaultSequential;
        Check(Equals(Get("LossSec"),55d) && Get("ExtraFuel")==null && Get("Limiting")==null,"sequential");
        model.Regulation=PitServiceRegulation.NecSimultaneous;
        Check(Equals(Get("RefuelSec"),8d) && Equals(Get("LossSec"),51d),"NEC once");
        model.Permitted=59.95;
        Check(Equals(Get("FuelAdd"),"20 L") && ((string)Get("FitsText")).StartsWith("11.9 L"),"falling headroom");
        Check(Act("Max") && Act("AddDown") && Equals(Get("FuelAdd"),"10 L"),"floor after minus");
        model.Permitted=57;
        Check(Get("PitSpace")==null && Get("BoxSec")==null,"balance above cap");
        model.Permitted=null;
        Check(Act("Max") && !Act("AddDown") && Act("Zero"),"no MAX step without proof");
        model.Permitted=60;
        Set("6");
        Check(Equals(Get("ExtraFuel"),6d),"space-limited opportunity");
        model.TyreSeconds=5;
        Check(Equals(Get("ExtraFuel"),1.5d),"time-limited opportunity");
        model.TyreSeconds=2;
        Check(Get("ExtraFuel")==null && Equals(Get("Limiting"),"FUEL"),"no time");
        model.TyreSeconds=null;
        Check(Get("LossSec")==null && Equals(Get("RefuelSec"),4d),"unknown tyre duration");
        model.TyreSeconds=26;
        Check(Get("Confirmed")==null && Equals(Get("Fuel"),58d) && Equals(Get("Burn"),40d) &&
            Equals(Get("Reserve"),10d),"report, measured fuel, reserve and burn independent");
        Type("12"); session.ObserveRejoin(true);
        Check(!Act("UpliftSet") && !Act("Tyres"),"Rejoin interruption");
        session.ObserveRejoin(false);
        Type("3"); Act("ClosePit");
        Check(!Act("UpliftSet"),"navigation interruption");
        model.RepairsLeft=0;
        Check(!Act("Repair") && Equals(Get("RepairCount"),0),"known zero repairs");
        model.RepairsLeft=1; model.RepairAvailable=true;
        Check(Act("Repair") && Get("BoxSec")==null,"unknown repair overlap");
        model.RepairsLeft=null; model.RepairAvailable=false;
        Check(Get("RepairCount")==null && Act("Repair") && !Act("Repair"),"remove with missing evidence");
        rev=(int)Get("Revision");
        Check(Act("TearOff") && Act("Tyres") && Act("Clear") && Act("Select") && Flag("TearOff") &&
            Equals(Get("Tyres"),"WET") && !Flag("Repair") && Equals(Get("Revision"),rev+4),"one revision per service change");
        Check(EngineerSession.WetTrack(1,true)==false && EngineerSession.WetTrack(4,false)==true &&
            EngineerSession.WetTrack(null,true)==true && EngineerSession.WetTrack(null,false)==null &&
            EngineerSession.WetTrack(99,true)==null && EngineerSession.WetTrack(3,true)==null,"surface precedence");
        model.Wet=false; Tick();
        Check(Equals(Get("CompoundWarning"),"DRY TRACK") && Equals(Get("Message"),"CHECK TYRE COMPOUND"),"wet on dry");
        for(int i=0;i<5;i++) Tick();
        Check(!Equals(Get("Message"),"CHECK TYRE COMPOUND") && Get("CompoundWarning")!=null,"advisory expires");
        Act("Tyres"); model.Wet=true; Tick();
        Check(Get("CompoundWarning")==null,"off");
        Act("Tyres"); Tick();
        Check(Equals(Get("CompoundWarning"),"WET TRACK") && Equals(Get("Message"),"CHECK TYRE COMPOUND"),"dry on wet rearm");
        model.Wet=null; Tick();
        Check(Get("CompoundWarning")==null,"no surface");
        Check(EngineerSession.PermittedCapacity(60,"raw",.6)==60 &&
            EngineerSession.PermittedCapacity(60,"fallback",.6)==null &&
            EngineerSession.PermittedCapacity(60,"raw",null)==null &&
            EngineerSession.PermittedCapacity(60,"raw",.01f)==60 &&
            EngineerSession.PermittedCapacity(60,"raw",(double).01f)==null &&
            EngineerSession.PermittedCapacity(double.PositiveInfinity,"raw",1)==null,"restriction and provenance");
        model.Normal=3; // Exit with sufficient reach to avoid BOX THIS LAP.
        model.Approach=true;
        var entry=Tick(true);
        session.ObserveService(entry,true,EngineerFuelResult.Unknown,null);
        Check(Flag("PitPopup") && Equals(Get("Phase"),"PIT APPROACH") && Get("PitSpace")==null,"entry");
        model.Approach=false; Tick(true);
        Check(Equals(Get("Phase"),"IN PIT LANE") && Equals(Get("LaneElapsed"),1d) && Get("BoxElapsed")==null,"lane");
        Check(Act("VisitAdjust") && Flag("VisitAdjust") && Act("Zero") && Act("ClosePit") && !Flag("VisitAdjust"),"local visit adjustment");
        sample.Mandatory=8; sample.Optional=15; sample.ExitSeconds=26.6;
        Tick(true,true,0);
        Check(Equals(Get("Phase"),"IN BOX") && Get("Changed")==null && !Flag("Complete") &&
            Get("OptionalWork")==null && Get("ExitSeconds")==null && Get("Exit.Rank")==null,"no inferred work");
        sample.Required=EngineerWork.Fuel|EngineerWork.Tyres;
        sample.Verified=EngineerWork.Fuel; sample.Changed=2;
        Tick(true,true,1);
        Check(Equals(Get("Changed"),2) && !Flag("Complete") && !Flag("NoRepairs"),"partial");
        sample.Mandatory=0; sample.Optional=null;
        Check(!Flag("NoRepairs") && Equals(Get("Mandatory"),0d),"zero and unknown");
        sample.Optional=0;
        Check(Flag("NoRepairs") && !Flag("Complete"),"two zeroes only replace repairs");
        sample.Verified=sample.Required.Value; sample.Changed=4;
        Check(Flag("Complete"),"positive coverage");
        sample.Optional=1;
        Check(!Flag("NoRepairs") && !Flag("Complete"),"repair evidence changes");
        model.PitSample=null;
        Tick(true,false,2);
        Check(Equals(Get("Phase"),"DEPARTURE") && Equals(Get("BoxElapsed"),2d) && !Flag("Complete"),"departure retains box");
        Tick(true,false,2);
        var exit=Tick(false,false,2);
        session.ObserveService(exit,false,EngineerFuelResult.Completed,0);
        Check(Flag("PitSummary") && Equals(Get("NetAdded"),0d) && Equals(Get("ActualBox"),2d) &&
            Equals(Get("ActualLane"),6d) && Equals(Get("ActualRank"),6),"exit retains measured zero");
        session.ObserveService(exit,false,EngineerFuelResult.Completed,88);
        for(int i=0;i<9;i++) Tick();
        Check(Flag("PitSummary") && Equals(Get("NetAdded"),0d),"summary not replaced");
        Tick();
        Check(!Flag("PitSummary") && Get("NetAdded")==null,"ten seconds");
        Capture("expired");
        Tick(true); session.DismissPit(); Tick(true);
        Check(!Flag("PitPopup") && Get("BoxElapsed")==null,"dismiss and clear previous box");
        Tick();
        Check(!Flag("PitSummary"),"dismissed exit");
        Capture("dismissed");
        Tick(true); Tick(true);
        Check(Flag("PitPopup"),"rearm");
        Tick();
        Check(Flag("PitSummary") && Get("NetAdded")==null && Get("ActualBox")==null,"lane-only unknown");
        Tick(true);
        Check(!Flag("PitSummary"),"new visit suppresses summary");
        Tick(true,true,0); driver=9; model.Measured=null; Tick(true,null);
        Check(Get("TeamFuel")==null && Get("BoxElapsed")==null && Get("LaneElapsed")!=null,"substitution preserves lane");
        session.Suspend();
        Check(!Flag("PitSummary") && Get("Phase")==null && !Act("Zero"),"suspension");
        driver=7; model.Measured=58;
        Tick(); Tick();
        var partial=Tick(true);
        session.ObserveService(partial,true,EngineerFuelResult.Unknown,null);
        Tick(true,true,0);
        var broken=Tick(true,null);
        session.ObserveService(broken,false,EngineerFuelResult.Interrupted,11);
        Tick();
        Check(Flag("PitSummary") && Equals(Get("Receipt"),"INTERRUPTED") &&
            Get("NetAdded")==null && Get("ActualBox")==null,"interrupted summary never supplies delivered amount");
        Check(Act("CloseSummary") && !Flag("PitSummary"),"manual dismissal");
        entry=Tick(true); session.ObserveService(entry,true,EngineerFuelResult.Unknown,null);
        Tick(true); exit=Tick();
        session.ObserveService(exit,false,EngineerFuelResult.Completed,null);
        Check(Flag("PitSummary") && Equals(Get("Receipt"),"UNKNOWN") && Get("NetAdded")==null,"completed unknown");
        session.ObserveRejoin(true); session.ObserveRejoin(false);
        Check(!Flag("PitSummary"),"Rejoin retires summary");
        Tick(true); Tick(true); model.Measured=null; Tick();
        Check(!Flag("PitSummary") && !string.IsNullOrEmpty(Get("Message") as string),"urgent fuel message takes priority");
        Capture("alert");
        session.Acknowledge(); model.Measured=58; Tick();
        Type("5"); driver=9; model.Measured=null; Tick();
        Check(!Act("UpliftSet") && !Flag("UpliftActive"),"authority changed before SET");
        driver=7; model.Measured=58; model.Pit=.5; model.Normal=60; model.Permitted=58; Tick();
        Check(Equals(Get("PitSpace"),0d) && Act("Max") && !Act("AddDown"),"full at pit entry");
        model.Capacity=null; model.Permitted=null; Tick();
        Check(Act("Zero") && !Act("UpliftOpen") && !Act("AddUp") && Act("Max"),"direct intent without capacity");

        model.Capacity=60; model.Permitted=60; model.Pit=.75; model.Normal=3; Tick();
        Type("18");
        var replacement = new EngineerInputs { AutoPit=true, Measured=58, Pit=.75, Normal=3, Permitted=60 };
        session.SetInputs(replacement);
        Check(!Flag("UpliftActive") && !Act("UpliftSet") && Get("UpliftFitsText")==null,"lost request ceiling");
        Tick();
        model.AutoPit=false;
        Tick(); Tick(true); Tick(true); Tick();
        Check(!Flag("PitSummary") && Get("ActualLane")==null,"disabled throughout");
        Capture("disabled");
        for(int i=0;i<9;i++) Tick();
        Capture("disabled+9");
        Tick(); Capture("disabled+10");
        model.AutoPit=true; Tick();
        Tick(true); model.AutoPit=false; Tick(true); Tick();
        Check(!Flag("PitSummary"),"disable in lane");
        Capture("midVisit");
        model.AutoPit=true; Tick();
        Check(!Flag("PitSummary"),"enable after disabled exit");
        Tick(true); Tick(true);
        model.AutoPit=false; Tick();
        Capture("atExit");
        model.AutoPit=true; Tick();
        Check(!Flag("PitSummary"),"disabled on exit cannot reappear");
        Tick(true); Tick(true);
        model.AutoPit=false; Tick(false,false,0,null,false);
        model.AutoPit=true; Tick();
        Check(!Flag("PitSummary"),"disabled exit between display samples");
        Tick(true); Tick(true); Tick();
        Check(Flag("PitSummary"),"genuine return visit");
        Capture("enabled");
        model.AutoPit=false; Tick(false,false,0,null,false);
        model.AutoPit=true; Tick();
        Check(!Flag("PitSummary"),"disable between projections retires summary");
        Capture("reenabled");
        Tick(true); Tick(true); Tick();
        Check(Flag("PitSummary"),"receipt before input withdrawal");
        replacement.AutoPit=false; replacement.Capacity=60;
        session.SetInputs(replacement);
        Check(!Flag("PitSummary"),"disable on input sample");
        session.SetInputs(model);
        Check(!Flag("PitSummary"),"no old receipt on input re-enable");
        Type("8"); Tick(true);
        Check(!Flag("UpliftActive") && !Act("UpliftSet") && Act("VisitAdjust"),"entry interrupts ordinary keypad");
        Type("18");
        Check(!Flag("PitSummary") && Flag("UpliftActive") && Get("UpliftFitsText")==null,"visit has no entry projection");
        Capture("visit");
        Tick();
        Check(!Flag("UpliftActive") && !Act("UpliftSet") && Flag("PitSummary"),"exit interrupts visit keypad");
        Check(Act("CloseSummary") && !Flag("PitSummary"),"manual close permits routing");
        Capture("closed");
        Tick(true); session.ObserveRejoin(true); Tick();
        session.ObserveRejoin(false);
        Check(!Flag("PitSummary"),"Rejoin spanning exit cannot reveal a deferred receipt");
        Tick(true); Tick(); driver=9; model.Measured=null; Tick();
        Check(!Flag("PitSummary"),"observer transition retires prior receipt");
        driver=7; model.Measured=58; Tick();
        Check(!Flag("PitSummary"),"driver return cannot revive receipt");
    }

    static void ServiceEvidence(string folder)
    {
        var session = new EngineerSession();
        int time = 0;
        EngineerFrame Tick(bool lane, int? driver = 7, int camera = 5, int generation = 1)
        {
            var frame = new EngineerFrame { Event = "receipts", Entry = "team", Player = 0,
                Active = driver, Local = 7, Driving = driver == 7, Camera = camera, Generation = generation,
                Replay = true, SessionState = time == 0 ? 3 : 4, Time = time++,
                Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(frame, folder, _ => null, lane);
            return frame;
        }
        void Arm(EngineerFrame f) => session.ObserveService(f, true, EngineerFuelResult.Unknown, 999);
        void Done(EngineerFrame f, double? amount) => session.ObserveService(f, false, EngineerFuelResult.Completed, amount);
        Tick(false);
        Tick(false);
        foreach (double? amount in new double?[] { 44, 1.75, 0, null })
        {
            var entry = Tick(true);
            Arm(entry);
            var visit = session.Record.Actual.Last();
            Check(!visit.ActualFuelAdded.HasValue, "no provisional receipt");
            var box = Tick(true, camera: 42);
            Done(entry, 77);
            Check(visit.FuelResult == EngineerFuelResult.Unknown, "old frame ignored");
            Done(box, amount);
            Done(box, 80);
            Arm(box);
            Done(Tick(false), 99);
            Check(visit.FuelResult == EngineerFuelResult.Completed && visit.ActualFuelAdded == amount &&
                visit.FuelDriver == 7 && !visit.DriverChanged && visit.LaneSeconds == 2 &&
                visit.ServiceDetail.Contains("Tyres unknown"), "one completed result per entry including zero and null");
        }
        Arm(Tick(true));
        var exit = Tick(false);
        session.ObserveService(exit, false, EngineerFuelResult.Unknown, null);
        Done(exit, 11);
        Check(session.Record.Actual.Last().FuelResult == EngineerFuelResult.Unknown, "lane only is not a measured zero");
        Arm(Tick(true));
        Done(Tick(false), 12);
        Check(session.Record.Actual.Last().ActualFuelAdded == 12, "completion on exit");
        Arm(Tick(true));
        Done(Tick(true, 9), 42);
        Tick(false, 9);
        Check(session.Record.Actual.Last().DriverChanged &&
            session.Record.Actual.Last().FuelResult == EngineerFuelResult.Interrupted, "substitution breaks measurement");
        Arm(Tick(true, 9));
        Done(Tick(false, 9), 30);
        Check(session.Record.Actual.Last().FuelResult == EngineerFuelResult.Unknown, "observer cannot certify service");
        Tick(false);
        Arm(Tick(true));
        Tick(true, null);
        Done(Tick(false, 9), 20);
        Check(!session.Record.Actual.Last().DriverChanged && session.Record.Trips == 9, "no substitution through missing identity");
        Tick(false);
        Arm(Tick(true));
        var lost = Tick(true);
        session.ObserveService(lost, false, EngineerFuelResult.Interrupted, 12);
        Done(Tick(false), 12);
        Check(session.Record.Actual.Last().FuelResult == EngineerFuelResult.Interrupted, "owner invalidation final");
        Arm(Tick(true));
        session.Suspend();
        Done(Tick(false), 75);
        var saved = session.Record;
        Check(saved.Actual.Last().FuelResult == EngineerFuelResult.Interrupted &&
            !saved.Actual.Last().LaneSeconds.HasValue, "no evidence across reconnect");
        Arm(Tick(true));
        Done(Tick(false, generation: 2), 18);
        Check(saved.Actual.Last().FuelResult == EngineerFuelResult.Interrupted &&
            session.Record.Actual.Count == 0, "generation discards active receipt");
        var store = new EngineerStore(System.IO.Path.Combine(folder, "receipts"), saved.Key);
        store.Save(Newtonsoft.Json.JsonConvert.SerializeObject(saved.Snapshot()));
        var recovered = store.Read(saved.Key);
        Check(recovered.Actual[0].ActualFuelAdded == 44 && recovered.Actual[2].ActualFuelAdded == 0 &&
            recovered.Actual[3].ActualFuelAdded == null && recovered.Actual[6].DriverChanged &&
            recovered.Actual.Last().FuelResult == EngineerFuelResult.Interrupted, "typed history cold recovery");
    }

    static void Reconciliation(string folder)
    {
        var plan = new EngineerPlan {
            Start = new DateTime(2027, 1, 30), Count = 5, Capacity = 80, Burn = 4, Cadence = 1, TyreTime = 12,
            Pace = 100, Reserve = 4, Lane = 25, Rate = 2,
            Roster = { new EngineerDuty { Driver = "A" }, new EngineerDuty { Driver = "B" } }
        };
        var session = new EngineerSession();
        int time = 0, driver = 7;
        object Read(string key)
        {
            if (key == EngineerContext.T + "CarIdxLapCompleted") return new[] { 0 };
            if (key == EngineerContext.T + "CarIdxLapDistPct") return new[] { .1 };
            return null;
        }
        EngineerFrame Tick(bool lane)
        {
            var f = new EngineerFrame { Event = "review", Number = "07", Driver = "Crew", Entry = "team", Player = 0, Active = driver,
                Local = 7, Driving = driver == 7, Generation = 1, Replay = true, Camera = time % 12,
                Time = time, SessionState = time++ == 0 ? 3 : 4, Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, lane);
            session.SetInputs(new EngineerInputs { Capacity = 80, Normal = 4 });
            session.Publish(f, Read, null, null, null, null, true);
            return f;
        }
        void Reject(Action action, string label)
        {
            bool rejected = false;
            try { action(); } catch (System.IO.InvalidDataException) { rejected = true; }
            Check(rejected, label);
        }
        EngineerStint Stop(double? amount, EngineerFuelResult result = EngineerFuelResult.Completed, bool late = false)
        {
            var entry = Tick(true);
            session.ObserveService(entry, true, EngineerFuelResult.Unknown, null);
            session.ObserveService(entry, true, EngineerFuelResult.Unknown, null);
            Tick(true);
            var box = Tick(true);
            var done = late ? Tick(false) : box;
            session.ObserveService(done, false, result, amount);
            session.ObserveService(done, false, EngineerFuelResult.Completed, 67);
            if (!late) Tick(false);
            var revision = session.ForecastRevision;
            session.ObserveService(done, false, EngineerFuelResult.Completed, 70);
            Tick(false);
            Check(revision == session.ForecastRevision, "stable after duplicate callbacks");
            return session.Record.Actual.Last();
        }
        Tick(false);
        Tick(false);
        session.SetPlan(plan, true, true);
        Check(Equals(session.Read("Plan.OffsetSec"), 0d) && Equals(session.Read("Plan.Mode"), "EST"),
            "follow zero against original is meaningful");
        var first = Stop(24);
        Check(first.Decision.Choice == "Assumed" && first.ActualFuelAdded == 24 && !first.DriverChanged &&
            first.Decision.Tyres == "Unknown" && session.LockedRuns == 2 && session.Runs[1].Start == 4 &&
            session.Drift.Contains("Assumed"), "normal service advances just once, no planned driver or tyre as fact");
        var preview = session.Preview(true, null, null, 98, null, null, null);
        var original = session.Original;
        int rev = session.ForecastRevision;
        var prior = session.Record.Snapshot();
        session.Reconcile(first, rev, "Partial", "Partial", "Unknown", 23);
        Check(session.Read("Plan.OffsetSec")==null && session.Read("Plan.Row2.Start")==null,
            "pending decisions hold dates and offset");
        Check(session.LockedRuns == 1 && session.TimingHeld && session.Runs[1].Elapsed == "—" &&
            first.Decision.ReportedLitres == 23 && first.ActualFuelAdded == 24 && first.Decision.WasAssumed &&
            prior.Actual[0].Decision.Choice == "Assumed" && session.Original == original, "manual partial reverses assumption only");
        Reject(() => session.Apply(preview), "decision retires trial");
        Reject(() => session.Reconcile(first, rev, "Deviation", "Unknown", "Unknown", null), "stale revision rejected");
        Reject(() => session.Reconcile(first, session.ForecastRevision, "Confirmed", "Target met", "Unknown", null),
            "tyre request cannot confirm itself");
        var laneVisit = Stop(null, EngineerFuelResult.Unknown, true);
        var partial = Stop(4);
        Check(laneVisit.FuelResult == EngineerFuelResult.Unknown && partial.Decision.Choice == "Pending" &&
            session.LockedRuns == 1, "drive through and positive delivery do not clear recorded partial work");
        session.Reconcile(partial, session.ForecastRevision, "Confirmed", "Target met", "DRY", null);
        var zero = Stop(0);
        Check(zero.Decision.Choice == "Pending" && zero.ActualFuelAdded == 0 && session.LockedRuns == 2, "zero contradicts fill");
        session.Reconcile(zero, session.ForecastRevision, "Repair only", "None", "None", null);
        Check(session.LockedRuns == 2 && session.TimingHeld, "repair keeps work");
        Check(Stop(null).Decision.Choice == "Pending" &&
            Stop(0, EngineerFuelResult.Interrupted).Decision.Choice == "Pending", "unknown and interrupted remain pending");
        session.ObserveService(Tick(true), true, EngineerFuelResult.Unknown, null);
        Tick(true);
        var transient = Tick(false);
        session.ObserveService(transient, false, EngineerFuelResult.Completed, 8, clearOfStall:false);
        session.ObserveService(transient, false, EngineerFuelResult.Completed, 9);
        Check(session.Record.Actual.Last().Decision.Choice == "Pending" && session.LockedRuns == 2 &&
            session.Record.Actual.Last().ActualFuelAdded == 8, "stall conflict vetoes lane loss, preserves measurement");
        Tick(true);
        Tick(false);
        Check(session.LockedRuns == 2, "restored lane without qualified receipt cannot double advance");
        var second = Stop(30, late:true);
        var third = Stop(35);
        Check(second.Decision.Run == 2 && third.Decision.Run == 3 && session.LockedRuns == 4 &&
            session.Runs[3].Start == EngineerSession.ObservedElapsed(session.Record), "delayed then consecutive exits, lane included once");
        var contextKey = session.FollowKey;
        session.ObserveService(Tick(true), true, EngineerFuelResult.Unknown, null);
        driver = 9;
        Tick(true);
        Tick(false);
        var swap = session.Record.Actual.Last();
        Check(swap.DriverChanged && swap.Decision.Choice == "Pending" && session.FollowKey == contextKey, "swap holds same entry");
        var observer = Stop(45);
        Check(observer.Decision.Choice == "Pending" && !observer.ActualFuelAdded.HasValue, "observer needs box attestation");
        session.Reconcile(observer, session.ForecastRevision, "Observer assumption", "Unknown", "Unknown", null);
        Check(session.LockedRuns == 5 && session.Drift.Contains("Observer assumption") &&
            !observer.ActualFuelAdded.HasValue, "attested assumption without fuel authority");
        session.Reconcile(observer, session.ForecastRevision, "Retain", "Unknown", "Unknown", null);
        session.Reconcile(observer, session.ForecastRevision, "Deviation", "None", "WET", null);
        Check(session.LockedRuns == 5 && session.Runs[3].Status == "Deviation", "accept deviation once");
        session.Reconcile(second, session.ForecastRevision, "Retain", "Partial", "None", 29);
        Check(session.FollowKey == null && session.LockedRuns == 0 && session.Record.Actual.Count == 12 &&
            third.Decision.Choice == "Assumed" && session.Original == original, "historical correction stops dependent forecast");
        Reject(() => session.SetPlan(plan, false, true), "cannot rebase past decisions on unrelated plan");
        var store = new EngineerStore(System.IO.Path.Combine(folder, "review"), contextKey);
        store.Save(Newtonsoft.Json.JsonConvert.SerializeObject(session.Record.Snapshot()));
        var recovered = store.Read(contextKey);
        Check(recovered.Actual[0].Decision.WasAssumed && recovered.Actual[0].Decision.ReportedLitres == 23 &&
            recovered.Actual[0].ActualFuelAdded == 24 && recovered.Actual[9].Decision.Choice == "Assumed" &&
            recovered.Actual[11].Decision.Choice == "Deviation" && recovered.Actual[11].Decision.WasAssumed, "cold recovery separates observation, assumption and report");
    }

    static void FollowThroughPit(string folder)
    {
        var session = new EngineerSession();
        var plan = new EngineerPlan
        {
            Start = new DateTime(2027, 1, 30), Count = 3, Capacity = 80, Burn = 4,
            Pace = 100, Reserve = 4, Lane = 25, Rate = 2,
            Roster = { new EngineerDuty { Driver = "A" }, new EngineerDuty { Driver = "B" } }
        };
        object Read(string name)
        {
            if (name == EngineerContext.T + "CarIdxLapCompleted") return new[] { 0 };
            if (name == EngineerContext.T + "CarIdxLapDistPct") return new[] { 0.1 };
            return null;
        }
        void Tick(int second, bool lane, bool publish)
        {
            var f = new EngineerFrame { Event = "plan", Entry = "team", Player = 0, Number = "07",
                Replay = true, Active = second < 40 ? 1 : 2, Driver = second < 40 ? "A" : "B",
                Time = second, SessionState = second == 0 ? 3 : 4,
                Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, lane);
            if (!publish) return;
            session.SetInputs(new EngineerInputs { Capacity = 80, Normal = 4 });
            session.Project(f, Read, null, null, null, null, true);
        }
        Tick(0, false, false);
        Tick(1, false, true);
        session.SetPlan(plan, false, true);
        var trial = session.Preview(true, null, null, 99, null, null, null);
        for (int i = 2; i < 30; i++) Tick(i, false, true);
        Tick(30, true, false);
        Check(session.LockedRuns == 1 && session.Runs[1].Elapsed == "—" &&
            session.Drift.Contains("pending") && EngineerSession.ObservedElapsed(session.Record) == 29,
            "pit entry holds timing and preserves the request");
        bool blocked = false;
        try { session.Preview(true, null, null, 101, null, null, null); }
        catch (System.IO.InvalidDataException) { blocked = true; }
        Check(blocked && session.EditToken == "", "boundary does not authorise edits");
        for (int i = 31; i < 60; i++) Tick(i, true, true);
        Tick(60, false, true);
        Check(session.LockedRuns == 1 && session.Runs[2].Local == "—" &&
            session.Record.Actual[0].DriverChanged && session.Record.Actual[0].LaneSeconds == 30 &&
            session.Runs[0].Stop == plan.Schedule()[0].Stop && EngineerSession.ObservedElapsed(session.Record) == 59 &&
            session.Record.Trips == 1, "substitution and exit count elapsed once without proving service");
        bool stale = false;
        try { session.Apply(trial); } catch (System.IO.InvalidDataException) { stale = true; }
        Check(stale, "reject pre-entry schedule trial");
        var later = session.Preview(true, null, null, 98, null, null, null);
        for (int i = 61; i <= 68; i++) Tick(i, i % 2 != 0, true);
        Check(session.Record.Trips == 5 && session.LockedRuns == 1 &&
            session.Runs[0].Status == "Service pending" && session.Runs[1].Elapsed == "—" &&
            EngineerSession.ObservedElapsed(session.Record) == 67, "more visits than planned rows retain work");
        stale = false;
        try { session.Apply(later); } catch (System.IO.InvalidDataException) { stale = true; }
        Check(stale, "reject superseded trial even when the locked count is unchanged");
        int previousRevision = session.ForecastRevision;
        session.Suspend();
        Check(session.FollowKey == null && session.LockedRuns == 0 && session.Drift.Contains("stopped") &&
            session.ForecastRevision == previousRevision + 1, "disconnect retires Follow without another update");
        session.Suspend();
        Check(session.ForecastRevision == previousRevision + 1, "repeated suspend keeps offline revision");
        Tick(61, false, true);
        Check(session.FollowKey == null, "interrupted coverage still detaches");
    }

    // Same between-callback read as HeldBoundary. The Cloud F slice omits Opponents,
    // so seed only the last projection and exercise the real Update and getters.
    static void RankBoundary(string folder)
    {
        var session = new EngineerSession();
        object Read(string key) => key == EngineerContext.T + "CarIdxLapDistPct" ? new[] { 0.5 } : null;
        EngineerFrame Tick(double time, int? rank)
        {
            var f = new EngineerFrame { Entry = "team", Event = "held", Player = 0, Active = 1,
                Number = "01", TeamRace = true, Replay = true, SessionState = 4, Time = time,
                Rank = rank, LastRank = 10, Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, false);
            return f;
        }
        var keys = new[] { "Ahead.CarIdx", "Behind.CarIdx", "Leader.CarIdx", "Overview.Rank",
            "Board1.Driver", "Overview.Ahead.Identity" };
        void Seed(EngineerFrame frame)
        {
            session.Project(frame, Read, null, null, null, null, true);
            var field = typeof(EngineerSession).GetField("_display",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var view = (Dictionary<string, object>)field.GetValue(session);
            foreach (string k in keys) view[k] = 10;
            view["Track.Ahead1.CarIdx"] = 34;
            view["Bar1.Gap"] = 2d;
            view["Bar1.Racing"] = true;
            view["Bar1.Status"] = "RCE";
            Check(keys.All(k => session.Read(k) != null), "rank test armed");
        }
        void Withdrawn(string when)
        {
            Check(keys.All(k => session.Read(k) == null) && Equals(session.Read("Team"), "#01   --") &&
                Equals(session.Read("Bar1.Racing"), false) && !Equals(session.Read("Bar1.Status"), "RCE"),
                "class withdrawal " + when);
            Check(Equals(session.Read("Track.Ahead1.CarIdx"), 34) && Equals(session.Read("Bar1.Gap"), 2d),
                "physical retention " + when);
        }
        Seed(Tick(31390.315494684546, 10));
        Tick(31390.34882801788, null);
        Withdrawn("89870");
        Tick(31390.448828017878, null);
        Withdrawn("89877");
        var back = Tick(31390.58216135121, 10);
        Withdrawn("89885 before projection");
        Seed(back);
        Tick(31390.6, 9);
        Withdrawn("direct rank change");
    }

    static void PitPublication(string folder)
    {
        var session = new EngineerSession();
        var exports = new Dictionary<string, Func<object>>();
        session.Register((key, get) => exports.Add(key, get));
        var cars = new CarSAOutputs(5, 5) { Valid = true };
        cars.PlayerSlot.CarIdx = 0;
        cars.PlayerSlot.CarNumber = "07";
        var slot = cars.AheadSlots[0];
        slot.CarIdx = 1;
        slot.CarNumber = "2";
        slot.UserID = 2;
        slot.TeamID = 20;
        slot.IsValid = slot.IsOnTrack = true;
        slot.GapTrackSec = 2;
        const string roster = EngineerContext.Y + "DriverInfo.Drivers";
        bool located = true;
        object Read(string key)
        {
            if (key == roster + "03.CarIdx") return cars.PlayerSlot.CarIdx;
            if (key == roster + "03.CarNumber") return "07";
            if (key == roster + "03.UserID") return 1;
            if (key == roster + "01.CarIdx") return 1;
            if (key == roster + "01.CarNumber") return "2";
            if (key == roster + "01.UserID") return 2;
            if (key == EngineerContext.T + "CarIdxLapCompleted") return new[] { 2 };
            if (key == EngineerContext.T + "CarIdxLapDistPct") return located ? new[] { 0.1, 0.3 } : null;
            if (key == EngineerContext.T + "PlayerCarTeamIncidentCount") return 7;
            return null;
        }
        double time = 10;
        EngineerFrame Tick(bool lane)
        {
            var f = new EngineerFrame { Entry = "team", Event = "boundary", Player = 0, Number = "07",
                Replay = true, Active = 1, Driving = true, Time = time += 0.02, SessionState = 4,
                Received = System.Diagnostics.Stopwatch.GetTimestamp() };
            session.Update(f, folder, Read, lane);
            return f;
        }
        void Inputs(double? fuel) => session.SetInputs(new EngineerInputs {
            Measured = fuel, Capacity = 80, Normal = 3, Pace = 90, Pit = 0.6 });
        void Publish(EngineerFrame f, string traffic = null)
        {
            session.Project(f, Read, cars, null, traffic, null, true);
        }
        void Pending(string phase, bool traffic = false)
        {
            Check(session.Read("Overview.FuelLine") == null && session.Read("Overview.FuelDetail") == null &&
                session.Read("Overview.Remaining") == null && session.Read("Overview.Box") == null &&
                session.Read("Overview.FuelDue") == null && session.Read("Overview.Check") == null &&
                (traffic ? Equals(session.Read("Message"), "P4 GT 3.0s") :
                session.Read("Message") == null && session.Read("Overview.Severity") == null), phase + " advice");
            Check(session.Operation("Fuel") == null && session.Operation("Revision") == null &&
                session.Operation("FuelSource") == null && session.EditToken == "" && !session.Act("Apply"),
                phase + " operations");
            Check(session.Read("Lane") == null && session.Read("Stops") == null &&
                !Equals(exports["RE.PitPopup"](), true) && session.Read("Overview.Stint") == null,
                phase + " visit");
            Check(Equals(session.Read("Track.Ahead1.CarIdx"), 1) &&
                Equals(session.Read("Bar1.Gap"), 2d), phase + " physical traffic");
            Check(Equals(session.Read("Incidents"), 7) && session.Read("Team") != null, phase + " team");
        }
        var road = Tick(false);
        Inputs(3);
        Publish(road);
        Check(Equals(session.Read("Message"), "BOX THIS LAP") && session.Confirm(session.EditToken, 3, 3)
            && session.Act("Preview"), "armed pit advice");
        string token = session.EditToken;
        located = false;
        Tick(false);
        Check(session.Read("Message") == null && session.Read("Overview.Box") == null &&
            session.Operation("Revision") == null && Equals(session.Read("Lane"), false) &&
            Equals(session.Read("Track.Ahead1.CarIdx"), 1), "progress invalidates advice only");
        located = true;
        road = Tick(false);
        slot.GapTrackSec = 1.5;
        Publish(road);
        Check(Equals(session.Read("Bar1.Gap"), 1.5d) && session.Operation("Fuel") == null,
            "independent traffic refresh while fuel is unavailable");
        slot.GapTrackSec = 2;
        Inputs(3);
        Check(session.Operation("Fuel") == null && !session.Act("Apply"), "progress recovery waits");
        Publish(road);
        Check(Equals(session.Read("Message"), "BOX THIS LAP") && session.Act("Preview"),
            "progress recovery projects fresh advice");
        var entry = Tick(true);
        Pending("entry");
        Publish(entry);
        Pending("entry without inputs");
        session.Acknowledge();
        session.DismissPit();
        Check(session.Act("Cancel") && !session.Act("Apply"), "cancel pending without edit authority");
        Inputs(3);
        Pending("entry inputs");
        Publish(road);
        Pending("late pre-entry projection");
        entry = Tick(true);
        Publish(entry);
        Pending("later callback needs its own inputs");
        Inputs(3);
        Publish(entry);
        Check(Equals(exports["RE.PitPopup"](), true) && Equals(session.Read("Stops"), 1) &&
            Equals(session.Operation("Fuel"), 3d) && Equals(session.Read("Overview.Box"), false) &&
            Equals(session.Read("Message"), ""), "entry projection");
        session.DismissPit();
        var service = Tick(true);
        Inputs(15);
        Publish(service, "P4 GT 3.0s");
        var exit = Tick(false);
        Pending("exit", true);
        Publish(exit);
        Pending("exit without inputs", true);
        Inputs(0);
        Pending("exit inputs", true);
        Publish(exit);
        Check(Equals(session.Operation("Fuel"), 0d) && Equals(session.Operation("FuelSource"), "MEASURED")
            && Equals(session.Operation("Confirmed"), 3d) && Equals(session.Operation("Burn"), 3d)
            && !session.Confirm(token, 9, 3) && session.Record.Actual.Single().RefuelObserved &&
            Equals(session.Read("Lane"), false), "exit retains report, measured zero and service evidence");
        var second = Tick(true);
        Inputs(2);
        Publish(second);
        session.DismissPit();
        Tick(false);
        var third = Tick(true);
        session.DismissPit();
        Pending("rapid re-entry");
        Inputs(null);
        Publish(third);
        Check(Equals(exports["RE.PitPopup"](), true) && Equals(session.Read("Stops"), 3) &&
            Equals(session.Operation("FuelSource"), "UNKNOWN"), "rapid re-entry is a new visit");
        var back = Tick(false);
        Inputs(3);
        Publish(back);
        Check(Equals(session.Read("Message"), "BOX THIS LAP"), "fresh advice recovers after exit");
        foreach (double fuel in new[] { 9d, 15d })
        {
            var approach = Tick(false);
            Inputs(fuel);
            Publish(approach);
            string limit = fuel == 9 ? "5 MIN" : "10 MIN";
            Check((session.Read("Message") as string)?.Contains("WITHIN " + limit) == true,
                "armed estimate " + limit);
            var stop = Tick(true);
            Pending("withdraw " + limit);
            Inputs(fuel);
            Publish(stop);
            Check(Equals(session.Read("Message"), ""), "no lane estimate");
            var resume = Tick(false);
            Inputs(null);
            Publish(resume);
            Check(Equals(session.Read("Message"), "FUEL UPDATE REQUIRED"), "unknown after visit");
        }
        var next = Tick(true);
        Pending("withdraw fuel reminder");
        Inputs(20);
        session.Suspend();
        Publish(next);
        Check(session.Operation("Fuel") == null && session.Read("Team") == null, "suspended before publish");
    }

    static void Interruptions(string folder)
    {
        var session = new EngineerSession();
        var f = new EngineerFrame { Event = "test", Entry = "team", TeamRace = true, Player = 0,
            Number = "07", Replay = true, Active = 1, Driver = "A", Time = 10, SessionState = 4 };
        int? points = 0;
        const string t = EngineerContext.T;
        object Read(string name)
        {
            switch (name)
            {
                case t + "CarIdxLapCompleted": return new[] { 1 };
                case t + "CarIdxLapDistPct": return new[] { 0.1 };
                case t + "PlayerCarTeamIncidentCount": return points;
                case t + "CarIdxTrackSurface": return new[] { 3 };
                default: return null;
            }
        }
        void Tick(bool lane)
        {
            f.Time += 0.25;
            f.Received = System.Diagnostics.Stopwatch.GetTimestamp();
            session.Update(f, folder, Read, lane);
        }
        void Publish()
        {
            session.SetInputs(new EngineerInputs { Capacity = 80, Normal = 3 });
            session.Project(f, Read, null, null, null, null, true);
        }
        Tick(false);
        points = 4;
        Tick(false);
        Publish();
        Check(Equals(session.Read("StintPoints"), 4) && session.Confirm(session.EditToken, 30, 3)
            && session.Act("Preview"), "known stint and open fuel editor before interruption");
        string token = session.EditToken;
        session.Suspend();
        Check(session.Read("Incidents") == null && session.Operation("Fuel") == null &&
            !session.Act("Apply") && !session.Act("Select"), "disabled tracking blocks presentation and edits");
        Check(session.Act("Cancel") && !session.Act("Apply"), "navigation can abandon a preview while suspended");
        points = 5;
        f.Active = 2;
        f.Camera = 35;
        Tick(true);
        // A shorter than two second interruption leaves the timestamp fresh.
        Check(session.Read("Incidents") == null && session.Read("Message") == null,
            "old display must not revive between resume and publication");
        var lost = session.Record.Actual.Single();
        Check(lost.Partial && lost.Mixed && lost.CounterGap && !lost.Points.HasValue &&
            session.Record.Trips == 0, "gap ending in lane cannot credit the pre-gap delta");
        Publish();
        Check(Equals(session.Read("Incidents"), 5) && session.Record.Drivers.Count == 2,
            "resume retains team total and separate driver transition");
        Tick(false);
        Publish();
        Check(!session.Confirm(token, 30, 3) && !session.Act("Apply") && session.Operation("Fuel") == null,
            "rejected preview after interruption");
        points = null;
        Tick(false);
        points = 6;
        Tick(false);
        Check(!session.Record.Current.Points.HasValue && session.Record.Total == 6, "missing counter breaks delta only");
        points = 7;
        Tick(true);
        Publish();
        var exports = new Dictionary<string, Func<object>>();
        session.Register((name, get) => exports.Add(name, get));
        session.DismissPit();
        Check(Equals(exports["RE.PitPopup"](), false), "dismiss current visit");
        session.Suspend();
        Tick(true);
        Publish();
        Check(Equals(exports["RE.PitPopup"](), false), "same visit stays dismissed through suspension");
        session.DismissPit();
        Tick(false);
        Check(session.Record.Actual.Last().LaneSeconds == null && session.Record.Trips == 1,
            "interrupted lane observation keeps the trip but cannot measure lane duration");
        // A second lane edge can arrive before the next display update.
        Tick(true);
        Publish();
        Check(Equals(exports["RE.PitPopup"](), true) && session.Record.Trips == 2, "new visit after dismissal");
        session.DismissPit();
        Tick(false);
        Publish();
        Tick(true);
        Publish();
        Check(Equals(exports["RE.PitPopup"](), true), "ordinary re-entry restores pit overlay");
        var qualified = session.Record.Actual[2];
        Check(qualified.LaneSeconds == 0.25, "independently observed visit keeps its measured lane time");
        session.Suspend();
        Tick(false);
        Check(session.Record.Actual.Last().LaneSeconds == null && session.Record.Trips == 3 &&
            session.Record.Current.Partial, "unseen departure cannot time the lane or start a complete stint");
        session.Suspend();
        f.Time += 30;
        Tick(false);
        Publish();
        Check(session.Read("StintElapsedSec") == null && session.Read("StintPoints") == null &&
            qualified.LaneSeconds == 0.25, "off-lane interruption withdraws elapsed and points without losing prior history");
        Tick(true);
        var interrupted = session.Record.Actual.Last();
        Check(interrupted.End.HasValue && interrupted.Elapsed(interrupted.End)==null && session.Record.Trips==4,
            "observed entry after interrupted stint retains boundary without inventing duration");
        f.Generation++;
        f.Event = "replacement";
        f.Time = 0;
        points = 0;
        Tick(false);
        Publish();
        Check(session.Record.Actual.Count == 0 && session.Record.Drivers.Count == 1 &&
            Equals(session.Read("Incidents"), 0) && !session.Confirm(token, 30, 3), "rollover and valid zero");
        session.Flush();
        Check(!System.IO.Directory.Exists(folder), "replay did not create storage");

        f.Generation++;
        f.Replay = false;
        Tick(false);
        session.Flush();
        Tick(false);
        session.Flush();
        Publish();
        Check(session.Confirm(session.EditToken, 0, 3), "measured amount of zero may be reported");
        session.Flush();
        var path = System.IO.Directory.GetFiles(folder, "*.json").Single();
        var recovered = new EngineerStore(folder, session.Record.Key).Read(session.Record.Key);
        Check(recovered.Operations.Quantity == 0 && recovered.Operations.ReportedAt == recovered.Through,
            "paired zero quantity and report at last observed time recover");
        string saved = System.IO.File.ReadAllText(path);
        var revision = session.EditToken;
        Check(!session.Confirm(revision, -1, 3) && !session.Confirm(revision, 81, 3) &&
            !session.Confirm(revision, double.NaN, 3) && !session.Confirm(revision, 1, 0) &&
            !session.Confirm(revision, 1, double.PositiveInfinity) && session.EditToken == revision &&
            session.Record.Operations.Quantity == 0 && session.Record.Operations.Burn == 3,
            "invalid edits preserve confirmed zero, burn and revision");
        var missingBurn = recovered.Snapshot();
        missingBurn.Operations.Burn = null;
        var store = new EngineerStore(folder, recovered.Key);
        System.IO.File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(missingBurn));
        bool rejectedPair = false;
        try { store.Read(recovered.Key); } catch (System.IO.InvalidDataException) { rejectedPair = true; }
        Check(rejectedPair, "a saved manual quantity cannot silently adopt an inherited burn");
        foreach (var damage in new[] { new double?[] { 30, 20 }, new double?[] { 0.25, null }, new double?[] { null, 20 } })
        {
            var snapshot = session.Record.Snapshot();
            snapshot.Operations.ReportedAt = damage[0];
            snapshot.Operations.Quantity = damage[1];
            var invalid = Newtonsoft.Json.JsonConvert.SerializeObject(snapshot);
            System.IO.File.WriteAllText(path, invalid);
            session = new EngineerSession();
            Tick(false);
            session.Flush();
            Tick(false);
            session.Flush();
            Check(session.Storage == "Recovery required" && System.IO.File.ReadAllText(path) == invalid,
                "reject future or incomplete confirmation without overwriting it");
        }
        // Isolate a first-write interruption even if the platform scheduled an extra save.
        folder = System.IO.Path.Combine(folder, "first-write");
        System.IO.Directory.CreateDirectory(folder);
        path = System.IO.Path.Combine(folder, System.IO.Path.GetFileName(path));
        System.IO.File.WriteAllText(path + ".tmp", saved);
        session = new EngineerSession();
        Tick(false);
        session.Flush();
        Tick(false);
        session.Flush();
        Check(session.Storage == "Recovery required" && !System.IO.File.Exists(path) &&
            System.IO.File.ReadAllText(path + ".tmp") == saved, "interrupted first save preserved");
    }

    static void Projection(string folder)
    {
        const string t = EngineerContext.T, d = EngineerContext.Y + "DriverInfo.Drivers";
        const string a = d + "03.", b = d + "01.", extra = d + "10.";
        var rank = new[] { 4, 6 };
        var pct = new[] { 0.1, 0.3 };
        var laps = new[] { 2, 2 };
        var data = new Dictionary<string, object>
        {
            [a+"CarIdx"]=0, [a+"CarNumber"]="01", [a+"TeamID"]=10, [a+"UserID"]=1, [a+"UserName"]="First",
            [b+"CarIdx"]=1, [b+"CarNumber"]="2", [b+"TeamID"]=20, [b+"UserID"]=2, [b+"UserName"]="Second", [b+"TeamName"]="Blue",
            [t+"CarIdxClassPosition"]=rank, [t+"CarIdxLapDistPct"]=pct, [t+"CarIdxLap"]=laps,
            [t+"CarIdxOnPitRoad"]=new[] { false, false }, [t+"PlayerCarTeamIncidentCount"]=8,
            [EngineerContext.Y+"WeekendInfo.WeekendOptions.IncidentLimit"]="unlimited",
            [t+"TrackWetness"]=0, [EngineerContext.G+"AirTemperature"]=-5.2, [t+"SessionTimeRemain"]=100
        };
        object Read(string key) => data.TryGetValue(key, out var v) ? v : null;
        var f = new EngineerFrame { Entry="10-01", Event="projection", TeamRace=true, Team=10, Number="01",
            Driver="First", Active=1, Player=0, Rank=4, Time=10, Replay=true, SessionState=4 };
        var us = new OpponentsEngine.NativeCarRow { CarIdx=0, TeamID=10, UserID=1, CarNumber="01",
            OfficialPositionInClass=4, EffectivePositionInClass=2, ClassName="GT", CarClassID=7, BlendedPaceSec=90 };
        var other = new OpponentsEngine.NativeCarRow { CarIdx=1, TeamID=20, UserID=2, CarNumber="2",
            OfficialPositionInClass=6, EffectivePositionInClass=1, ClassName="GT", CarClassID=7, Lap=2, IRating=1234,
            IsCompetingParticipant=true, LastLapSec=59.9998, BlendedPaceSec=89 };
        var ahead = new OpponentsEngine.OpponentTargetOutput { CarIdx=1, IsValid=true, CarNumber="2",
            PositionInClass=1, TeamID=20, UserID=2, Name="Cached", GapToPlayerSec=59.95, PaceDeltaSecPerLap=1 };
        var leader = new OpponentsEngine.OpponentTargetOutput { CarIdx=1, IsValid=true, CarNumber="2",
            PositionInClass=1, GapToPlayerSec=59.95 };
        var field = new EngineerSession.ClassFeed { Player=0, Position=2, Rows=new[] { us,other },
            Ahead=ahead, Leader=leader, Gap=r => r == us ? 0 : 59.95 };
        var cars = new CarSAOutputs(5,5) { Valid=true };
        cars.PlayerSlot.CarIdx=0;
        var h2h = new H2HEngine.H2HOutputs();
        foreach (var target in new[] { h2h.Race.Ahead, h2h.Track.Ahead })
        {
            target.CarIdx=1; target.Valid=true; target.UserID=2; target.CarNumber="2"; target.Name="Previous";
        }
        var slot = cars.AheadSlots[0];
        slot.CarIdx=1; slot.CarNumber="2"; slot.UserID=2; slot.TeamID=20;
        slot.IsValid=slot.IsOnTrack=true; slot.GapTrackSec=2;
        var session = new EngineerSession();
        void Tick(bool race = true)
        {
            f.Time += 0.25;
            f.Received = System.Diagnostics.Stopwatch.GetTimestamp();
            session.Update(f, folder, Read, false);
            session.Project(f, Read, cars, field, null, "NA", race, h2h);
        }
        string Text(string key) => session.Read(key) as string;
        bool Hidden() => Text("Ahead.Name")==null && Text("Ahead.Line")==null && Text("Leader.Name")==null &&
            Text("Overview.Ahead.Identity")==null && Text("Board1.Driver")==null && session.ClassField.Count==0;
        foreach (string row in new[] { a,b })
        {
            data[row+"CarClassID"]=7;
            data[row+"IsSpectator"]=data[row+"CarIsPaceCar"]=false;
        }
        data[a+"IRating"]=us.IRating=1000;
        data[b+"IRating"]=1234;
        data[t+"CarIdxTrackSurface"]=new[] { 3,2 };
        data[t+"CarIdxTireCompound"]=new[] { 1,1 };
        f.Driving=false; f.Spectating=true; f.Camera=1;
        Tick();
        Check(Equals(session.Read("Observer"),true) && Text("Subject.Name")=="#01 First" &&
            Text("Race.Ahead.Name")=="#2 Second" && Text("H2HRace.Ahead.Name")==null, "observer uses entry");
        Check(Equals(session.Read("Occupancy"),2) && Equals(session.Read("LiveAverage"),1117d)
            && session.Read("StartingField")==null && Equals(session.Read("Ahead.RatingDelta"),234), "transit and late join");
        f.Rank=null; f.Camera=0;
        data[t+"CarIdxTrackSurface"]=new[] { 3,3 };
        Tick();
        Check(Text("Physical.Ahead.Name")=="#2 Second" && Text("Race.Ahead.Name")==null &&
            Text("Subject.Name")=="#01 First", "rank loss and camera switch");
        data[b+"CarClassID"]=3;
        data[t+"CarIdxTrackSurface"]=new[] { 3,1 };
        Tick();
        Check(Text("Physical.Ahead.Name")==null && Equals(session.Read("LiveAverage"),1000d)
            && Equals(session.Read("Occupancy"),1), "different class and box");
        data[b+"CarClassID"]=null; Tick();
        Check(Text("Physical.Ahead.Name")==null,"unverified class");
        f.Rank=4; data[b+"CarClassID"]=7;
        data[t+"CarIdxTireCompound"]=new[] { 0,0 };
        data[t+"CarIdxTrackSurface"]=new[] { 3,3 };
        f.Driving=true; f.Spectating=false; Tick();
        Check(Text("Subject.Name")==null && session.Read("Observer")==null &&
            Text("Ahead.Notice")==null, "role transition and unqualified compound");
        f.Driving=null; f.Spectating=null;
        Tick();
        Check(Text("Board1.TeamName")=="Blue" && Equals(session.Read("Board1.LastSec"),other.LastLapSec)
            && session.Read("Ahead.ThreeSec")==null && session.Read("Ahead.ObservedLaps")==null, "matched entry, no inferred history");
        for (int i=3; i<=5; i++) { laps[1]=other.Lap=i; other.LastLapSec=90+i; Tick(); }
        Check(Equals(session.Read("Board1.ThreeSec"),94d) && Equals(session.Read("Ahead.ThreeSec"),94d) &&
            session.Read("Ahead.ThreeDeltaSec")==null, "observer raw pace needs two eligible samples for comparison");
        session.Record.Current.Pace.AddRange(new[] { 95d, 95d, 95d });
        Tick();
        Check(Equals(session.Read("Board1.ThreeDeltaSec"),-1d) && Equals(session.Read("Ahead.ThreeDeltaSec"),-1d),
            "same entry raw average minus our last three without display rounding");
        session.Record.Current.Pace.Clear();
        other.UserID=999; Tick();
        Check(session.Read("Board1.TeamName")==null && session.Read("Ahead.ThreeSec")==null, "wrong occupant removes labels and pace");
        other.UserID=2; other.LastLapSec=59.9998; laps[1]=other.Lap=2; Tick();
        Check(session.Read("Ahead.ThreeSec")==null, "no pace resurrection after identity gap");
        Check(Text("Overview.Driver")=="First" && Text("Board2.Driver")=="First" && Text("Board1.Driver")=="Second" &&
            Text("Ahead.Name")=="Second" && Text("Leader.Name")=="Second" && Text("Overview.Ahead.Identity")=="#2 Second" &&
            session.ClassField.Single().Driver=="Second", "coherent roster names across detail, board and overview");
        Check(Text("TeamClass")=="GT" && Text("Ahead.Class")=="GT" && Text("Board1.Gap")=="+01:00" &&
            Text("Ahead.LastLap")=="1:00.000" && Text("Board1.Last")=="1:00.000", "native labels and clock carries");
        Check(Text("Points")=="8 / --" && Text("IncidentLimit")=="unlimited" && Equals(session.Read("Lane"),false) &&
            Equals(session.Read("AirC"),-5.2) && Text("Surface")==null, "raw options preserved and unknown values retained");
        Check(Text("H2HRace.Ahead.Name")==null && Text("H2HTrack.Ahead.Name")==null,"no observer H2H names");
        f.Driving=true; Tick();
        Check(Text("H2HRace.Ahead.Name")=="Second" && Text("H2HTrack.Ahead.Name")=="Second","H2H uses matched roster");
        // Context ticks between 250 ms class publications. Use a distinct frame, like the host.
        void Callback(int? official)
        {
            f = new EngineerFrame { Entry=f.Entry, Event=f.Event, TeamRace=true, Team=10, Number="01",
                Driver="First", Active=1, Player=0, Rank=official, LastRank=4, Time=f.Time+1.0/60,
                Replay=true, Driving=true, SessionState=4, Received=System.Diagnostics.Stopwatch.GetTimestamp() };
            rank[0]=official ?? 0;
            session.Update(f, folder, Read, false);
        }
        Callback(4);
        f.Driving=false;
        session.Update(f, folder, Read, false);
        Check(Text("H2HRace.Ahead.Name")==null && Text("H2HTrack.Ahead.Name")==null &&
            Text("Ahead.Name")=="Second", "same occupant role loss revokes H2H without losing team evidence");
        Callback(4);
        Check(Text("H2HRace.Ahead.Name")==null, "driving recovery waits for publication");
        Tick();
        Callback(null);
        Check(f.RankState=="Held" && Hidden() && session.Read("Ahead.CarIdx")==null &&
            session.Read("Board1.LastSec")==null && session.Read("Board1.TeamName")==null &&
            session.Read("Overview.Rank")==null && Text("H2HRace.Ahead.Name")==null, "held before next publication");
        Check(Text("Track.Ahead1.Line")!=null && Equals(session.Read("Bar1.Gap"),2d) &&
            !Equals(session.Read("Bar1.Racing"),true) && Text("Bar1.Status")!="RCE" &&
            Text("H2HTrack.Ahead.Name")=="Second", "physical traffic survives without a race claim");
        Callback(4);
        Check(Hidden(), "recovery cannot revive prior comparison");
        Tick();
        Check(Text("Ahead.Name")=="Second", "verified publication restores rivals");
        Callback(3);
        Check(Hidden(), "rank change withdraws previous effective neighbour");
        Callback(4); Tick();
        h2h.Track.Ahead.Valid=false; h2h.Race.Ahead.UserID=3; Tick();
        Check(Text("H2HRace.Ahead.Name")==null && Text("H2HTrack.Ahead.Name")==null,"invalid or prior occupant H2H");
        h2h.Track.Ahead.Valid=true; h2h.Track.Ahead.CarNumber="99"; h2h.Race.Ahead.UserID=2;
        h2h.Race.Ahead.CarIdx=0; Tick();
        Check(Text("H2HRace.Ahead.Name")==null && Text("H2HTrack.Ahead.Name")==null,"unrelated H2H subjects");
        f.Driving=false;
        data.Remove(t+"CarIdxOnPitRoad"); Tick();
        Check(session.Read("Lane")==null && Equals(session.Read("Overview.Box"),false), "unknown observer lane");
        data[t+"CarIdxOnPitRoad"]=new[]{false,false};
        slot.GapTrackSec=double.NaN; Tick();
        Check(Text("Track.Ahead1.Line")==null && session.Read("Bar1.Gap")==null, "no missing-gap traffic marker");
        slot.GapTrackSec=2;
        var duplicate = cars.BehindSlots[0];
        duplicate.CarIdx=1; duplicate.CarNumber="2"; duplicate.UserID=2; duplicate.TeamID=20;
        duplicate.IsValid=duplicate.IsOnTrack=true; duplicate.GapTrackSec=-2;
        Tick();
        Check(Text("Track.Ahead1.Line")==null && Text("Track.Behind1.Line")==null && session.Read("Bar1.Gap")==null &&
            Text("Ahead.Name")=="Second", "ambiguous physical side cannot select a marker or change race order");
        duplicate.IsValid=false;
        pct[0]=-1; Tick();
        Check(Text("Track.Ahead1.Line")==null && session.Read("Bar1.Gap")==null, "no spatial reference without player progress");
        pct[0]=0.1; Tick();
        Check(Equals(session.Read("Bar1.Gap"),2d) && session.Read("Bar2.Gap")==null, "recover one genuine slot");
        field.League="Pro"; f.Camera=1;
        Tick(false);
        Check(Text("TeamClass")=="Pro" && Text("Ahead.Class")=="Pro" && Equals(session.Read("Overview.Rank"),2) &&
            Text("Bar1.Rank")=="P1" && Text("RaceRemaining")=="--", "camera independent effective order with native rank evidence");
        for (int i=3; i<=5; i++) { other.Lap=laps[1]=i; Tick(); }
        Check(Text("Board1.Three")=="1:00.000", "three verified crossings");
        data[b+"UserID"]=3; data[b+"UserName"]="Third"; other.Lap=laps[1]=6;
        Tick();
        Check(Hidden() && Text("Track.Ahead1.Line")==null && session.Read("Bar1.Gap")==null,
            "old user hidden including driver tags and rating while owner lags");
        other.UserID=3; other.IRating=987; slot.UserID=3;
        Tick();
        Check(Text("Board1.Driver")=="Third" && Text("Board1.Three")=="--" && Text("Ahead.Name")==null &&
            Text("Leader.Name")=="Third" && session.ClassField.Single().Rating=="987", "old target cannot follow a replacement");
        ahead.UserID=3;
        data[b+"UserID"]=2; data[b+"UserName"]="Second"; Tick();
        Check(Hidden(), "delayed roster cannot name replacement");
        data[b+"UserID"]=3; data[b+"UserName"]="Third"; Tick();
        Check(Text("Ahead.Name")=="Third" && Text("Track.Ahead1.Line")!=null, "identity recovery");
        data[extra+"CarIdx"]=1; data[extra+"UserID"]=4; Tick();
        Check(Hidden(), "duplicate slot");
        data[extra+"CarIdx"]=2; data[extra+"UserID"]=3; Tick();
        Check(Hidden(), "duplicate user on different slot");
        data[extra+"UserID"]=9; data[extra+"TeamID"]=20; data[extra+"CarNumber"]="#2"; Tick();
        Check(Hidden(), "same team and number listed at two indexes");
        data.Remove(extra+"CarIdx"); data[b+"TeamID"]=99; Tick();
        Check(Hidden() && Text("Track.Ahead1.Line")==null, "same index and number on another team");
        data[b+"TeamID"]=20; rank[1]=0; Tick();
        Check(Hidden() && Text("Bar1.Rank")=="--", "rank loss keeps physical evidence only");
        rank[1]=6; pct[1]=double.NaN; Tick();
        Check(Hidden() && Text("Track.Ahead1.Line")==null, "lost progress across both projections");
        pct[1]=0.2; f.Rank=null; Tick();
        Check(Hidden() && session.Read("Overview.Rank")==null, "no held team rank");
        f.Rank=4; field.Player=1; Tick();
        Check(Hidden(), "wrong owner player");
        field.Player=0; field.Rows=new[] { us,other,other }; Tick();
        Check(Hidden(), "duplicate owner index");
        field.Rows=new[] { us,other }; other.EffectivePositionInClass=2; Tick();
        Check(Hidden() && session.Read("Overview.Rank")==null, "ambiguous effective position");
        us.EffectivePositionInClass=field.Position=1; field.Ahead=null; field.Behind=ahead;
        ahead.PositionInClass=2; Tick();
        Check(Text("Leader.Name")==null && Text("Behind.Name")=="Third" && Equals(session.Read("Behind.PaceDeltaSec"),-1d),
            "old leader withheld on order change");
        leader.CarIdx=0; leader.CarNumber="01"; Tick();
        Check(Text("Overview.Leader.Identity")=="OUR CAR" && session.Read("Overview.Leader.Delta")==null &&
            session.Read("Overview.Leader.Distance")==null, "new P1 has no self comparison");
        f = new EngineerFrame { Event=f.Event, Entry=f.Entry, Number=f.Number, Team=f.Team, TeamRace=true,
            Rank=f.Rank, Time=f.Time+0.1, Player=0, SessionState=4, Replay=true,
            Received=System.Diagnostics.Stopwatch.GetTimestamp() };
        session.Update(f,folder,Read,false);
        Check(Text("Overview.Driver")==null && Text("Board1.Driver")==null,"withdraw between publication ticks");
        Tick();
        Check(Text("Overview.Driver")=="--" && Text("Board1.Driver")==null, "no substitution from driver history");
        f.Active=1; us.UserID=4; Tick();
        Check(Text("Overview.Driver")=="--" && Text("Board1.Driver")==null,"team roster trails owner");
        data[a+"UserID"]=us.UserID=4; data[a+"UserName"]="Fourth"; f.Active=4; f.Driver="Fourth"; Tick();
        Check(Text("Overview.Driver")=="Fourth" && Text("Board1.Driver")=="Fourth", "new occupant");
        session.Suspend();
        Check(Text("Overview.Driver")==null && Text("Behind.Name")==null, "withhold on loss");
        Tick();
        Check(Text("Behind.Name")=="Third", "recover on verified publication");
        // A player forecast can describe the active cycle, never the detached local plan.
        f.DriverIndex = 0; f.Driving = true; f.Spectating = false; f.Local = 4;
        rank[0] = 1; f.Rank = 1;
        us.OfficialPositionInClass = 1;
        us.IdentityKey = "entry";
        field.League = null;
        data[t+"SessionTimeRemain"] = 600;
        data[t+"CarIdxLapCompleted"] = new[] { 1, 1 };
        void Forecast(bool lane, string identity="entry", int rival=3)
        {
            f.Time += .25;
            f.Received = System.Diagnostics.Stopwatch.GetTimestamp();
            us.IsInPit = lane;
            field.Exit = new OpponentsEngine.PitExitSnapshot { Valid=true, ActivePitCycle=true, PlayerIdentityKey=identity,
                PlayerPositionInClass=1, PredictedPositionInClass=2, AheadUserID=rival, AheadCarNumber="2", AheadGapSec=1.5 };
            session.Update(f,folder,Read,lane,true);
            session.SetInputs(new EngineerInputs { AutoPit=true, Measured=10, Capacity=60, PitSample=new EngineerPitSample { ExitSeconds=7 } });
            session.Project(f,Read,cars,field,null,"NA",true);
        }
        Forecast(false);
        Check(session.Read("Exit.Rank")==null,"player forecast outside lane");
        Forecast(true,"other");
        Check(session.Read("Exit.Rank")==null,"wrong player identity");
        Forecast(true,rival:2);
        Check(Equals(session.Read("Exit.Rank"),2) && session.Read("Exit.Ahead")==null,"withhold old rival independently");
        Forecast(true);
        Check(Equals(session.Read("Exit.Change"),"-1") && Text("Exit.Ahead")=="#2" &&
            Text("Exit.AheadGap")=="+1.5s" && Equals(session.Operation("ExitSeconds"),7d),"active player class projection");
        data[t+"SessionTimeRemain"] = 120; Forecast(true);
        Check(session.Read("Exit.Rank")==null,"final suppression");
        data[t+"SessionTimeRemain"] = 300; Forecast(true); Forecast(false);
        Check(Equals(session.Operation("PredictedRank"),2) && Equals(session.Operation("ActualRank"),1),"same-visit forecast");

    }

    static void ObservedRace()
    {
        const string t = EngineerContext.T, d = EngineerContext.Y + "DriverInfo.Drivers";
        var data = new Dictionary<string,object>();
        object Read(string key) => data.TryGetValue(key, out var v) ? v : null;
        var session = new EngineerSession();
        var us = new OpponentsEngine.NativeCarRow();
        var car = new OpponentsEngine.NativeCarRow();
        var order = new EngineerSession.ClassFeed { Player=0, Position=2, Rows=new[] { us,car },
            Ahead=new OpponentsEngine.OpponentTargetOutput { IsValid=true, CarIdx=1, TeamID=21, CarNumber="1", PositionInClass=1 },
            Gap=r => r==us ? 0 : 4 };
        var lane = new bool[2];
        var surface = new[] {3,3};
        var laps = new int[2];
        var progress = new double[2];
        data[t+"CarIdxLap"]=laps;
        data[t+"CarIdxLapDistPct"]=progress;
        data[t+"CarIdxOnPitRoad"]=lane;
        data[t+"CarIdxTrackSurface"]=surface;
        data[t+"CarIdxClassPosition"]=new[] { 2,1 };
        data[t+"PlayerCarTeamIncidentCount"]=0;
        data[t+"TrackWetness"]=1;
        data[t+"CarIdxLastLapTime"]=new[] { 90d,92d };
        data[EngineerContext.Y+"WeekendInfo.Category"]="sportsCar";
        int active=11, rival=12, tick=-1;
        bool Cache(int idx, out CarSAEngine.FixedSectorCacheSnapshot snapshot)
        {
            var value = new CarSAEngine.FixedSectorValue(true,15 + idx + tick*.001);
            snapshot = new CarSAEngine.FixedSectorCacheSnapshot(value,value,value,value,value,value);
            return true;
        }
        void Step(int n, bool grid=false)
        {
            tick=n;
            int lap=n/90;
            data[t+"CarIdxLapCompleted"]=new[] {lap,lap};
            order.Ahead.UserID=rival;
            order.Ahead.GapToPlayerSec=5.0-lap*.5;
            var f = new EngineerFrame { Entry="20-0", Event="observed", TeamRace=true, Team=20, Number="0",
                Driver="A"+active, Active=active, Player=0, Rank=2, Time=n+1, Replay=true, SessionState=grid?3:4,
                Received=System.Diagnostics.Stopwatch.GetTimestamp(), Spectating=true, Driving=false, Camera=n%2, Local=99 };
            for(int i=0;i<2;i++)
            {
                string p=d+"0"+(i+1)+".";
                var row=i==0?us:car;
                row.CarIdx=i;
                row.IsCompetingParticipant=row.IsConnected=row.HasValidLapDist=true;
                row.IsInPit=lane[i];
                row.Lap=laps[i]=lap+1;
                row.LapDistPct=progress[i]=(n%90)/90.0+i*.005;
                row.OfficialPositionInClass=row.EffectivePositionInClass=2-i;
                row.SafetyRating=i==0?3.7:4.2;
                row.Licence="A";
                data[p+"CarIdx"]=i;
                data[p+"CarNumber"]=row.CarNumber=i.ToString();
                data[p+"CarClassID"]=row.CarClassID=7;
                data[p+"TeamID"]=row.TeamID=20+i;
                data[p+"UserID"]=row.UserID=i==0?active:rival;
                data[p+"UserName"]="A"+row.UserID;
                data[p+"IRating"]=row.IRating=row.UserID*100;
                data[p+"IsSpectator"]=data[p+"CarIsPaceCar"]=false;
            }
            session.Update(f, null, Read, lane[0]);
            if (!grid)
            {
                if (session.AtLine(f))
                    session.Project(f, Read, null, order, null, "Dry", true, cache:Cache, sampleOnly:true);
                session.Project(f, Read, null, order, null, "Dry", true, cache:Cache);
            }
        }
        object Value(string key) => session.Read(key);
        Step(0,true);
        for(int i=0;i<=90;i++) Step(i);
        Step(90);
        Check(Value("Ahead.GainSec")==null && Value("PB.Ahead.Last")==null, "one line and initial partial");
        Check(Equals(Value("StartingField"),2) && Equals(Value("StartingAverage"),1150d), "original field captured");
        rival=13;
        for(int i=91;i<=180;i++) Step(i);
        Check(Equals(Value("Ahead.GainSec"),.5) && Equals(Value("Ahead.Sample2"),4d), "gap sampled at team line through rival change");
        Check(Equals(Value("PB.Ahead.Name"),"DRIVER A11") && Equals(Value("PB.Behind.Name"),"TEAM A11"), "eligible pair");
        Check(Equals(Value("LiveAverage"),1200d) && Equals(Value("StartingAverage"),1150d) &&
            Equals(Value("Ahead.RatingDelta"),200) && (double?)Value("Ahead.SafetyDelta")>0,"substitution and licence strength");
        active=14;
        Step(181);
        Check(Value("PB.Ahead.Name")==null && Value("Subject.Split")==null && Value("Race.Ahead.S1")==null &&
            Value("PB.Behind.Name")!=null,"clean substitution and retained team");
        for(int i=182;i<=270;i++) Step(i);
        Check(Value("PB.Ahead.Name")==null, "mixed driver lap excluded");
        active=11; Step(271);
        Check(Value("PB.Ahead.Name")!=null && Value("Subject.Last")==null,"return without inherited lap");
        data[t+"TrackWetness"]=4; Step(272);
        Check(Value("PB.Behind.Name")==null,"wet reference independent");
        lane[1]=true; surface[1]=2; Step(273);
        Check(Value("Ahead.Sample1")==null && Equals(Value("Ahead.Notice"),"IN PITS"), "rival pit clears graph");
        lane[1]=false; surface[1]=0; Step(274);
        Check(Equals(Value("Occupancy"),1),"off track excluded");
        session.Suspend();
        Check(Value("Observer")==null && Value("LiveAverage")==null,"all observations withdrawn");
    }

    static void Operational()
    {
        var a = new EngineerGapTrend();
        var b = new EngineerGapTrend();
        a.Sample(1, "A", 4);
        b.Sample(1, "B", -4);
        a.Sample(1, "A", 99);
        Check(a.Gain == null, "one sample and duplicate");
        a.Sample(2, "A", 3);
        b.Sample(2, "B", -3);
        Check(a.Gain == 1 && b.Gain == -1, "team perspective");
        a.Sample(3, null, null);
        a.Sample(4, "A", 0);
        Check(a.Points[2] == null && a.Gain == 4 && a.Points[3] == 0, "broken trend and measured zero");
        a.Sample(5, "A", 2);
        a.Sample(6, "A", 4);
        Check(a.Points.Count == 5 && a.Gain == -1, "rolling oldest");
        a.Sample(7, "C", 2);
        Check(a.Gain == null && b.Gain == -1, "entry reset independent");
        b.Sample(5, "B", -5);
        Check(b.Gain == null, "discontinuous lap");
        b.Sample(6, "B", double.NaN);
        Check(b.Gain == null, "invalid gap");
        var window = new EngineerTemperature();
        for (int i = 0; i < 300; i++) Check(window.Observe(i, -2) == null, "partial trend");
        Check(window.Observe(300, -1.5) == .5 && window.Observe(301, -2.5) == -.5, "trend boundary");
        Check(window.Observe(304, 3) == null && window.Observe(1, 3) == null, "interruption and rewind");
        Check(window.Observe(2, null) == null && window.Observe(303, 1) == null, "missing temperature");
        Check(EngineerSession.CompactRating(850) == "850" && EngineerSession.CompactRating(1350) == "1.4k" &&
            EngineerSession.CompactRating(2480) == "2.5k" && EngineerSession.CompactRating(4725) == "4.7k", "ratings");
        var history = new EngineerReferences();
        history.Offer(1, false, 89, "A", new double?[] { 15, null, 14, 16, 15, 14 });
        history.Offer(2, false, 88, "B", new double?[6]);
        history.Offer(1, true, 93, "A", new double?[6]);
        history.Offer(1, false, 92, "A", new double?[6]);
        Check(history.Find(1,false).Seconds == 89 && history.Find(0,false).Driver == "B" &&
            history.Find(1,true).Seconds == 93 && history.Find(2,true) == null, "rotation, team, conditions");
        Check(history.Find(1,false).Sectors[1] == null, "missing sector");
        var sectors = new EngineerSectors();
        var raw = new double?[6];
        for (int j=0; j<=12; j++)
        {
            if (j>0 && j!=9) raw[(j-1)%6] = 10+j;
            sectors.Observe(1,j,j%6,(double?[])raw.Clone());
        }
        Check(sectors.Full && sectors.Completed[0]==17 && sectors.Completed[2]==null && sectors.Completed[5]==22, "observed sectors only");
        sectors.Observe(2,13,1,raw);
        Check(!sectors.HasLap && sectors.Latest.All(x => x==null), "substitution clears six sectors");
        sectors.Observe(1,14,2,raw);
        Check(!sectors.HasLap && sectors.Live.All(x => x==null), "returning driver starts clean");
        var notice = new EngineerNotice();
        Check(notice.Update(1, 10, 4, 3, false, 900) == null, "initial acquisition");
        Check(notice.Update(2, 10, 4, 0, false, 900) == "OFF TRACK", "off track edge");
        for (int i=3; i<7; i++) notice.Update(i, 10, 4, 0, false, 900);
        Check(notice.Update(7, 10, 4, 0, false, 900) == null, "no retrigger");
        Check(notice.Update(8, 11, 4, 1, true, 1350) == "IN PITS", "persistent priority");
        Check(notice.Update(9, 11, 4, 3, false, 1350) == "DRIVER CHANGE 1.4k", "incoming driver");
        for (int i=10; i<18; i++) notice.Update(i, 11, 4, 3, false, 1350);
        Check(notice.Update(18, 11, 4, 3, false, 1350) == "OUT LAP" &&
            notice.Update(19, 11, 5, 3, false, 1350) == null, "expiry and lap completion");
    }

    static void Run()
    {
        Operational();
        ObservedRace();
        const string t = EngineerContext.T, y = EngineerContext.Y, g = EngineerContext.G;
        const string d = y + "DriverInfo.", r = d + "Drivers05.";
        var values = new Dictionary<string, object>
        {
            [t+"PlayerCarIdx"] = 0, [t+"CamCarIdx"] = 0, [d+"DriverCarIdx"] = 0,
            [d+"DriverUserID"] = 1, [y+"WeekendInfo.TeamRacing"] = 1, [g+"Spectating"] = false,
            [g+"IsReplay"] = true, [t+"SessionTime"] = 0, [t+"SessionNum"] = 0,
            [y+"WeekendInfo.SubSessionID"] = 55, [r+"CarIdx"] = 0, [r+"TeamID"] = 2,
            [r+"CarNumber"] = "01", [r+"UserID"] = 1, [t+"IsOnTrack"] = true, [t+"IsOnTrackCar"] = true
        };
        var ctx = new EngineerContext();
        EngineerFrame Tick()
        {
            ctx.Update(key => values.TryGetValue(key, out object value) ? value : null);
            return ctx.Current;
        }
        values[g+"IsReplay"] = false;
        values[g+"ReplayMode"] = "Replay";
        Check(Tick().Replay == true, "host replay overrides false game flag");
        values.Remove(g+"ReplayMode");
        values[t+"IsReplayPlaying"] = true;
        Check(Tick().Replay == false && Tick().SimulatorPlayback == true, "simulator playback retains session");
        var blocked = new DriverAuthority();
        blocked.Observe(Tick());
        Check(!blocked.CommandGeneration().HasValue, "simulator playback veto");
        values.Remove(t+"IsReplayPlaying");
        values[g+"IsReplay"] = true;
        var start = Tick();
        Check(start.Fresh && start.Driving == true && start.Player == 0, "zero slot driving");
        values[t+"CarIdxClassPosition"] = new[] { 0 };
        Check(Tick().RankState == "Unavailable", "zero rank");
        values[t+"CarIdxClassPosition"] = new[] { 8 };
        Check(Tick().Rank == 8, "valid rank");
        values[t+"CarIdxClassPosition"] = new[] { -1 };
        Check(Tick().RankState == "Held" && !Tick().Rank.HasValue && Tick().LastRank == 8, "historical only");
        values[t+"CarIdxClassPosition"] = new[] { 7 };
        Check(Tick().Rank == 7, "rank recovery");
        values.Remove(t+"CarIdxClassPosition");
        values[t+"CamCarIdx"] = 23;
        Check(Tick().Entry == start.Entry && Tick().Camera == 23, "camera independent");
        values[r+"UserID"] = 8;
        Check(Tick().Driving == false && Tick().Entry == start.Entry, "substitution");
        Check(!start.ObserverFuelUnavailable, "measured zero is not a role");
        Check(Tick().ObserverFuelUnavailable, "relief cannot use stale positive fuel");
        values[g+"Spectating"] = true;
        Check(Tick().ObserverFuelUnavailable, "spectator");
        values[g+"Spectating"] = false;
        values[t+"SessionState"] = 2;
        Check(!Tick().ObserverFuelUnavailable, "pre-grid setup");
        values[t+"SessionState"] = 4;
        var authority = new DriverAuthority();
        var driver = Tick();
        driver.Active = driver.Local;
        driver.Driving = true;
        authority.Observe(driver);
        Check(authority.Samples && !authority.CommandGeneration().HasValue, "replay transport veto");
        driver.Replay = false;
        authority.Observe(driver);
        int? pending = authority.CommandGeneration();
        Check(pending.HasValue, "driver");
        authority.Observe(Tick());
        int writes = 0, sends = 0;
        if (authority.AcceptCrossing(true)) writes++;
        if (authority.CommandGeneration() == pending) sends++;
        Check(authority.Revoked && writes == 0 && sends == 0, "cancel on substitution");
        authority.Observe(driver);
        Check(!authority.AcceptCrossing(true) && authority.AcceptCrossing(true), "discard mixed lap");
        Check(authority.CommandGeneration() != pending, "no replay of pending action on return");
        int calls = 0;
        bool FakeSend() { calls++; return true; }
        int ticket = authority.CommandGeneration().Value;
        Check(authority.RunWhileCurrent(ticket, FakeSend), "authorised fake send");
        driver.SimulatorPlayback = true;
        authority.Observe(driver);
        Check(!authority.RunWhileCurrent(ticket, FakeSend) && calls == 1,
            "revocation during transport");
        driver.SimulatorPlayback = false;
        driver.Driving = false;
        driver.SessionState = 2;
        authority.Observe(driver);
        Check(authority.Controls && !authority.Samples, "team pregrid");
        var offline = new DriverAuthority();
        Check(offline.CanConfigure && !offline.Controls && !offline.CommandGeneration().HasValue, "offline configuration only");
        var oldTicket = authority.CommandGeneration().Value;
        Action queued = () => authority.RunWhileCurrent(oldTicket, FakeSend);
        authority.Observe(Tick());
        authority.Observe(driver);
        queued();
        Check(calls == 1, "queued operation invalid after returning");
        var frozen = new EngineerContext();
        long now = System.Diagnostics.Stopwatch.GetTimestamp();
        frozen.Timestamp = () => now - 3 * System.Diagnostics.Stopwatch.Frequency;
        object ReadFrame(string key) => values.TryGetValue(key, out var val) ? val : null;
        values[r+"UserName"] = "Test driver";
        var exported = new Dictionary<string,Func<object>>();
        frozen.Register((name,get) => exported[name] = get);
        frozen.Update(ReadFrame);
        frozen.Timestamp = System.Diagnostics.Stopwatch.GetTimestamp;
        frozen.Update(ReadFrame);
        Check(!frozen.Current.Fresh, "paused frames expire");
        Check((string)exported["RE.Driver"]() == "", "paused dashboard driver withdrawn");
        values[t+"SessionTime"] = 1;
        frozen.Update(ReadFrame);
        Check((string)exported["RE.Driver"]() == "Test driver", "dashboard driver returns");
        Check(frozen.Current.Fresh && frozen.Current.Team == start.Team, "unchanged measurement advancing clock");
        Check(EngineerSession.SameNumber("#01", "01") && !EngineerSession.SameNumber("01", "1") &&
            !EngineerSession.SameNumber(null, "12"), "reused slot number and missing identity");
        var pit = new PitObservation();
        pit.Update(start, true, true, 0);
        Check(pit.Learn && pit.Lane, "ordinary stop");
        Check(!pit.DisplayLane(false), "presentation ordinary stop");
        pit.Update(Tick(), false, null, 0);
        Check(pit.Lane && !pit.Learn, "gap at rest");
        pit.Update(Tick(), false, false, 0);
        Check(pit.Lane, "false exit");
        Check(pit.DisplayLane(false), "presentation false exit");
        pit.Update(Tick(), true, true, 0);
        Check(pit.Lane && !pit.Learn, "same stop");
        pit.Update(Tick(), false, false, 55);
        Check(!pit.Lane && !pit.Learn, "relief departure");
        Check(!pit.DisplayLane(false), "presentation relief departure");
        Check(!pit.AllowsFuelAdvice(Tick()), "no fuel warnings without seat");
        Check(!pit.AllowsFuelAdvice(start), "no exit comparison across disputed service");
        Check(pit.AllowsFuelAdvice(driver), "pregrid not blocked by service gate");
        pit.Update(start, true, true, 20);
        pit.Update(start, false, false, 35);
        Check(!pit.Lane && pit.Learn, "independent second stop");
        Check(pit.AllowsFuelAdvice(start), "valid driver fuel warnings resume");
        values[d+"Drivers07.CarIdx"] = 0;
        Check(!Tick().Bound, "duplicate");
        values.Remove(d+"Drivers07.CarIdx");
        values.Remove(r+"CarIdx");
        Check(!Tick().Bound, "lost roster");
        values[r+"CarIdx"] = 0;
        values[r+"TeamID"] = 3;
        Check(!Tick().Bound, "reused slot");
        values[t+"SessionNum"] = 1;
        Check(Tick().Generation != start.Generation && Tick().Bound, "new session");
        values[t+"SessionTime"] = 40;
        int gen = Tick().Generation;
        values[t+"SessionTime"] = 2;
        Check(Tick().Generation > gen, "seek");
        values[y+"WeekendInfo.TeamRacing"] = false;
        values.Remove(r+"TeamID");
        values[r+"UserID"] = 1;
        Check(Tick().Bound && Tick().Driving == true, "solo");
        values.Remove(t+"PlayerCarIdx");
        Check(!Tick().Bound, "missing slot");
        ctx.Update(null);
        Check(!ctx.Current.Fresh, "offline");
        var session = new EngineerSession();
        values[t+"PlayerCarIdx"] = 0;
        values[t+"SessionState"] = 4;
        values[t+"CarIdxLapDistPct"] = new[] { 0.2 };
        values[t+"CarIdxLastLapTime"] = new[] { 90 };
        values[t+"CarIdxTrackSurface"] = new[] { 3 };
        values[t+"PlayerCarTeamIncidentCount"] = 0;
        var folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Engineer-" + Guid.NewGuid());
        void Feed(int lap, bool lane = false, bool live = false)
        {
            values[t+"CarIdxLapCompleted"] = new[] { lap };
            var f = Tick();
            if (live) { f.Replay = false; f.Event = "test"; }
            session.Update(f, folder, ReadFrame, lane);
            if (live && session.Storage == "Loading")
            {
                session.Flush();
                session.Update(f, folder, ReadFrame, lane);
            }
        }
        Feed(3);
        Check(session.Record.Current.Partial && session.Record.Current.Points == 0, "late join zero points");
        Feed(4);
        Feed(5);
        Check(!session.Record.Current.LastThree.HasValue, "unqualified");
        Feed(6);
        values[t+"PlayerCarTeamIncidentCount"] = 4;
        Feed(6);
        Check(session.Record.Current.LastThree == 90 && session.Record.Current.Points == 4, "eligible pace and points");
        Feed(7, true);
        Feed(7, true);
        Check(session.Record.Trips == 1 && session.Record.Actual.Count == 1, "single trip");
        Feed(7);
        Feed(8);
        Check(session.Record.Current.Pace.Count == 0, "exclude outlap");
        values[t+"PlayerCarTeamIncidentCount"] = 1;
        Feed(8);
        Check(!session.Record.Current.Points.HasValue, "counter reset");
        Feed(8, true);
        Feed(8);
        Feed(8, true);
        Feed(8);
        Check(session.Record.Trips == 3 && session.Record.Actual.Count == 3 &&
            session.Record.Actual[2].LaneSeconds.HasValue && !session.Record.Actual[2].RefuelObserved &&
            session.Record.Actual[2].FirstLap == session.Record.Actual[2].LastLap,
            "distinct short visits with no observed fuel service");
        Check(!System.IO.Directory.Exists(folder), "scratch only");
        Projection(folder);
        ConfirmationAge(System.IO.Path.Combine(folder, "age"));
        RankBoundary(System.IO.Path.Combine(folder, "held"));
        PitPublication(System.IO.Path.Combine(folder, "publication"));
        Interruptions(System.IO.Path.Combine(folder, "interruptions"));
        SilentExpiry(folder);
        RoleBoundary(folder);
        RollingStart(folder);
        FollowThroughPit(folder);
        EngineerRecoveryCases.Run(System.IO.Path.Combine(folder,"recovery004"), Check);
        EngineerRecoveryCases.Run(System.IO.Path.Combine(folder,"keypad005A"), Check, "keypad");
        ServiceEvidence(folder);
        LocalPit(folder);
        Reconciliation(folder);
        LongEvent(System.IO.Path.Combine(folder,"long-event"));
        // Independent fixtures can outlast the two-second source clock. Advance the live sample.
        values[t+"SessionTime"] = 3;
        Feed(8, false, true);
        session.Flush();
        Feed(9, false, true);
        session.Flush();
        Check(System.IO.Directory.GetFiles(folder, "*.bak").Length == 1, "atomic backup");
        session = new EngineerSession();
        Feed(9, false, true);
        session.Flush();
        Check(session.Record.Current.Partial && session.Storage == "Local", "partial restore");
        var savedPath = System.IO.Directory.GetFiles(folder, "*.json")[0];
        var saved = System.IO.File.ReadAllText(savedPath);
        foreach (var invalid in new[] { saved.Replace("\"Mode\":\"NORMAL\"", "\"Mode\":\"INVALID\""),
            saved.Replace("\"Add\":0.0", "\"Add\":-1"), saved.Replace("\"Key\":\"test/", "\"Key\":\"alien/"),
            saved.Replace("\"Trips\":0", "\"Trips\":2"), saved.Replace("\"Total\":1", "\"Total\":-1"),
            saved.Replace("\"LaneSeconds\":null", "\"LaneSeconds\":\"NaN\""),
            saved.Replace("\"Trips\":0", "\"Trips\":-1"), saved.Replace("\"Schema\":1", "\"Schema\":2"),
            saved.Replace("\"Schema\":1,", ""), saved.Replace("\"Actual\":[]", "\"Actual\":[null]"),
            System.Text.RegularExpressions.Regex.Replace(saved, "\"Pace\":\\[[^\\]]*\\]", "\"Pace\":null"), "{" })
        {
            System.IO.File.WriteAllText(savedPath, invalid);
            session = new EngineerSession();
            Feed(9, false, true);
            session.Flush();
            Check(session.Storage == "Recovery required" && System.IO.File.ReadAllText(savedPath) == invalid,
                "reject damaged or unknown local history without overwrite");
        }
        System.IO.File.Copy(savedPath + ".bak", savedPath, true);
        session = new EngineerSession();
        Feed(9, false, true);
        session.Flush();
        Check(session.Storage == "Local" && session.Record.Drivers.Count == 1, "restore known good backup without duplicate");
        using (var blockedDisk = new System.Threading.ManualResetEventSlim())
        using (var waiting = new System.Threading.ManualResetEventSlim())
        {
            session.BeforeWrite = () => { waiting.Set(); blockedDisk.Wait(5000); };
            Feed(10, false, true);
            Check(waiting.Wait(2000), "delayed write scheduled");
            var other = Tick();
            other.Event = "next";
            other.Replay = false;
            session.Update(other, folder, ReadFrame, false);
            Check(!session.Available && session.Storage == "Loading" && !blockedDisk.IsSet,
                "no event wait or cross-entry publication");
            blockedDisk.Set();
            session.Flush();
            session.BeforeWrite = () => { throw new System.IO.IOException(); };
            session.Update(other, folder, ReadFrame, false);
            session.Flush();
            Check(session.Storage == "Unsaved", "failed write observable");
            Feed(10);
            Check(session.Storage == "Replay" && System.IO.Directory.GetFiles(folder, "*.json").Length == 1,
                "replay isolated after failure");
        }
        Check(session.TrafficVisible("P2 Fast Car 3.0s", 10), "traffic starts");
        Check(!session.TrafficVisible("P2 Fast Car 1.0s", 16), "changing ETA does not restart pop-up");
        Check(session.TrafficVisible("P3 Fast Car 1.0s", 17), "new approach");
        Check(!session.TrafficVisible(null, 18) && session.TrafficVisible("P3 Fast Car 1.0s", 19), "new episode");
        // Exercise real publication and dismissal on either side of the six-second cutoff.
        var previousTime = values[t+"SessionTime"];
        foreach (bool tapBefore in new[] { true, false })
        {
            var alerts = new EngineerSession();
            string AlertAt(double second, string line)
            {
                values[t+"SessionTime"] = second;
                var frame = Tick();
                alerts.Update(frame, folder, ReadFrame, false);
                var cars = new CarSAOutputs(5, 5);
                cars.Valid = true;
                cars.PlayerSlot.CarIdx = frame.Player.Value;
                cars.PlayerSlot.CarNumber = frame.Number;
                alerts.Project(frame, ReadFrame, cars, null, line, null);
                return alerts.Read("Message") as string;
            }
            Check(AlertAt(10, "P2 GT 6.1s") == "P2 GT 6.1s", "published traffic episode");
            Check((string)alerts.Read("Overview.FuelLine") == "--" &&
                (string)alerts.Read("Overview.FuelDetail") == "TARGET  --" &&
                Equals(alerts.Read("Overview.FuelDue"), false) && alerts.Operation("Fuel") == null,
                "no fuel inputs must not suspend the display or trigger fuel advice");
            // Advance at normal cadence to keep the generation continuous.
            for (int tick = 1; tick < 24; tick++) AlertAt(10 + tick * 0.25, "P2 GT 1.0s");
            Check(AlertAt(15.999, "P2 GT 0.1s") == "P2 GT 0.1s", "visible immediately before cutoff");
            if (tapBefore) alerts.Acknowledge();
            Check(AlertAt(16, "P2 GT 0.1s") == "", "hidden at exact cutoff");
            alerts.Acknowledge();
            Check(AlertAt(16.001, "P2 GT 0.0s") == "", "expiry tap cannot revive the old episode");
            Check(AlertAt(16.25, "P3 GT 1.0s") == "P3 GT 1.0s", "next episode independent");
            alerts.Acknowledge();
            Check(AlertAt(16.5, "P3 GT 0.8s") == "", "next episode dismisses normally");
        }
        values[t+"SessionTime"] = previousTime;
        var notices = new HashSet<string>();
        Check(EngineerSession.UrgentMessage(true,true,notices)=="box", "box outranks reminder");
        notices.Add("box");
        Check(EngineerSession.UrgentMessage(true,true,notices)=="fuel","dismiss box independently");
        notices.Add("fuel");
        Check(EngineerSession.UrgentMessage(true,true,notices)==null,"both acknowledged");
        Check(EngineerSession.ShortClock(89)=="01:29" && EngineerSession.ShortClock(3601)=="01:00:01","stint time");
        Check(EngineerSession.ShortLabel("A long name",6)=="A lon…" && EngineerSession.ShortLabel(null,5)=="--","bounded text");
        var fast = new CarSASlot { CarIdx=4, IsValid=true, IsOnTrack=true, IsBad=true,
            GapTrackSec=3.1, StatusE=(int)CarSAStatusE.HotlapWarning };
        var near = new CarSASlot { CarIdx=6, IsValid=true, IsOnTrack=true, IsFriend=true, GapTrackSec=-0.4 };
        var far = new CarSASlot { CarIdx=7, IsValid=true, IsOnTrack=true, GapTrackSec=4.9, LapDelta=-15 };
        var stack = EngineerSession.DrawOrder(new[]{fast, near, far, new CarSASlot()}).ToList();
        Check(stack.SequenceEqual(new[]{far, near, fast}) && fast.GapTrackSec==3.1,"draw priority preserves physical position");
        Check(EngineerSession.BarStatus(fast,true)=="FAST!" && EngineerSession.BarStatus(near,true)=="FRIEND","conflict and tag");
        Check(EngineerSession.BarStatus(far,false)=="-15L","full lap relation");
        near.IsFriend=false;
        Check(EngineerSession.BarStatus(near,false)=="" && EngineerSession.BarStatus(near,true)=="RCE","race target required");
        Check(EngineerSession.Duration(86400) == "24:00:00", "24h");
        Check(EngineerSession.Duration(null) == "--", "unknown clock");
        Check(EngineerSession.SignedGap(59.94,true)=="+59.9s" && EngineerSession.SignedGap(59.95,true)=="+01:00" &&
            EngineerSession.SignedGap(119.5,false)=="-02:00" && EngineerSession.SignedGap(double.PositiveInfinity,true)=="--",
            "round before gap boundary");
        Check(EngineerSession.RacingTime(59.9994)=="0:59.999" && EngineerSession.RacingTime(119.9996)=="2:00.000",
            "millisecond carry");
        var comparisons = new Dictionary<string, object>();
        Check(EngineerSession.Comparison(comparisons, "Leader", false, 1, 0.4, 3) == "+1.0s" &&
            Equals(comparisons["Leader.GapSec"], 1d) && Equals(comparisons["Leader.FightLaps"], 3d), "real leader comparison");
        Check(EngineerSession.Comparison(comparisons, "Leader", true, 0, 0, 0) == "OUR CAR" &&
            comparisons["Leader.GapSec"] == null && comparisons["Leader.PaceDeltaSec"] == null &&
            comparisons["Leader.FightLaps"] == null, "self leader clears numeric comparisons");
        Check(EngineerSession.Comparison(comparisons, "Behind", false, 2, 0.4, 999) == "-2.0s" &&
            Equals(comparisons["Behind.PaceDeltaSec"], -0.4) && comparisons["Behind.FightLaps"] == null, "rival after self");
        Check(EngineerSession.SignedGap(60, false) == "-01:00", "gap minute");
        Check(EngineerSession.TrackStatus(-24,240,"- 9L")=="-24L" && EngineerSession.TrackStatus(12,230,"+ 9L")=="+12L", "uncapped lap relationship");
        Check(EngineerSession.TrackStatus(-3,100,"OUT")=="-3L OUT" && EngineerSession.TrackStatus(0,100,"OUT")=="OUT", "preserve out lap");
        Check(EngineerSession.RivalDelta(0.5,true)==-0.5 && EngineerSession.RivalDelta(-0.5,true)==0.5, "rear gains adverse");
        Check(EngineerSession.RivalDelta(0.5,false)==0.5 && EngineerSession.RivalDelta(-0.5,false)==-0.5, "front gains adverse");
        Check(EngineerSession.RivalDelta(0,true)==0 && !EngineerSession.RivalDelta(double.NaN,true).HasValue, "equal and absent");
        Check(EngineerSession.RacingTime(99.2)=="1:39.200" && EngineerSession.RacingTime(59.9998)=="1:00.000", "lap display");
        Check(EngineerSession.RacingTime(null)=="--" && EngineerSession.RacingTime(0)=="--" && EngineerSession.RacingTime(double.NaN)=="--", "invalid lap");
        Check(EngineerSession.SignedGap(-0.5, true) == "+0.5s", "physical ahead");
        session = new EngineerSession();
        values[t+"CarIdxLapDistPct"] = new[] { 0.95 };
        Feed(11);
        var model = new EngineerInputs
        {
            Pit = 0.7, Normal = 3.2, Save = 3.1, Push = 3.3, Margin = 0.1, Capacity = 80, Permitted = 80, Pace = 100,
            Regulation = PitServiceRegulation.DefaultSequential, NecPercent = 100,
            RepairAvailable = false, LaneLoss = 26, TyreSeconds = 10, Service = (litres, tyres) =>
                PitServiceTimeModel.Calculate(PitServiceRegulation.DefaultSequential, litres, 1, tyres, 0, 100)
        };
        void Refresh()
        {
            session.SetInputs(model);
            session.Project(ctx.Current, key => values.TryGetValue(key, out object val) ? val : null, null, null, null, null);
        }
        Refresh();
        string token = session.EditToken;
        Check(session.Confirm(token, 40, 3.2), "manual");
        void PublishRace() => session.Project(ctx.Current, ReadFrame, null, null, null, null, true);
        PublishRace();
        Check((bool)session.Read("Overview.FuelDue")==false,"confirmed quantity clears reminder");
        Check(Equals(session.Operation("ConfirmedLap"),12d) && Equals(session.Operation("Reach"),session.Operation("ReachNormal"))
            && (double)session.Operation("ReachSave") >= (double)session.Operation("ReachPush"), "three independent reaches and original lap");
        Check(Equals(session.Operation("ServiceRule"),"DEFAULT · SEQUENTIAL") && session.Operation("NecPercent")==null &&
            Equals(session.Operation("LaneLossSec"),26d) &&
            Equals(session.Operation("BoxSec"),(double)session.Operation("RefuelSec")+(double)session.Operation("TyreServiceSec")),
            "same service components without lane double count");
        model.Regulation=PitServiceRegulation.NecSimultaneous;
        Check(Equals(session.Operation("NecPercent"),100d) && Equals(session.Operation("ServiceRule"),"NEC · SIMULTANEOUS"), "NEC only");
        model.Regulation=PitServiceRegulation.DefaultSequential;
        Check(!session.Confirm(token, 60, 4), "stale apply");
        values[t+"CarIdxLapDistPct"] = new[] { 0.05 };
        Feed(11);
        Check((double)session.Operation("Fuel") == 40, "staggered wrap");
        Check(!session.Confirm(session.EditToken, 30, 3.5), "do not anchor between wrap frames");
        Feed(12);
        Check(Math.Abs((double)session.Operation("Fuel") - 39.68) < .001, "fractional burn");
        Check(Math.Abs((double)session.Operation("Reserve") - .32) < .001, "one lap reserve");
        Check(session.Act("Save") && (double)session.Operation("Burn") == 3.2, "target independent");
        Check(session.Act("Preview") && !session.Act("LitreUp") && !session.Act("BurnDown") && session.Act("Cancel") &&
            !session.Act("Apply"), "cancel preview");
        session.Act("Tyres");
        session.Act("Tyres");
        session.Act("ToggleServices");
        Check((string)session.Operation("ServiceAction")=="SELECT ALL","cleared services");
        session.Act("ToggleServices");
        Check((string)session.Operation("ServiceAction")=="CLEAR ALL","restored services");
        Check(string.Join(",",EngineerSession.Window(new[]{1,2,3,4,5,6,7,8,9},2))=="1,2,3,4,5,6,7,8","P2 fill");
        Check(string.Join(",",EngineerSession.Window(new[]{1,2,3,4,5,6,7,8,9},9))=="1,3,4,5,6,7,8,9","last fill");
        Check(string.Join(",",EngineerSession.Window(new[]{1,2,3,4,5,6,7,8,9},1))=="1,2,3,4,5,6,7,8","leader once");
        Check((string)session.Operation("Tyres") == "WET" && (bool)session.Operation("TearOff") &&
            !(bool)session.Operation("Repair") && (string)session.Operation("FuelAdd") == "MAX", "restore selections");
        Check((double)session.Operation("LossSec") - (double)session.Operation("BoxSec") == 26, "lane once");
        Check(!session.Act("Repair"), "no repair");
        Check(session.Act("Push") && Equals(session.Operation("Mode"), "PUSH") &&
            session.Act("Normal") && Equals(session.Operation("Mode"), "NORMAL") &&
            session.Act("Save") && Equals(session.Operation("Mode"), "SAVE"), "003C mode controls");
        Check(Equals(session.Operation("Reach"),session.Operation("ReachSave")), "save reach parity");
        session.Act("Push");
        Check(Equals(session.Operation("Reach"),session.Operation("ReachPush")), "push reach parity");
        session.Act("Save");
        Check(session.Act("ZeroMax") && Equals(session.Operation("FuelAdd"), "0 L") &&
            session.Act("AddUp") && Equals(session.Operation("FuelAdd"), "1 L") &&
            session.Act("AddDown") && Equals(session.Operation("FuelAdd"), "0 L") &&
            session.Act("ZeroMax") && Equals(session.Operation("FuelAdd"), "MAX"), "003C local volume controls");
        Check(session.Act("TearOff") && Equals(session.Operation("TearOff"), false) &&
            session.Act("TearOff") && Equals(session.Operation("TearOff"), true), "003C tear-off toggle");
        model.RepairAvailable = true;
        Refresh();
        Check(session.Act("Repair") && Equals(session.Operation("Repair"), true) &&
            session.Operation("BoxSec") == null && session.Operation("TyreServiceSec")==null &&
            session.Operation("RefuelSec")==null, "repair withdraws box and service components");
        model.RepairAvailable = false;
        Refresh();
        Check(session.Act("Repair") && Equals(session.Operation("Repair"), false), "003C cancel unavailable repair");
        var originalFuel = session.Operation("Fuel");
        Check(session.Act("Preview") && !session.Act("LitreDown") && !session.Act("BurnUp") &&
            session.Act("Preview") && Equals(session.Operation("PreviewFuel"), originalFuel) &&
            Equals(session.Operation("PreviewBurn"), session.Operation("Burn")) &&
            session.Act("Cancel") && !session.Act("Apply"), "old dashboard remains read only");
        model.Pace = 30;
        Refresh();
        Check(ShowMessage().Contains("10 MIN"), "pit advisory");
        session.Acknowledge();
        Refresh();
        Check(ShowMessage().Length == 0, "local acknowledgement");
        model.Pace = 15;
        Refresh();
        Check(ShowMessage().Contains("5 MIN"), "five minute escalation");
        model.Pace = 100;
        string ShowMessage() => session.Read("Message") as string ?? "";
        model.LaneLoss = null;
        Check(session.Operation("LossSec") == null && session.Operation("BoxSec") != null, "no lane evidence");
        model.Push = null;
        Check(session.Operation("ReachPush")==null && session.Operation("ReachNormal")!=null &&
            session.Operation("LaneLossSec")==null && Equals(session.Operation("ConfirmedLap"),12d), "no fallback reach or moving confirmation");
        Check(!session.Act("Push"), "unavailable band");
        model.Push = 3.3;
        values[t+"CarIdxTrackSurface"] = new[] { 0 };
        Feed(12);
        values[t+"CarIdxTrackSurface"] = new[] { 3 };
        int eligible = session.Record.Current.Pace.Count;
        Feed(13);
        Check(session.Record.Current.Pace.Count == eligible, "off-track exclusion");
        Feed(12, true);
        Feed(12);
        Refresh();
        Check(session.Operation("Fuel") == null && !session.Act("AssumeFull"), "unidentified service");
        PublishRace();
        Check(ShowMessage()=="FUEL UPDATE REQUIRED","unconfirmed prompts");
        session.Acknowledge();
        PublishRace();
        Check(ShowMessage()=="" && (bool)session.Read("Overview.FuelDue"),"dismiss keeps persistent reminder");
        model.Measured = 0;
        Refresh();
        Check((double)session.Operation("Fuel") == 0 && (string)session.Operation("FuelSource") == "MEASURED", "valid empty");
        Check(new[] { "ReachNormal", "ReachSave", "ReachPush", "TyreServiceSec", "RefuelSec" }
            .All(k => session.Operation(k)==null), "empty measurement never becomes predicted reach or service");
        ctx.Current.Received = 0;
        Check(session.Operation("ServiceRule")==null && session.Operation("LaneLossSec")==null &&
            session.Operation("ConfirmedLap")==null, "stale model withdrawn");
        Check(StintFuelMath.Calculate(12.1, 3.1, 3, 3.2, 0, 0).Band == "SAVE", "economy gains a lap");
        session = new EngineerSession();
        model.Measured = null;
        values[t+"CarIdxLapDistPct"] = new[] { 0.9 };
        Feed(15);
        Refresh();
        Check(session.Confirm(session.EditToken, 24, 3.2) && session.Act("OpenFuel") &&
            session.Act("FuelPlus") && session.AdjustFuel(session.EditToken,"RateMinus") &&
            session.AdjustFuel(session.EditToken,"RateMinus"), "moving working observation");
        values[t+"CarIdxLapDistPct"] = new[] { 0.1 };
        Feed(15);
        Refresh();
        Check(!session.ConfirmFuel(session.EditToken), "cannot confirm while lap counters disagree");
        Feed(16);
        Refresh();
        Check(session.ConfirmFuel(session.EditToken) && Math.Abs((double)session.Operation("Fuel") - 24.38) < .001 &&
            (double)session.Operation("Confirmed") == 25, "working rate includes distance across line once");
        model.Measured = 4;
        Feed(16, true);
        Refresh();
        model.Measured = 30;
        Feed(16, true);
        Refresh();
        model.Measured = null;
        Feed(16);
        Refresh();
        values[t+"CarIdxLapDistPct"] = new[] { 0.35 };
        Feed(16);
        Refresh();
        Check(session.Act("AssumeFull") && Math.Abs((double)session.Operation("Fuel") - 79.225) < .001 &&
            (string)session.Operation("FuelSource") == "ASSUMED EST", "assumed tank starts at exit");
        model.Measured = 10;
        Feed(16, true);
        Refresh();
        model.Measured = 40;
        Feed(16, true);
        Refresh();
        Feed(16);
        Refresh();
        model.Measured = null;
        Refresh();
        Check(!session.Act("AssumeFull") && (double)session.Operation("Fuel") == 40,
            "measured departure invalidates full assumption");
        Check(session.Confirm(session.EditToken, 20, 4.5) && !session.Act("Push") && session.Operation("Target") == null, "withdraw inverted push band");
        Check(session.Confirm(session.EditToken, 20, 2.6) && !session.Act("Save") &&
            (string)session.Operation("BurnSource") == "MANUAL", "withdraw inverted save band");
        var plan = new EngineerPlan
        {
            Start = new DateTime(2027,1,30,23,50,0), Source = "LOCAL", Count = 5,
            Capacity = 80, Burn = 4, Pace = 100, Reserve = 4, Formation = 4, Lane = 25,
            Rate = 2, TyreTime = 20, Cadence = 2, Parallel = true,
            Roster = { new EngineerDuty { Driver = "A", Runs = 2 },
                new EngineerDuty { Driver = "B", Pace = 98, Burn = 3.8,
                AwayFrom = new DateTime(2027,1,31), Until = new DateTime(2027,1,31,2,0,0) } }
        };
        var rows = plan.Schedule();
        Check(rows[0].Laps == 18 && rows[1].Laps == 19 && rows[2].Laps == 20 && rows[2].Seconds == 1960,
            "owner reach, formation once, driver overrides");
        Check(rows[1].Local.Contains("31 Jan") && rows[1].Engineer == "B" && rows[2].Status.Contains("away"),
            "rotation, next duty, midnight and conflict");
        Check(rows[1].Tyres == "DRY" && rows[1].Loss == 63 && rows[4].Loss == 0, "cadence and terminal service");
        session.PlanFolder = System.IO.Path.Combine(folder,"plans");
        session.SaveOriginal(plan);
        plan.Changes[2] = new EngineerStop { Tyres = "WET", Driver = "B", Engineer = "A" };
        session.SetPlan(plan,false,false);
        Check(Equals(session.Read("Plan.Row2.Driver"),"B") && Equals(session.Read("Plan.Row2.Engineer"),"A") &&
            Equals(session.Read("Plan.Row2.LossSec"),session.Runs[1].Loss) && Equals(session.Read("Plan.Stops"),4) &&
            Equals(session.Read("Plan.Row2.BoxSec"),session.Runs[1].Loss-plan.Lane) && session.Read("Plan.OffsetSec")==null &&
            Equals(session.Read("Plan.TargetSec"),session.Runs[0].Seconds), "detached schedule stays separate from original");
        var historical = new EngineerEvent { Current = new EngineerStint { User=1, Pace={90,90,90} } };
        historical.Actual.Add(new EngineerStint { User=1, Driver="A", End=10, Pace={91,91,91} });
        historical.Actual.Add(new EngineerStint { User=2, Driver="B", Start=10, End=20, Pace={89,89,89}, TimingGap=true });
        var cells = new Dictionary<string,object>();
        EngineerSession.HistoryFields(cells,historical);
        Check(Equals(cells["History.Previous.Name"],"B") && cells["History.Previous.DurationSec"]==null &&
            Equals(cells["History.BestTeam.DeltaSec"],1d) && Equals(cells["History.Driver.DeltaSec"],-1d), "distinct eligible cohorts and signed deltas");
        historical.Current.Mixed = true;
        historical.Actual.Last().Partial = true;
        cells.Clear();
        EngineerSession.HistoryFields(cells,historical);
        Check(!cells.ContainsKey("History.Previous.Name") && !cells.ContainsKey("History.Driver.Name") &&
            Equals(cells["History.BestTeam.Name"],"A"), "partial and ambiguous history withheld");
        Check(session.Runs[1].Tyres == "WET" && session.Runs[1].Driver == "B" &&
            session.Latest().Schedule()[1].Tyres == "DRY" && session.Original.Changes.Count == 0, "original isolated");
        bool invalidPlan = false;
        try { var bad = plan.Copy(); bad.Rate = double.NaN; bad.Schedule(); }
        catch (System.IO.InvalidDataException) { invalidPlan = true; }
        Check(invalidPlan, "missing service input");
        var shortRun = new EngineerStint { Pace = new List<double> { 92, 95 } };
        Check(!shortRun.Average.HasValue && shortRun.Best == 92, "short runs have no qualified average");
        shortRun.Pace.Add(96);
        Check(shortRun.Average == shortRun.LastThree, "three samples qualify");
        var snap = session.Record.Snapshot();
        session.Record.Current.Pace.Add(95);
        Check(session.Record.Current.Pace.Count == snap.Current.Pace.Count + 1, "immutable pending history");
        {
            var rival = new EngineerRival();
            double simTime=0;
            int lapIndex=1;
            void Step(bool inPit, int ticks)
            {
                for(int j=0;j<ticks;j++) rival.Observe(simTime++,lapIndex,inPit,"Dry",true,"+3.7s");
            }
            Step(false,1);
            for(int i=0;i<3;i++)
            {
                Step(true,43);
                if(i==1)Check(rival.Estimate=="—","one observed run insufficient");
                if(i<2)for(int k=0;k<20;k++){Step(false,92);lapIndex++;}
                else Step(false,1);
            }
            Check(rival.Estimate=="L60–62" && rival.Gaps.Count==24,"observed range and gap history");
            for(int k=0;k<22;k++){lapIndex++;Step(false,92);}
            Check(rival.Estimate=="—","overdue range withdrawn");
            Step(true,44);Step(false,1);
            Check(rival.Estimate!="—","two comparable stints retained");
            rival.Observe(simTime++,lapIndex,false,"Wet",true,"—");
            Check(rival.Estimate=="—","changed conditions");
            rival.Break();
            Check(rival.Entries==4 && rival.Length=="—","withdraw current keep trips");
        }
        {
            var preview=session.Preview(false,null,null,99,15,null,"WET");
            Check(session.Runs[0].Laps==18 && session.Original.Changes.Count==0,"preview detached");
            session.Apply(preview);
            Check(session.Runs[0].Laps==15 && session.Runs[0].Tyres=="WET" && session.Runs[1].Driver=="B" &&
                session.Original.Changes.Count==0, "apply future only");
            bool stale=false;
            try { session.Apply(preview); } catch(System.IO.InvalidDataException){ stale=true; }
            Check(stale,"stale trial rejected");
            var partial = session.Preview(true,null,null,null,null,null,null,44,1);
            var projected = partial.Candidate.Schedule();
            Check(projected[3].FillTo == 44 && projected[3].Loss == 65 && projected[4].Laps == 10 &&
                projected[4].Reserve == 4 && projected[4].Loss == 0, "service only adds the difference and final reserve retained");
            Check(session.Runs[4].Laps == 19 && !session.Forecast.FinalTank.HasValue, "trial leaves active schedule alone");
            int rejected = 0;
            foreach (double target in new[] { 0, 4, 81, double.NaN })
                try { session.Preview(true,null,null,null,null,null,null,target); } catch(System.IO.InvalidDataException){ rejected++; }
            try { session.Preview(false,null,null,null,null,null,null,44); } catch(System.IO.InvalidDataException){ rejected++; }
            try { session.Preview(true,null,null,null,5,null,null,40); } catch(System.IO.InvalidDataException){ rejected++; }
            Check(rejected == 6, "no drain, invalid tank or scope");
            session.Apply(partial);
            Check(session.Forecast.FinalTank == 44 && !session.Original.FinalTank.HasValue &&
                session.Runs[3].Stop == "44 / DRY", "final target applied locally");
            var history=new EngineerEvent { Actual={new EngineerStint { Start=100,End=1650 }} };
            Check(EngineerSession.ObservedElapsed(history)==1550,"no guessed lane time");
            history.Current=new EngineerStint { Start=1720 };
            Check(EngineerSession.ObservedElapsed(history)==1620,"elapsed loss counted once");
        }
        Check(EngineerContext.Numeric(float.PositiveInfinity) == null && EngineerContext.Numeric(double.NaN) == null &&
            EngineerContext.Numeric(1234.5678f) == (double)1234.5678f,"preserve finite binary values");
        int skewed = 0;
        for (int frameNumber = 0; frameNumber < 600; frameNumber++)
        {
            double stamp = 9853.256197 + frameNumber / 60.0;
            if (EngineerContext.Numeric(stamp) != stamp) skewed++;
        }
        Check(skewed == 0, "same-frame time must not precede owner, rejected " + skewed + "/600");
        Console.WriteLine("PASS " + checks + " Engineer checks");
    }
}
