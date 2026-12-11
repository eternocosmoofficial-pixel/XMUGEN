using System.Text;
namespace MugenX;
public record SoundEntry(int Group,int Number,byte[] Wave);
public static class SndReader {
 public static List<SoundEntry> Read(Stream stream) {
  if(!stream.CanSeek) throw new InvalidDataException("SND requer acesso aleatório");
  using var r=new BinaryReader(stream,Encoding.ASCII,true); stream.Position=0;
  if(stream.Length<24 || Encoding.ASCII.GetString(r.ReadBytes(12))!="ElecbyteSnd\0") throw new InvalidDataException("SND inválido");
  r.ReadBytes(4); uint count=r.ReadUInt32(), offset=r.ReadUInt32();
  if(count>100000) throw new InvalidDataException("Muitos sons");
  List<SoundEntry> result=new(); HashSet<uint> visited=new(); long total=0;
  for(uint i=0;i<count;i++) {
   if(offset<24 || (long)offset+16>stream.Length || !visited.Add(offset)) throw new InvalidDataException("Índice SND inválido");
   stream.Position=offset; uint next=r.ReadUInt32(), length=r.ReadUInt32(); int group=r.ReadInt32(), number=r.ReadInt32();
   if(length<12 || length>32*1024*1024 || stream.Position+length>stream.Length || (total+=length)>128*1024*1024) throw new InvalidDataException("Tamanho SND inválido");
   var wave=r.ReadBytes((int)length);
   if(Encoding.ASCII.GetString(wave,0,4)!="RIFF" || Encoding.ASCII.GetString(wave,8,4)!="WAVE") throw new InvalidDataException("Som não é WAV");
   result.Add(new(group,number,wave)); offset=next;
  } return result;
 }
}
public record StageConfig(string Name,string? SpriteFile,string? MusicFile,IReadOnlyList<Section> Backgrounds,IReadOnlyList<Section> Sections);
public record ScreenpackConfig(string Name,string? SpriteFile,string? SoundFile,string? SelectFile,string? FightFile,IReadOnlyList<Section> Sections);
public static class MediaConfig {
 static Section? Find(List<Section> s,string name)=>s.FirstOrDefault(x=>x.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
 static string? Value(Section? s,string key)=>s?.Get(key)?.Trim('"');
 public static StageConfig Stage(string text){var s=Mugen.Parse(text);return new(Value(Find(s,"Info"),"name")??"",Value(Find(s,"BGDef"),"spr"),Value(Find(s,"Music"),"bgmusic"),s.Where(x=>x.Name.StartsWith("BG ",StringComparison.OrdinalIgnoreCase)).ToArray(),s);}
 public static ScreenpackConfig Screenpack(string text){var s=Mugen.Parse(text);var f=Find(s,"Files");return new(Value(Find(s,"Info"),"name")??"",Value(f,"spr"),Value(f,"snd"),Value(f,"select"),Value(f,"fight"),s);}
}
