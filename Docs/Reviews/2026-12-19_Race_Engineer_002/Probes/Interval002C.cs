// Callback pair from Drive 17281-2, plus a synthetic 0.50 s boundary control.
// Use the build directory and the host path for dependency resolution only.
using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
class Interval002C
{
    const BindingFlags Flags = BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static void Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>{
            string path=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(path)?Assembly.LoadFrom(path):null;
        };
        var dll=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LaunchPlugin.dll"));
        var type=dll.GetType("LaunchPlugin.LalaLaunch",true);
        var frame=dll.GetType("LaunchPlugin.EngineerFrame",true);
        const double start=10311.349967368962;
        foreach(double end in new[]{start+0.50,10312.483300702279})
        {
            var state=FormatterServices.GetUninitializedObject(type);
            var learning=type.GetField("_refuelLearning",Flags);
            learning.SetValue(state,Activator.CreateInstance(learning.FieldType,true));
            bool Observe(double t,double fuel)
            {
                var current=Activator.CreateInstance(frame,true);
                frame.GetField("Replay",Flags).SetValue(current,true);
                frame.GetField("Time",Flags).SetValue(current,t);
                return (bool)type.GetMethod("ObserveFuelFrame",Flags).Invoke(state,
                    new object[]{current,false,true,true,4,97,t,fuel,false});
            }
            if(!Observe(start,74.34046)) throw new Exception("seed");
            type.GetField("_lapStartFuel",Flags).SetValue(state,75.0);
            bool continuous=Observe(end,74.3046646);
            bool interrupted=(bool)type.GetField("_fuelLapInterrupted",Flags).GetValue(state);
            double anchor=(double)type.GetField("_lapStartFuel",Flags).GetValue(state);
            Console.WriteLine($"dt={end-start:R} continuous={continuous} interrupted={interrupted} anchor={anchor}");
            if(interrupted!=(end-start>0.50) || continuous==interrupted || anchor!=(interrupted?-1:75))
                throw new Exception("interval");
        }
    }
}
