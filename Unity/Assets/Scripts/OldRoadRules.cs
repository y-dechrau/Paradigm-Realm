using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The rules of the ancient highways (owner order, 29 Dec 2026: "if a civ wants to build on an ancient road, they should be made aware
// that it gives a +3 to movement. roads build toward it merge onto it. warkers cannot build roads on top of an ancient road").
//  - It is a road for everyone, without the Wheel and without upkeep: a step from paved tile to paved tile costs 1, and it carries
//    trade, caravans, ports and town links as a road does (Paved is what every such rule asks).
//  - A land unit that begins its turn on one has 3 more movement that turn (Unit.extraMove, as the kingdoms' own units use).
//  - No road is laid on top of one. A road on the next tile joins it by itself, in the rules and in the picture (OldRoadJoins).
//  - A farm's fields lie over it and put it out of use until they are gone; a mine, a fort, a camp or a town stands beside it. The
//    player is told all this and asked before anything is built there; Workers left to themselves keep their fields off it.
//  - Roads laid on one before this order are lifted when the game is loaded: the highway does their work, and costs nothing.
public partial class World {
 public const int OldRoadBonus=3;
 [NonSerialized] bool roadPlanning;/* Route is laying out a road, which cannot cross a ruin of the old world */
 // Whether a highway of the old world lies open here, fit to walk on.
 public bool OldRoadHere(Tile t){return t!=null&&t.oldWay!=0&&!t.farm&&OldRoads.Ground(t.terrain)&&!FantasyLand;}
 public bool Paved(Tile t){return t!=null&&(t.road||OldRoadHere(t));}
 public int OldRoadMoves(Unit u){return !IsNaval(u.type)&&OldRoadHere(At(u.x,u.y))?OldRoadBonus:0;}
 // "The Giants' Road" while nobody knows who built it, "The old world's highway" afterwards.
 string OldRoadCalled(int owner){return HasTech(owner,OldRoads.Tech)?"The old world's highway":OldRoads.Folk;}
 public string OldRoadTold(int owner){return OldRoadCalled(owner)+" runs here. A unit that begins its turn on it has +"+OldRoadBonus+" movement.";}
 public string OldRoadTaken(int owner){return OldRoadCalled(owner)+" already runs here: +"+OldRoadBonus+" movement. Roads built up to it join it.";}
 internal void LiftDoubledRoads(){if(tiles==null)return;var towns=CityCentres();for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t.oldWay==0||!t.road||towns.Contains(i)||!OldRoadHere(t))continue;t.road=t.rememberedRoad=t.rememberedHighway=false;t.highway=0;networks=null;ResetRoadCount();}
  // Work begun before the order on what may no longer be built.
  if(units!=null)foreach(var u in units)if(u.job>0){var t=At(u.x,u.y);if(t!=null&&(t.oldSite>0||(u.job==1||u.job==HighwayRules.Job)&&OldRoadHere(t)))u.job=u.jobTurns=u.nextJob=0;}}
}
public partial class RealmGame {
 int oldRoadUnit=-1,oldRoadJob;
 // Before a Worker builds on a highway: true when the player is to be asked first.
 bool OldRoadAsks(Unit u,int job){
  if(u==null||job==1||job==5||!world.OldRoadHere(world.At(u.x,u.y)))return false;if(!world.ClearsFirst(u,job)&&world.WorkerTeam(u).Any(a=>world.JobReason(a,job)!=""))return false;/* refused anyway: the reason is shown */
  oldRoadUnit=u.id;oldRoadJob=job;ResetMapGesture();return true;}
 void DrawOldRoadPrompt(){
  var u=world.units.Find(a=>a.id==oldRoadUnit);if(u==null||!world.OldRoadHere(world.At(u.x,u.y))){oldRoadUnit=-1;return;}
  GUI.enabled=true;string what=oldRoadJob==World.CampJob?"camp":World.JobNames[oldRoadJob].ToLower();
  string line=world.OldRoadTold(0)+(oldRoadJob==2?" A farm's fields would cover it, and it would be of no use for as long as they stand.":" A "+what+" would stand beside it, and the road stays.");
  float y;var box=GuidePanel(line,170,out y,70);
  if(GUI.Button(new Rect(box.x+14,y,252,32),"Build the "+what,button)){oldRoadUnit=-1;string reason=world.WorkerTeam(u).Select(a=>world.JobReason(a,oldRoadJob)).FirstOrDefault(r=>r!="")??"";world.EndConnectOrder(u);if(!world.StartJob(u,oldRoadJob))status=reason;GUIUtility.ExitGUI();}
  if(GUI.Button(new Rect(box.x+274,y,252,32),"Leave the road",button)){oldRoadUnit=-1;status="Nothing is built here.";GUIUtility.ExitGUI();}
 }
 // The sides from which a road runs into this highway tile; along its own line it joins the next piece without one.
 int OldRoadJoins(Tile t){
  int arms=0;for(int k=0;k<6;k++){var n=world.KnownTile(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]));if(n!=null&&n.seen&&n.road&&!world.OldRoadHere(n))arms|=1<<k;}return arms;}
}
}
