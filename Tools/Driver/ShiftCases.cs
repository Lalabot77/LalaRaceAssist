using System;
using LaunchPlugin;
using static Runner;
#if ISOLATED
using Clock = LaunchPlugin.DateTime;
#else
using Clock = System.DateTime;
#endif

internal sealed class ShiftCases
{
    readonly Type type = typeof(PitServiceTimeModel).Assembly.GetType("LaunchPlugin.ShiftAssistEngine", true);
    readonly object engine;
    Clock now = Clock.UtcNow;

    ShiftCases()
    {
        engine = Activator.CreateInstance(type, new object[] { new Func<Clock>(() => now) });
    }

    void Tick(int ms, int gear, int rpm, bool expected, double throttle = 1, int lead = 0)
    {
#if ISOLATED
        Clock.Advance(ms);
        now = Clock.UtcNow;
#else
        now = now.AddMilliseconds(ms);
#endif
        Equal(expected, type.GetMethod("Evaluate").Invoke(engine,
            new object[] { gear, rpm, throttle, 6000, 500, 300, lead, 6800 }), gear + " @ " + rpm);
    }

    void Check(string name, string value) => Equal(value, type.GetProperty(name).GetValue(engine).ToString(), name);

    public static void Run()
    {
#if ISOLATED
        Case("S.enabled", () => new ShiftExport().CheckEnabled());
#endif
        Case("S.gears", () => new ShiftCases().Gears());
        Case("S.cues", () => new ShiftCases().Cues());
        Case("S.rate", () => new ShiftCases().Rate());
    }

    void Gears()
    {
        Tick(0, 0, 6000, false);
        Check("LastState", "NoData");
        Tick(100, 1, 6000, true);
        Tick(600, 2, 6100, false);
        Check("IsSuppressingUpshift", "True");
        Tick(100, 2, 5700, false);
        Check("IsSuppressingUpshift", "True");
        Tick(100, 2, 5699, false);
        Tick(100, 2, 6000, true);
        Tick(600, 1, 6100, false);
        Check("IsSuppressingDownshift", "True");
        Tick(100, 1, 5699, false);
        Tick(100, 1, 6000, true);
        Tick(100, 9, 6000, false);
        Check("LastState", "NoData");
    }

    void Cues()
    {
        Tick(0, 8, 6000, false, .89);
        Tick(100, 8, 6000, true, .90);
        Tick(100, 8, 5500, false);
        Tick(399, 8, 6000, false);
        Check("LastState", "Cooldown");
        Tick(100, 8, 5500, false);
        Tick(100, 8, 6000, true);
        Tick(999, 8, 6600, false);
        Tick(1, 8, 6600, true);
        Check("LastBeepWasUrgent", "True");
        Tick(1000, 8, 6600, false);
        type.GetMethod("Reset").Invoke(engine, null);
        Check("LastState", "Off");
        Tick(0, 8, 6000, true);
    }

    void Rate()
    {
        Tick(0, 3, 5200, false);
        Tick(100, 3, 5600, true, 1, 120);
        Check("LastRpmRate", "4000");
        Check("LastEffectiveTargetRpm", "5600");
        Tick(100, 4, 4500, false);
        Tick(500, 4, 4500, false);
        Tick(10, 4, 6000, false);
        Tick(10, 4, 6000, false);
        Tick(10, 4, 6000, true);
    }
}
