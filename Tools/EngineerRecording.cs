using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LaunchPlugin;

// Optional redacted recording adapter. Never touches SimHub or native command transport.
internal static class EngineerRecording
{
    internal static void Check(string path)
    {
        const string t = EngineerContext.T, y = EngineerContext.Y, g = EngineerContext.G;
        const string d = y + "DriverInfo.", r = d + "Drivers03.";
        var ctx = new EngineerContext();
        var pit = new PitObservation();
        var role = new DriverAuthority();
        var session = new EngineerSession();
        int frames = 0, entries = 0, exits = 0, dropout = 0, offCamera = 0, solo = 0, lostRank = 0;
        bool lane = false, drove = false, relief = false;
        string last = "", entry = null;
        int generation = 0;
        foreach (string line in File.ReadLines(path))
        {
            var a = line.Split('\t');
            int slot = int.Parse(a[2]);
            object[] Indexed(int n)
            {
                var array = new object[64];
                array[slot] = a[n];
                return array;
            }
            var v = new Dictionary<string, object>
            {
                // These older extracts did not include the parent ID or game veto. Model stable inputs.
                [y+"WeekendInfo.SessionID"] = 1, [g+"IsGameReplay"] = false,
                [t+"PlayerCarIdx"] = slot, [y+"WeekendInfo.SubSessionID"] = a[3],
                [y+"WeekendInfo.TeamRacing"] = a[4], [d+"DriverCarIdx"] = a[5], [d+"DriverUserID"] = a[6],
                [r+"UserID"] = a[7], [r+"TeamID"] = a[8], [r+"CarNumber"] = a[9], [r+"CarIdx"] = slot,
                [d+"PaceCarIdx"] = a[10], [t+"SessionTime"] = a[11], [t+"SessionState"] = a[12],
                [t+"SessionNum"] = a[13], [t+"CamCarIdx"] = a[14], [t+"IsOnTrack"] = a[15],
                [t+"IsOnTrackCar"] = a[16], [t+"IsReplayPlaying"] = a[17],
                [t+"PlayerCarTeamIncidentCount"] = a[21], [t+"CarIdxLapCompleted"] = Indexed(23),
                [t+"CarIdxLapDistPct"] = Indexed(24), [t+"CarIdxLastLapTime"] = Indexed(25),
                [t+"CarIdxTrackSurface"] = Indexed(27), [t+"CarIdxClassPosition"] = Indexed(26), [g+"ReplayMode"] = "Replay",
                [g+"Spectating"] = a[0] == "S"
            };
            object Read(string key) => v.TryGetValue(key, out object value) ? value : null;
            if (last != a[0])
            {
                ctx.Update(null);
                last = a[0];
                lane = false;
                entry = null;
            }
            ctx.Update(Read);
            var f = ctx.Current;
            if (!f.Bound) throw new Exception(last + " unbound " + f.Status + " at " + a[1]);
            if (entry == null) { entry = f.Entry; generation = f.Generation; }
            if (f.Entry != entry || f.Generation != generation) throw new Exception(last + " lost entry");
            role.Observe(f);
            pit.Update(f, bool.Parse(a[18]), bool.Parse(a[22]), 3.6 * double.Parse(a[19], CultureInfo.InvariantCulture));
            session.Update(f, null, Read, pit.Lane);
            if (role.CommandGeneration().HasValue) throw new Exception("replay authority");
            if (last == "D")
            {
                if (lane != pit.Lane) { if (pit.Lane) entries++; else exits++; }
                lane = pit.Lane;
                if (role.Samples) drove = true;
                if (f.Local != f.Active) relief = true;
                if (drove && !role.Samples && pit.Learn) throw new Exception("learning across handover");
                if (a[27] == "-1" && !bool.Parse(a[22]) && pit.Lane) dropout++;
            }
            if (last == "S")
            {
                if (role.Samples || !f.ObserverFuelUnavailable) throw new Exception("observer guidance");
                if (f.Player != f.Camera) offCamera++;
                if (int.Parse(a[26]) <= 0 && f.Rank == null) lostRank++;
            }
            if (last == "C" && role.Samples && f.TeamRace == false) solo++;
            frames++;
        }
        Console.WriteLine("Recorded adapter: {0} frames, {1}/{2} lane edges, {3} dropout, {4} off-camera, {5} rank loss, {6} solo",
            frames, entries, exits, dropout, offCamera, lostRank, solo);
        if (!drove || !relief || entries != 1 || exits != 1 || dropout == 0 || offCamera == 0 || lostRank == 0 || solo == 0)
            throw new Exception("recorded transition coverage");
    }
}
