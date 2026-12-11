namespace MugenX;
public record Section(string Name, List<string> Lines) {
 public string? Get(string key) => Lines.Select(l=>l.Split('=',2)).FirstOrDefault(p=>p.Length==2 && p[0].Trim().Equals(key,StringComparison.OrdinalIgnoreCase))?[1].Trim();
}
public static class Mugen {
 public static List<Section> Parse(string text) {
  List<Section> result=new(); Section? current=null;
  foreach(var raw in text.Split('\n')) { var line=raw.Split(';')[0].Trim(); if(line.Length==0)continue; if(line.StartsWith('[')&&line.EndsWith(']')) {current=new(line[1..^1].Trim(),new());result.Add(current);} else current?.Lines.Add(line); } return result;
 }
 public static List<string> Characters(string text)=>Parse(text).Where(s=>s.Name.Equals("Characters",StringComparison.OrdinalIgnoreCase)).SelectMany(s=>s.Lines).Select(l=>l.Split(',')[0].Trim()).Where(l=>l.Length>0).ToList();
 public static List<string> Stages(string text)=>Parse(text).Where(s=>s.Name.Equals("ExtraStages",StringComparison.OrdinalIgnoreCase)).SelectMany(s=>s.Lines).ToList();
 public static List<int> Actions(string text)=>Parse(text).Select(s=>s.Name.Split(' ',StringSplitOptions.RemoveEmptyEntries)).Where(p=>p.Length==3&&p[0].Equals("Begin",StringComparison.OrdinalIgnoreCase)&&p[1].Equals("Action",StringComparison.OrdinalIgnoreCase)).Select(p=>int.TryParse(p[2],out var n)?(int?)n:null).OfType<int>().ToList();
}
