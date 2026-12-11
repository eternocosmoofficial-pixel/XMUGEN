using MugenX;
var input="[Characters]\nkfm, stages/kfm.def ; comment\n[ExtraStages]\nstages/kfm.def\n[Begin Action 0]\n0,0,0,0,5";
if(Mugen.Characters(input).Single()!="kfm"||Mugen.Stages(input).Count!=1||Mugen.Actions(input).Single()!=0)throw new Exception("Falha");Console.WriteLine("OK");
var root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
try {using var ms=new MemoryStream();using(var z=new System.IO.Compression.ZipArchive(ms,System.IO.Compression.ZipArchiveMode.Create,true)){using var w=new StreamWriter(z.CreateEntry("demo/data/select.def").Open());w.Write("[Characters]\nrandomselect");}ms.Position=0;var g=Library.Import(ms,root);if(g.Name!="demo"||Library.List(root).Count()!=1)throw new Exception("Importação falhou");using var bad=new MemoryStream();using(var z=new System.IO.Compression.ZipArchive(bad,System.IO.Compression.ZipArchiveMode.Create,true)){z.CreateEntry("../escape");}bad.Position=0;try{Library.Import(bad,root);throw new Exception("ZIP inseguro aceito");}catch(InvalidDataException){} }finally{if(Directory.Exists(root))Directory.Delete(root,true);}
var a=AirReader.Read("[Begin Action 10]\n0,0,0,0,2\nLoopStart\n0,1,0,0,1,H").Single();var player=new AnimationPlayer(a);player.Tick();if(player.Index!=0)throw new Exception("AIR timing");player.Tick();player.Tick();if(player.Index!=1)throw new Exception("AIR loop");
var pcx=new byte[899];pcx[0]=10;pcx[2]=1;pcx[3]=8;pcx[65]=1;pcx[66]=2;pcx[128]=7;pcx[129]=0;pcx[130]=12;if(PcxReader.Decode(pcx).Pixels.Single()!=7)throw new Exception("PCX");
using(var sff=new MemoryStream(new byte[545])){using(var w=new BinaryWriter(sff,System.Text.Encoding.ASCII,true)){w.Write(System.Text.Encoding.ASCII.GetBytes("ElecbyteSpr\0"));w.Write(new byte[]{0,0,0,1});w.Write(1u);w.Write(1u);w.Write(512u);w.Write(32u);sff.Position=512;w.Write(0u);w.Write(1u);}if(SffReader.ReadV1(sff).Single().Offset!=544)throw new Exception("SFF");}
var states=CnsReader.Read("[Statedef 0]\nanim=0\n[State 0, move]\ntype=VelSet\ntrigger1=time=0\nx=2\n[State 0, next]\ntype=ChangeState\ntrigger1=time=2\nvalue=1\n[Statedef 1]\nanim=10");var runtime=new FighterRuntime(states);runtime.Tick();runtime.Tick();runtime.Tick();if(runtime.State!=1||runtime.X!=4||runtime.Animation!=10)throw new Exception("CNS runtime");
var cmd=CmdReader.Read("[Command]\nname=\"test\"\ncommand=D,F,a\ntime=15").Single();var ci=new CommandInput();ci.Update(new[]{"D"});ci.Update(new[]{"F"});ci.Update(new[]{"a"});if(!ci.Matches(cmd))throw new Exception("CMD");if(!new HitBox(0,0,10,10).Overlaps(new HitBox(5,5,15,15)))throw new Exception("Collision");
var attackStates=CnsReader.Read("[Statedef 0]\n[State 0, attack]\ntype=HitDef\ntrigger1=time=0\ndamage=100,10\ngetpower=50");
var idleStates=CnsReader.Read("[Statedef 0]");
var f1=new Combatant(new FighterRuntime(attackStates)){AttackBoxes=new[]{new HitBox(0,0,10,10)}};
var f2=new Combatant(new FighterRuntime(idleStates)){HurtBoxes=new[]{new HitBox(0,0,10,10)}};
var match=new Match(f1,f2);match.Tick();match.Tick();if(f2.Life!=900||f1.Power!=50)throw new Exception("HitDef damage or duplicate hit");
var clock=new FixedStepClock();int ticks=0;clock.Advance(1.0/30,()=>ticks++);if(ticks!=2)throw new Exception("Fixed step");
var stage=MediaConfig.Stage("[Info]\nname=Demo\n[BGDef]\nspr=stage.sff\n[Music]\nbgmusic=sound/test.ogg\n[BG 0]\ntype=normal");if(stage.SpriteFile!="stage.sff"||stage.Backgrounds.Count!=1)throw new Exception("Stage");
var screen=MediaConfig.Screenpack("[Files]\nspr=system.sff\nsnd=system.snd\nselect=select.def");if(screen.SoundFile!="system.snd")throw new Exception("Screenpack");
using(var snd=new MemoryStream()){using(var w=new BinaryWriter(snd,System.Text.Encoding.ASCII,true)){w.Write(System.Text.Encoding.ASCII.GetBytes("ElecbyteSnd\0"));w.Write(0u);w.Write(1u);w.Write(24u);w.Write(0u);w.Write(12u);w.Write(2);w.Write(3);w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF\0\0\0\0WAVE"));}var sound=SndReader.Read(snd).Single();if(sound.Group!=2||sound.Number!=3)throw new Exception("SND");}

if(!Sff2Archive.DecodeRle8(new byte[]{4,0,0,0,0x43,7,8},4).SequenceEqual(new byte[]{7,7,7,8}))throw new Exception("RLE8");
try{Sff2Archive.DecodeRle8(new byte[]{2,0,0,0,0x43,7},2);throw new Exception("RLE8 overflow accepted");}catch(InvalidDataException){}
