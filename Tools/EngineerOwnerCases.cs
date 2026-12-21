using System;
using System.Collections.Generic;
using System.Globalization;
using LaunchPlugin;

// Characterization at #956. Update the expected outcomes on an approved owner fix.
// Methods come from the production source slices in Test-EngineerCloud.py.
internal partial class OwnerCases
{
    private int checks;
    private void Expect(bool actual, string scenario)
    {
        if (!actual) throw new Exception("Shared owner behavior changed at " + scenario);
        checks++;
    }

    internal static void Run()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var cases = new OwnerCases();
        cases.Flags();
        Console.WriteLine("PASS " + cases.checks + " CarSA characterization cases");
        cases.checks = 0;
        cases.Traffic();
        Console.WriteLine("PASS " + cases.checks + " Messaging characterization cases");
    }

    private readonly CarSA_CarState[] _carStates = { new CarSA_CarState(), new CarSA_CarState() };

    private void Flags()
    {
        var slot = new CarSASlot { IsValid=true, IsOnTrack=true, CarIdx=0, TrackSurfaceRaw=3 };
        for (int i=0; i<2; i++) { _carStates[i].Reset(i); _carStates[i].TrackSurfaceRaw=3; }
        string Bits()
        {
            GetCompromisedFlagBits(slot, out var black, out var furled, out var repair, out var dq);
            return (black ? "B" : "") + (furled ? "F" : "") + (repair ? "R" : "") + (dq ? "D" : "");
        }
        void Edge(uint flags, string decoded, bool pen, int lap=2)
        {
            if (!TryConvertToIntArray(new uint[] { flags,0 }, out var raw)) throw new Exception("uint conversion");
            Sample(raw, new[] { lap,lap }, lap*100);
            Display(slot);
            Expect(Bits()==decoded && (slot.StatusShort=="PEN")==pen && slot.CompromisedThisLap==pen &&
                (slot.CompromisedStatusE==122)==pen && slot.SessionFlagsRaw==unchecked((int)flags),
                flags.ToString("X8") + " on lap " + lap);
        }
        Edge(0x10000,"B",true);
        Edge(0,"",false);
        Edge(0x20000,"F",true);
        Edge(0x40000,"",false);
        Edge(0x80000,"R",true);
        Edge(0x100000,"D",true);
        Edge(0x200000,"",false);
        Edge(0x220000,"F",true);
        Edge(0x1B0000,"BFRD",true);
        Edge(0x80000000,"",false);
        Edge(0x80010000,"",false);
        Edge(uint.MaxValue,"",false);
        Edge(0x10000,"B",true);
        Edge(0x10000,"B",true,3);
        slot.IsOnPitRoad=true; Display(slot);
        Expect(slot.StatusShort=="PIT" && slot.CompromisedStatusE==122,"pit precedence");
        slot.IsOnPitRoad=false;
        slot.CarIdx=1; Display(slot);
        Expect(slot.SessionFlagsRaw==0 && !slot.CompromisedThisLap && slot.StatusShort!="PEN","slot rebound");
        slot.CarIdx=0; Display(slot);
        Expect(slot.StatusShort=="PEN","original index still set");
        slot.UserID=99; slot.TeamID=33; Display(slot);
        Expect(slot.StatusShort=="PEN","same index occupant change before new sample");
        _carStates[0].TrackSurfaceRaw=slot.TrackSurfaceRaw=-1;
        Sample(null,new[]{3,3},303); Display(slot);
        Expect(Bits()=="" && slot.CompromisedThisLap,"NIW at grace boundary");
        Sample(null,new[]{3,3},303.001); Display(slot);
        Expect(slot.SessionFlagsRaw==-1 && !slot.CompromisedThisLap,"NIW past grace");
        _carStates[0].TrackSurfaceRaw=slot.TrackSurfaceRaw=3;
        Edge(0x10000,"B",true,4);
        Sample(null,new[]{4,4},401); Display(slot);
        Expect(slot.SessionFlagsRaw==-1 && !slot.CompromisedThisLap,"missing in world");
        Edge(0x10000,"B",true,4);
        Edge(0,"",false,5);
        Routes(slot);
        slot.IsValid=false; slot.SessionFlagsRaw=0x10000;
        Expect(Bits()=="","invalid slot");
    }

    private sealed class FlagField
    {
        public object CarIdxSessionFlags;
    }

    // Same wire values through direct, reflected property and reflected field paths.
    private void Routes(CarSASlot slot)
    {
        var vectors = new object[] { null, new int[0], new[] { -1 }, new[] { 0 },
            new uint[]{0x10000}, new long[]{0x00020000}, new ulong[]{0x00080000}, new uint[]{0x100000},
            new uint[]{0x80010000}, new uint[]{0x80020000}, new uint[]{0x80080000}, new uint[]{0x80100000},
            new uint[]{0x801B0000} };
        const string telemetry = "DataCorePlugin.GameRawData.Telemetry";
        foreach (var vector in vectors)
        {
            string baseline = null;
            foreach (var path in new[] { "direct", "property", "field" })
            {
                object Read(string key)
                {
                    if (key == telemetry + ".CarIdxSessionFlags") return path=="direct" ? vector : null;
                    if (key != telemetry) return null;
                    if (path=="property") return new { CarIdxSessionFlags=vector };
                    return new FlagField { CarIdxSessionFlags=vector };
                }
                bool found = TryReadTelemetryIntArray(Read,"CarIdxSessionFlags",out var raw,out var mode,out _);
                Sample(raw,new[]{6,6},600);
                Display(slot);
                GetCompromisedFlagBits(slot,out var black,out var furled,out var repair,out var dq);
                string result = $"{slot.SessionFlagsRaw}/{slot.StatusShort}/{black}/{furled}/{repair}/{dq}";
                if (path=="direct") baseline=result;
                Expect(found==(vector!=null) && mode==(found ? path : "none") && result==baseline &&
                    (raw!=null && raw.Length>0 || slot.SessionFlagsRaw==-1) &&
                    (slot.SessionFlagsRaw>=0 || (!black && !furled && !repair && !dq && slot.StatusShort!="PEN")),
                    path+" flag route "+result);
            }
        }
    }

    // Plain candidate values at the selector boundary, with no game or plugin object.
    private class Observation
    {
        internal string CarClass;
        internal double? RelativeGapToPlayer, GaptoPlayer;
        internal int PositionInClass, Position;
    }

    private void Traffic()
    {
        const string t="DataCorePlugin.GameRawData.Telemetry.", d="DataCorePlugin.GameRawData.SessionData.DriverInfo.Drivers";
        var data = new Dictionary<string, object>
        {
            [d+"04.CarIdx"]=0, [d+"04.CarClassShortName"]="GT",
            [d+"01.CarIdx"]=1, [d+"01.CarClassShortName"]="GTP",
            [d+"02.CarIdx"]=2, [d+"02.CarClassShortName"]="GT4",
            [t+"PlayerCarIdx"]=0, [t+"CarIdxClassPosition"]=new[]{1,7,9}
        };
        object Read(string key) => data.TryGetValue(key, out var value) ? value : null;
        var time = new DateTime(2026,1,1);
        var behind = new List<Observation>();
        void Hit(string expected, int ms=1000)
        {
            time=time.AddMilliseconds(ms);
            Select(time,Read,"GT",behind);
            Expect(OvertakeApproachLine==expected && (OtherClassBehindGap>0)==(expected!=""),
                "expected '" + expected + "' got '" + OvertakeApproachLine + "'");
        }
        var fast = new Observation { CarClass="GTP", PositionInClass=7, RelativeGapToPlayer=4, GaptoPlayer=2 };
        var slow = new Observation { CarClass="GT4", Position=12, RelativeGapToPlayer=3 };
        behind.Add(fast);
        Hit("P7 GTP 4.0s");
        behind.Add(slow); Hit("P12 GT4 3.0s");
        slow.RelativeGapToPlayer=4; Hit("P7 GTP 4.0s");
        fast.RelativeGapToPlayer=null; Hit("P7 GTP 2.0s");
        fast.RelativeGapToPlayer=-1; slow.CarClass="gt"; Hit("");
        fast.RelativeGapToPlayer=5; data[t+"CarIdxOnPitRoad"]=new[]{false,true,false};
        Hit("P7 GTP 5.0s"); // No indexed pit filter on the primary path.
        behind.Clear(); Hit("P7 GTP 5.0s",349); Hit("",1);
        for (int i=0; i<5; i++) behind.Add(slow);
        behind.Add(fast); Hit("");
        // Progress examples are ground truth supplied alongside the SDK estimates.
        // Player half way round, other car just past the line, no primary hit.
        var pct = new[]{0.5,0.02,0.8};
        var est = new[]{50f,2f,80f};
        data[t+"CarIdxLapDistPct"]=pct; data[t+"CarIdxEstTime"]=est;
        Hit(""); // indexed pit
        data.Remove(t+"CarIdxOnPitRoad"); Hit("P7 GTP 2.0s");
        behind.Clear();
        // #949 paired ground truth, 5 km circuit. A is 2400 m back, B is 150 m back.
        // Shift the field 10% of a lap, preserving distances and speeds.
        pct[2]=0.47; est[2]=47; Hit("P7 GTP 2.0s");
        pct[0]=0.6; pct[1]=0.12; pct[2]=0.57;
        est[0]=60; est[1]=12; est[2]=57; Hit("");
        pct[1]=0.02; est[1]=2;
        pct[0]=0.01; est[0]=1; Hit("P7 GTP 2.0s"); // ahead
        pct[1]=0.99; est[1]=99; Hit(""); // behind across line
        pct[0]=0.99; est[0]=99; pct[1]=0.01; est[1]=1; Hit("P7 GTP 1.0s"); // ahead across line
        est[1]=3; est[2]=2; Hit("P9 GT4 2.0s");
        est[2]=3; Hit("P7 GTP 3.0s");
        data[t+"CarIdxTrackSurface"]=new[]{3,0,3}; Hit("P9 GT4 3.0s");
        data[t+"CarIdxTrackSurface"]=new[]{3,2,3}; Hit("P7 GTP 3.0s");
        data.Remove(t+"CarIdxClassPosition"); Hit("P0 GTP 3.0s");
        data.Remove(t+"PlayerCarIdx"); Hit("P0 GTP 3.0s");
        data[t+"PlayerCarIdx"]=1; est[0]=1; Hit("P0 GT 1.0s");
        data[t+"PlayerCarIdx"]=63; Hit("",1);
        data[t+"PlayerCarIdx"]=0; est[1]=5.01f; est[2]=float.NaN; Hit("");
        est[1]=5f; Hit("P0 GTP 5.0s");
        behind.Add(fast); fast.RelativeGapToPlayer=4; Hit("P7 GTP 4.0s");
        data.Remove(t+"CarIdxEstTime"); WarnSeconds=90; fast.RelativeGapToPlayer=61; Hit("");
        fast.RelativeGapToPlayer=60; Hit("P7 GTP 60.0s");
    }
}
