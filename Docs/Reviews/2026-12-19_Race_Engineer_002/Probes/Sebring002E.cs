// Offline only. Supply the SimHub dependency directory and a private, numeric
// Sebring.csv in the Segments column order documented in Probes/README.md.
// This tests the shared continuity guard. No installation or storage writes.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

class Sebring002E
{
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static void Main(string[] args)
    {
        if (args.Length != 2) throw new ArgumentException("Dependencies and indexed CSV required");
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) => {
            string path = Path.Combine(args[0], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        var dll = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LaunchPlugin.dll"));
        var type = dll.GetType("LaunchPlugin.LalaLaunch", true);
        var frame = dll.GetType("LaunchPlugin.EngineerFrame", true);
        var check = type.GetMethod("ObserveFuelFrame", Flags);
        var learning = type.GetField("_refuelLearning", Flags);
        var anchor = type.GetField("_lapStartFuel", Flags);

        void Test(int ordinal, int lap, bool lane, double start, double end, double first, double second, bool interrupt)
        {
            var state = FormatterServices.GetUninitializedObject(type);
            learning.SetValue(state, Activator.CreateInstance(learning.FieldType, true));
            bool Observe(double t, double fuel)
            {
                var current = Activator.CreateInstance(frame, true);
                frame.GetField("Replay", Flags).SetValue(current, true);
                frame.GetField("Time", Flags).SetValue(current, t);
                return (bool)check.Invoke(state, new object[] { current, false, true, true, 4, lap, t, fuel, lane });
            }
            if (!Observe(start, first)) throw new Exception("Seed rejected");
            anchor.SetValue(state, 75.0);
            bool continuous = Observe(end, second);
            bool interrupted = (bool)type.GetField("_fuelLapInterrupted", Flags).GetValue(state);
            if (interrupted != interrupt || continuous == interrupt || (double)anchor.GetValue(state) != (interrupt ? -1 : 75))
                throw new Exception("Unexpected continuity at " + ordinal);
            Console.WriteLine($"{ordinal} dt={end-start:R} interrupted={interrupted}");
        }

        Test(-1, 1, false, 50, 50.5, 40.2, 40.1, false);
        Test(-2, 1, true, 50, 50, 30, 30.019, false);
        var jumps = new HashSet<int> { 78946, 107021, 120207, 154961, 191185, 195358, 196389, 206812 };
        var rises = new HashSet<int> { 144241, 144357, 144416 };
        int next = 57616;
        double t0 = 0, f0 = 0;
        foreach (string line in File.ReadLines(args[1]))
        {
            var row = line.Split(',');
            if (row[0] == "frame") continue;
            int i = int.Parse(row[0], CultureInfo.InvariantCulture);
            if (i < 57616) continue;
            if (i > 211318) break;
            if (i != next++ || row[3] != "2" || row[5] != "14") throw new InvalidDataException("Sequence or session");
            double t = double.Parse(row[2], CultureInfo.InvariantCulture);
            double f = double.Parse(row[8], CultureInfo.InvariantCulture);
            bool box = i >= 142900 && i <= 145151 || i >= 201324 && i <= 203263;
            bool jump = i > 57616 && t - t0 > 0.5;
            bool rise = box && t == t0 && Math.Abs(f - f0) > 0.02;
            if (jump != jumps.Remove(i) || rise != rises.Remove(i)) throw new InvalidDataException("Pair " + i);
            if (jump || rise) Test(i, int.Parse(row[7], CultureInfo.InvariantCulture), rise, t0, t, f0, f, true);
            t0 = t;
            f0 = f;
        }
        if (next != 211319 || jumps.Count + rises.Count != 0) throw new InvalidDataException("Incomplete fixture");
        Console.WriteLine("13 controls passed");
    }
}
