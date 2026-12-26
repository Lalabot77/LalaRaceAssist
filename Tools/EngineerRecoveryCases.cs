using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using LaunchPlugin;

internal static class EngineerRecoveryCases
{
    internal static void Run(string folder, Action<bool,string> check, string phase = null)
    {
        const string Event = "live-2401-2-team";
        const int Last = 24653, Now = Last + 12000;
        long? epoch = 1;
        int driver = 1, camera = 0, team = 77, generation = 1, local = 2;
        bool replay = false, indexed = true;
        double? capacity = 73.6;
        string race = Event;
        double? measured = null;
        double pct = 0;
        var session = new EngineerSession();
        object Read(string field)
        {
            if (indexed && field == EngineerContext.T + "CarIdxOnPitRoad") return new[] { false };
            if (field == EngineerContext.T + "CarIdxLapCompleted") return new[] { 0 };
            if (field == EngineerContext.T + "CarIdxLapDistPct") return new[] { pct };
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
                session.SetInputs(new EngineerInputs { Normal = 3.2, Capacity = capacity, Pace = 106, Pit = 0, Margin = 1, Measured = measured });
                session.Project(f, Read, null, null, null, null, true);
            }
            return f;
        }
        void Restart(int time, bool provider = true)
        {
            session.Flush();
            session = new EngineerSession();
            if (provider) session.RecoveryAuthority = f => epoch;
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
            epoch = null;
            Reject(() => session.SetPlan(session.Forecast,false,true), "A8 uncertain authority cannot replace");
            check(session.FollowKey == null && session.Record.Recovery.Superseded, "A8 remains retired");
            epoch = 2;
            Tick(2);
            session.BeforeWrite = () => epoch++;
            session.SetPlan(session.Forecast,false,true);
            session.Flush();
            session.BeforeWrite = null;
            check(session.Storage == "Unsaved" && session.FollowKey == null && session.Record.Recovery.Superseded &&
                disk.Read(session.Record.Key).Recovery.Superseded, "A8 expiry during replacement cannot publish");
            Tick(3);
            Attach("A4 repeated replacement after requalification");
            check(File.ReadAllLines(path).Distinct().Count() == 5 && first.Revision < previous.Revision, "A7 no ID reuse");
            epoch = null;
            session.SetPlan(session.Forecast,false,false);
            check(session.Storage == "Unsaved" && !disk.Read(session.Record.Key).Recovery.Superseded,
                "A8 unqualified detach is local only");
            epoch = 4;
            Tick(4);
            Attach("A8 deferred retirement precedes replacement");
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
        check(!session.RequestRecovery(preview,true), "expired action cannot revive");
        preview = session.InspectRecovery("0435Z");
        session.BeforeWrite = () => { throw new IOException(); };
        check(session.RequestRecovery(preview,true), "queue interrupted write");
        session.Flush();
        session.BeforeWrite = null;
        check(session.FollowKey == null && File.ReadAllText(file) == prior, "no mutation on failed write");
        camera = 36;
        Tick(Now);
        check(session.RequestRecovery(preview,true), "observer apply ignores camera");
        session.Flush();
        check(session.RequestRecovery(preview,true) && session.Record.Recovery.Audit.Count == 1 &&
            session.LockedRuns == 16 && session.Drift == "FOLLOWING / PARTIAL HISTORY · Next pit 0435Z", "duplicate apply");
        check(RecoveryPreview.Z(session.Runs[15].PitUtc) == "0435Z" && RecoveryPreview.Z(session.Runs[16].PitUtc) == "0520Z" &&
            RecoveryPreview.Z(session.Runs[17].PitUtc) == "0600Z" && session.Runs[16].Driver == "Andy" &&
            session.Runs[17].Driver == "Andy" && session.Original.Reserve == 3.2 &&
            RecoveryPreview.Z(session.Record.Recovery.OriginalPits[15]) == "0440Z", "only next pit changed");
        Reject(() => session.Apply(trial), "superseded What If");
        var committed = File.ReadAllText(file);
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
        var withPartial = File.ReadAllText(file);
        session.SetPlan(plan,false,false);
        session.Flush();
        check(!session.RequestRecovery(beforeRetirement,true) && store.Read(key).Actual.Single().Decision.Choice == "Partial",
            "A7/A9 reject formerly eligible preview without closing mandatory work");
        Reject(() => session.SetPlan(plan,false,true), "A9 no replacement across partial coverage");
        File.WriteAllText(file,withPartial);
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
        File.WriteAllText(file, committed);
        File.WriteAllText(file + ".tmp","{");
        Restart(Now + 20000);
        check(session.FollowKey == null && session.Record.Recovery.Audit.Count == 1 && session.RequestRecovery(preview,true),
            "restart after commit, ignore incomplete tmp, retry receipt");
        check(session.InspectRecovery().Pit == null && session.RequestRecovery(session.InspectRecovery(),true), "end of plan");
        session.Flush();
        check(session.LockedRuns == plan.Count && session.Drift.Contains("END OF PLAN"), "terminal anchor creates no stop");
        File.WriteAllText(file, seed);
        Restart(Now,false);
        check(session.InspectRecovery() == null && session.Storage == "Recovery held" && File.ReadAllText(file) == seed,
            "no production writer or unqualified restore");
        session.RecoveryAuthority = f => epoch;
        pct = -1;
        Tick(Now);
        check(session.Storage == "Recovery held", "unqualified progress during queued restoration");
        pct = 0;
        Tick(Now);
        session.Flush();
        var stale = session.InspectRecovery();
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
        File.WriteAllText(file,seed);
        Restart(Last - 1);
        check(session.Storage == "Recovery required", "future checkpoint rejected");
        saved.Recovery = null;
        File.WriteAllText(file,saved.Encode());
        Restart(Now);
        check(session.Storage == "Local" && session.InspectRecovery() == null, "legacy file stays readable");
        File.WriteAllText(file,seed.Replace("\"PlanId\":", "\"Missing\":"));
        Restart(Now);
        check(session.Storage == "Recovery required" && session.InspectRecovery() == null, "incomplete checkpoint protected");
    }
}
