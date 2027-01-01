using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using LaunchPlugin;

internal static class EngineerRecoveryCases
{
    private sealed class Ticket : IEngineerAdmission
    {
        private EngineerWrite _bound;
        internal Ticket(EngineerWrite write) { _bound = write; }
        public bool TryTake(EngineerWrite write)
        {
            if (write != _bound || write == null) return false;
            _bound = null;
            return true;
        }
        public void Dispose() { _bound = null; }
    }

    internal static void Run(string folder, Action<bool,string> check, string phase = null)
    {
        const string Event = "live-2401-2-team";
        const int Last = 24653, Now = Last + 12000;
        long? epoch = 1;
        int driver = 1, camera = 0, team = 77, generation = 1, local = 2;
        bool replay = false, indexed = true;
        double? capacity = 73.6, pace = 106, push = null;
        double normal = 3.2, reserve = 1;
        string race = Event;
        double? measured = null;
        double pct = 0, distance = 0;
        var session = new EngineerSession();
        object Read(string field)
        {
            if (indexed && field == EngineerContext.T + "CarIdxOnPitRoad") return new[] { false };
            if (field == EngineerContext.T + "CarIdxLapCompleted") return phase == "working" ? (indexed ? new[] { (int)distance } : null) : new[] { 0 };
            if (field == EngineerContext.T + "CarIdxLapDistPct") return new[] { phase == "working" ? distance % 1 : pct };
            return null;
        }
        EngineerFrame Tick(int time, bool lane = false, bool publish = true)
        {
            var f = new EngineerFrame {
                Generation = generation, Event = race, Entry = team + "-77", Team = team, TeamRace = true,
                Player = 0, Camera = camera, Number = "77", Driver = driver == 1 ? "James" : "Michael",
                Local = local, Active = driver, Replay = replay, SimulatorPlayback = false,
                Driving = driver == local, Spectating = driver != local, Received = Stopwatch.GetTimestamp(),
                Time = time, SessionState = time == 0 ? 3 : 4
            };
            session.Update(f, folder, Read, lane);
            if (publish)
            {
                session.SetInputs(new EngineerInputs { Normal = normal, Capacity = capacity, Pace = pace, Pit = 0,
                    Margin = reserve, Measured = measured, Push = push });
                session.Project(f, Read, null, null, null, null, true);
            }
            return f;
        }
        bool commit = true;
        IEngineerAdmission Gate(EngineerWrite write, EngineerFrame current) =>
            commit && write.Epoch == epoch && System.Threading.Monitor.IsEntered(session.Sync) ? new Ticket(write) : null;
        void Restart(int time, bool provider = true)
        {
            session.Flush();
            session = new EngineerSession();
            if (provider) { session.RecoveryAuthority = f => epoch; session.Admit = Gate; }
            Tick(time);
            session.Flush();
            Tick(time);
            session.Flush();
        }
        void Reject(Action action, string name)
        {
            try { action(); }
            catch (InvalidDataException) { check(true,name); return; }
            check(false,name);
        }

        if (phase == "keypad")
        {
            replay = true;
            normal = 0;
            reserve = .10;
            int time = 1;
            Restart(time);
            object Op(string field) => session.Operation(field);
            bool Act(string name) => session.Act(name);
            void Advance(bool lane = false) => Tick(++time, lane);
            void Open(string mode)
            {
                session.Acknowledge();
                check(Act("OpenFuel") && Act("Pad" + mode) && Equals(Op("PadEntry"), "") &&
                    Equals(Op("PadIsFuel"), mode == "Fuel") && Equals(Op("PadCanSet"), false), "fresh " + mode);
            }
            void Enter(string digits)
            {
                foreach (char digit in digits)
                    check(Act(digit == '.' ? "PadPoint" : "Pad" + digit), "accepted digit " + digit);
            }
            void Interrupted(string why)
            {
                check(!Equals(Op("PadActive"), true) && !Act("PadSetFuel") && !Act("PadSetBurn"), why);
            }
            void Near(string field, double expected)
            {
                check(Op(field) is double n && Math.Abs(n - expected) < 1e-8, field + " expected " + expected + " got " + Op(field));
            }

            check(EngineerSession.ShortDuration(3599) == "59:59" && EngineerSession.ShortDuration(3600) == "01:00:00" &&
                EngineerSession.ShortDuration(null) == "--", "compact clock boundary");
            check(Act("OpenFuel") && !Act("PadBurn") && !Act("PadFuel"), "alert first");
            session.Acknowledge();
            check(!Act("PadFuel") && !Act("RatePlus") && !Act("FuelPlus") && Op("Fuel") == null && Op("Burn") == null, "no invented starting point");
            Open("Burn");
            check(!Act("PadSetBurn") && !Act("Pad-") && !Act("PadNaN") && !Act("PadInfinity"), "no signed or special input");
            Enter("000.");
            check(Equals(Op("PadEntry"), "0.") && !Act("PadSetBurn") && !Act("PadPoint") &&
                Equals(Op("PadCorrection"), true) && Act("PadBack"), "incomplete and repeated separator");
            Enter("00");
            check(!Act("PadSetBurn") && Act("PadBack") && Act("Pad1") && Equals(Op("PadCanSet"), true), "burn floor");
            check(!Act("Pad9") && !Act("PadSetBurn") && Act("PadBack") && Act("PadCancel"), "excess burn precision");
            Open("Burn");
            Enter("003.17");
            check(!Act("PadSetFuel") && Act("PadSetBurn") && !Act("PadSetBurn") && Op("Fuel") == null && Op("Confirmed") == null,
                "direct non-grid burn only");
            Near("Burn", 3.17);
            check(Act("PadFuel"), "same screen after first burn");
            Enter("55.0");
            check(!Act("PadSetFuel") && Equals(Op("PadEntry"), "55.0") && Equals(Op("PadHint"), "Wait for the next update"),
                "repeat digits retained on consumed frame");
            Advance();
            check(!Act("PadBurn") && !Act("ReserveUp") && !Act("RatePlus") && !Act("ConfirmFuel") &&
                !Act("Pad1") && !Act("PadSetFuel") && Act("PadBack") && Act("PadSetFuel") &&
                !Act("PadSetFuel") && !Act("ConfirmFuel"), "modal, excess fuel precision, single tablet commit");
            Near("Fuel", 55);
            check(Op("Confirmed") == null && Equals(Op("FuelDirty"), true) && Op("Reach") != null, "predictions without report");
            pct = .25;
            Advance();
            check(Act("ConfirmFuel") && !Act("ConfirmFuel"), "separate report");
            Near("Confirmed", 55);
            Near("ConfirmedLap", 1);
            Near("AgeSec", 1);
            Near("Fuel", 55-.25*3.17);
            Open("Fuel");
            string token = session.EditToken;
            Enter("012345678900");
            check(Equals(Op("PadEntry"), "12345678900") && !Act("PadSetFuel"), "rapid ordered deliveries, capacity");
            pct = .4;
            Advance();
            check(Act("PadCancel") && session.EditToken == token && Equals(Op("FuelDirty"), false), "cancel no edit");
            Near("Fuel", 55-.4*3.17);
            Near("AgeSec", 2);
            Open("Burn");
            Enter("3.1");
            check(Act("PadSetBurn") && Equals(Op("FuelDirty"), true), "no trailing zero needed");
            pct = .6;
            Advance();
            Near("Fuel", 55-.4*3.17-.2*3.1);
            Near("Confirmed", 55);
            check(Act("ReserveDown"), "first reserve step");
            Advance();
            check(Act("ReserveDown") && Equals(Op("ReserveLocal"), true), "explicit zero");
            Near("ReservePercent", 0);
            Advance();
            check(Act("InheritReserve") && Equals(Op("ReserveLocal"), false) && Equals(Op("FuelDirty"), true), "reset to inherited");
            Near("ReservePercent", 10);
            Near("AgeSec", 5);
            Open("Fuel");
            Enter("73.7");
            check(!Act("PadSetFuel") && Act("PadBack") && Act("Pad6"), "capacity boundary");
            Advance();
            token = session.EditToken;
            check(Act("PadSetFuel") && !session.EditFuel(token, 21, null), "tablet wins competing WPF");
            Near("Fuel", 73.6);
            Open("Fuel");
            Enter("9");
            check(session.EditFuel(session.EditToken, 50, null), "WPF wins competing tablet");
            Interrupted("invalidated by WPF");
            for (int i=0; i<3; i++)
            {
                Open("Fuel");
                Enter("0");
                check(Act("CloseFuel") && !Act("PadSetFuel"), "navigation interrupt");
                Near("Fuel", 50);
            }
            Open("Fuel");
            Enter("47");
            capacity = 46; Advance();
            Interrupted("capacity changed");
            capacity = null; Advance();
            Open("Fuel");
            Enter("151");
            check(Act("PadSetFuel"), "no assumed capacity");
            Open("Fuel");
            Enter("12345678901234567");
            Advance();
            check(!Act("PadSetFuel"), "no silent floating point loss");
            check(Act("PadCancel"), "cancel unrepresentable value");
            Open("Fuel");
            Enter("45");
            measured = 0; Advance();
            Interrupted("new measurement");
            check(Act("OpenFuel") && !Act("FuelPlus") && !Act("PadFuel") && !Act("ConfirmFuel"), "measured zero locked");
            Near("Fuel", 0);
            Open("Burn");
            Enter(".94");
            check(Act("PadSetBurn"), "burn independent of measured zero");
            Near("Fuel", 0);
            Near("Burn", .94);
            Open("Burn");
            Enter("3");
            var properties = new System.Collections.Generic.Dictionary<string, Func<object>>();
            session.Register(properties.Add);
            var wide = properties["RE.WideTraffic"];
            session.TrafficScale();
            check(Equals(wide(), false), "widget scale behind mask");
            measured = 4; Advance();
            check(!string.IsNullOrEmpty(session.Read("Message") as string), "alert above entry");
            measured = 0; Advance();
            Interrupted("pit warning cleared");
            Open("Burn");
            Enter("3");
            session.ObserveRejoin(true);
            check(!Act("PadBurn"), "no reentry during rejoin");
            session.ObserveRejoin(false);
            Interrupted("rejoin between fuel samples");
            Open("Burn");
            Enter("3");
            driver = 3; Advance();
            Interrupted("driver change");
            Open("Burn");
            Enter("3");
            local = 0; Advance();
            Interrupted("role withdrawal");
            local = 2; Advance();
            Open("Burn");
            Enter("3");
            pct = .2; Advance();
            pct = .7; Advance();
            Interrupted("staggered progress");
            Open("Burn");
            Enter("3");
            measured = null; Advance();
            Interrupted("measurement withdrawn");
            Open("Burn");
            Enter("3");
            Advance(true);
            Interrupted("automatic pit");
            check(!Act("OpenFuel"), "active visit");
            normal = 0; measured = 0; pct = 0; race += "-new";
            Restart(++time);
            check(Op("Burn") == null && Equals(Op("Fuel"), 0d), "measured zero, unknown burn");
            Open("Burn");
            Enter("3.13");
            check(Act("PadSetBurn") && !Act("PadFuel"), "initial measured burn");
            Open("Burn");
            Enter("4");
            session.Suspend();
            Interrupted("suspension");
            normal = 3.1; measured = null;
            Restart(++time);
            Open("Fuel");
            Enter("42");
            var staleFrame = Tick(++time);
            staleFrame.Received -= 3 * Stopwatch.Frequency;
            Interrupted("expired publication");
            Restart(++time);
            Open("Fuel");
            Enter("0");
            check(Act("PadSetFuel") && Equals(Op("Fuel"), 0d) && !Equals(Op("FuelSource"), "MEASURED"),
                "manual zero, known inherited burn");
            Open("Fuel");
            Enter("12");
            generation++;
            race += "-event";
            Advance();
            session.Flush();
            Advance();
            Interrupted("changed subject event and generation");
            session.Flush();
            return;
        }

        if (phase == "working")
        {
            replay = true;
            reserve = .125;
            push = 3.4;
            Restart(1);
            object Op(string name) => session.Operation(name);
            bool Step(string action) => session.AdjustFuel(session.EditToken,action);
            void Near(string name, double expected)
            {
                var result = Op(name);
                check(result is double n && Math.Abs(n - expected) < 1e-8, name+" expected "+expected+" got "+result);
            }
            check(Op("Fuel")==null && Equals(Op("FuelSource"),"UNKNOWN") && Equals(Op("Reminder"),true) &&
                !Step("FuelPlus") && !Step("ConfirmFuel"),"no guessed tank or report");
            check(!session.EditFuel(session.EditToken, double.NaN, 3) && !session.EditFuel(session.EditToken,74,null)
                && !session.EditFuel(session.EditToken,0,0) && !session.EditFuel(session.EditToken,0,double.PositiveInfinity),
                "invalid input rejected without partial changes");
            check(session.EditFuel(session.EditToken,60,3.2) && Step("ConfirmFuel"),"opening driver observation");
            string old = session.EditToken;
            check(!Step("ConfirmFuel"),"duplicate at same clock");
            for (int i=1; i<=40; i++) { distance=i*.25; Tick(1+i); }
            Near("Fuel",28);
            check(Step("RateMinus") && Step("RateMinus") && !session.ConfirmFuel(old),"prospective pair and stale confirmation");
            Near("Fuel",28);
            Near("Burn",3.10);
            Near("Confirmed",60);
            Near("ConfirmedLap",1);
            Near("AgeSec",40);
            for (int i=41; i<=44; i++) { distance=i*.25; Tick(1+i); }
            Near("Fuel",24.9);
            check(session.Act("Push") && Step("RatePlus"),"push does not change deduction basis");
            distance=11.25; Tick(46);
            Near("Fuel",24.9-.25*3.15);
            check(Step("RateMinus") && session.Act("Normal"),"change back at quarter lap");
            distance=11.5; Tick(47);
            Near("Fuel",24.9-.25*(3.15+3.1));
            for (int i=0;i<100;i++) if (!Step("RatePlus") || !Step("RateMinus")) throw new Exception("step drift");
            Near("Burn",3.10);
            check(session.EditFuel(session.EditToken,48,3.204) && Step("ConfirmFuel"),"two-decimal adoption");
            Near("Burn",3.20);
            var fullReach=Op("Reach");
            check(session.Act("OpenFuel") && session.Act("FuelMinus") && !session.Act("FuelMinus"),"consume once on duplicate delivery");
            Near("Fuel",47);
            check(session.Act("CloseFuel") && !session.Act("FuelMinus") && session.Act("OpenFuel"),"close and reopen");
            Tick(48);
            check(session.Act("FuelMinus") && session.Act("CloseFuel") && !session.Act("Apply"),"second exit and stale Apply");
            Near("Fuel",46);
            Near("Confirmed",48);
            Near("AgeSec",1);
            check(!Equals(Op("Reach"),fullReach) && Equals(Op("FuelDirty"),true),"immediate predictions");
            Near("ReservePercent",12.5);
            check(Step("ReserveDown") && Step("ReserveDown") && Step("ReserveDown") && !Step("ReserveDown"),"directional entry and explicit zero");
            for (int i=0;i<=6;i++)
            {
                if (i>0) check(Step("ReserveUp"),"five point step");
                Near("ReservePercent",5*i);
                Near("Reserve",.16*i);
                check(Equals(Op("ReserveLocal"),true) && Equals(Op("FuelDirty"),true),"local and dirty independent");
            }
            check(!Step("ReserveUp") && reserve==.125,"maximum and unchanged upstream");
            reserve=.17; Tick(49);
            Near("ReservePercent",30);
            check(Step("InheritReserve") && !Step("InheritReserve"),"return to inherited");
            Near("ReservePercent",17);
            Near("Confirmed",48);
            Near("AgeSec",2);
            check(session.EditFuel(session.EditToken,25,3),"fresh moving observation");
            distance=11.75; Tick(50);
            check(session.Act("OpenFuel") && session.Act("CloseFuel"),"movement during navigation");
            distance=12; Tick(51);
            check(session.Act("OpenFuel") && session.Act("ConfirmFuel"),"explicit confirmation after movement");
            Tick(51);
            check(!session.Act("ConfirmFuel"),"a repeated delivery cannot move the observation");
            Near("Fuel",23.5);
            Near("Confirmed",25);
            Near("ConfirmedLap",12);
            Near("AgeSec",2);
            check(session.Record.Operations.ConfirmationProgress==11.5 && Step("ReserveUp") &&
                Equals(Op("FuelDirty"),false),"original progress and clean reserve-only change");
            Tick(1248);
            check(Equals(Op("Reminder"),false),"1199 seconds");
            Tick(1249);
            check(Equals(Op("Reminder"),true),"1200 seconds");
            check(session.Act("OpenFuel"),"tablet opened");
            old=session.EditToken;
            check(session.EditFuel(old,23.75,null) && !session.Act("FuelPlus") && !session.AdjustFuel(old,"RatePlus"),
                "keyboard wins competing revision");
            check(Step("FuelPlus") && Step("RatePlus"),"quantity before burn");
            Near("Fuel",24.75);
            old=session.EditToken;
            measured=0; Tick(1250);
            Near("Fuel",0);
            check(!Step("FuelPlus") && !Step("ConfirmFuel") && !session.EditFuel(old,20,3) &&
                Equals(Op("Reminder"),false),"authoritative zero and pending report withdrawn");
            measured=null; Tick(1251);
            Near("Fuel",0);
            check(!Step("FuelMinus") && session.EditFuel(session.EditToken,capacity,.01) && !Step("RateMinus") &&
                !Step("FuelPlus"),"boundaries");
            old=session.EditToken;
            driver=3; Tick(1252);
            check(!session.ConfirmFuel(old) && Equals(Op("ReserveLocal"),true),"relief preserves reserve only for same team");
            old=session.EditToken;
            indexed=false; Tick(1253);
            check(!Step("RatePlus") && !session.ConfirmFuel(old) && Op("Fuel")==null,"missing progress");
            indexed=true; Tick(1254,true);
            check(!Step("ReserveUp") && !Step("ConfirmFuel"),"active lane");
            Tick(1255);
            check(Op("Fuel")==null && session.EditFuel(session.EditToken,null,3.1) && Op("Fuel")==null,
                "burn alone cannot restore fuel");
            team++; Tick(1256);
            check(Equals(Op("ReserveLocal"),false) && Op("Confirmed")==null,"new team");
            check(Step("ReserveUp"),"second team override");
            race+="-new"; Tick(1257);
            check(Equals(Op("ReserveLocal"),false) && !Directory.Exists(folder),"new race and replay isolation");
            check(session.EditFuel(session.EditToken,25,null),"unconfirmed inherited burn");
            normal=3.1; distance+=.25; Tick(1258);
            Near("Fuel",24.2);
            distance+=.25; Tick(1259);
            Near("Fuel",23.425);
            return;
        }
        if (phase == "reserve-save" || phase == "reserve-read" || phase == "reserve-expire" || phase == "reserve-reset")
        {
            reserve=.05;
            if (phase=="reserve-save")
            {
                Restart(1,false);
                check(session.AdjustFuel(session.EditToken,"ReserveDown") && session.Act("Select"),"in-memory zero and ordinary save");
                session.Flush();
                var legacyEvent=new EngineerStore(folder,session.Record.Key).Read(session.Record.Key);
                check(!legacyEvent.PitReservePercent.HasValue && legacyEvent.Operations.Max,"no passive piggyback on service write");
                Restart(2);
                check(Equals(session.Operation("ReserveLocal"),false),"legacy file without percentage");
                session.Admit=Gate;
                check(session.AdjustFuel(session.EditToken,"ReserveDown"),"qualified zero");
                session.Flush();
                check(new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).PitReservePercent==0,"durable explicit zero");
                return;
            }
            driver=3;
            session.RecoveryAuthority=f=>epoch;
            Tick(phase=="reserve-read" ? 4 : 6);
            session.Flush();
            Tick(phase=="reserve-read" ? 4 : 6);
            check(session.Available && session.Storage=="Reserve held" && !session.Record.ProtectedReserve &&
                Equals(session.Operation("ReserveLocal"),false) && !session.Record.Operations.Max,
                "monitor without adopting protected reserve or service");
            session.Admit=Gate;
            Tick(phase=="reserve-read" ? 4 : 6);
            session.Flush(); // fresh store read before adopting held state
            Tick(phase=="reserve-read" ? 4 : 6);
            session.Flush();
            check(Equals(session.Operation("ReservePercent"),0d) && session.Record.Operations.Max &&
                session.Record.Drivers.First().User==1,"same event, new process and driver, history retained");
            if (phase=="reserve-read")
            {
                session.Suspend();
                Tick(5);
                check(Equals(session.Operation("ReserveLocal"),true),"same entry reconnection");
                session.Flush();
            }
            if (phase=="reserve-expire")
            {
                session.BeforeWrite=()=>epoch++;
                check(session.AdjustFuel(session.EditToken,"ReserveUp"),"queue reserve");
                session.Flush();
                check(session.Storage=="Unsaved" && new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).PitReservePercent==0,
                    "expired before replace");
                session.BeforeWrite=null;
                session.Act("Clear");
                session.Flush();
                check(new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).Operations.Max,
                    "new epoch cannot replay a withdrawn reserve on an ordinary save");
                Tick(6);
                check(session.Available && session.Record.ProtectedReserve==false &&
                    Equals(session.Operation("ReserveLocal"),false),"expired edit withdrawn");
                Restart(6);
                commit=false;
                check(session.AdjustFuel(session.EditToken,"ReserveUp"),"exercise denied commit admission");
                session.Flush();
                check(new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).Operations.Max,"ordinary save guarded too");
            }
            if (phase=="reserve-reset")
            {
                check(session.AdjustFuel(session.EditToken,"InheritReserve"),"explicit reset");
                session.Flush();
                check(!new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).PitReservePercent.HasValue,"durable reset");
            }
            return;
        }

        // The Cloud runner waits for full process exit between each phase.
        if (phase == "return" || phase == "receipt")
        {
            driver = 2;
            local = 3;
            Restart(phase == "return" ? Now : Now + 60);
            var checkpoint = session.Record.Recovery;
            check(session.FollowKey == null && session.Record.Actual.Count == 0, "cold restart detached");
            if (phase == "return")
            {
                check(checkpoint.Gaps.Single().Unverified == 5 && session.Confirm(session.EditToken,48,3.2), "cold report");
                session.Flush();
                var request = session.InspectRecovery("0435Z");
                check(request.Margin.Value.TotalSeconds == 104 && session.RequestRecovery(request,true), "cold apply");
                session.Flush();
                check(session.LockedRuns == 16, "cold durable publication");
            }
            else
            {
                check(checkpoint.Audit.Single().Index == 15 && checkpoint.Gaps.Count == 2 &&
                    RecoveryPreview.Z(checkpoint.Rows[15].PitUtc) == "0435Z" &&
                    RecoveryPreview.Z(checkpoint.Rows[16].PitUtc) == "0520Z", "cold receipt and fixed rows");
            }
            return;
        }

        var plan = new EngineerPlan {
            Source = "Daytona 24 · GT3 #77", Start = new DateTime(2027,1,30,18,1,8,DateTimeKind.Utc),
            Count = 20, Capacity = 73.6, Burn = 3.2, Pace = 106, Reserve = 3.2, Lane = 32.8, Rate = 2,
            Roster = { new EngineerDuty { Driver = "Michael" }, new EngineerDuty { Driver = "Andy", Runs = 2 } }
        };
        if (phase == "keypad-advice" || phase == "reserve-advice" || phase == "admission" || phase == "queued" || phase == "materiality")
        {
            Restart(0);
            Tick(1);
            session.SetPlan(plan,true,true);
            session.Flush();
            session.Suspend();
            local = driver;
            capacity = 83.2;
            push = 3.3;
            measured = 48.2;
            Tick(Now);
            session.Flush();
            RecoveryPreview Evidence() => session.InspectRecovery("0435Z");
            var sufficient = Evidence();
            check(sufficient.Margin.Value.TotalSeconds == 104 && sufficient.Block == null, "B Daytona positive control");
            if (phase == "keypad-advice")
            {
                session.Acknowledge();
                check(session.Act("OpenFuel") && session.Act("PadBurn") && session.Act("Pad3") &&
                    session.Act("PadPoint") && session.Act("Pad1") && sufficient.SameDecision(Evidence()),
                    "digits alone preserve the decision");
                check(session.Act("PadSetBurn") && !sufficient.SameDecision(Evidence()) &&
                    !session.RequestRecovery(sufficient,true), "keypad burn supersedes recovery approval");
                session.Flush();
                return;
            }
            if (phase == "reserve-advice")
            {
                reserve=.1;
                measured=null;
                Tick(Now+1);
                check(session.Confirm(session.EditToken,48,3.2),"report before edit");
                session.Flush();
                var openingAdvice=Evidence();
                check(session.AdjustFuel(session.EditToken,"FuelMinus") && !openingAdvice.SameDecision(Evidence()) &&
                    Evidence().FuelSource=="WORKING EST","working edit invalidates advice");
                var working=Evidence();
                check(session.AdjustFuel(session.EditToken,"RateMinus") && !working.SameDecision(Evidence()),"rate invalidates advice");
                var rate=Evidence();
                check(session.ConfirmFuel(session.EditToken) && !rate.SameDecision(Evidence()),"report invalidates advice");
                session.Flush();
                var confirmed=Evidence();
                check(session.AdjustFuel(session.EditToken,"ReserveUp") && !confirmed.SameDecision(Evidence()) &&
                    Evidence().ReserveFraction==.15 && Evidence().FollowingLaps==confirmed.FollowingLaps &&
                    Evidence().ReportAge==confirmed.ReportAge,"local advice separate from future forecast and age");
                var adjusted=Evidence();
                session.Flush();
                session.BeforeWrite=()=>{ session.BeforeWrite=null; session.AdjustFuel(session.EditToken,"ReserveUp"); };
                check(session.RequestRecovery(adjusted,true),"queue before reserve changes");
                session.Flush();
                check(session.FollowKey==null && session.Record.Recovery.Audit.Count==0,"queued reserve change veto");
                return;
            }
            if (phase == "queued")
            {
                session.BeforeWrite = () => { measured = 44; Tick(Now + 1); };
                check(session.RequestRecovery(sufficient,true), "B11 queued against sufficient fuel");
                session.Flush();
                check(session.FollowKey == null && session.Record.Recovery.Audit.Count == 0 &&
                    new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).Recovery.Audit.Count == 0,
                    "B11 shortfall during write must veto durable Apply");
                return;
            }
            Tick(Now + 1);
            check(sufficient.SameDecision(Evidence()), "B1 forward time");
            measured = 48.1;
            Tick(Now + 2);
            check(sufficient.SameDecision(Evidence()), "B2 same reach and margin class");
            measured = 44;
            Tick(Now + 2);
            var shortfall = Evidence();
            check(shortfall.Margin < TimeSpan.Zero, "B shortfall boundary reached");
            if (phase == "admission")
            {
                bool accepted = session.RequestRecovery(sufficient,true);
                check(!accepted && session.FollowKey == null, "B10 obsolete positive margin must not admit Apply");
                check(!session.RequestRecovery(shortfall,false) && session.RequestRecovery(shortfall,true),
                    "B10 revised advisory requires explicit acknowledgement");
                session.Flush();
                check(session.Record.Recovery.Audit.Single().Request == shortfall.Request,
                    "B10 only the renewed request committed");
                return;
            }
            check(!sufficient.SameDecision(shortfall), "B3 fuel margin becomes insufficient");
            measured = 48.1;
            Tick(Now + 2);
            check(!shortfall.SameDecision(Evidence()), "B4 shortfall becomes margin");
            pace = 98;
            Tick(Now + 2);
            var slowReach = Evidence();
            check(slowReach.Laps == sufficient.Laps && slowReach.Margin < TimeSpan.Zero &&
                !sufficient.SameDecision(slowReach), "B3 sign changes with identical complete laps");
            pace = null;
            Tick(Now + 2);
            check(!slowReach.SameDecision(Evidence()) && !Evidence().Reach.HasValue, "B5 lost qualified reach");
            pace = 106;
            measured = 52;
            Tick(Now + 2);
            check(Evidence().Margin > TimeSpan.Zero && !sufficient.SameDecision(Evidence()), "B9 extra usable lap");
            measured = 48.1;
            capacity = 73.6;
            Tick(Now + 2);
            var infeasible = Evidence();
            check(!sufficient.SameDecision(infeasible) && infeasible.Warning.Contains("may exceed"),
                "B7 following interval now exceeds range");
            capacity = null;
            Tick(Now + 2);
            check(!sufficient.SameDecision(Evidence()) && !infeasible.SameDecision(Evidence()) &&
                Evidence().Warning == "Check fuel range", "B8 both known states differ from unavailable capacity");
            capacity = 83.3;
            normal = 3.20001;
            Tick(Now + 2);
            check(sufficient.SameDecision(Evidence()), "B2 sub-display burn and same range capacity");
            normal = 3.19;
            Tick(Now + 2);
            check(Evidence().Laps == sufficient.Laps && !sufficient.SameDecision(Evidence()), "B9 changed adopted burn");
            normal = 3.2;
            reserve = .9;
            Tick(Now + 2);
            check(!sufficient.SameDecision(Evidence()), "B9 changed reserve");
            reserve = 1;
            measured = null;
            Tick(Now + 2);
            check(Evidence().Fuel.HasValue && !sufficient.SameDecision(Evidence()), "B6 measured becomes estimated");
            measured = 0;
            Tick(Now + 2);
            var zero = Evidence();
            check(zero.Fuel == 0 && !zero.Reach.HasValue && zero.FuelSource == "MEASURED", "B5 measured zero");
            measured = .1;
            Tick(Now + 2);
            check(!zero.SameDecision(Evidence()), "B5 zero differs from positive below reserve");
            measured = null;
            pct = .1;
            Tick(Now + 2);
            check(!Evidence().Fuel.HasValue && !zero.SameDecision(Evidence()), "B5 known to unknown");
            check(session.Confirm(session.EditToken,48.1,3.2), "B1 fresh report");
            session.Flush();
            var report = Evidence();
            Tick(Now + 3);
            check(report.SameDecision(Evidence()), "B1 advancing report age alone");
            check(session.Act("Push"), "B9 mode selection");
            session.Flush();
            check(!report.SameDecision(Evidence()) && !session.RequestRecovery(report,true), "B9 changed operating mode");
            var stable = Evidence();
            pct = .101;
            Tick(Now + 4);
            check(stable.SameDecision(Evidence()) && stable.Fuel != Evidence().Fuel, "B2 ordinary progress and fuel use");
            check(session.RequestRecovery(stable,true), "B1 unchanged decision can apply");
            session.Flush();
            check(session.LockedRuns == 16 && session.Record.Recovery.Audit.Count == 1, "B1 durable after forward movement");
            return;
        }
        if (phase == "replacement-return" || phase == "failure-return")
        {
            Restart(Now);
            var recovered = session.Record.Recovery;
            var ids = File.ReadAllLines(Path.Combine(folder, "ids"));
            check(session.FollowKey == null, "A5 cold restart never follows");
            if (phase == "failure-return")
                check(recovered.Superseded && recovered.PlanId.ToString() == ids[0] && session.InspectRecovery() == null,
                    "A6 interrupted replacement leaves only the retired checkpoint");
            else
            {
                check(!recovered.Superseded && recovered.PlanId.ToString() == ids.Last() &&
                    !ids.Take(ids.Length-1).Contains(recovered.PlanId.ToString()), "A5 only the final ID returns");
                check(recovered.Original.Source == "revised" && recovered.Forecast.Source == "latest" &&
                    session.InspectRecovery().Source == recovered && recovered.Gaps.Count == 1, "A5 latest pair and one gap");
            }
            return;
        }
        if (phase == "replace" || phase == "failure")
        {
            Restart(0);
            Tick(1);
            session.PlanFolder = Path.Combine(folder, "originals");
            session.SetPlan(plan,false,false);
            session.SaveOriginal(session.Forecast);
            session.SetPlan(session.Forecast,false,true);
            session.Flush();
            var first = session.Record.Recovery;
            var path = Path.Combine(folder, "ids");
            File.WriteAllLines(path, new[] { first.PlanId.ToString() });
            var archive = Directory.GetFiles(session.PlanFolder,"*.json").Single();
            var bytes = File.ReadAllBytes(archive);
            var disk = new EngineerStore(folder,session.Record.Key);
            var previous = first;
            void Attach(string label)
            {
                session.SetPlan(session.Forecast,false,true);
                session.Flush();
                var fresh = disk.Read(session.Record.Key).Recovery;
                check(!fresh.Superseded && fresh.PlanId != previous.PlanId && fresh.Revision > previous.Revision &&
                    fresh.Revision == session.ForecastRevision && fresh.OriginalRevision == fresh.Revision &&
                    fresh.PlanId == session.Record.Recovery.PlanId, label);
                File.AppendAllLines(path,new[] { fresh.PlanId.ToString() });
                previous = fresh;
            }
            // Exercise the exact DETACH button call, including its queued save.
            session.SetPlan(session.Forecast,false,false);
            if (phase == "failure")
            {
                session.Flush();
                session.BeforeWrite = () => { throw new IOException("interrupted replacement"); };
                session.SetPlan(session.Forecast,false,true);
                session.Flush();
                check(session.Storage == "Unsaved" && session.Record.Recovery.Superseded &&
                    disk.Read(session.Record.Key).Recovery.Superseded, "A6 interrupted publication stays retired");
                return;
            }
            Attach("A1 explicit detach and eligible Follow must replace the retired checkpoint");
            session.SetPlan(session.Forecast,false,false);
            var revised = plan.Copy();
            revised.Source = "revised";
            revised.Pace = 107;
            session.SetPlan(revised,false,false);
            Attach("A2 changed working schedule");
            check(previous.Original.Pace == 106 && previous.Forecast.Pace == 107, "A2 independent original");
            session.SetPlan(session.Forecast,false,false);
            session.SaveOriginal(session.Forecast);
            Attach("A3 revised original");
            check(previous.Original.Source == "revised" && Directory.GetFiles(session.PlanFolder,"*.json").Length == 2 &&
                bytes.SequenceEqual(File.ReadAllBytes(archive)), "A3 archived originals preserved");
            session.SetPlan(session.Forecast,false,false);
            session.Flush();
            var latest = revised.Copy();
            latest.Source = "latest";
            session.SetPlan(latest,false,false);
            Attach("A4 repeated replacement within the qualified interval");
            check(File.ReadAllLines(path).Distinct().Count() == 5 && first.Revision < previous.Revision, "A7 no ID reuse");
            epoch = null;
            session.SetPlan(session.Forecast,false,false);
            check(session.Storage == "Unsaved" && !disk.Read(session.Record.Key).Recovery.Superseded,
                "A8 unqualified detach is local only");
            Reject(() => session.SetPlan(session.Forecast,false,true), "A8 uncertain authority cannot replace");
            check(session.FollowKey == null && session.Record.Recovery.Superseded, "A8 remains retired locally");
            epoch = 2;
            Tick(2);
            Reject(() => session.SetPlan(latest,true,true),"A8 no deferred retirement under another interval");
            check(session.Available && session.FollowKey==null && session.Record.Recovery==null &&
                !disk.Read(session.Record.Key).Recovery.Superseded,"A8 monitoring without rewriting history");

            // A cold read is partial. Exercise a queued successor with its own
            // continuous observation from green, leaving the A5 file intact.
            folder = Path.Combine(folder,"successor");
            Restart(0);
            Tick(1);
            session.Flush();
            session.SetPlan(plan,true,true);
            session.Flush();
            session.SetPlan(plan,false,false);
            session.Flush();
            session.BeforeWrite = () => epoch++;
            session.SetPlan(plan,false,true);
            session.Flush();
            session.BeforeWrite = null;
            check(session.Storage == "Unsaved" && session.FollowKey == null && session.Record.Recovery.Superseded &&
                new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).Recovery.Superseded,
                "A8 expiry during replacement cannot publish");
            Tick(3);
            Reject(() => session.SetPlan(plan,true,true),"A8 expired successor cannot retry");
            return;
        }
        Restart(0);
        Tick(1);
        session.SetPlan(plan, true, true);
        var trial = session.Preview(false,null,null,105,null,null,null);
        check(session.Confirm(session.EditToken, 38, 3.2), "initial report");
        for (int t = 3; t <= Last; t += 2) Tick(t, false, false);
        session.Flush();
        check(new EngineerStore(folder,session.Record.Key).Read(session.Record.Key).Recovery.Through == Last,
            "End flush persists final qualified observation without suspend");
        if (phase == "save") return;
        session.Suspend();
        session.Flush();
        var key = session.Record.Key;
        var file = Directory.GetFiles(folder, "*.json").Single();
        var store = new EngineerStore(folder, key);
        var saved = store.Read(key);
        check(saved.Recovery.Through == Last && saved.Recovery.Driver == "James" && session.FollowKey == null,
            "save last observation before detach");
        // Isolate independent scenarios by restoring the complete synthetic file set.
        Action Capture()
        {
            var files = Directory.GetFiles(folder, Path.GetFileName(file) + "*").ToDictionary(x => x, File.ReadAllBytes);
            var head = Directory.GetFiles(folder+".continuity",Path.GetFileNameWithoutExtension(file)+".head").Single();
            files.Add(head, File.ReadAllBytes(head));
            return () => {
                session.Flush();
                foreach (var path in Directory.GetFiles(folder, Path.GetFileName(file) + "*"))
                    if (!files.ContainsKey(path)) File.Delete(path);
                foreach (var item in files) File.WriteAllBytes(item.Key, item.Value);
            };
        }
        var restoreSeed = Capture();
        var seed = File.ReadAllText(file);
        driver = 2;
        local = 3;
        team = 78;
        Restart(Now);
        check(session.Record.Recovery == null, "different team");
        team = 77;
        race = "live-2402-2-team";
        Restart(Now);
        check(session.Record.Recovery == null, "different race at same circuit");
        race = Event;
        replay = true;
        Restart(Now);
        check(session.Storage == "Replay" && session.InspectRecovery() == null && File.ReadAllText(file) == seed, "replay isolation");
        replay = false;
        Restart(Now);
        camera = 7;
        Tick(Now);
        var gap = session.Record.Recovery.Gaps.Single();
        check(gap.Unverified == 5 && gap.Until - gap.From == 12000 && RecoveryPreview.Z(gap.StartUtc) == "0052Z" &&
            RecoveryPreview.Z(gap.EndUtc) == "0412Z" && gap.LastDriver == "James", "one Daytona gap");
        check(session.Record.Actual.Count == 0 && session.Record.Current.TimingGap && session.Record.Current.Points == null &&
            session.Record.Trips == 0 && session.FollowKey == null && session.Forecast == null, "no invented history or automatic follow");
        check(session.InspectRecovery().Fuel == null && (double)session.Operation("AgeSec") == Now - 1,
            "old report cannot become current");
        Reject(() => session.SetPlan(plan,false,true), "ordinary Follow remains guarded");
        check(session.Read("StintLaps") == null && session.InspectRecovery().BurnSource == "MANUAL", "withhold unseen laps and preserve manual burn");
        indexed = false;
        Tick(Now);
        check(session.InspectRecovery().Block != null, "observer needs indexed lane clearance");
        indexed = true;
        capacity = null;
        Tick(Now);
        check(session.InspectRecovery("0435Z").Warning == "Check fuel range", "unknown following range");
        capacity = 73.6;
        Tick(Now);
        check(session.Confirm(session.EditToken,48,3.2), "fresh driver report");
        session.Flush();
        var original = session.InspectRecovery();
        check(original.Block == null && original.Index == 15 && original.Frame.Driver == "Michael" &&
            original.Fuel == 48 && original.Burn == 3.2 && original.Laps == 14 &&
            original.Reach.Value.TimeOfDay == new TimeSpan(4,36,44) && original.Margin.Value.TotalSeconds == -196,
            "Daytona 0440Z shortfall");
        var preview = session.InspectRecovery("0435Z");
        check(preview.Margin.Value.TotalSeconds == 104 && preview.Interval.Value.TotalMinutes == 45 &&
            preview.Warning.Contains("may exceed") && RecoveryPreview.Z(preview.Following) == "0520Z", "0435Z margin and range");
        var prior = File.ReadAllText(file);
        check(!session.RequestRecovery(preview,false) && File.ReadAllText(file) == prior, "cancel / missing acknowledgement");
        check(session.InspectRecovery("0412Z").Block != null && session.InspectRecovery("0520Z").Block != null &&
            session.InspectRecovery("2570").Block != null, "past, collision and malformed UTC");
        var day = new DateTime(2027,1,31,0,1,0,DateTimeKind.Utc);
        check(RecoveryPreview.Edit(day,"2359Z") == day.AddMinutes(-2) &&
            RecoveryPreview.Edit(day.AddMinutes(-2),"0001Z") == day, "UTC midnight");
        epoch = null;
        check(!session.RequestRecovery(preview,true), "ambiguous authority");
        epoch = 2;
        Tick(Now);
        check(session.Available && session.Record.Recovery==null && !session.RequestRecovery(preview,true),
            "expired action cannot revive");
        restoreSeed(); // isolate the interruption case with a fresh validated opening
        Restart(Now);
        prior = File.ReadAllText(file);
        preview = session.InspectRecovery("0435Z");
        session.BeforeWrite = () => { throw new IOException(); };
        check(session.RequestRecovery(preview,true), "queue interrupted write");
        session.Flush();
        session.BeforeWrite = null;
        check(session.FollowKey == null && File.ReadAllText(file) == prior, "no mutation on failed write");
        restoreSeed();
        Restart(Now);
        check(session.Confirm(session.EditToken,48,3.2), "renew after failed writer");
        session.Flush();
        preview = session.InspectRecovery("0435Z");
        camera = 36;
        Tick(Now);
        check(session.RequestRecovery(preview,true), "observer apply ignores camera");
        session.Flush();
        check(!session.RequestRecovery(preview,true) && session.Record.Recovery.Audit.Count == 1 &&
            session.LockedRuns == 16 && session.Drift == "FOLLOWING / PARTIAL HISTORY · Next pit 0435Z", "duplicate apply");
        check(RecoveryPreview.Z(session.Runs[15].PitUtc) == "0435Z" && RecoveryPreview.Z(session.Runs[16].PitUtc) == "0520Z" &&
            RecoveryPreview.Z(session.Runs[17].PitUtc) == "0600Z" && session.Runs[16].Driver == "Andy" &&
            session.Runs[17].Driver == "Andy" && session.Original.Reserve == 3.2 &&
            RecoveryPreview.Z(session.Record.Recovery.OriginalPits[15]) == "0440Z", "only next pit changed");
        Reject(() => session.Apply(trial), "superseded What If");
        var restoreCommitted = Capture();
        check(store.Read(key).Recovery.Audit.Single().Request == preview.Request, "durable request");
        check(session.RequestRecovery(session.InspectRecovery(null,true),true), "eligible undo");
        session.Flush();
        check(session.FollowKey == null && session.Record.Recovery.Gaps.Count == 1 &&
            session.Record.Recovery.Audit.Count == 2 && RecoveryPreview.Z(session.InspectRecovery().Pit) == "0440Z",
            "undo compensates without erasing");
        check(session.RequestRecovery(session.InspectRecovery("0435Z"),true), "reapply");
        session.Flush();
        local = driver;
        var entry = Tick(Now + 1,true);
        session.ObserveService(entry,true,EngineerFuelResult.Unknown,null);
        session.Flush();
        check(!session.RequestRecovery(session.InspectRecovery(null,true),true), "active visit blocks undo");
        var exit = Tick(Now + 2);
        session.ObserveService(exit,false,EngineerFuelResult.Completed,24);
        session.ObserveService(exit,false,EngineerFuelResult.Completed,24);
        Tick(Now + 3);
        session.Flush();
        check(session.LockedRuns == 17 && session.Record.Actual.Single().ActualFuelAdded == 24 &&
            session.Record.Actual.Single().Decision.Choice == "Assumed" &&
            !session.RequestRecovery(session.InspectRecovery(null,true),true), "later service once and no undo");
        session.Reconcile(session.Record.Actual.Single(),session.ForecastRevision,"Partial","Partial","Unknown",12);
        session.Flush();
        Restart(Now + 100);
        measured = 0;
        Tick(Now + 101);
        check(session.Record.Recovery.Gaps.Count == 2 && session.InspectRecovery().Fuel == 0 &&
            session.Record.Actual.Single().Decision.Choice == "Partial", "second gap, genuine zero, open work");
        var beforeRetirement = session.InspectRecovery();
        var restorePartial = Capture();
        session.SetPlan(plan,false,false);
        session.Flush();
        check(!session.RequestRecovery(beforeRetirement,true) && store.Read(key).Actual.Single().Decision.Choice == "Partial",
            "A7/A9 reject formerly eligible preview without closing mandatory work");
        Reject(() => session.SetPlan(plan,false,true), "A9 no replacement across partial coverage");
        restorePartial();
        Restart(Now + 102);
        check(session.RequestRecovery(session.InspectRecovery(),true), "acknowledge unresolved partial work");
        session.Flush();
        check(session.Record.Actual.Single().Decision.Choice == "Partial" && !session.TimingHeld, "no certification of old work");
        session.Reconcile(session.Record.Actual.Single(),session.ForecastRevision,"Deviation","Partial","Unknown",12);
        session.Flush();
        check(session.LockedRuns == 16 && session.Record.Actual.Single().ActualFuelAdded == 24,
            "correcting pre-anchor service preserves measurement and position");
        var detachedEvidence = session.Record.Recovery;
        session.SetPlan(session.Forecast,false,false);
        session.Flush();
        var oldRequest = session.InspectRecovery();
        check(oldRequest.Block != null && !session.RequestRecovery(oldRequest,true), "A7 superseded preview stays blocked");
        Reject(() => session.SetPlan(session.Forecast,false,true), "A9 detached service decision prevents replacement");
        var retained = store.Read(key);
        check(retained.Recovery.Superseded && retained.Recovery.PlanId == detachedEvidence.PlanId &&
            retained.Recovery.Audit.Count == detachedEvidence.Audit.Count && retained.Recovery.Gaps.Count == detachedEvidence.Gaps.Count &&
            retained.Actual.Single().ActualFuelAdded == 24 && retained.Actual.Single().Decision.Choice == "Deviation",
            "A9 retirement preserves service, coverage and audit");
        restoreCommitted();
        File.WriteAllText(file + ".tmp","{");
        Restart(Now + 20000);
        check(session.Storage == "Recovery required" && File.ReadAllText(file + ".tmp") == "{", "preserve incomplete tmp");
        restoreCommitted();
        Restart(Now + 20000);
        check(session.FollowKey == null && session.Record.Recovery.Audit.Count == 1 && !session.RequestRecovery(preview,true),
            "restart after commit, preserve receipt and refuse resubmission");
        check(session.InspectRecovery().Pit == null && session.RequestRecovery(session.InspectRecovery(),true), "end of plan");
        session.Flush();
        check(session.LockedRuns == plan.Count && session.Drift.Contains("END OF PLAN"), "terminal anchor creates no stop");
        restoreSeed();
        Restart(Now,false);
        check(session.InspectRecovery() == null && session.Storage == "Recovery held" && File.ReadAllText(file) == seed,
            "no production writer or unqualified restore");
        session.RecoveryAuthority = f => epoch;
        session.Admit = Gate;
        pct = -1;
        Tick(Now);
        check(session.Storage == "Recovery held", "unqualified progress during queued restoration");
        pct = 0;
        Tick(Now);
        session.Flush();
        Tick(Now); // consume the independently rechecked history
        session.Flush();
        var stale = session.InspectRecovery();
        check(stale != null && stale.Block==null,"requalified after held open");
        local = 3;
        Tick(Now);
        local = driver;
        Tick(Now);
        session.Flush();
        check(!session.RequestRecovery(stale,true), "role change and return invalidate request");
        var queued = session.InspectRecovery();
        session.BeforeWrite = () => epoch++;
        check(session.RequestRecovery(queued,true), "stage before expiry");
        session.Flush();
        session.BeforeWrite = null;
        check(session.FollowKey == null && store.Read(key).Recovery.Audit.Count == 0, "expiry during write rejects commit");
        Tick(Now);
        check(session.Available && session.InspectRecovery()==null,"withdrawn queue stays detached");
        restoreSeed(); // isolate reversal from the expired writer
        Restart(Now);
        var refreshed = session.InspectRecovery();
        Tick(Now - 1);
        check(!session.RequestRecovery(refreshed,true) && !session.Available, "clock reversal");
        Tick(Now + 1);
        session.Flush();
        check(session.Record.Recovery.Gaps.Count == 2, "distinct reconnect after reversal");
        var oldGeneration = session.InspectRecovery();
        generation++;
        Tick(Now + 2);
        session.Flush();
        Tick(Now + 2);
        session.Flush();
        check(!session.RequestRecovery(oldGeneration,true) && session.Record.Recovery.Gaps.Count == 3,
            "generation change reloads before access");
        var newer = session.InspectRecovery();
        File.WriteAllText(file,seed);
        check(session.RequestRecovery(newer,true), "disk replacement check queued");
        session.Flush();
        check(session.FollowKey == null && File.ReadAllText(file) == seed, "stale disk revision veto");
        File.WriteAllText(file,seed.Replace("Michael","Changed"));
        Restart(Now);
        check(session.Storage == "Recovery required", "changed assignment checksum");
        restoreSeed();
        Restart(Last - 1);
        check(session.Storage == "Recovery required", "future checkpoint rejected");
        File.Delete(file + ".journal");
        File.Delete(file + ".bak");
        saved.Transaction = Guid.Empty;
        saved.Recovery = null;
        File.WriteAllText(file,saved.Encode());
        Restart(Now);
        check(session.Storage == "Recovery required" && session.InspectRecovery() == null, "legacy replacement cannot bypass continuity");
        File.WriteAllText(file,seed.Replace("\"PlanId\":", "\"Missing\":"));
        Restart(Now);
        check(session.Storage == "Recovery required" && session.InspectRecovery() == null, "incomplete checkpoint protected");
    }
}
