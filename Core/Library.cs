using System.IO.Compression;
namespace MugenX;
public record GameInfo(string Root,string Name,int Characters,int Stages);
public static class Library {
 public static GameInfo Inspect(string root) {
  var select=Directory.EnumerateFiles(root,"*",SearchOption.AllDirectories).FirstOrDefault(p=>Path.GetFileName(p).Equals("select.def",StringComparison.OrdinalIgnoreCase)&&Path.GetFileName(Path.GetDirectoryName(p)).Equals("data",StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidDataException("data/select.def não encontrado");
  var gameRoot=Path.GetDirectoryName(Path.GetDirectoryName(select))!;
  var text=File.ReadAllText(select); return new(gameRoot,Path.GetFileName(gameRoot),Mugen.Characters(text).Count,Mugen.Stages(text).Count);
 }
 public static GameInfo Import(Stream input,string library) {
  Directory.CreateDirectory(library); var dest=Path.Combine(library,Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dest);
  try {
   using var zip=new ZipArchive(input,ZipArchiveMode.Read,true); long total=0; int count=0;
   foreach(var e in zip.Entries) {
    if(++count>50000)throw new InvalidDataException("Muitos arquivos");
    var name=e.FullName.Replace('\\','/'); if(name.StartsWith('/')||name.Contains(':')||name.Split('/').Contains(".."))throw new InvalidDataException("Caminho inválido");
    var target=Path.GetFullPath(Path.Combine(dest,name)); if(!target.StartsWith(dest+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new InvalidDataException("Caminho inválido");
    if(name.EndsWith('/')) {Directory.CreateDirectory(target);continue;}
    Directory.CreateDirectory(Path.GetDirectoryName(target)!); using var src=e.Open(); using var dst=new FileStream(target,FileMode.CreateNew); var buffer=new byte[65536]; int n; while((n=src.Read(buffer,0,buffer.Length))>0){total+=n;if(total>8L*1024*1024*1024)throw new InvalidDataException("Limite de 8 GiB excedido");dst.Write(buffer,0,n);}
   }
   return Inspect(dest);
  } catch {Directory.Delete(dest,true);throw;}
 }
 public static IEnumerable<GameInfo> List(string library) {if(!Directory.Exists(library))yield break; foreach(var dir in Directory.EnumerateDirectories(library)){GameInfo? info=null;try{info=Inspect(dir);}catch(InvalidDataException){}catch(IOException){} if(info!=null)yield return info;}}
}
