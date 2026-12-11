using System.Globalization;
namespace MugenX;
public record Controller(string Type, Section Data);
public record StateDef(int Number, Section Data, List<Controller> Controllers);
public static class CnsReader {
 public static Dictionary<int,StateDef> Read(string text) {
  Dictionary<int,StateDef> result=new();
  foreach(var s in Mugen.Parse(text)) { var p=s.Name.Split(' ',2,StringSplitOptions.RemoveEmptyEntries); if(p.Length!=2||!int.TryParse(p[1].Split(',')[0].Trim(),out int n))continue;
   if(p[0].Equals("Statedef",StringComparison.OrdinalIgnoreCase)) result[n]=new(n,s,new());
   else if(p[0].Equals("State",StringComparison.OrdinalIgnoreCase)&&result.TryGetValue(n,out var state)) state.Controllers.Add(new(s.Get("type")??"",s));
  } return result;
 }
}
public record CommandDef(string Name,string[] Steps,int Time);
public static class CmdReader {
 public static List<CommandDef> Read(string text)=>Mugen.Parse(text).Where(s=>s.Name.Equals("Command",StringComparison.OrdinalIgnoreCase)).Select(s=>new CommandDef((s.Get("name")??"").Trim('"'),(s.Get("command")??"").Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries),int.TryParse(s.Get("time"),out int t)?Math.Clamp(t,1,120):15)).Where(c=>c.Name.Length>0&&c.Steps.Length>0).ToList();
}
public sealed class CommandInput {
 readonly List<(int Tick,HashSet<string> Keys)> history=new(); int tick; HashSet<string> previous=new();
 public void Update(IEnumerable<string> keys){tick++;var current=new HashSet<string>(keys,StringComparer.Ordinal);if(!current.SetEquals(previous)){history.Add((tick,current));previous=current;}history.RemoveAll(e=>tick-e.Tick>120);}
 public bool Matches(CommandDef cmd){int step=cmd.Steps.Length-1; if(history.Count==0||history[^1].Tick!=tick)return false; for(int i=history.Count-1;i>=0&&step>=0;i--){var e=history[i];if(tick-e.Tick>=cmd.Time)break;var parts=cmd.Steps[step].Split('+',StringSplitOptions.TrimEntries);if(parts.All(p=>e.Keys.Contains(p)))step--;else if(i==history.Count-1)return false;}return step<0;}
}
public sealed class FighterRuntime {
 readonly Dictionary<int,StateDef> states; public int State {get;private set;} public int Time {get;private set;} public int Animation {get;private set;} public double X,Y,Vx,Vy; public double Gravity=.44; public int StateRevision {get;private set;} public int AnimationRevision {get;private set;} public HitSpec? ActiveHit {get;private set;} public int HitRevision {get;private set;} public bool Airborne; public HashSet<string> Commands {get;}=new(StringComparer.Ordinal); public HashSet<string> Unsupported {get;}=new();
 public FighterRuntime(Dictionary<int,StateDef> states,int initial=0){this.states=states;Enter(initial);}
 static double Num(string? s)=>double.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out var n)&&double.IsFinite(n)?n:throw new NotSupportedException(s??"missing value");
 void Enter(int n){if(!states.TryGetValue(n,out var s))throw new NotSupportedException("state "+n);State=n;StateRevision++;ActiveHit=null;Time=0;Airborne=s.Data.Get("type")?.Equals("A",StringComparison.OrdinalIgnoreCase)==true;if(s.Data.Get("anim") is string a){Animation=(int)Num(a);AnimationRevision++;}if(s.Data.Get("velset") is string v){var p=v.Split(',');if(p.Length==2){Vx=Num(p[0]);Vy=Num(p[1]);}}}
 bool Trigger(string s){s=s.Trim();if(s=="1")return true;if(s=="0")return false;var m=System.Text.RegularExpressions.Regex.Match(s,@"^(time|stateno|pos\s+y|vel\s+y)\s*(<=|>=|!=|=|<|>)\s*(-?\d+(?:\.\d+)?)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);if(m.Success){double a=m.Groups[1].Value.ToLowerInvariant() switch{"time"=>Time,"stateno"=>State,"pos y"=>Y,"vel y"=>Vy,_=>throw new NotSupportedException(s)};double b=Num(m.Groups[3].Value);return m.Groups[2].Value switch{"="=>a==b,"!="=>a!=b,"<"=>a<b,">"=>a>b,"<="=>a<=b,">="=>a>=b,_=>false};}var c=System.Text.RegularExpressions.Regex.Match(s,"^command\\s*=\\s*\"([^\"]+)\"$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);if(c.Success)return Commands.Contains(c.Groups[1].Value);throw new NotSupportedException(s);}
 bool Enabled(Section s){var rows=s.Lines.Select(l=>l.Split('=',2)).Where(p=>p.Length==2).Select(p=>(Key:p[0].Trim().ToLowerInvariant(),Value:p[1].Trim())).Where(p=>p.Key.StartsWith("trigger")).ToList();return rows.Where(p=>p.Key=="triggerall").All(p=>Trigger(p.Value))&&rows.Where(p=>p.Key!="triggerall").GroupBy(p=>p.Key).Any(g=>g.All(p=>Trigger(p.Value)));}
 public void Tick(){foreach(var c in states[State].Controllers){try{if(!Enabled(c.Data))continue;var d=c.Data;switch(c.Type.ToLowerInvariant()){case "null":break;case "changestate":Enter((int)Num(d.Get("value")));return;case "changeanim":Animation=(int)Num(d.Get("value"));AnimationRevision++;break;case "hitdef":ActiveHit=HitSpec.Parse(d);HitRevision++;break;case "velset":if(d.Get("x") is string x)Vx=Num(x);if(d.Get("y") is string y)Vy=Num(y);break;case "veladd":Vx+=Num(d.Get("x")??"0");Vy+=Num(d.Get("y")??"0");break;case "posadd":X+=Num(d.Get("x")??"0");Y+=Num(d.Get("y")??"0");break;case "gravity":Vy+=Gravity;break;default:Unsupported.Add(c.Type);break;}}catch(NotSupportedException e){Unsupported.Add(e.Message);}}X+=Vx;Y+=Vy;Time++;}
}
public record HitBox(double Left,double Top,double Right,double Bottom){public bool Overlaps(HitBox b)=>Left<b.Right&&Right>b.Left&&Top<b.Bottom&&Bottom>b.Top;public HitBox Translate(double x,double y)=>new(Left+x,Top+y,Right+x,Bottom+y);}
