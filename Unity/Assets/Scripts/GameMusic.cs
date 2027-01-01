using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
namespace ParadigmRealm {
// Music while the game is played (owner, 1 Jan 2027: "create a meaningful in game playlists of background music in the same style as the
// main menu screen"). Each playlist has a meaning: what the player's world is at that moment decides what is heard.
//   dawn      the first age: fire and hand drums          realm     Classical and Medieval Ages in peace
//   industry  the Industrial Age                          future    the Modern Age and after
//   war       at war at home (two pieces of war, then one of the age, for a war can last centuries)
//   wonder    looking at another world                    infernal  looking at the Infernal Depths
// The pieces are ordinary sound files (.ogg, .mp3, .wav) in a folder named Music beside the game or in its data folder; a file belongs
// to the playlist its name begins with ("war-1.mp3", "dawn-First Fires.ogg"). New ones are found when a game is opened: no build is
// needed. A playlist without pieces of its own borrows the age's, then any home one, and last the owner's theme, so there is always
// something in the theme's own voice. Between pieces there is silence, as long as a quiet walk; nothing repeats until all have been heard.
public partial class RealmGame {
 internal static readonly string[] MusicMoods={"dawn","realm","industry","future","war","wonder","infernal"};
 const string MusicTheme="*theme";const float GameMusicFade=4f,GameMusicFirstWait=25f,GameMusicGapLeast=35f,GameMusicGapMost=80f;
 AudioSource gameMusic;AudioClip gameMusicOwn;/* a clip read from a file, to be let go after it */UnityWebRequest gameMusicLoad;string gameMusicNow="",gameMusicMood="",gameMusicNext="";float gameMusicWait=GameMusicFirstWait,gameMusicMoodSince,gameMusicBegan,gameMusicAsked;bool gameMusicLeaving,gameMusicPlayed;
 List<string> gameMusicFiles;readonly List<string> gameMusicHeard=new List<string>();int gameMusicWarRun;static bool? gameMusicPref;static float gameMusicVolume=-1;
 bool GameMusicOn{get{if(!gameMusicPref.HasValue){try{gameMusicPref=PlayerPrefs.GetInt("RealmGameMusic",1)!=0;}catch{gameMusicPref=true;}}return gameMusicPref.Value;}
  set{if(gameMusicPref==value)return;gameMusicPref=value;try{PlayerPrefs.SetInt("RealmGameMusic",value?1:0);PlayerPrefs.Save();}catch{}}}
 float GameMusicVolume{get{if(gameMusicVolume<0){try{gameMusicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("RealmGameMusicVolume",.4f));}catch{gameMusicVolume=.4f;}}return gameMusicVolume;}
  set{if(Mathf.Abs(gameMusicVolume-value)<.005f)return;gameMusicVolume=value;try{PlayerPrefs.SetFloat("RealmGameMusicVolume",value);}catch{}}}

 // What the moment means. Only what the player knows: a war is one the player is in.
 internal string MusicMoodNow()
 {
  if(viewRealm==3)return "infernal";if(viewRealm!=0)return "wonder";string age=MusicAgeMood();
  for(int o=1;o<world.civCount;o++)if(world.war[o]&&world.met[o]&&world.HomeRealm(o)==0&&world.cities.Any(c=>c.owner==o))return "war";return age;
 }
 string MusicAgeMood(){string a=LookAgeName(0);return a=="dawn-"?"dawn":a=="industrial-"?"industry":a=="modern-"?"future":"realm";}
 internal static string MusicMoodOf(string file){string n=Path.GetFileNameWithoutExtension(file).ToLowerInvariant();return MusicMoods.FirstOrDefault(m=>n.StartsWith(m))??"";}
 // A piece for this mood that has not been heard for longest; the playlist it borrows from when it has none of its own.
 internal string PickMusic(string mood,List<string> files,int dice)
 {
  string age=MusicAgeMood();
  foreach(var list in new[]{mood,age,"realm","dawn","industry","future"}){var fit=files.Where(f=>MusicMoodOf(f)==list).ToList();if(fit.Count==0)continue;
   var fresh=fit.Where(f=>!gameMusicHeard.Contains(f)).ToList();if(fresh.Count==0){string last=gameMusicHeard.LastOrDefault(f=>fit.Contains(f));gameMusicHeard.RemoveAll(f=>fit.Contains(f)&&f!=last);fresh=fit.Where(f=>f!=last||fit.Count==1).ToList();}
   return fresh[(dice&0x7fffffff)%fresh.Count];}
  return MusicTheme;
 }
 internal static List<string> MusicFilesIn(params string[] folders)
 {
  var found=new List<string>();foreach(var d in folders)try{if(Directory.Exists(d))found.AddRange(Directory.GetFiles(d).Where(f=>{string e=Path.GetExtension(f).ToLowerInvariant();return (e==".ogg"||e==".mp3"||e==".wav")&&MusicMoodOf(f)!="";}).OrderBy(f=>f,StringComparer.OrdinalIgnoreCase));}catch(Exception x){Debug.LogWarning("Music folder: "+x.Message);}
  return found;
 }
 void GameMusicStep()
 {
  if(musicSilent&&!musicTest)return;bool want=GameMusicOn&&!OnMenuScreens;float dt=Mathf.Min(.1f,Time.unscaledDeltaTime),full=GameMusicVolume;
  if(!want){DropMusicLoad();if(gameMusic!=null&&gameMusic.isPlaying){gameMusic.volume=Mathf.Max(0,gameMusic.volume-dt*Mathf.Max(.05f,full)/MenuMusicFade);if(gameMusic.volume<=0)EndPiece();}gameMusicWait=GameMusicFirstWait;gameMusicFiles=null;gameMusicMood="";return;}
  if(gameMusicFiles==null)gameMusicFiles=MusicFilesIn(Path.Combine(Application.dataPath,"Music"),Path.Combine(Path.GetDirectoryName(Application.dataPath)??"","Music"));
  // The mood is taken a few times a minute, and must hold for a while before it turns the music.
  float now=Time.unscaledTime;if(now-gameMusicMoodSince>3f){gameMusicMoodSince=now;string mood=MusicMoodNow();if(mood!=gameMusicMood&&mood==gameMusicNext){bool turn=gameMusicMood!=""&&(Strong(mood)||Strong(gameMusicMood))&&gameMusicFiles.Any(f=>MusicMoodOf(f)==mood);gameMusicMood=mood;if(turn){gameMusicWarRun=0;if(gameMusicNow!=""&&MusicMoodOf(gameMusicNow)!=mood)gameMusicLeaving=true;gameMusicWait=Mathf.Min(gameMusicWait,2f);}}gameMusicNext=mood;}
  if(gameMusic!=null&&gameMusicNow!="")
  {
   float step=dt*Mathf.Max(.05f,full)/GameMusicFade;
   if(gameMusicLeaving){gameMusic.volume=Mathf.Max(0,gameMusic.volume-step);if(gameMusic.volume<=0){EndPiece();gameMusicWait=1.5f;}return;}
   gameMusic.volume=gameMusic.volume<full?Mathf.Min(full,gameMusic.volume+step):Mathf.Max(full,gameMusic.volume-step*2);
   if(gameMusic.isPlaying)gameMusicPlayed=true;else if(!gameMusicPlayed&&now-gameMusicBegan>10f){EndPiece();gameMusicWait=10f;}else if(gameMusicPlayed&&Application.isFocused){EndPiece();gameMusicWait=UnityEngine.Random.Range(GameMusicGapLeast,GameMusicGapMost);}
   return;
  }
  if(gameMusicLoad!=null)
  {
   string file=gameMusicHeard.LastOrDefault()??"";if(!gameMusicLoad.isDone){if(now-gameMusicAsked>20f){gameMusicLoad.Abort();DropMusicLoad();gameMusicFiles.Remove(file);gameMusicWait=3f;}return;}AudioClip clip=null;
   try{if(gameMusicLoad.result==UnityWebRequest.Result.Success)clip=DownloadHandlerAudioClip.GetContent(gameMusicLoad);}catch(Exception){}
   DropMusicLoad();if(clip==null||clip.length<1){if(clip!=null)Destroy(clip);Debug.LogWarning("Music: "+Path.GetFileName(file)+" could not be read and is left out.");gameMusicFiles.Remove(file);gameMusicWait=3f;return;}
   gameMusicOwn=clip;StartPiece(clip,file);return;
  }
  gameMusicWait-=dt;if(gameMusicWait>0||gameMusicMood==""||full<=.005f)return;
  string want2=gameMusicMood;if(want2=="war"&&++gameMusicWarRun%3==0)want2=MusicAgeMood();
  string pick=PickMusic(want2,gameMusicFiles,UnityEngine.Random.Range(0,int.MaxValue));gameMusicHeard.Remove(pick);gameMusicHeard.Add(pick);
  if(pick==MusicTheme){var theme=Resources.Load<AudioClip>("Audio/paradigm-reborn");if(theme==null){gameMusicWait=600;return;}StartPiece(theme,pick);return;}
  string kind=Path.GetExtension(pick).ToLowerInvariant();
  try{gameMusicLoad=UnityWebRequestMultimedia.GetAudioClip(new Uri(pick).AbsoluteUri,kind==".ogg"?AudioType.OGGVORBIS:kind==".mp3"?AudioType.MPEG:AudioType.WAV);((DownloadHandlerAudioClip)gameMusicLoad.downloadHandler).streamAudio=true;gameMusicAsked=now;gameMusicLoad.SendWebRequest();}
  catch(Exception x){Debug.LogWarning("Music: "+x.Message);DropMusicLoad();gameMusicFiles.Remove(pick);gameMusicWait=3f;}
 }
 static bool Strong(string mood){return mood=="war"||mood=="infernal"||mood=="wonder";}
 void StartPiece(AudioClip clip,string name)
 {
  if(FindAnyObjectByType<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
  if(gameMusic==null){gameMusic=gameObject.AddComponent<AudioSource>();gameMusic.playOnAwake=false;gameMusic.spatialBlend=0;gameMusic.loop=false;}
  gameMusic.clip=clip;gameMusic.volume=0;gameMusicPlayed=false;gameMusicLeaving=false;gameMusicNow=name;gameMusicBegan=Time.unscaledTime;gameMusic.Play();
 }
 void EndPiece(){if(gameMusic!=null){gameMusic.Stop();gameMusic.clip=null;}if(gameMusicOwn!=null){Destroy(gameMusicOwn);gameMusicOwn=null;}gameMusicNow="";gameMusicLeaving=false;gameMusicPlayed=false;}
 void DropMusicLoad(){if(gameMusicLoad!=null){try{gameMusicLoad.Dispose();}catch(Exception){}gameMusicLoad=null;}}
 void DrawMusicSettings()
 {
  MenuMusicOn=GUILayout.Toggle(MenuMusicOn,"Music on the opening screens");GameMusicOn=GUILayout.Toggle(GameMusicOn,"Music while you play");
  if(GameMusicOn){GUILayout.Label("Volume while you play: "+Mathf.RoundToInt(GameMusicVolume*100)+"%",body);GameMusicVolume=GUILayout.HorizontalSlider(GameMusicVolume,0,1);}
 }
}
}
