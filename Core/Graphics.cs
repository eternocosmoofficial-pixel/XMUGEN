using System.Buffers.Binary;
namespace MugenX;
public record AirFrame(int Group,int Image,int X,int Y,int Ticks,string Flip);
public record AirAction(int Number,IReadOnlyList<AirFrame> Frames,int LoopStart);
public static class AirReader {
 public static List<AirAction> Read(string text) {
 var result=new List<AirAction>();
 foreach(var s in Mugen.Parse(text)) {
 var p=s.Name.Split(' ',StringSplitOptions.RemoveEmptyEntries);
 if(p.Length!=3||!p[0].Equals("Begin",StringComparison.OrdinalIgnoreCase)||!p[1].Equals("Action",StringComparison.OrdinalIgnoreCase)||!int.TryParse(p[2],out int n))continue;
 var frames=new List<AirFrame>(); int loop=0;
 foreach(var line in s.Lines){if(line.Equals("LoopStart",StringComparison.OrdinalIgnoreCase)){loop=frames.Count;continue;} var f=line.Split(','); if(f.Length<5)continue; var v=new int[5]; bool ok=true; for(int i=0;i<5;i++)ok &= int.TryParse(f[i].Trim(),out v[i]); if(!ok||v[4]<-1)continue; frames.Add(new(v[0],v[1],v[2],v[3],v[4],f.Length>5?f[5].Trim().ToUpperInvariant():""));}
 if(frames.Count>0)result.Add(new(n,frames,Math.Min(loop,frames.Count-1)));
 }return result;
 }
}
public sealed class AnimationPlayer(AirAction action){public int Index{get;private set;} int elapsed; public AirFrame Current=>action.Frames[Index]; public void Tick(){if(Current.Ticks<0)return;if(++elapsed>=Math.Max(1,Current.Ticks)){elapsed=0;Index=Index+1<action.Frames.Count?Index+1:action.LoopStart;}}}
public record SpriteEntry(int Group,int Image,int X,int Y,long Offset,int Length,int Link);
public static class SffReader {
 // SFF v1 directory only. Payloads are PCX or linked sprites.
 public static List<SpriteEntry> ReadV1(Stream stream){using var r=new BinaryReader(stream,System.Text.Encoding.ASCII,true); if(!stream.CanSeek||stream.Length<512)throw new InvalidDataException("SFF truncado");stream.Position=0; if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(12))!="ElecbyteSpr\0")throw new InvalidDataException("Assinatura SFF inválida");var version=r.ReadBytes(4);if(version[3]!=1)throw new NotSupportedException("Somente diretório SFF v1 nesta versão");r.ReadUInt32();uint count=r.ReadUInt32(),offset=r.ReadUInt32(),header=r.ReadUInt32();if(count>100000||header<32)throw new InvalidDataException("Cabeçalho SFF inválido");var list=new List<SpriteEntry>();var seen=new HashSet<uint>();for(int i=0;i<count;i++){if(offset<512||offset+(long)header>stream.Length||!seen.Add(offset))throw new InvalidDataException("Offset SFF inválido");stream.Position=offset;uint next=r.ReadUInt32(),len=r.ReadUInt32();int x=r.ReadInt16(),y=r.ReadInt16(),g=r.ReadUInt16(),im=r.ReadUInt16(),link=r.ReadUInt16();long start=offset+(long)header;if(len>int.MaxValue||start+len>stream.Length||(len==0&&link>=i))throw new InvalidDataException("Sprite inválido");list.Add(new(g,im,x,y,start,(int)len,link));offset=next;}return list;}
}
public record IndexedImage(int Width,int Height,byte[] Pixels,byte[] Palette);
public static class PcxReader {
 public static IndexedImage Decode(byte[] data){if(data.Length<897||data[0]!=10||data[2]!=1||data[3]!=8||data[65]!=1||data[^769]!=12)throw new NotSupportedException("PCX indexado de 8 bits com paleta própria necessário");int U(int i)=>BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(i,2));int w=U(8)-U(4)+1,h=U(10)-U(6)+1,stride=U(66);if(w<=0||h<=0||stride<w||stride*(long)h>16000000)throw new InvalidDataException("Dimensões PCX inválidas");var pixels=new byte[w*h];int pos=128,end=data.Length-769;for(int y=0;y<h;y++){int x=0;while(x<stride){if(pos>=end)throw new InvalidDataException("PCX truncado");int b=data[pos++],run=1;if((b&192)==192){run=b&63;if(run==0||pos>=end)throw new InvalidDataException("RLE inválido");b=data[pos++];}if(x+run>stride)throw new InvalidDataException("RLE excede linha");for(int j=0;j<run;j++,x++)if(x<w)pixels[y*w+x]=(byte)b;}}return new(w,h,pixels,data[^768..]);}
}
