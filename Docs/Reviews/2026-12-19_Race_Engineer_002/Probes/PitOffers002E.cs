// #919. Offline candidate latch check, no profile, session or file sink.
// One entry, one exit and five subsequent clear laps. Exit 2 means repeat offers.
using System;
using System.IO;
using System.Reflection;
using LaunchPlugin;

class PitOffers002E
{
    static int Main(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("Dependency directory required");
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) => {
            string path = Path.Combine(args[0], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        return Check();
    }

    static int Check()
    {
        var cycle = new PitCycleLite(null); // No timer source. Positive in/out delta selects DTL.
        int count = 0;
        void Tick(bool lane, int lap, double last, double average)
        {
            cycle.Update(lane, lap, last, average, false, 60);
            if (!cycle.ConsumeCandidate(out double loss, out string source)) return;
            count++;
            Console.WriteLine($"lap={lap} kind={cycle.LastLapType} source={source} loss={loss}");
            if (cycle.ConsumeCandidate(out _, out _)) throw new Exception("Duplicate immediate read");
        }
        Tick(false, 11, 120, 120);
        Tick(true, 11, 120, 120);
        Tick(true, 12, 130, 120);
        if (count != 0) throw new Exception("Premature offer");
        Tick(false, 12, 130, 120);
        Tick(false, 13, 140, 120);
        if (count != 1) throw new Exception("Missing or duplicate first offer");
        for (int i = 14; i <= 18; i++)
            Tick(false, i, 105 + i, i < 17 ? 120 : 119);
        Console.WriteLine($"one exit, {count} offers");
        return count == 1 ? 0 : 2;
    }
}
