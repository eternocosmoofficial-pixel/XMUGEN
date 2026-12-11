namespace MugenX;
// Experimental subset; not a complete MUGEN HitDef implementation.
public record HitSpec(int Damage,int GuardDamage,int PowerGain,int HitPause) {
 public static HitSpec Parse(Section s) {
  int[] Read(string key,string fallback) {var parts=(s.Get(key)??fallback).Split(',');return parts.Select(p=>int.TryParse(p.Trim(),out int n)&&n>=0&&n<=100000? n:throw new NotSupportedException(key)).ToArray();}
  var d=Read("damage","0,0");var p=Read("getpower","0");var pause=Read("pausetime","0,0");return new(d[0],d.Length>1?d[1]:0,p[0],Math.Min(600,pause.Max()));
 }
}
public sealed class Combatant(FighterRuntime runtime,int maxLife=1000) {
 public FighterRuntime Runtime {get;}=runtime;
 public int MaxLife {get;}=Math.Max(1,maxLife);
 public int Life {get;internal set;}=Math.Max(1,maxLife);
 public int Power {get;internal set;}
 public int Pause {get;internal set;}
 public bool Guarding {get;set;}
 public int Facing {get;set;}=1;
 public IReadOnlyList<HitBox> AttackBoxes {get;set;}=Array.Empty<HitBox>();
 public IReadOnlyList<HitBox> HurtBoxes {get;set;}=Array.Empty<HitBox>();
 internal int ConsumedHit=-1;
 internal HitBox World(HitBox b)=> (Facing<0?new HitBox(-b.Right,b.Top,-b.Left,b.Bottom):b).Translate(Runtime.X,Runtime.Y);
}
public enum RoundResult { Running, Player1, Player2, Draw }
public sealed class Match(Combatant first,Combatant second,int seconds=99) {
 public int RemainingTicks {get;private set;}=Math.Clamp(seconds,1,999)*60;
 public RoundResult Result {get;private set;}
 public void Tick() {
  if(Result!=RoundResult.Running)return;
  bool a=Advance(first),b=Advance(second);
  // Snapshot both attacks before applying damage to permit simultaneous hits.
  var h1=a?Contact(first,second):null;var h2=b?Contact(second,first):null;
  if(h1!=null)Apply(first,second,h1);if(h2!=null)Apply(second,first,h2);
  RemainingTicks--;
  if(first.Life==0||second.Life==0||RemainingTicks==0){long x=(long)first.Life*second.MaxLife,y=(long)second.Life*first.MaxLife;Result=x==y?RoundResult.Draw:x>y?RoundResult.Player1:RoundResult.Player2;}
 }
 static bool Advance(Combatant c){if(c.Pause>0){c.Pause--;return false;}c.Runtime.Tick();return true;}
 static HitSpec? Contact(Combatant a,Combatant b){var r=a.Runtime;if(r.ActiveHit is null||a.ConsumedHit==r.HitRevision)return null;return a.AttackBoxes.Any(x=>b.HurtBoxes.Any(y=>a.World(x).Overlaps(b.World(y))))?r.ActiveHit:null;}
 static void Apply(Combatant a,Combatant b,HitSpec h){a.ConsumedHit=a.Runtime.HitRevision;b.Life=Math.Max(0,b.Life-(b.Guarding?h.GuardDamage:h.Damage));a.Power=(int)Math.Min(3000L,(long)a.Power+h.PowerGain);a.Pause=Math.Max(a.Pause,h.HitPause);b.Pause=Math.Max(b.Pause,h.HitPause);}
}
// Host supplies elapsed seconds from a monotonic clock. Bound catch-up after suspension.
public sealed class FixedStepClock {
 double accumulator; public const double Step=1.0/60;
 public int Advance(double seconds,Action tick){if(!double.IsFinite(seconds)||seconds<0)throw new ArgumentOutOfRangeException(nameof(seconds));accumulator+=Math.Min(seconds,.25);int count=0;while(accumulator+1e-12>=Step&&count<15){accumulator=Math.Max(0,accumulator-Step);tick();count++;}return count;}
}
