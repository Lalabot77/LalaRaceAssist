using System;
using System.Collections.Generic;

namespace LaunchPlugin
{
    // Bind unqualified clock references in the isolated compilation only.
    internal struct DateTime
    {
        private long ticks;
        public static readonly DateTime MinValue = default(DateTime);
        public static DateTime UtcNow { get; private set; }
        public static void Start() { UtcNow = new DateTime { ticks = TimeSpan.TicksPerDay }; }
        public static void Advance(int milliseconds)
        {
            UtcNow = new DateTime { ticks = UtcNow.ticks + milliseconds * TimeSpan.TicksPerMillisecond };
        }
        public static TimeSpan operator -(DateTime a, DateTime b) => TimeSpan.FromTicks(a.ticks - b.ticks);
        public static bool operator ==(DateTime a, DateTime b) => a.ticks == b.ticks;
        public static bool operator !=(DateTime a, DateTime b) => !(a == b);
        public override bool Equals(object obj) => obj is DateTime other && this == other;
        public override int GetHashCode() => ticks.GetHashCode();
    }

    internal sealed class Stopwatch
    {
        private DateTime start;
        public bool IsRunning { get; private set; }
        public TimeSpan Elapsed => IsRunning ? DateTime.UtcNow - start : TimeSpan.Zero;
        public void Restart() { start = DateTime.UtcNow; IsRunning = true; }
        public void Reset() { IsRunning = false; }
    }

    public class PitEngine { public PitPhase CurrentPitPhase; }
}

namespace GameReaderCommon
{
    public class GameData
    {
        public bool GameRunning = true;
        public string GameName = "IRacing";
        public Sample NewData = new Sample();
    }
    public class Sample
    {
        public double SpeedKmh = 100, TrackPositionPercent = 0.5;
        public int IsInPitLane;
        public string SessionTypeName = "Race", Gear = "3";
    }
}

namespace SimHub.Plugins
{
    public class PluginManager : Dictionary<string, object>
    {
        public object GetPropertyValue(string key) => TryGetValue(key, out var value) ? value : null;
    }
}

namespace SimHub
{
    public static class Logging { public static readonly Sink Current = new Sink(); }
    public class Sink { public void Info(string message) {} }
}

// Compile the unused converter without loading a serializer.
namespace Newtonsoft.Json
{
    public class JsonConverterAttribute : Attribute { public JsonConverterAttribute(Type type) {} }
    public enum JsonToken { Null, Integer, String }
    public class JsonReader { public JsonToken TokenType; public object Value; }
    public class JsonWriter { public void WriteValue(int value) { throw new NotSupportedException(); } }
    public class JsonSerializer {}
    public abstract class JsonConverter
    {
        public abstract bool CanConvert(Type type);
        public abstract object ReadJson(JsonReader reader, Type type, object value, JsonSerializer serializer);
        public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);
    }
}
