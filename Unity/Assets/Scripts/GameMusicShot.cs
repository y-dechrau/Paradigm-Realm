using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -musicOnly" checks the playlists of GameMusic.cs without a sound (the listener is
// turned down to nothing): which mood each state of the game gives, that nothing repeats too soon, and that files really load and play.
// "-musicFile <path>" has it play that file too.
public partial class RealmGame {
 static bool musicTest;
 static void WriteTone(string path,int seconds,double hz){int n=seconds*8000;using(var w=new BinaryWriter(File.Create(path))){w.Write(0x46464952);w.Write(36+n*2);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(8000);w.Write(16000);w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(n*2);for(int i=0;i<n;i++)w.Write((short)(6000*System.Math.Sin(i*hz*6.2831853/8000)));}}
 System.Collections.IEnumerator GameMusicShots(string folder){
  Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  AudioListener.volume=0;for(int o=1;o<world.civCount;o++)world.war[o]=false;
  var got=new List<string>();foreach(var a in new[]{"dawn-","classic-","","industrial-","modern-"}){lookAgeTest=a;got.Add(MusicMoodNow());}lookAgeTest="classic-";
  Probe("music: each age has its playlist ("+string.Join(", ",got.ToArray())+")",string.Join(",",got.ToArray())=="dawn,realm,realm,industry,future");
  int foe=Enumerable.Range(1,world.civCount-1).First(o=>world.HomeRealm(o)==0);world.war[foe]=true;world.met[foe]=false;string unmet=MusicMoodNow();world.met[foe]=true;if(!world.cities.Any(c=>c.owner==foe)){var at=world.units.First(u=>u.owner==foe);world.cities.Add(new City{id=world.nextId++,owner=foe,x=at.x,y=at.y,name="Foe",pop=1});}string war=MusicMoodNow();world.war[foe]=false;
  Probe("music: a war is heard only with a people already met ("+unmet+", "+war+")",unmet=="realm"&&war=="war");
  viewRealm=3;string hell=MusicMoodNow();viewRealm=1;string other=MusicMoodNow();viewRealm=0;Probe("music: other worlds have their own ("+hell+", "+other+")",hell=="infernal"&&other=="wonder");
  var files=new List<string>{"c:/m/war-1.mp3","c:/m/realm-1.ogg","c:/m/realm-2.ogg","c:/m/realm-3.ogg","c:/m/dawn-1.wav"};gameMusicHeard.Clear();bool again=false;string last="";var seen=new List<string>();
  for(int k=0;k<30;k++){string p=PickMusic("realm",files,k*7919);again|=p==last;last=p;gameMusicHeard.Remove(p);gameMusicHeard.Add(p);seen.Add(p);}
  Probe("music: all of a playlist is heard before a piece returns, and none twice running",!again&&seen.Take(3).Distinct().Count()==3&&seen.All(f=>f.Contains("realm")));
  Probe("music: a playlist with nothing in it borrows the age's, and the theme when there is nothing at all",PickMusic("infernal",files,1).Contains("realm")&&PickMusic("war",new List<string>(),1)==MusicTheme);
  // The real thing: a folder with two tones and a broken file, played through the same steps as in a game.
  string dir=Path.Combine(folder,"Music");Directory.CreateDirectory(dir);WriteTone(Path.Combine(dir,"realm-1.wav"),3,220);WriteTone(Path.Combine(dir,"war-1.wav"),30,330);File.WriteAllText(Path.Combine(dir,"realm-2.ogg"),"not music");File.WriteAllText(Path.Combine(dir,"notes.txt"),"x");
  var args=System.Environment.GetCommandLineArgs();int given=System.Array.IndexOf(args,"-musicFile");if(given>0)File.Copy(args[given+1],Path.Combine(dir,"wonder-1"+Path.GetExtension(args[given+1])),true);
  gameMusicHeard.Clear();gameMusicFiles=MusicFilesIn(dir);int found=gameMusicFiles.Count;gameMusicWait=.2f;gameMusicPref=true;gameMusicVolume=.4f;musicTest=true;var heard=new List<string>();float until=Time.realtimeSinceStartup+24;bool warOn=false,crossed=false;
  while(Time.realtimeSinceStartup<until){string n=gameMusicNow==""?"":Path.GetFileName(gameMusicNow);if(n!=""&&gameMusic.isPlaying&&!heard.Contains(n))heard.Add(n);if(gameMusicNow==""&&gameMusicWait>3)gameMusicWait=1;if(heard.Contains("realm-1.wav")&&!warOn){warOn=true;world.war[foe]=true;}if(heard.Contains("war-1.wav")&&given>0&&viewRealm==0&&gameMusic.volume>.05f){viewRealm=1;crossed=true;}if(heard.Any(h=>h.StartsWith("wonder"))&&gameMusic.volume>.05f)break;if(given<0&&heard.Contains("war-1.wav"))break;yield return null;}
  Probe("music: files are found, a broken one is passed over, and war takes over from peace ("+found+" found; heard "+string.Join(", ",heard.ToArray())+")",heard.Contains("realm-1.wav")&&heard.Contains("war-1.wav")&&!heard.Contains("realm-2.ogg")&&!gameMusicFiles.Any(f=>f.EndsWith("realm-2.ogg")));
  if(given>0)Probe("music: the given "+Path.GetExtension(args[given+1])+" plays ("+(gameMusicOwn!=null?gameMusicOwn.length.ToString("0")+" s, "+gameMusicOwn.frequency+" Hz":"no clip")+")",crossed&&heard.Any(h=>h.StartsWith("wonder")));
  viewRealm=0;musicTest=false;EndPiece();lookAgeTest=null;settingsScreen=true;pauseMenu=true;yield return Frames(20);yield return Shot(folder,"music-settings.bmp",5);Application.Quit();
 }
}
}
