namespace MugenX;
// Experimental single-resource playback session, not a complete match loader.
public sealed class SpriteSource : IDisposable {
 readonly FileStream stream; readonly List<SpriteEntry>? v1; readonly Sff2Archive? v2;
 public SpriteSource(string path){stream=File.OpenRead(path);try{stream.Position=15;int version=stream.ReadByte();if(version==1)v1=SffReader.ReadV1(stream);else if(version==2)v2=new(stream);else throw new NotSupportedException("Versão SFF");}catch{stream.Dispose();throw;}}
 public (IndexedImage Image,int X,int Y) Load(int group,int image){if(v2!=null){int i=v2.Sprites.FindIndex(s=>s.Group==group&&s.Image==image);if(i<0)throw new InvalidDataException("Sprite ausente");var s=v2.Sprites[i];return(v2.DecodeRaw(i),s.X,s.Y);}var list=v1!;int j=list.FindIndex(s=>s.Group==group&&s.Image==image);if(j<0)throw new InvalidDataException("Sprite ausente");var original=list[j];while(list[j].Length==0)j=list[j].Link;var e=list[j];if(e.Length>32*1024*1024)throw new InvalidDataException("Sprite muito grande");stream.Position=e.Offset;var bytes=new byte[e.Length];stream.ReadExactly(bytes);return(PcxReader.Decode(bytes),original.X,original.Y);}
 public void Dispose()=>stream.Dispose();
}
public sealed class PlaybackSession : IDisposable {
 readonly Dictionary<int,AirAction> actions; readonly List<CommandDef> commands; readonly CommandInput input=new(); readonly FixedStepClock clock=new(); readonly SpriteSource sprites; AnimationPlayer? animation; int revision=-1;
 public FighterRuntime Runtime {get;} public AirFrame? Frame=>animation?.Current;
 public PlaybackSession(string sff,string air,string cns,string cmd){actions=AirReader.Read(air).GroupBy(a=>a.Number).ToDictionary(g=>g.Key,g=>g.First());commands=CmdReader.Read(cmd);Runtime=new(CnsReader.Read(cns));sprites=new(sff);Sync();}
 void Sync(){if(revision==Runtime.AnimationRevision)return;revision=Runtime.AnimationRevision;animation=actions.TryGetValue(Runtime.Animation,out var a)?new(a):null;}
 public int Advance(double seconds,IEnumerable<string> keys){var snapshot=keys.ToArray();return clock.Advance(seconds,()=>{input.Update(snapshot);Runtime.Commands.Clear();foreach(var c in commands)if(input.Matches(c))Runtime.Commands.Add(c.Name);Runtime.Tick();if(revision!=Runtime.AnimationRevision)Sync();else animation?.Tick();});}
 public (IndexedImage Image,int X,int Y)? LoadFrame()=>Frame is AirFrame f?sprites.Load(f.Group,f.Image):null;
 public void Dispose()=>sprites.Dispose();
}
