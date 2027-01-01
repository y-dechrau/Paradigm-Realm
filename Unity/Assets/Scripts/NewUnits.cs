using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The Priest, Medic, Warrior and Worker drawn for a world a thousand years after the fall (owner, 1 Jan 2027: "Yes, download them /
// I download the 2.8 MB sheet and animate all four"): a staff with a jade stone, a leaf on the healer's bag, a flint axe and a
// shield set with old glass, tools of bone, flint and antler. Painted in SpriteCook; cut, mended and lined up by hand
// (Design/New-Units-2027-01-01). The Priest, Medic and Warrior are so in every age; the stone-age Worker in the Dawn Age only, after
// which the Worker with the steel spade takes over. Peoples with artwork of their own keep it.
//  Visuals/NewUnits/new-<who>.png             the standing figure on a square canvas
//  Visuals/NewUnits/new-<who>-<clip>.png      a row of square frames on the same canvas, or on one a quarter larger where a raised
//                                             tool needs the room: every frame is already laid over the standing figure.
// Until an editor build takes them in, they lie loose in ParadigmRealm_Data/Units.
public partial class RealmGame {
 static readonly Dictionary<string,string> NewStills=new Dictionary<string,string>{{"unit-02","new-warrior"},{"unit-10","new-medic"},{"unit-15","new-priest"}};
 static string NewUnitOf(int type){string who;return NewStills.TryGetValue("unit-"+type.ToString("00"),out who)?who:null;}
 static Texture2D NewUnitPicture(string name){var t=Resources.Load<Texture2D>("Visuals/NewUnits/"+name);return t!=null?t:LooseUnit(name);}
 const int ClipPixels=128,BigClipPixels=160;// a finished frame, and one with room for a raised tool: drawn a quarter larger (FigureGrows)
 readonly Dictionary<string,Texture2D[]> newClips=new Dictionary<string,Texture2D[]>();
 // The frames of a clip, finished as the standing picture is, or null where there is none. All are set down by the same amount as
 // the standing figure, so a spade pushed into the ground does not lift the digger.
 Texture2D[] NewClip(string who,string clip){
  if(who==null)return null;string key=who+"-"+clip;Texture2D[] set;if(newClips.TryGetValue(key,out set)){if(set==null)return null;bool whole=true;foreach(var t in set)if(t==null){whole=false;break;}if(whole)return set;}
  set=null;
  try{
   var sheet=NewUnitPicture(key);var still=Art(StillName(who));
   if(sheet!=null&&still!=null){
    int H=sheet.height,W=sheet.width,n=W/H,S=still.width,Out=H>S?BigClipPixels:ClipPixels;
    if(n>=2&&n*H==W){
     // Where the standing figure comes to stand when it is finished on this canvas.
     var stand=new[]{int.MinValue};var from=ReadArtPixels(still);var page=new uint[H*H];int gap=(H-S)/2,drop=(int)Math.Round((H-S)*.945);
     for(int y=0;y<S;y++)for(int x=0;x<S;x++){int u=x+gap,v=y+drop;if(u>=0&&v>=0&&u<H&&v<H)page[v*H+u]=from[y*S+x];}PixelArt.UnitSprite(page,H,H,Out,stand);
     var all=ReadArtPixels(sheet);set=new Texture2D[n];
     for(int f=0;f<n;f++){var one=new uint[H*H];for(int y=0;y<H;y++)Array.Copy(all,y*W+f*H,one,y*H,H);set[f]=SoftTexture(PixelArt.UnitSprite(one,H,H,Out,stand));themeTextures.Add(set[f]);}}}
  }catch(Exception x){Debug.LogException(x);set=null;}
  newClips[key]=set;return set;}
 static string StillName(string who){foreach(var e in NewStills)if(e.Value==who)return e.Key;return who;}
 static float FigureGrows(Texture2D art){return art!=null&&art.width==BigClipPixels?BigClipPixels/(float)ClipPixels:1;}
 // ---------- the Worker of the Dawn Age ----------
 const string DawnWorker="new-worker";Texture2D dawnWorker;bool dawnWorkerTried;
 bool DawnWorks(int owner){return world!=null&&owner>=0&&owner<world.civCount&&owner<world.nations.Length&&SpeciesPeoples.ArtFile(SpeciesPeoples.ArtOf(world.nations[owner].civ),1)==null&&LookAgeName(owner)=="dawn-"&&DawnWorkerStill()!=null;}
 bool DawnWorks(Unit u){return u!=null&&u.type==1&&DawnWorks(u.owner);}
 Texture2D DawnWorkerStill(){
  if(dawnWorker==null&&!dawnWorkerTried){dawnWorkerTried=true;var art=Art(DawnWorker);if(art!=null)try{dawnWorker=SoftTexture(PixelArt.UnitSprite(ReadArtPixels(art),art.width,art.height,128));}catch(Exception x){Debug.LogException(x);}}
  return dawnWorker;}
 // A unit type's picture on the player's own lists: what a town builds, the army's page.
 Texture2D UnitCardArt(int type){return type==1&&DawnWorks(0)?Art(DawnWorker)??people[1]:people[type];}
 // The walking frame of one of these units, or null. Eight frames are two steps, as six were, so the feet keep the same pace.
 Texture2D NewWalkFrame(Unit u,float walk){var set=NewClip(DawnWorks(u)?DawnWorker:NewUnitOf(u.type),"walk");return set==null?null:set[(int)(Mathf.Max(0,walk)*WalkFramesPerTile*set.Length/WalkFrameCount)%set.Length];}
}
}
