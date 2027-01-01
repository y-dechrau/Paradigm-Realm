using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (owner, 30 Dec 2026: "minimap needs to render faster"): "-miniProbe <save> <folder>" times the mini-map in the real
// build at 60 frames a second: from a change (a unit has moved, another view, the window dragged) to the finished picture, and the
// longest single frame meanwhile. Written to <folder>/mini.txt.
public partial class RealmGame {
 IEnumerator MiniProbe(string save,string folder){
  var lines=new List<string>();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;UnityEngine.Debug.Log("MINI loaded");if(world==null){Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;Quiet();var home=world.CapitalCity(0);FocusTile(home.x,home.y);MiniLayer=0;yield return Frames(200);
  Func<bool> ready=()=>miniRepaints>=probeWant&&miniLayerBuilt==MiniLayer&&(miniZoom<1.5f||miniDetail!=null&&miniDetailFrom==miniRepaints&&miniDetailLayer==MiniLayer&&Covers(miniDetailAt,MiniWindow(MiniDrawn())));
  var clock=new Stopwatch();var frame=new Stopwatch();
  if(Environment.GetCommandLineArgs().Contains("-shipsExplore")){ShipsExplore(lines);File.WriteAllLines(Path.Combine(folder,"ships.txt"),lines.ToArray());Application.Quit();yield break;}
  bool narrowOnly=Environment.GetCommandLineArgs().Contains("-miniNarrow");if(!narrowOnly)foreach(int layer in new[]{0,3})foreach(float z in new[]{1f,5f}){MiniLayer=layer;miniZoom=z;var p=MiniPoint(new Rect(0,0,1,1),home.x,home.y);miniU=p.x;miniV=p.y;miniTouched=-9;yield return Frames(150);Quiet();string line="view "+layer+" zoom "+z+":";
   foreach(string what in new[]{"unit moved","view changed","dragged"}){if(what=="dragged"&&z<1.5f)continue;var took=new List<double>();double worst=0;
    for(int k=0;k<3;k++){yield return Frames(60);Quiet();probeWant=miniRepaints;if(what=="unit moved"){miniSig=-1;probeWant++;}else if(what=="view changed"){MiniLayer=layer==0?1:0;yield return Frames(90);MiniLayer=layer;probeWant=miniRepaints+1;}else{var d=MiniDrawn();MiniDrag(new Vector2((k&1)==0?-120:120,0));}
     clock.Restart();frame.Restart();double slow=0;while(clock.ElapsedMilliseconds<6000){yield return null;slow=Math.Max(slow,frame.Elapsed.TotalMilliseconds);frame.Restart();if(ready())break;}took.Add(clock.Elapsed.TotalMilliseconds);worst=Math.Max(worst,slow);}
    line+="  "+what+" "+took.Average().ToString("0")+" ms (longest frame "+worst.ToString("0")+")";}
   lines.Add(line);File.WriteAllLines(Path.Combine(folder,"mini.txt"),lines.ToArray());}
  // Land one tile wide, without and with the strip that joins it (1 Jan 2027).
  {var thin=world.tiles.Where(t=>t.realm==0&&t.seen&&!PixelArt.IsWater(t.terrain)&&world.TilesAround(t.x,t.y,1).Count(n=>n!=t&&n.seen&&!PixelArt.IsWater(n.terrain))==2&&world.TilesAround(t.x,t.y,1).All(n=>n.seen)).ToList();lines.Add("land one tile wide: "+thin.Count+" tiles");
   for(int k=0;k<Math.Min(3,thin.Count);k++){var t=thin[k*(thin.Count-1)/2];FocusTile(t.x,t.y);MiniLayer=Array.IndexOf(MiniLayerNames,"Terrain");miniZoom=4;var p=MiniPoint(new Rect(0,0,1,1),t.x,t.y);miniU=p.x;miniV=p.y;miniTouched=-9;foreach(bool joined in new[]{false,true}){MiniPainter.Joins=joined;miniSig=-1;yield return Frames(150);Quiet();yield return Shot(folder,"narrow-"+k+(joined?"-after":"-before")+".bmp",5);}}{var folk=Enumerable.Range(1,world.civCount-1).FirstOrDefault(o=>world.NationName(o)=="Vigil of Lanterns");lines.Add("gateways locked "+world.gatesLocked+"; Vigil of Lanterns "+folk+": shut away "+(folk>0&&world.ShutAway(folk))+", met "+(folk>0&&world.met[folk]));var clockMeet=Stopwatch.StartNew();world.Reveal();var home2=world.CapitalCity(0);world.MeetWhoIsSeen(home2.x,home2.y);lines.Add("sight and contacts "+clockMeet.ElapsedMilliseconds+" ms; met now "+(folk>0&&world.met[folk])+"; war: "+(folk>0?world.WarReason(0,folk):"")+"|");}
   if(narrowOnly){File.WriteAllLines(Path.Combine(folder,"mini.txt"),lines.ToArray());Application.Quit();yield break;}}
  // Where a round world meets itself: is the close-up sharp from side to side?
  MiniLayer=3;miniZoom=5;miniU=.001f;miniTouched=-9;yield return Frames(200);Quiet();yield return Shot(folder,"seam.bmp",10);
  clock.Restart();BuildMiniTexture();lines.Add("whole picture at once "+clock.ElapsedMilliseconds+" ms");clock.Restart();BuildAtlasTexture();lines.Add("atlas picture "+clock.ElapsedMilliseconds+" ms");
  File.WriteAllLines(Path.Combine(folder,"mini.txt"),lines.ToArray());Application.Quit();}
 // "-miniProbe <save> <folder> -shipsExplore": what Explore does for each ship of the player's in that game (1 Jan 2027).
 void ShipsExplore(List<string> lines){
  foreach(var u in world.units.Where(a=>a.owner==0&&World.IsNaval(a.type)).ToList()){int x=u.x,y=u.y,m=u.moves;string was=world.Activity(u);if(u.moves<=0)u.moves=world.MaxMoves(u);int notes=world.log==null?0:world.log.Count;world.AutoExplore(u);
   lines.Add(World.UnitNames[u.type]+" "+u.id+" at "+x+","+y+" moves "+m+" was "+was+" -> "+u.x+","+u.y+" moves "+u.moves+" exploring "+u.exploring+"; "+world.ExploreReasonForChecks(u,x,y)+"; log: "+(world.log==null?"":string.Join(" | ",world.log.Skip(Math.Max(0,world.log.Count-2)).ToArray())));}}
 int probeWant;
}
}
