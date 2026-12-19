// Run in separate seed and check processes with the same unique fixture id.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using System.Threading;
using System.Diagnostics;

class ColdStore
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Assembly Product = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LaunchPlugin.dll"));
    static object New(string name,params object[] args) => Activator.CreateInstance(
        Product.GetType("LaunchPlugin.Engineer"+name,true),Flags,null,args,null);
    static object Call(object o,string method,params object[] args) => o.GetType().GetMethod(method,Flags).Invoke(o,args);
    static object Get(object o,string key) => o.GetType().GetProperty(key,Flags).GetValue(o);
    static void Set(object o,string key,object value) => o.GetType().GetField(key,Flags).SetValue(o,value);
    static void Check(bool ok,string message)
    {
        Console.WriteLine((ok?"PASS ":"FAIL ")+message);
        if(!ok) throw new InvalidDataException(message);
    }
    static string Key = "fixture/team";
    static bool Reject(object store)
    {
        try { Call(store,"Read",Key); return false; }
        catch(TargetInvocationException e) when(e.InnerException is InvalidDataException || e.InnerException is JsonException) { return true; }
    }
    static void Main(string[] args)
    {
        string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Store-"+Guid.Parse(args[1]).ToString("N"));
        var store=New("Store",dir,Key);
        string path=(string)store.GetType().GetField("_path",Flags).GetValue(store);
        string tmp=path+".tmp",bak=path+".bak";
        if(args[0]=="seed")
        {
            if(Directory.Exists(dir)) throw new IOException("Fixture must be new");
            var record=Call(store,"Read",Key);
            Set(record,"Through",1d);
            Call(store,"Save",JsonConvert.SerializeObject(record));
            Set(record,"Through",2d);
            Call(store,"Save",JsonConvert.SerializeObject(record));
            Check(File.Exists(path)&&File.Exists(bak),"seed primary and backup");
            return;
        }
        if(args[0]!="check" || !File.Exists(bak)) throw new InvalidOperationException();
        double Through()=> (double)Call(store,"Read",Key).GetType().GetField("Through").GetValue(Call(store,"Read",Key));
        Check(Through()==2,"cold process reads latest");
        string primary=File.ReadAllText(path),backup=File.ReadAllText(bak);
        File.WriteAllText(tmp,"{");
        Check(Through()==2 && File.ReadAllText(tmp)=="{","uncommitted fragment cannot supersede primary");
        File.WriteAllText(path,"{");
        Check(Reject(store)&&File.ReadAllText(path)=="{"&&File.ReadAllText(bak)==backup,"corrupt primary preserved");
        File.Copy(bak,path,true);
        Check(Through()==1,"explicit valid backup restoration");
        var orphan=New("Store",Path.Combine(dir,"isolated"),Key);
        string first=(string)orphan.GetType().GetField("_path",Flags).GetValue(orphan);
        Directory.CreateDirectory(Path.GetDirectoryName(first));
        File.WriteAllText(first+".tmp","{");
        bool blocked=Reject(orphan);
        Console.WriteLine((blocked?"PASS ":"FAIL ")+"orphan temporary alone blocked");
        Check(!File.Exists(first)&&File.ReadAllText(first+".tmp")=="{","orphan bytes unchanged by read");
        File.WriteAllText(first+".bak",primary);
        Check(Reject(orphan),"missing primary with backup blocked");
        var s=New("Session");
        var f=New("Frame");
        Set(f,"Event","fixture"); Set(f,"Entry","team"); Set(f,"Active",1);
        Set(f,"Player",0); Set(f,"SessionState",4); Set(f,"Replay",false);
        int points=0;
        Func<string,object> read=k=>k.EndsWith(".PlayerCarTeamIncidentCount")?(object)points:null;
        void Tick(double time)
        {
            Set(f,"Time",time);Set(f,"Received",Stopwatch.GetTimestamp());
            Call(s,"Update",f,dir,read,false);
        }
        Tick(3);Call(s,"Flush");Tick(4);Call(s,"Flush");
        Check((string)Get(s,"Storage")=="Local"&&Through()==4,"cold session drained");
        using(var wait=new ManualResetEventSlim())
        using(var done=new ManualResetEventSlim())
        {
            Action barrier=()=>{wait.Set(); if(!done.Wait(5000)) throw new TimeoutException();};
            s.GetType().GetProperty("BeforeWrite",Flags).SetValue(s,barrier);
            points++;Tick(5);
            Check(wait.Wait(2000)&&Through()==4,"delayed save leaves committed file readable");
            points++;Tick(6);done.Set();Call(s,"Flush");
            Check(Through()==6,"queued shutdown drain preserves latest observation");
            s.GetType().GetProperty("BeforeWrite",Flags).SetValue(s,null);
        }
        using(var locked=new FileStream(tmp,FileMode.Create,FileAccess.ReadWrite,FileShare.None))
        {
            points++;Tick(7);Call(s,"Flush");
            Check((string)Get(s,"Storage")=="Unsaved"&&Through()==6,"real write denial retains primary");
        }
        points++;Tick(8);Call(s,"Flush");
        Check((string)Get(s,"Storage")=="Local"&&Through()==8,"next qualified save recovers");
        var prior=File.ReadAllText(path);
        Set(f,"Generation",1); Set(f,"Replay",true);points++;Tick(9); Call(s,"Flush");
        Check((string)Get(s,"Storage")=="Replay"&&prior==File.ReadAllText(path),"replay does not alter live record");
        if(!blocked) Environment.ExitCode=2;
    }
}
