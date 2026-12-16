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
    }

    internal sealed class EngineerRun
    {
        public int No { get; set; }
        public string Driver { get; set; }
        public string Engineer { get; set; }
        public int Laps { get; set; }
        public double Seconds, Start, Loss, Burn, Pace, Reserve;
        public string Duration => EngineerSession.Duration(Seconds);
        public string Elapsed => EngineerSession.Duration(Start);
        public string Local { get; set; }
        public string Tyres { get; set; }
        public string Stop => Tyres == "END" ? "—" : "MAX / " + Tyres;
        public string Pit => Tyres == "END" ? "—" : Loss.ToString("0.0") + " s";
        public string Status { get; set; }
    }

    internal sealed class EngineerPlan
    {
        [JsonRequired] public int Schema = 1;
        public string Source;
        public DateTime Start;
        public double Capacity, Burn, Pace, Lane, Rate, TyreTime, Reserve, Formation;
        public int Count, Cadence;
        public bool Parallel;
        [JsonRequired] public List<EngineerDuty> Roster = new List<EngineerDuty>();
        [JsonRequired] public Dictionary<int, EngineerStop> Changes = new Dictionary<int, EngineerStop>();

        internal EngineerPlan Copy() => JsonConvert.DeserializeObject<EngineerPlan>(JsonConvert.SerializeObject(this));
        internal static void Require(bool valid, string message)
        {
            if (!valid) throw new InvalidDataException(message);
        }

        internal List<EngineerRun> Schedule()
        {
            Require(Schema == 1 && Start.Year >= 2000 && Start.Year < 9998 && Count >= 1 && Count <= 240 &&
                Cadence >= 0 && Cadence <= 240, "Check local date, stint count (1–240) and tyre cadence.");
            Require(Capacity > 0 && Capacity < 5000 && Burn >= .01 && Burn <= Capacity && Pace >= 20 && Pace <= 900 &&
                Reserve >= 0 && Formation >= 0 && Reserve + Formation < Capacity, "Check capacity, burn, pace, reserve and formation.");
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
            var rows = new List<EngineerRun>();
            double start = 0;
            for (int i = 1; i <= Count; i++)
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
                double usable = Capacity - formation - Reserve;
                int max = (int)StintFuelMath.Calculate(usable, burn, burn, burn, 0, 0).Stable;
                int laps = x.Laps ?? max;
                Require(laps >= 1 && laps <= max && laps * burn <= usable + .00001, "Insufficient fuel on stint " + i);
                string tyres = i == Count ? "END" : x.Tyres ?? (Cadence > 0 && i % Cadence == 0 ? "DRY" : "OFF");
                Require(tyres == "OFF" || tyres == "DRY" || tyres == "WET" || (i == Count && tyres == "END"), "Check compound.");
                Require(tyres == "END" || tyres == "OFF" || TyreTime > 0, "Enter a tyre service time.");
                var service = PitServiceTimeModel.Calculate(Parallel ? PitServiceRegulation.ImsaSimultaneous :
                    PitServiceRegulation.DefaultSequential, laps * burn + formation, Rate, tyres == "OFF" ? 0 : TyreTime, 0, 100);
                double loss = i == Count ? 0 : Lane + service.CoreServiceSeconds;
                var from = Start.AddSeconds(start);
                var end = from.AddSeconds(laps * pace + loss);
                var status = new List<string>();
                if (person.Away(from,end)) status.Add("Driver away");
                if (people[engineer].Away(from,end)) status.Add("Engineer away");
                if (people[engineer] == person) status.Add("Dual duty");
                rows.Add(new EngineerRun { No = i, Driver = driver, Engineer = engineer, Laps = laps, Burn = burn,
                    Pace = pace, Seconds = laps * pace, Start = start, Loss = loss, Tyres = tyres,
                    Reserve = Capacity - formation - laps * burn, Local = from.ToString("dd MMM HH:mm:ss", CultureInfo.InvariantCulture),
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
        internal int LockedRuns => FollowKey != null && Record?.Key == FollowKey ?
            Record.Actual.Count + (Record.Current == null ? 0 : 1) : 0;

        internal void SetPlan(EngineerPlan input, bool original, bool follow)
        {
            var plan = input.Copy();
            var rows = plan.Schedule();
            lock (Sync)
            {
                if (follow) EngineerPlan.Require(Ready && !Record.Actual.Any(a => a.Partial) &&
                    Record.Current?.Partial != true, "Following requires coverage from the start.");
                if (FollowKey != null && Record?.Key == FollowKey && follow)
                {
                    EngineerPlan.Require(rows.Count >= LockedRuns && Runs.Count >= LockedRuns, "Schedule shorter than race progress.");
                    for (int i = 0; i < LockedRuns; i++) rows[i] = Runs[i];
                }
                if (original) Original = plan.Copy();
                Forecast = plan;
                Runs = rows;
                FollowKey = follow ? Record.Key : null;
                ForecastRevision++;
            }
        }

        internal void SaveOriginal(EngineerPlan plan)
        {
            plan.Schedule();
            EngineerPlan.Require(!string.IsNullOrEmpty(PlanFolder), "Local plan folder unavailable.");
            Directory.CreateDirectory(PlanFolder);
            string file = Path.Combine(PlanFolder, DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff",CultureInfo.InvariantCulture) + ".json");
            File.WriteAllText(file + ".tmp", JsonConvert.SerializeObject(plan, Formatting.Indented));
            File.Move(file + ".tmp", file);
            lock (Sync) Original = plan.Copy();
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
