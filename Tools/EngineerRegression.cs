using System;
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

    static void Main()
    {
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
        driver.Driving = false;
        driver.SessionState = 2;
        authority.Observe(driver);
        Check(authority.Controls && !authority.Samples, "team pregrid");
        var pit = new PitObservation();
        pit.Update(start, true, true, 0);
        Check(pit.Learn && pit.Lane, "ordinary stop");
        pit.Update(Tick(), false, null, 0);
        Check(pit.Lane && !pit.Learn, "gap at rest");
        pit.Update(Tick(), false, false, 0);
        Check(pit.Lane, "false exit");
        pit.Update(Tick(), true, true, 0);
        Check(pit.Lane && !pit.Learn, "same stop");
        pit.Update(Tick(), false, false, 55);
        Check(!pit.Lane && !pit.Learn, "relief departure");
        pit.Update(start, true, true, 20);
        pit.Update(start, false, false, 35);
        Check(!pit.Lane && pit.Learn, "independent second stop");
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
        Console.WriteLine("PASS " + checks + " Engineer checks");
    }
}
