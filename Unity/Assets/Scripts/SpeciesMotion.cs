using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The elf, orc and dwarf units move (owner request, 19 Dec 2026). Each of their pictures (Visuals/Species/<art>-<role>) has clips
// made in SpriteCook from that same picture: a walk for all seven roles, an attack and a guard for the warrior, archer and
// mounted soldier, a guard for the scout, an attack for the siege engine, and one work loop for the worker. A clip is ONE picture, a row of square frames
// facing right: Resources/Visuals/Species/Motion/<art>-<role>-<clip>.png, or, while the pictures are not yet inside a build,
// the same file beside the game in ParadigmRealm_Data/SpeciesMotion. The row is cut into frames and each frame is laid over
// the unit's own standing picture exactly as the kingdoms' clips are (MatchFrames), so size, footing and finish agree.
// Drawing only; a people or a role without a clip keeps its still picture, never the kingdoms' animation.
public partial class RealmGame {
 public const string SpeciesMotionFolder="SpeciesMotion";
 public static readonly string[] SpeciesMotionArts={"elf","orc","dwarf"};
 // Which clips each role has (the name SpeciesPeoples.ArtFile ends with).
 public static string[] SpeciesClipsOf(string role){
  switch(role){case "warrior":case "archer":case "cavalry":return new[]{"walk","attack","guard"};case "scout":return new[]{"walk","guard"};case "siege":return new[]{"walk","attack"};case "worker":return new[]{"walk","work"};default:return new[]{"walk"};}}
 readonly Dictionary<string,Texture2D[]> speciesClips=new Dictionary<string,Texture2D[]>();
 static Texture2D LooseSheet(string key){
  try{string file=System.IO.Path.Combine(System.IO.Path.Combine(Application.dataPath,SpeciesMotionFolder),key+".png");if(!System.IO.File.Exists(file))return null;
   var bytes=System.IO.File.ReadAllBytes(file);var t=new Texture2D(2,2,TextureFormat.RGBA32,false);bool ok=false;try{ok=t.LoadImage(bytes,false);}catch(Exception){}
   if(!ok){UnityEngine.Object.Destroy(t);return null;}return t;}
  catch(Exception){return null;}}
 // The frames of a unit's clip, or null when its people or role has none.
 Texture2D[] SpeciesClip(Unit u,string clip){
  if(u==null||world==null||u.owner<0||u.owner>=world.nations.Length||World.IsNaval(u.type))return null;
  string file=SpeciesPeoples.ArtFile(SpeciesPeoples.ArtOf(world.nations[u.owner].civ),u.type);return file==null?null:SpeciesClipOf(file,clip);}
 Texture2D[] SpeciesClipOf(string file,string clip){
  string key=file+"-"+clip;Texture2D[] set;
  if(speciesClips.TryGetValue(key,out set)){if(set==null)return null;bool whole=true;foreach(var t in set)if(t==null){whole=false;break;}if(whole)return set;}
  set=null;
  try{
   var sheet=Resources.Load<Texture2D>("Visuals/Species/Motion/"+key);bool loose=false;if(sheet==null){sheet=LooseSheet(key);loose=sheet!=null;}
   var still=Resources.Load<Texture2D>("Visuals/Species/"+file);
   if(sheet!=null){
    try{
     int H=sheet.height,W=sheet.width,n=H>0?W/H:0;
     if(still!=null&&n>=2&&n*H==W){
      var all=ReadArtPixels(sheet);var px=new List<uint[]>();var ws=new List<int>();var hs=new List<int>();
      for(int f=0;f<n;f++){var one=new uint[H*H];for(int y=0;y<H;y++)Array.Copy(all,y*W+f*H,one,y*H,H);px.Add(one);ws.Add(H);hs.Add(H);}
      var made=MatchFrames(still,px,ws,hs);bool ok=made.Length==n;foreach(var t in made)if(t==null)ok=false;if(ok)set=made;}
    }finally{if(loose)Destroy(sheet);else Resources.UnloadAsset(sheet);}
   }
  }catch(Exception){set=null;}
  speciesClips[key]=set;return set;
 }
 // Development picture (-hudShot -setupOnly): one people's standing pictures and every frame of every clip, a clip to a row.
 string motionSheet;
 public static readonly string[] SpeciesRoles={"settler","worker","warrior","scout","archer","cavalry","siege"};
 void DrawSpeciesMotionSheet(){
  Fill(FullCanvas,new Color(.16f,.2f,.16f));float y=6,cell=52;
  foreach(string role in SpeciesRoles)foreach(string clip in SpeciesClipsOf(role)){
   string file=motionSheet+"-"+role;GUI.Label(new Rect(8,y+16,150,22),role+" "+clip);
   var still=Resources.Load<Texture2D>("Visuals/Species/"+file);if(still!=null)GUI.DrawTexture(new Rect(160,y,cell,cell),still,ScaleMode.ScaleToFit,true);
   var set=SpeciesClipOf(file,clip);if(set!=null)for(int f=0;f<set.Length;f++)GUI.DrawTexture(new Rect(230+f*(cell+4),y,cell,cell),set[f],ScaleMode.ScaleToFit,true);
   y+=cell;}
 }
 // The walking frame while a unit of these peoples glides: stepped by distance like the kingdoms' (MotionUI.WalkFramesPerTile).
 Texture2D SpeciesWalkFrame(Unit u,float walk){var set=SpeciesClip(u,"walk");return set==null?null:set[(int)(Mathf.Max(0,walk)*WalkFramesPerTile)%set.Length];}
}
}
