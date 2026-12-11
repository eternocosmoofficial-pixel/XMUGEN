using Android.Media;
using MugenX;
namespace MugenX.AndroidApp;
// Experimental playback adapter. Call from the activity thread and dispose on exit.
public sealed class AudioPlayer : IDisposable {
 MediaPlayer? music; readonly List<(MediaPlayer Player,string Path)> effects=new();
 public void PlayMusic(string path){StopMusic();var p=new MediaPlayer();try{p.SetDataSource(path);p.Looping=true;p.Prepare();p.Start();music=p;}catch{p.Release();p.Dispose();throw;}}
 public void StopMusic(){music?.Release();music?.Dispose();music=null;}
 public void PlayEffect(SoundEntry entry,string cacheDirectory){
  if(effects.Count>=16)return;
  Directory.CreateDirectory(cacheDirectory);var path=Path.Combine(cacheDirectory,Guid.NewGuid()+".wav");File.WriteAllBytes(path,entry.Wave);var p=new MediaPlayer();
  try{p.SetDataSource(path);p.Prepare();effects.Add((p,path));p.Completion+=(s,e)=>Remove(p,path);p.Start();}catch{Remove(p,path);throw;}
 }
 void Remove(MediaPlayer p,string path){effects.RemoveAll(x=>ReferenceEquals(x.Player,p));p.Release();p.Dispose();File.Delete(path);}
 public void Dispose(){StopMusic();foreach(var x in effects.ToArray())Remove(x.Player,x.Path);}
}
