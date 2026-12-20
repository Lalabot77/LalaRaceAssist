// Inert Strategy owner and a compiled WPF Engineer control in a separate process.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Controls;

static class PlanImport
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static void Check(bool ok,string name)
    {
        if(!ok) throw new InvalidDataException(name);
        Console.WriteLine("PASS "+name);
    }
    static IEnumerable<Button> Buttons(DependencyObject root)
    {
        if(root is Button b) yield return b;
        foreach(var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            foreach(var next in Buttons(child)) yield return next;
    }
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>{
                var path=Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
                return File.Exists(path)?Assembly.LoadFrom(path):null;
            };
            var dll=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LaunchPlugin.dll"));
            Type T(string name)=>dll.GetType("LaunchPlugin."+name,true);
            var planner=T("FuelCalcs");
            var p=FormatterServices.GetUninitializedObject(planner);
            void Seed(string key,object value)=>planner.GetField(key,Flags).SetValue(p,value);
            Seed("_planningMode",Enum.Parse(planner.GetNestedType("PlanningMode",BindingFlags.Public|BindingFlags.NonPublic),"Manual"));
            Seed("_estimatedLapTime","1:40.000");
            Seed("_fuelPerLap",3.5d);
            Seed("<PlannerTankBasisLitres>k__BackingField",80d);
            Seed("_refuelRate",2d);
            Seed("_pitLaneTimeLoss",25d);
            Seed("_tireChangeTime",20d);
            Seed("_formationLapFuelLiters",2d);
            Seed("_liveMaxFuel",74d);
            Seed("<LiveFuelPerLap>k__BackingField",3.2d);
            new Application();
            var session=Activator.CreateInstance(T("EngineerSession"),true);
            string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Import-"+Guid.NewGuid().ToString("N"));
            session.GetType().GetField("PlanFolder",Flags).SetValue(session,dir);
            var control=(UserControl)Activator.CreateInstance(T("EngineerView"),Flags,null,new[]{session,p},null);
            void Click(string key)
            {
                var button=control.FindName(key) as Button ??
                    Buttons(control).Single(b=>Equals(b.Content,key)&&b.IsEnabled);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,button));
            }
            TextBox Box(string key)=>(TextBox)control.FindName(key);
            string Fields()=>string.Join("/",new[]{"Tank","PlanBurn","PlanPace","Lane","RateLps","TyreTime","Formation"}.Select(k=>Box(k).Text));
            var fields=planner.GetFields(Flags);
            object[] Snapshot()=>fields.Select(x=>x.GetValue(p)).ToArray();
            var before=Snapshot();
            Click("RotationTab");
            var roster=(IList)((DataGrid)control.FindName("Roster")).ItemsSource;
            foreach(var id in new[]{"Alpha","Beta"})
            {
                var person=Activator.CreateInstance(T("EngineerDuty"),true);
                person.GetType().GetProperty("Driver").SetValue(person,id);
                roster.Add(person);
            }
            Click("PlanTab");
            Click("MANUAL");
            Check(Fields()=="80/3.5/100/25/2/20/2","manual copy "+Fields());
            Click("LIVE");
            Check(Fields()=="80/3.5/100/25/2/20/2" && ((TextBlock)control.FindName("PlanResult")).Text.Contains("unavailable"),"absent live preserves fields");
            Box("StartDate").Text="2027-01-30 23:45";
            Box("RunCount").Text="4";
            Box("MarginLitres").Text="3";
            Box("Frequency").Text="2";
            Click("BuildSchedule");
            Check(((DataGrid)control.FindName("Schedule")).Items.Count==4,"built four runs");
            Click("SavePlan");
            var file=Directory.GetFiles(dir,"*.json").Single();
            var original=File.ReadAllText(file);
            Click("FuelTab");
            ((Expander)control.FindName("Trials")).IsExpanded=true;
            ((ComboBox)control.FindName("TrialScope")).SelectedIndex=1;
            string Result()=>((TextBlock)control.FindName("TrialResult")).Text;
            int Revision()=>(int)session.GetType().GetProperty("ForecastRevision",Flags).GetValue(session);
            int initial=Revision();
            Box("TrialTank").Text="39";
            Click("TrialPreview");
            Check(Result().Contains("Final tank 39") && initial==Revision(),"preview partial tank");
            Click("DISCARD");
            Check(Result().Contains("Discarded") && initial==Revision(),"discard");
            Click("TrialPreview");
            Box("TrialTank").Text="40";
            Click("TrialApply");
            Check(Result().Contains("Preview") && initial==Revision(),"reject changed trial");
            Click("TrialPreview");
            Click("TrialApply");
            Check(Result().StartsWith("Applied") && initial+1==Revision() && File.ReadAllText(file)==original,
                "applied trial leaves original alone");
            Click("PlanTab");
            Box("PlanBurn").Text="4";
            Click("BuildSchedule");
            Click("LOAD ORIGINAL");
            Check(Fields()=="80/3.5/100/25/2/20/2" && File.ReadAllText(file)==original,"reload restores original copy");
            Check(before.SequenceEqual(Snapshot()),"manual source unchanged");
            Seed("_isLiveSessionActive",true);
            before=Snapshot();
            Click("LIVE");
            Check(Fields()=="74/3.2//25/2/20/2","live copy without qualified pace "+Fields());
            Check(before.SequenceEqual(Snapshot()) && Directory.GetFiles(dir).Length==1,"live source and archive count unchanged");
            return 0;
        }
        catch(Exception ex){Console.Error.WriteLine(ex);return 2;}
    }
}
