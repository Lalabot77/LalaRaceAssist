using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace LaunchPlugin
{
    // A schedule of explicit full-tank runs, not a race finish solver.
    internal sealed class EngineerDuty
    {
        public string Driver { get; set; }
        public int Runs { get; set; } = 1;
        public double? Pace { get; set; }
        public double? Burn { get; set; }
        public DateTime? AwayFrom { get; set; }
        public DateTime? Until { get; set; }

        internal bool Away(DateTime start, DateTime end) => AwayFrom < end && Until > start;
    }

    internal sealed class EngineerStop
    {
        public string Driver, Engineer, Tyres;
        public double? Pace { get; set; }
        public double? Burn { get; set; }
        public int? Laps { get; set; }
        public double? ServiceRate { get; set; }
    }

    internal sealed class EngineerRun
    {
        public int No { get; set; }
        public string Driver { get; set; }
        public string Engineer { get; set; }
        public int Laps { get; set; }
        public double Seconds, Start, Loss, Burn, Pace, Reserve;
        [JsonProperty] internal double? BoxSec;
        [JsonProperty] internal DateTime? PitUtc;
        [JsonIgnore] public string FixedPit => PitUtc?.ToString("dd MMM HHmm'Z'", CultureInfo.InvariantCulture) ?? "—";
        internal EngineerRun Copy() => (EngineerRun)MemberwiseClone();
        [JsonIgnore] public string Duration => EngineerSession.Duration(Seconds);
        [JsonIgnore] public string Elapsed => Local == "—" ? "—" : EngineerSession.Duration(Start);
        public string Local { get; set; }
        public string Tyres { get; set; }
        public double? FillTo { get; set; }
        [JsonIgnore] public string Stop => Tyres == "END" ? "—" : (FillTo?.ToString("0.##") ?? "MAX") + " / " + Tyres;
        [JsonIgnore] public string Pit => Tyres == "END" ? "—" : Loss.ToString("0.0") + " s";
        public string Status { get; set; }
    }

    internal sealed class EngineerPlan
    {
        [JsonRequired] public int Schema = 1;
        public string Source;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string EntryKey;
        public DateTime Start;
        public double Capacity, Burn, Pace, Lane, Rate, TyreTime, Reserve, Formation;
        public int Count, Cadence;
        public double? FinalTank { get; set; }
        public bool Parallel;
        [JsonRequired] public List<EngineerDuty> Roster = new List<EngineerDuty>();
        [JsonRequired] public Dictionary<int, EngineerStop> Changes = new Dictionary<int, EngineerStop>();

        internal EngineerPlan Copy() => JsonConvert.DeserializeObject<EngineerPlan>(JsonConvert.SerializeObject(this));
        internal static void Require(bool valid, string message)
        {
            if (!valid) throw new InvalidDataException(message);
        }

        internal List<EngineerRun> Schedule(List<EngineerRun> locked = null, double start = 0)
        {
            Require(Schema == 1 && Start.Year >= 2000 && Start.Year < 9998 && Count >= 1 && Count <= 240 &&
                Cadence >= 0 && Cadence <= 240, "Check local date, stint count (1–240) and tyre cadence.");
            Require(Capacity > 0 && Capacity < 5000 && Burn >= .01 && Burn <= Capacity && Pace >= 20 && Pace <= 900 &&
                Reserve >= 0 && Formation >= 0 && Reserve + Formation < Capacity, "Check capacity, burn, pace, reserve and formation.");
            Require(!FinalTank.HasValue || (Count >= 2 && FinalTank > Reserve && FinalTank <= Capacity),
                "Final tank must exceed reserve and fit in the car after a planned stop.");
            Require(Lane >= 0 && Lane < 3600 && Rate > 0 && Rate < 1000 && TyreTime >= 0 && TyreTime < 3600,
                "Enter lane loss, effective refuel rate and tyre time.");
            Require(Roster != null && Roster.Count > 0 && Roster.Count <= 128 && Changes != null &&
                Changes.All(p => p.Key >= 1 && p.Key <= Count && p.Value != null), "Check roster and stint overrides.");
            var people = new Dictionary<string, EngineerDuty>(StringComparer.OrdinalIgnoreCase);
            var cycle = new List<string>();
            foreach (var p in Roster)
            {
                Require(p != null && !string.IsNullOrWhiteSpace(p.Driver) && !people.ContainsKey(p.Driver.Trim()) &&
                    p.Runs > 0 && p.Runs <= 240 && p.AwayFrom.HasValue == p.Until.HasValue &&
                    (!p.AwayFrom.HasValue || p.AwayFrom < p.Until), "Check unique names, run counts and away periods.");
                string name = p.Driver.Trim();
                people.Add(name, p);
                cycle.AddRange(Enumerable.Repeat(name, p.Runs));
            }
            EngineerStop Edit(int i) => Changes.TryGetValue(i, out var x) ? x : new EngineerStop();
            string Driver(int i) => Edit(i).Driver ?? cycle[(i - 1) % cycle.Count];
            var rows = locked ?? new List<EngineerRun>();
            for (int i = rows.Count + 1; i <= Count; i++)
            {
                var x = Edit(i);
                string driver = Driver(i);
                string engineer = x.Engineer ?? Enumerable.Range(i + 1, Math.Min(cycle.Count + Count, 240))
                    .Select(Driver).FirstOrDefault(name => !string.Equals(name,driver,StringComparison.OrdinalIgnoreCase)) ?? driver;
                Require(people.ContainsKey(driver) && people.ContainsKey(engineer), "Unknown duty on stint " + i);
                var person = people[driver];
                double pace = x.Pace ?? person.Pace ?? Pace, burn = x.Burn ?? person.Burn ?? Burn;
                Require(pace >= 20 && pace <= 900 && burn >= .01 && burn <= Capacity, "Check pace and burn on stint " + i);
                double formation = i == 1 ? Formation : 0;
                double tank = i == Count ? FinalTank ?? Capacity : Capacity;
                double usable = tank - formation - Reserve;
                int max = (int)StintFuelMath.Calculate(usable, burn, burn, burn, 0, 0).Stable;
                int laps = x.Laps ?? max;
                Require(laps >= 1 && laps <= max && laps * burn <= usable + .00001, "Insufficient fuel on stint " + i);
                string tyres = i == Count ? "END" : x.Tyres ?? (Cadence > 0 && i % Cadence == 0 ? "DRY" : "OFF");
                Require(tyres == "OFF" || tyres == "DRY" || tyres == "WET" || (i == Count && tyres == "END"), "Check compound.");
                Require(tyres == "END" || tyres == "OFF" || TyreTime > 0, "Enter a tyre service time.");
                double? fillTo = i == Count - 1 ? FinalTank : null;
                double remaining = tank - formation - laps * burn;
                double add = (fillTo ?? Capacity) - remaining;
                double rate = x.ServiceRate ?? Rate;
                Require(add >= -0.00001, "Final tank below planned arrival fuel. Increase litres or extend the prior run.");
                Require(rate > 0 && rate < 1000 && add / rate < 604800, "Check effective service rate.");
                var service = PitServiceTimeModel.Calculate(Parallel ? PitServiceRegulation.ImsaSimultaneous :
                    PitServiceRegulation.DefaultSequential, Math.Max(0, add), rate, tyres == "OFF" ? 0 : TyreTime, 0, 100);
                double loss = i == Count ? 0 : Lane + service.CoreServiceSeconds;
                var from = Start.AddSeconds(start);
                var end = from.AddSeconds(laps * pace + loss);
                var status = new List<string>();
                if (person.Away(from,end)) status.Add("Driver away");
                if (people[engineer].Away(from,end)) status.Add("Engineer away");
                if (people[engineer] == person) status.Add("Dual duty");
                rows.Add(new EngineerRun { No = i, Driver = driver, Engineer = engineer, Laps = laps, Burn = burn,
                    BoxSec = i == Count ? (double?)null : service.CoreServiceSeconds,
                    Pace = pace, Seconds = laps * pace, Start = start, Loss = loss, Tyres = tyres,
                    Reserve = remaining, FillTo = fillTo, Local = from.ToString("dd MMM HH:mm:ss", CultureInfo.InvariantCulture),
                    Status = status.Count > 0 ? string.Join(" / ",status) : "Planned" });
                start += laps * pace + loss;
                Require(start < 604800, "Schedule exceeds the supported time display.");
            }
            return rows;
        }
    }

    internal sealed partial class EngineerSession
    {
        internal string PlanFolder;
        internal EngineerPlan Original { get; private set; }
        internal EngineerPlan Forecast { get; private set; }
        internal int ForecastRevision { get; private set; }
        internal List<EngineerRun> Runs { get; private set; } = new List<EngineerRun>();
        internal string FollowKey { get; private set; }
        // Completed planning decisions and the current run are fixed independently of visit count.
        internal int LockedRuns => FollowKey != null && Record?.Key == FollowKey &&
            (Record.Actual.Count > 0 || Record.Current != null) ? _advanced + 1 : 0;

        // Read under Sync. Detached schedules remain available without a live car.
        private object PlanValue(string key)
        {
            if (Forecast == null || _advanced >= Runs.Count ||
                (FollowKey != null && (!Ready || Record.Key != FollowKey))) return null;
            bool held = TimingHeld;
            var current = Runs[_advanced];
            switch (key)
            {
                case "Plan.Mode": return held ? current.Status.ToUpperInvariant() : FollowKey == null ? "PLAN" : "EST";
                case "Plan.Stops": return Runs.Count - _advanced - 1;
                case "Plan.TargetSec": return current.Seconds;
                case "Plan.OffsetSec": return FollowKey == null || held || Record.Current == null ? null : _originalOffsetSec;
                case "Plan.Drivers": return string.Join(" / ", Runs.Skip(_advanced).Take(4).Select(r => r.Driver));
                case "Plan.Engineers": return string.Join(" / ", Runs.Skip(_advanced).Take(4).Select(r => r.Engineer));
                case "Plan.Tyres": return string.Join(" / ", Runs.Skip(_advanced).Take(4).Select(r => r.Tyres));
            }
            if (!key.StartsWith("Plan.Row", StringComparison.Ordinal) || key.Length < 11 || key[9] != '.') return null;
            int index = key[8] - '1';
            if (index < 0 || index >= 4 || index + _advanced >= Runs.Count) return null;
            var row = Runs[index + _advanced];
            switch (key.Substring(10))
            {
                case "No": return row.No;
                case "Driver": return row.Driver;
                case "Engineer": return row.Engineer;
                case "Laps": return row.Laps;
                case "Start": return held ? null : row.Local;
                case "Fuel": return row.Tyres == "END" ? null : row.FillTo?.ToString("0.##", CultureInfo.InvariantCulture) ?? "MAX";
                case "Tyres": return row.Tyres;
                case "BoxSec": return row.BoxSec;
                case "LossSec": return row.Tyres == "END" ? (double?)null : row.Loss;
                default: return null;
            }
        }

        internal void SetPlan(EngineerPlan input, bool original, bool follow)
        {
            var plan = input.Copy();
            plan.Schedule();
            lock (Sync)
            {
                EngineerPlan.Require(!follow || (HistoryVisible && !_heldTransaction.HasValue && _storage != "Recovery required" && _store?.Blocked != true),
                    "History read-only. Keep this plan detached.");
                EngineerPlan.Require(!follow || FollowKey != null || Record == null || !Record.Actual.Any(x => x.Decision != null),
                    "This race already has detached service decisions. Review the offline schedule.");
                EngineerPlan.Require(_successorOf == null, "Wait for checkpoint replacement.");
                EngineerPlan.Require(!_fixedSchedule || !follow, "Detach the fixed schedule before replanning.");
                var rows = Project(plan, follow);
                var basis = original ? plan.Copy() : Original;
                var prior = Record?.Recovery;
                EngineerCheckpoint replacement = null;
                long? epoch = null;
                if (!follow)
                {
                    RetireCheckpoint();
                    ClearFollowContext();
                }
                else if (prior?.Superseded == true)
                {
                    // Only an explicit, eligible Follow can start a new lineage. Suspend and
                    // automatic service projections never pass through this replacement path.
                    epoch = QualifiedEpoch();
                    EngineerPlan.Require(epoch.HasValue && !_store.Blocked && Admit != null && !_ending && FollowKey == null && prior.Gaps.Count == 0 &&
                        prior.Audit.Count == 0 && prior.Key == Record.Key && basis?.Start == plan.Start &&
                        Progress >= prior.Progress && Clock >= prior.Through && _lane == false,
                        "Replacement requires qualified continuous Follow and a matching original.");
                    int revision = checked(Math.Max(ForecastRevision, prior.Revision) + 1);
                    replacement = NewCheckpoint(basis, revision);
                    EngineerPlan.Require(replacement != null, "Review original start and observation coverage.");
                }
                // Explicitly loading an independent archived original replaces
                // the recovered schedule. A mere detach keeps its provenance.
                if (original && !follow) _recoveredForecast = false;
                Original = basis;
                Forecast = plan;
                Runs = rows;
                FollowKey = follow ? Record.Key : null;
                ForecastRevision = replacement?.OriginalRevision ?? (ForecastRevision + 1);
                UpdateDrift();
                if (replacement != null)
                {
                    if (_failed) Save(); // order a failed or deferred retirement ahead of its successor
                    // Do not expose successor authority until both writes are verified.
                    FollowKey = null;
                    _successorOf = prior;
                    CaptureRows(replacement, epoch.Value);
                    Save(prior, epoch, "Replacement");
                    Record.Recovery = prior;
                    _loadedPlan = Guid.Empty;
                }
                else if (follow && RecoveryAuthority != null)
                {
                    CaptureSchedule();
                    if (Record.Recovery != null) Save(edit: "Follow");
                }
            }
        }

        internal void SaveOriginal(EngineerPlan plan)
        {
            plan.Schedule();
            EngineerPlan.Require(!string.IsNullOrEmpty(PlanFolder), "Local plan folder unavailable.");
            Directory.CreateDirectory(PlanFolder);
            string file = Path.Combine(PlanFolder, DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff",CultureInfo.InvariantCulture) + ".json");
            var archive = plan.Copy();
            lock (Sync)
                if (archive.EntryKey == null && Available && _lastObservation?.Fresh == true && _lastObservation.Replay == false)
                    archive.EntryKey = Record.Key;
            File.WriteAllText(file + ".tmp", JsonConvert.SerializeObject(archive, Formatting.Indented));
            File.Move(file + ".tmp", file);
            lock (Sync)
            {
                RetireCheckpoint();
                Original = archive;
                _originalOffsetSec = null;
            }
        }

        internal EngineerPlan Latest()
        {
            if (string.IsNullOrEmpty(PlanFolder) || !Directory.Exists(PlanFolder)) return null;
            string file = Directory.GetFiles(PlanFolder, "*.json").OrderByDescending(p => p, StringComparer.Ordinal).FirstOrDefault();
            if (file == null) return null;
            var plan = JsonConvert.DeserializeObject<EngineerPlan>(File.ReadAllText(file));
            EngineerPlan.Require(plan != null, "Missing plan.");
            plan.Schedule();
            return plan;
        }
    }
}
