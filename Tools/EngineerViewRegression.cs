using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Diagnostics;

// Render the compiled WPF view with synthetic state. No SimHub window or native input.
internal static class EngineerViewRegression
{
    static BindingFlags all = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static Assembly dll;
    static object Make(string name) => Activator.CreateInstance(dll.GetType("LaunchPlugin."+name),true);
    static void Set(object o,string n,object v) => o.GetType().GetField(n,all).SetValue(o,v);
    static object Call(object o,string n,params object[] args) => o.GetType().GetMethod(n,all).Invoke(o,args);
    static void Render(UserControl control, int width, string file)
    {
        control.Measure(new Size(width,690));control.Arrange(new Rect(0,0,width,690));control.UpdateLayout();
        var bmp=new RenderTargetBitmap(width,690,96,96,PixelFormats.Pbgra32);
        bmp.Render(control);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
        using(var f=File.Create(file)) enc.Save(f);
    }
    static void Tap(UserControl control,string button)
    {
        var b=(Button)control.FindName(button);
        b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));
    }
    [STAThread]
    static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (s,e) => {
            var p = Path.Combine(args[0],new AssemblyName(e.Name).Name+".dll");
            return File.Exists(p) ? Assembly.LoadFrom(p) : null;
        };
        try
        {
            dll = Assembly.LoadFrom(args[1]);
            new Application();
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            var session = Make("EngineerSession");
            var frame = Make("EngineerFrame");
            Set(frame,"Received",Stopwatch.GetTimestamp());
            Set(frame,"Event","demo"); Set(frame,"Entry","team"); Set(frame,"Player",0);
            Set(frame,"Generation",1); Set(frame,"SessionState",4); Set(frame,"Number","42");
            Set(frame,"Active",7); Set(frame,"Rank",3); Set(frame,"Driver","Example driver"); Set(frame,"Replay",true); Set(frame,"Time",16342d);
            double fraction=.62;
            Func<string,object> read = key => {
                if(key.EndsWith(".CarIdx") || key.EndsWith(".CarNumber"))
                {
                    int n=int.Parse(key.Substring(key.IndexOf("Drivers")+7,2))-1;
                    if(n>10)return null;
                    if(key.EndsWith(".CarIdx"))return n;
                    return n==0?"42":(n<6?n+11:n+67).ToString();
                }
                if(key.EndsWith("CarIdxLapCompleted"))return new[]{87};
                if(key.EndsWith("CarIdxLapDistPct"))return new[]{fraction};
                if(key.EndsWith("SessionTimeRemain"))return 56434;
                if(key.EndsWith("PlayerCarTeamIncidentCount"))return 5;
                if(key.EndsWith("IncidentLimit"))return 100;
                return null;
            };
            Call(session,"Update",frame,null,read,false);
            var model = Make("EngineerInputs");
            Set(model,"Normal",3.15);Set(model,"Push",3.25);Set(model,"Save",3.09);Set(model,"Pit",.93);
            Set(model,"Capacity",80d);Set(model,"Margin",.1);Set(model,"Pace",96d);
            Set(model,"TyreSeconds",24d);Set(model,"LaneLoss",29d);
            Set(model,"Regulation",LaunchPlugin.PitServiceRegulation.ImsaSimultaneous);
            Set(model,"Service",new Func<double,double,LaunchPlugin.PitServiceTimeResult>((x,y)=>
                LaunchPlugin.PitServiceTimeModel.Calculate(LaunchPlugin.PitServiceRegulation.ImsaSimultaneous,x,2,y,1,100)));
            Call(session,"SetInputs",model);
            var traffic=Activator.CreateInstance(dll.GetType("LaunchPlugin.CarSAOutputs"),5,5);
            void Property(object target,string field,object value) => target.GetType().GetProperty(field).SetValue(target,value);
            object Read(object target,string field) => target.GetType().GetProperty(field,all).GetValue(target);
            Property(traffic,"Valid",true);
            Property(Read(traffic,"PlayerSlot"),"CarIdx",0);
            for(int i=0;i<5;i++)
            {
                foreach(string side in new[]{"AheadSlots","BehindSlots"})
                {
                    object slot=((Array)Read(traffic,side)).GetValue(i);
                    Property(slot,"IsValid",true);
                    Property(slot,"IsOnTrack",true);
                    Property(slot,"CarIdx",i+(side=="AheadSlots"?1:6));
                    Property(slot,"CarNumber",(i+(side=="AheadSlots"?12:73)).ToString());
                    Property(slot,"ClassName",i%2==0?"GTP":"GT3");
                    Property(slot,"GapTrackSec",0.7+1.65*i);
                    Property(slot,"StatusShort",i==2?"OUTLP":"");
                }
            }
            // Package 2 extends Publish with optional league and head-to-head inputs.
            var publish = session.GetType().GetMethod("Publish", all);
            switch (publish.GetParameters().Length)
            {
                case 7:
                    publish.Invoke(session, new object[] { frame, read, traffic, null, null, null, true });
                    break;
                case 14:
                    publish.Invoke(session, new object[] { frame, read, traffic, null, null, null, true,
                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, null });
                    break;
                case 13:
                    publish.Invoke(session, new object[] { frame, read, traffic, null, null, null, true,
                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing });
                    break;
                case 9:
                    publish.Invoke(session, new object[] { frame, read, traffic, null, null, null, true, Type.Missing, Type.Missing });
                    break;
                default:
                    throw new InvalidOperationException("Unsupported EngineerSession.Publish signature.");
            }
            Call(session,"Confirm","1/1",41.0,3.15,false,null,null);
            Call(session,"Act","Select");
            var control=(UserControl)Activator.CreateInstance(dll.GetType("LaunchPlugin.EngineerView"),all,null,new object[]{session,null},null);
            foreach(var width in new[]{900,680})
            {
                Set(frame,"Received",Stopwatch.GetTimestamp());
                Call(control,"Refresh");
                Render(control,width,Path.Combine(args[2],"Strategy-"+width+".png"));
            }
            Tap(control,"RotationTab");
            var roster=(System.Collections.IList)((DataGrid)control.FindName("Roster")).ItemsSource;
            foreach(var name in new[]{"Alex","Morgan","Sam","Jo"})
            {
                var person=Make("EngineerDuty");
                Property(person,"Driver",name);
                if(name=="Morgan") { Property(person,"Pace",97.25);Property(person,"Burn",3.08); }
                if(name=="Sam") { Property(person,"AwayFrom",new DateTime(2027,1,31));Property(person,"Until",new DateTime(2027,1,31,2,0,0)); }
                roster.Add(person);
            }
            Render(control,1050,Path.Combine(args[2],"Rotation.png"));
            Tap(control,"PlanTab");
            void Enter(string field,string value) { ((TextBox)control.FindName(field)).Text=value; }
            Enter("Tank","80"); Enter("PlanBurn","3.15"); Enter("PlanPace","96.8");
            Enter("StartDate","2027-01-30 23:40"); Enter("Lane","26"); Enter("RateLps","1.6");
            Enter("TyreTime","22"); Enter("Frequency","2"); Enter("MarginLitres","0.4");
            Tap(control,"BuildSchedule");
            if(((DataGrid)control.FindName("Schedule")).Items.Count!=12)throw new Exception(((TextBlock)control.FindName("PlanResult")).Text);
            Set(session,"PlanFolder",Path.Combine(args[2],"ExamplePlans"));
            Tap(control,"SavePlan");
            Render(control,1050,Path.Combine(args[2],"RacePlan.png"));
            var pick=(ComboBox)control.FindName("ExampleChoice");
            var host=(ContentControl)control.FindName("ExampleHost");
            var real=Call(session,"Latest");
            var original=((DataGrid)control.FindName("Schedule")).ItemsSource;
            var priorEvent=Read(session,"Record");
            if(real==null || pick.Items.Count!=4 || pick.SelectedIndex!=0) throw new Exception("example picker");
            for(int i=0;i<4;i++)
            {
                pick.SelectedIndex=i;
                Tap(control,"OpenExample");
                var copy=(UserControl)host.Content;
                if(copy==null || ((DataGrid)copy.FindName("Schedule")).Items.Count!=new[]{1,3,4,36}[i] ||
                    ((FrameworkElement)copy.FindName("FollowControls")).Visibility!=Visibility.Collapsed)
                    throw new Exception("isolated example "+i);
                Render(control,900,Path.Combine(args[2],"Example"+i+".png"));
                string pace=(90+i).ToString();
                ((TextBox)copy.FindName("PlanPace")).Text=pace;
                Tap(copy,"BuildSchedule"); Tap(copy,"SavePlan"); Tap(copy,"CloseExample");
                Tap(control,"OpenExample");
                copy=(UserControl)host.Content;
                if(((TextBox)copy.FindName("PlanPace")).Text==pace) throw new Exception("mutated factory");
                Tap(copy,"LoadOriginal");
                if(((TextBox)copy.FindName("PlanPace")).Text!=pace) throw new Exception("example reload");
                Tap(copy,"CloseExample");
                if(host.Content!=null || original!=((DataGrid)control.FindName("Schedule")).ItemsSource ||
                    priorEvent!=Read(session,"Record") ||
                    (double)real.GetType().GetField("Pace",all).GetValue(Call(session,"Latest"))!=96.8)
                    throw new Exception("owner plan or event changed");
            }
            Tap(control,"FuelTab");
            var trials = (Expander)control.FindName("Trials");
            trials.IsExpanded=true;
            Enter("TrialLaps","22"); Enter("TrialPace","97.15");
            ((ComboBox)control.FindName("TrialTyres")).SelectedIndex=2;
            Tap(control,"TrialPreview");
            Render(control,1050,Path.Combine(args[2],"Preview.png"));
            Tap(control,"TrialApply");
            if(!((TextBlock)control.FindName("TrialResult")).Text.StartsWith("Applied"))throw new Exception("apply failed");
            Render(control,1050,Path.Combine(args[2],"Applied.png"));
            ((ComboBox)control.FindName("TrialScope")).SelectedIndex=1;
            ((ComboBox)control.FindName("TrialTyres")).SelectedIndex=0;
            Enter("TrialLaps",""); Enter("TrialPace",""); Enter("TrialTank","39"); Enter("TrialRate","1.8");
            Tap(control,"TrialPreview");
            if(!((TextBlock)control.FindName("TrialResult")).Text.Contains("Final tank 39"))throw new Exception("last stop");
            Render(control,1050,Path.Combine(args[2],"FinalTank.png"));
            trials.IsExpanded=false;
            Tap(control,"FuelTab");
            Set(frame,"Received",Stopwatch.GetTimestamp());
            Tap(control,"Tyres");
            if((string)Call(session,"Operation","Tyres")!="WET") throw new Exception("service to dashboard");
            Call(session,"Act","Clear");
            Call(control,"Refresh");
            if(!((string)((Button)control.FindName("Tyres")).Content).Contains("OFF"))throw new Exception("service to WPF");
            Call(control,"BeginEdit");
            ((TextBox)control.FindName("Quantity")).Text="38.25";
            ((TextBox)control.FindName("Burn")).Text="3.19";
            Tap(control,"ConfirmFuel");
            if((double)Call(session,"Operation","Fuel")!=38.25)throw new Exception("WPF fuel");
            Call(session,"Act","Preview");
            Call(session,"Act","LitreDown");
            Call(session,"Act","Apply");
            Call(control,"Refresh");
            if(!((TextBlock)control.FindName("Amount")).Text.StartsWith("37."))throw new Exception("dashboard fuel");
            Call(control,"BeginEdit");
            ((TextBox)control.FindName("Burn")).Text="3.20";
            fraction=.87;
            Set(frame,"Time",16367d);
            Call(session,"Update",frame,null,read,false);
            Tap(control,"ConfirmFuel");
            if(Math.Abs((double)Call(session,"Operation","Fuel")-36.45)>.001 ||
                (double)Call(session,"Operation","AgeSec")!=25)throw new Exception("moving WPF burn correction");
            Call(control,"BeginEdit");
            ((TextBox)control.FindName("Quantity")).Text="0";
            fraction=.88;
            Call(session,"Update",frame,null,read,false);
            Tap(control,"ConfirmFuel");
            if((double)Call(session,"Operation","Fuel")!=0)throw new Exception("fresh keyboard zero");
            var record=Read(session,"Record");
            var actual=(System.Collections.IList)record.GetType().GetField("Actual").GetValue(record);
            object Stint(int i)
            {
                var st=Make("EngineerStint");
                Set(st,"Driver",i%2==0?"Alex":"Morgan");Set(st,"User",7+i%2);
                Set(st,"Start",1200d+i*2500);Set(st,"End",3620d+i*2500);
                Set(st,"FirstLap",25*i);Set(st,"LastLap",25*i+25);Set(st,"Points",i%2);
                Set(st,"LaneSeconds",80d);
                Set(st,"Pace",new System.Collections.Generic.List<double>{96.739+i,96.22+i,96.655+i});
                return st;
            }
            for(int i=0;i<4;i++)actual.Add(Stint(i));
            Set(record,"Current",Stint(4));
            var current=record.GetType().GetField("Current").GetValue(record);
            Set(current,"End",null);
            Set(actual[1],"LaneSeconds",null);
            Tap(control,"HistoryTab");
            ((DataGrid)control.FindName("HistoryTable")).SelectedIndex=1;
            Enter("Note","Clean changeover");
            Set(actual[1],"LaneSeconds",74.5d);
            Call(control,"Refresh");
            if(!((TextBlock)control.FindName("StintDetail")).Text.Contains("00:01:14") ||
                ((TextBox)control.FindName("Note")).Text!="Clean changeover")throw new Exception("pit exit refresh");
            Call(control,"WriteNote",null,null);
            if((string)Read(actual[1],"Note")!="Clean changeover")throw new Exception("note");
            Call(control,"Refresh");
            Render(control,1050,Path.Combine(args[2],"History.png"));
            var rival=Make("EngineerRival");
            void RivalValue(string n,object v) => rival.GetType().GetProperty(n,all).SetValue(rival,v);
            RivalValue("Driver","Jamie");RivalValue("Car","#72");RivalValue("Position",2);
            RivalValue("Rating","2450");RivalValue("Pace","92.14");Set(rival,"Offset",-1);
            double simTime=0;
            int lapIndex=1;
            void Step(bool inPit, int ticks)
            {
                for(int j=0;j<ticks;j++) Call(rival,"Observe",simTime++,lapIndex,inPit,"Dry",true,"+3.7s");
            }
            Step(false,1);
            for(int i=0;i<3;i++)
            {
                Step(true,43);
                if(i<2)for(int k=0;k<20;k++){Step(false,92);lapIndex++;}
                else Step(false,1);
            }
            ((System.Collections.IList)session.GetType().GetField("ClassField",all).GetValue(session)).Add(rival);
            Set(frame,"Received",Stopwatch.GetTimestamp());
            Tap(control,"CarsTab");
            if(((DataGrid)control.FindName("ClassGrid")).Items.Count!=1)throw new Exception("class field");
            Render(control,900,Path.Combine(args[2],"Competitors.png"));
            Set(record,"FromStart",true);
            Set(frame,"Received",Stopwatch.GetTimestamp());
            Call(session,"SetPlan",Read(session,"Forecast"),false,true);
            if((int)Read(session,"LockedRuns")!=1)throw new Exception("actual lock");
            var future=Call(session,"Preview",true,"Normal",null,101d,null,3,null,null,null);
            Call(session,"Apply",future);
            var list=(System.Collections.IList)Read(session,"Runs");
            if((double)list[0].GetType().GetField("Pace").GetValue(list[0])==101d ||
                (double)list[5].GetType().GetField("Pace").GetValue(list[5])!=101d)throw new Exception("live trial scope");
            Tap(control,"FuelTab");
            trials.IsExpanded=true;
            ((ComboBox)control.FindName("TrialScope")).SelectedIndex=1;
            ((ComboBox)control.FindName("TrialTyres")).SelectedIndex=0;
            Enter("TrialLaps",""); Enter("TrialPace",""); Enter("TrialTank","39"); Enter("TrialRate","1.8");
            Tap(control,"TrialPreview");
            if(!((TextBlock)control.FindName("TrialResult")).Text.Contains("Final tank 39"))throw new Exception("last stop");
            Render(control,1050,Path.Combine(args[2],"FutureTank.png"));
            Tap(control,"TrialApply");
            if(!((TextBlock)control.FindName("TrialResult")).Text.StartsWith("Applied"))throw new Exception("future final tank");
            trials.IsExpanded=false;
            Tap(control,"PlanTab");
            control.UpdateLayout();
            ((ScrollViewer)control.FindName("Workspace")).ScrollToBottom();
            Render(control,1050,Path.Combine(args[2],"Forecast.png"));
            ((ScrollViewer)control.FindName("Workspace")).ScrollToTop();
            var decision = Make("EngineerServiceDecision");
            Set(decision,"Run",1);
            Set(decision,"Request","MAX / DRY");
            Set(decision,"Basis","Observer · box unverified");
            Set(decision,"Choice","Pending");
            Set(decision,"Fuel","Unknown");
            Set(decision,"Tyres","Unknown");
            Set(decision,"Revision",Read(session,"ForecastRevision"));
            Set(actual[3],"Decision",decision);
            Set(control,"_reviewRevision",-1);
            Set(frame,"Received",Stopwatch.GetTimestamp());
            Call(control,"Refresh");
            ((Expander)control.FindName("ServiceReview")).IsExpanded=true;
            void Choose(string name,string item) => ((ComboBox)control.FindName(name)).SelectedItem=item;
            Choose("ServiceChoice","Observer assumption");
            Tap(control,"SaveService");
            if((int)Read(session,"LockedRuns")!=2 ||
                !((TextBlock)control.FindName("ServiceDetail")).Text.Contains("Observer assumption"))
                throw new Exception("witnessed normal visit " + ((TextBlock)control.FindName("ServiceWarning")).Text);
            Choose("ServiceChoice","Partial");
            Choose("ServiceFuel","Partial");
            Enter("ServiceLitres","12");
            Tap(control,"SaveService");
            if((int)Read(session,"LockedRuns")!=1 || !((TextBlock)control.FindName("ServiceDetail")).Text.Contains("12 L"))
                throw new Exception("WPF partial correction");
            Render(control,1050,Path.Combine(args[2],"Service.png"));
            var grid=(DataGrid)control.FindName("Schedule");
            var drift=(TextBlock)control.FindName("DriftLabel");
            Set(frame,"Received",Stopwatch.GetTimestamp()-3*Stopwatch.Frequency);
            Call(control,"Refresh");
            if(grid.Items.Count!=0 || !drift.Text.Contains("expired") || Read(session,"FollowKey")==null)
                throw new Exception("silent Follow withdrawal");
            try { Call(control,"ScheduleText"); throw new Exception("expired schedule exported"); }
            catch(TargetInvocationException ex) when(ex.InnerException is InvalidDataException) { }
            Call(session,"Suspend");
            Call(control,"Refresh");
            if(grid.Items.Count==0 || !drift.Text.Contains("stopped") || Read(session,"FollowKey")!=null ||
                !((string)Call(control,"ScheduleText")).Contains("Planned"))
                throw new Exception("offline schedule after suspension");
            Tap(control,"FuelTab");
            if (!trials.IsEnabled || ((StackPanel)control.FindName("LiveControls")).IsEnabled)
                throw new Exception("offline trial and live controls isolation");
            trials.IsExpanded=true;
            Render(control,900,Path.Combine(args[2],"Offline.png"));
            if (((TextBlock)control.FindName("Feedback")).Text.Length != 0) throw new Exception("stale confirmation");
            var result = (TextBlock)control.FindName("TrialResult");
            Call(control,"LoadPlan",null,null);
            if(result.Text.Contains("Applied") || result.Text.Contains("Final tank 39"))
                throw new Exception("old applied result survived reload");
            Tap(control,"TrialPreview");
            if(!result.Text.Contains("Final tank 39"))throw new Exception("offline preview");
            Call(control,"LoadPlan",null,null);
            if(result.Text.Contains("Final tank 39"))throw new Exception("old preview survived reload");
            var revision = (int)Read(session,"ForecastRevision");
            Tap(control,"TrialApply");
            if((int)Read(session,"ForecastRevision") != revision)throw new Exception("old trial applied");
            Tap(control,"TrialPreview");
            Tap(control,"TrialApply");
            if(!result.Text.StartsWith("Applied") || (int)Read(session,"ForecastRevision") != revision+1)
                throw new Exception("fresh trial after reload");
            Console.WriteLine("PASS compiled WPF local bidirectional edits and navigation");
            return 0;
        }
        catch(Exception ex){Console.WriteLine(ex.ToString());return 1;}
    }
}
