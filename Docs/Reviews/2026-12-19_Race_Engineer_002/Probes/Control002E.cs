// Offline assembly checks. Synthetic session and Pit phases, real continuity,
// measured fuel and Follow code. No host, storage or simulator commands.
using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json;

class Control002E
{
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static readonly Assembly Product = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LaunchPlugin.dll"));
    static Type T(string name) => Product.GetType("LaunchPlugin." + name, true);
    static object New(string name) => Activator.CreateInstance(T(name), true);
    static object Get(object obj, string name) => obj.GetType().GetProperty(name, Flags)?.GetValue(obj)
        ?? obj.GetType().GetField(name, Flags)?.GetValue(obj);
    static void Set(object obj, string name, object val) => obj.GetType().GetField(name, Flags).SetValue(obj, val);
    static object Call(object obj, string name, params object[] args) => obj.GetType().GetMethod(name, Flags).Invoke(obj, args);
    static int tests;
    static void Check(bool value, string reason)
    {
        if (!value) throw new InvalidDataException(reason);
        tests++;
    }

    static object FuelRuntime()
    {
        var type = T("LalaLaunch");
        var state = FormatterServices.GetUninitializedObject(type);
        var learning = type.GetField("_refuelLearning", Flags);
        learning.SetValue(state, Activator.CreateInstance(learning.FieldType, true));
        return state;
    }

    static void Numeric()
    {
        // Both observed sample-six input sets go through every assembly.
        // Only the published fractional reach is known, so use a zero origin.
        void Reach(double fuel, double reserve, double burn, double fraction, double expected)
        {
            var method = T("StintFuelMath").GetMethod("Calculate", BindingFlags.Static | BindingFlags.NonPublic);
            var value = method.Invoke(null, new object[] {fuel - reserve, burn, burn, burn, 0d, fraction});
            Check(Equals(Get(value, "Stable"), expected), "reach");
            Console.WriteLine("stable={0} fraction={1:R}", Get(value, "Stable"), Get(value, "Fraction"));
        }
        Reach(26.3331890106201, 0.324481391906738, 3.24481391906738, 0.01392390895456, 8);
        Reach(26.3357009887695, 0.324676513671875, 3.24676513671875, 0.01355887707144, 7);
    }

    static void Services(bool fault)
    {
        var runtime = FuelRuntime();
        var session = New("EngineerSession");
        var meter = New("PitFuelMeasurement");
        var inputs = New("EngineerInputs");
        Set(inputs, "Normal", 4d);
        Set(inputs, "Capacity", 80d);
        var plan = JsonConvert.DeserializeObject(@"{
          'Schema':1,'Source':'LOCAL','Start':'2027-01-30T23:50:00','Count':5,'Capacity':80,'Burn':4,
          'Pace':100,'Reserve':4,'Formation':4,'Lane':25,'Rate':2,'TyreTime':20,'Cadence':0,
          'Roster':[{'Driver':'A'},{'Driver':'B'}],'Changes':{}}", T("EngineerPlan"));
        Call(session, "SetPlan", plan, true, false);
        bool priorLane = false, priorBox = false;
        int positives = 0;
        // First crossing t=2. Stops start at 95 and 195 seconds. Repeat notifications.
        for (int i = 0; i <= 2250; i++)
        {
            double time = i / 10d;
            if (fault && i == 1025) time -= 0.1;
            int state = i < 10 ? 3 : 4;
            int lap = i < 20 ? -1 : (i - 20) / 1000;
            int j = i % 1000;
            bool lane = i >= 950 && (j >= 950 || j < 150);
            bool box = lane && j >= 20 && j < 90;
            double fuel = 25 + Math.Min(50, Math.Max(i - 1020, 0)) * .2 + Math.Min(50, Math.Max(i - 2020, 0)) * .2;
            var f = New("EngineerFrame");
            Set(f,"Number","12"); Set(f,"Driver","A"); Set(f,"Active",1); Set(f,"Local",1);
            Set(f,"Player",0); Set(f,"Event","race"); Set(f,"Entry","car"); Set(f,"Replay",true);
            Set(f,"Driving",true); Set(f,"Time",time); Set(f,"SessionState",state);
            Set(f,"Received",Stopwatch.GetTimestamp());
            Func<string,object> read = k => {
                if (k.EndsWith("CarIdxLapCompleted")) return new[]{lap};
                if (k.EndsWith("CarIdxLap")) return new[]{lap + 1};
                if (k.EndsWith("CarIdxLapDistPct")) return new[]{((i + 980) % 1000)/1000d};
                if (k.EndsWith("CarIdxTrackSurface")) return new[]{lane ? 1 : 3};
                if (k.EndsWith("CarIdxLastLapTime")) return new[]{100d};
                if (k.EndsWith("PlayerCarTeamIncidentCount")) return 0;
                return null;
            };
            Call(session, "Update", f, null, read, lane);
            bool flow = (bool)Call(runtime, "ObserveFuelFrame", f, false, true, true, state, Math.Max(0,lap), time, fuel, lane);
            var phase = Enum.Parse(T("PitPhase"), box ? "InBox" : priorBox ? "LeavingBox" : lane ? "EnteringPits" : "None");
            string result = Call(meter, "Observe", flow, true, priorLane, lane, phase, box, box ? 0d : 60d, fuel, 80d, 2d).ToString();
            if (result == "Completed") positives++;
            bool started = (bool)Get(meter, "Started");
            if (started || result != "None" || priorLane && !lane)
            {
                var outcome = Enum.Parse(T("EngineerFuelResult"), result == "None" ? "Unknown" : result);
                for (int k = 0; k < 3; k++)
                    Call(session, "ObserveService", f, started, outcome, result == "Completed" ? Get(meter, "Litres") : null, !box);
            }
            priorLane = lane;
            priorBox = box;
            Set(inputs,"Measured",fuel);
            Call(session,"SetInputs",inputs);
            var publish = session.GetType().GetMethod("Publish",Flags);
            var args = new object[publish.GetParameters().Length];
            args[0] = f; args[1] = read; args[6] = true;
            publish.Invoke(session,args);
            if (i == 21) Call(session,"SetPlan", plan, false, true);
            if (i == 1200 || i == 2200)
            {
                int visit = i == 1200 ? 1 : 2;
                var record = Get(session,"Record");
                var history = (IList)Get(record,"Actual");
                var latest = history[visit - 1];
                var decision = Get(latest,"Decision");
                bool held = fault && visit == 1;
                int expected = visit - (fault ? 1 : 0);
                Console.WriteLine("fault={0} visit={1} result={2} choice={3} locked={4} net={5}",
                    fault, visit, Get(latest,"FuelResult"), Get(decision,"Choice"), Get(session,"LockedRuns"), Get(latest,"ActualFuelAdded"));
                Check(history.Count == visit && Equals(Get(record,"Trips"),visit), "visit count");
                Check(Get(session,"FollowKey") != null && Equals(Get(session,"LockedRuns"), expected + 1), "locked");
                Check(Equals(Get(decision,"Choice"),held ? "Pending" : "Assumed"), "decision");
                Check(Equals(Get(decision,"Run"), fault ? 1 : visit), "planned run");
                Check(Equals(Get(decision,"Tyres"),"Unknown"), "tyres");
                Check(held ? Get(latest,"ActualFuelAdded") == null && Get(latest,"FuelResult").ToString() == "Interrupted" :
                    Equals(Get(latest,"ActualFuelAdded"),10d), "actual");
                Check(positives == expected, "completions");
                if (!held)
                {
                    var runs = (IList)Get(session, "Runs");
                    double elapsed = (double)Get(Get(record,"Current"),"Start") - (double)Get(history[0],"Start");
                    Check(Equals(Get(runs[expected],"Start"),elapsed), "elapsed");
                }
                if (visit == 2)
                {
                    int rev = (int)Get(session,"ForecastRevision");
                    Call(session, "Reconcile", latest, rev, "Partial", "Partial", "Unknown", null);
                    Check(Equals(Get(session,"LockedRuns"),expected), "reopened");
                    Check(Equals(Get(latest,"ActualFuelAdded"),10d) && history.Count == 2, "preserve measurements");
                    Check(Equals(Get(Get(latest,"Decision"),"WasAssumed"),true), "provenance");
                    Check(Equals(Get(session,"ForecastRevision"),rev+1), "new revision");
                    try
                    {
                        Call(session,"Reconcile",latest,rev,"Deviation","Unknown","Unknown",null);
                        throw new Exception("stale revision accepted");
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is InvalidDataException)
                    {
                        Check(Equals(Get(session,"ForecastRevision"),rev+1), "stale decision");
                    }
                }
            }
        }
    }

    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        AppDomain.CurrentDomain.AssemblyResolve += (sender,e) => {
            string path = Path.Combine(args[0], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        Numeric();
        if (args.Length == 2 && args[1] == "follow")
        {
            Services(false);
            Services(true);
        }
        Console.WriteLine("PASS assertions=" + tests);
    }
}
