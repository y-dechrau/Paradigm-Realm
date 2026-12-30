using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The player's side of highways (Highways.cs): plotting one, which is plotting a road with "Highway" chosen (H), and the question before a
// stretch is turned back into plain road.
public partial class RealmGame {
 bool roadHigh;/* what is being plotted is a highway */int highwayAsk=-1;/* the tile whose stretch the player is asked about */
 void HighwayKey(Unit u){
  if(u==null||u.type!=1){status="Select a worker to build a highway.";return;}
  string missing=world.HighwayTechMissing(u.owner);if(missing!=""){status="A highway: "+missing;return;}
  if(roadMode){roadHigh=!roadHigh;roadPlotKey=-1;status=roadHigh?"Plot the highway: click where it should go. H changes back to a plain road.":"Plot the road: click where it should go. H makes it a highway.";return;}
  roadMode=true;roadHigh=true;roadBends.Clear();roadPlotKey=-1;status="Plot the highway: click where it should go. It follows roads that are there already.";}
 string PlaceHighway(Unit u,int x,int y,List<Tile> course){
  if(course.Count==0&&u.x==x&&u.y==y)return HighwayHereNow(u);
  return world.PlanHighway(u,course);}
 string HighwayHereNow(Unit u){string why=world.WorkerTeam(u).Select(m=>world.JobReason(m,HighwayRules.Job)).FirstOrDefault(s=>s!="")??"";world.EndConnectOrder(u);return world.StartJob(u,HighwayRules.Job)?"Building a highway here.":why;}
 // What a plotted highway would do, worked out once for each course.
 string roadGainLine="";List<Tile> highwayPlot=new List<Tile>();/* what is plotted, with the Worker's own tile */
 void ReckonHighway(Unit u){
  roadGainLine="";highwayPlot=world.WithStart(u,roadPlotted);if(!roadHigh||roadPlotted.Count==0)return;
  if(world.HighwayForeign(u.owner,highwayPlot)!=null){roadGainLine="Not possible: it crosses another people's land";return;}
  var towns=new List<City>();int gain=world.HighwayGain(highwayPlot,u.owner,towns);
  roadGainLine=towns.Count==0?"Joins no town to the capital yet"+(gain>0?": +"+gain+" trade":""):(towns.Count==1?towns[0].name+" joined to the capital: +":towns.Count+" towns joined to the capital: +")+gain+" trade";}
 bool HighwayAsking(){return highwayAsk>=0;}
 void DrawHighwayPrompt(){
  var t=world!=null&&highwayAsk<world.tiles.Length?world.tiles[highwayAsk]:null;var stretch=world.HighwayStretch(0,t);if(stretch.Count==0){highwayAsk=-1;return;}
  GUI.enabled=true;int gold=world.HighwayGold(stretch);
  string line="Turn this stretch of highway back into a plain road? "+stretch.Count+(stretch.Count==1?" tile, ":" tiles, ")+gold+" gold a turn saved. The road stays and still joins your towns; the extra movement and the extra trade go. To have the highway again, workers must build it again.";
  float y;var box=GuidePanel(line,190,out y,90);
  if(GUI.Button(new Rect(box.x+14,y,252,32),"Turn it into a road",button)){highwayAsk=-1;int n=world.GiveUpHighway(0,stretch);miniBuilt=-99;status=n+(n==1?" tile of highway is":" tiles of highway are")+" plain road again: "+gold+" gold a turn saved.";GUIUtility.ExitGUI();}
  if(GUI.Button(new Rect(box.x+274,y,252,32),"Keep the highway",button)){highwayAsk=-1;GUIUtility.ExitGUI();}
 }
 // Lines under "All orders" of a Worker.
 void HighwayOrders(Unit u){
  bool was=GUI.enabled;string missing=world.HighwayTechMissing(0);GUI.enabled=was&&missing=="";
  if(Button("Highway to a destination [H, then click]")){roadMode=false;HighwayKey(u);}
  GUI.enabled=was;GUILayout.Label(missing!=""?missing:HighwayRules.TileGold+" gold a turn for every tile, "+HighwayRules.BridgeGold+" for a bridge. "+world.HighwayTold(),small);
  var t=world.At(u.x,u.y);if(world.HighwayHere(t)&&world.HighwayPayer(t)==0){var stretch=world.HighwayStretch(0,t);if(stretch.Count>0&&Button("Turn this highway back into a road ("+world.HighwayGold(stretch)+" gold a turn saved)")){highwayAsk=t.y*world.Width+t.x;ResetMapGesture();}}
 }
}
}
