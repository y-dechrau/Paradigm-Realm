using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (6 Dec 2026): "-hudShot <folder> -stageOneOnly" photographs stage one of the owner's refinement brief: the count
// on the End Turn button, the list it opens, the Settings lines, the route preview (reachable, and refused), and an explorer's
// card while it recovers. PROBE lines say whether the first press opens the list and the second ends the turn.
public partial class RealmGame {
 IEnumerator StageOneShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"stage-one-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  selected=-1;cityId=-1;var home=world.cities.First(c=>c.owner==0);isoWidth=96;FocusTile(home.x,home.y);
  for(int k=0;k<4;k++)if(RemindLabels[k]!=null)SetRemind(k,true);
  // 1. Things waiting: no research, a unit with no orders; and a city making nothing, which is not one of them.
  world.research=-1;world.nations[0].research=-1;home.autoManage=false;home.build=-1;home.queue.Clear();home.buildingProject=-1;home.buildingQueue.Clear();
  var warrior=world.Add(0,2,home.x,home.y);warrior.moves=world.MaxMoves(warrior);
  yield return Frames(20);var texts=OutstandingTexts();foreach(var t in texts)Debug.Log("STAGE1 waiting: "+t);
  Probe("the list names research and the unit, never the city that is making nothing",texts.Any(t=>t.StartsWith("Choose research"))&&!texts.Any(t=>t.StartsWith(home.name))&&texts.Any(t=>t.Contains("awaiting orders")));
  {int was=world.research;world.research=world.AvailableTech(0)[0];foreach(var u in world.units)if(u.owner==0)turnDismissed.Add("u"+u.id);var left=OutstandingTexts();Probe("with only an idle city left nothing holds up the turn: "+string.Join("; ",left.ToArray()),home.build<0&&home.buildingProject<0&&left.Count==0);world.research=was;turnDismissed.Clear();}
  yield return Shot(folder,"stage1-1-count.bmp",5);
  int turnBefore=world.turn;RequestEndTurn();
  Probe("the first press opens the list and does not end the turn",endTurnList&&!turnRunning&&world.turn==turnBefore);
  RequestEndTurn();Probe("a doubled press is ignored",endTurnList&&!turnRunning&&world.turn==turnBefore);
  yield return Frames(20);yield return Shot(folder,"stage1-2-list.bmp",5);
  // Leaving one line until next turn takes it off the list and the count.
  {int n=OutstandingTexts().Count;turnDismissed.Add("u"+warrior.id);Probe("a line put aside leaves the list",OutstandingTexts().Count==n-1);turnDismissed.Clear();}
  // A kind of reminder switched off in Settings is not listed.
  {SetRemind(0,false);Probe("a reminder switched off is not listed",!OutstandingTexts().Any(t=>t.StartsWith("Choose research")));SetRemind(0,true);}
  endTurnList=false;settingsScreen=true;pauseMenu=true;yield return Frames(20);yield return Shot(folder,"stage1-3-settings.bmp",5);settingsScreen=false;pauseMenu=false;
  // 2. The route preview: a journey of more than one turn, then a place the unit cannot go.
  selected=warrior.id;cityId=-1;
  Tile goal=null;RoutePlanResult plan=null;
  foreach(var t in world.tiles.Where(t=>t.realm==0&&world.nations[0].known[t.y*world.Width+t.x]).OrderBy(t=>Math.Abs(world.Distance(t.x,t.y,warrior.x,warrior.y)-6))){var p=world.RoutePlan(warrior,t.x,t.y);if(p.problem==""&&p.note==""&&!p.unknown&&p.Turns>=2&&p.legs.Count<=9){goal=t;plan=p;break;}}
  Probe("a known journey of two or more turns was found",goal!=null);
  if(goal!=null){
   previewPinned=true;moveMode=true;previewX=goal.x;previewY=goal.y;FocusTile((warrior.x+goal.x)/2,(warrior.y+goal.y)/2);
   foreach(var line in RoutePlateText(plan,world.MaxMoves(warrior)))Debug.Log("STAGE1 route: "+line);
   yield return Frames(20);yield return Shot(folder,"stage1-4-route.bmp",5);
   // The order is given and carried out: it arrives when the preview said.
   int forecast=plan.Turns,left=plan.Left;moveMode=false;previewX=-1;world.Order(warrior,goal.x,goal.y);world.ContinueOrder(warrior);int took=0;
   while(!(warrior.x==goal.x&&warrior.y==goal.y)&&took<20){took++;warrior.moves=world.MaxMoves(warrior);world.ContinueOrder(warrior);}
   Probe("the unit arrives when the preview said (forecast "+forecast+" turns, took "+took+"; goal "+goal.x+","+goal.y+" "+world.LandName(goal.terrain,goal.x,goal.y)+" owner "+goal.owner+", unit at "+warrior.x+","+warrior.y+" order "+warrior.hasOrder+" to "+warrior.destinationX+","+warrior.destinationY+" hp "+warrior.hp+" alive "+world.units.Contains(warrior)+"; others on the goal "+world.units.Count(o=>o.owner!=0&&o.x==goal.x&&o.y==goal.y)+")",took==forecast&&warrior.moves==left||world.units.Any(o=>o.owner!=0&&o.x==goal.x&&o.y==goal.y)&&world.Distance(warrior.x,warrior.y,goal.x,goal.y)==1);/* a goal found to be held by another people is stopped beside, as the rules say */}
  {var wall=world.tiles.Where(t=>t.realm==0&&world.nations[0].known[t.y*world.Width+t.x]&&world.RoutePlan(warrior,t.x,t.y).problem!="").OrderBy(t=>world.Distance(t.x,t.y,warrior.x,warrior.y)).FirstOrDefault();
   Probe("a place the unit cannot go was found",wall!=null);
   if(wall!=null){warrior.moves=world.MaxMoves(warrior);moveMode=true;previewX=wall.x;previewY=wall.y;FocusTile(wall.x,wall.y);Debug.Log("STAGE1 refused: "+world.RoutePlan(warrior,wall.x,wall.y).problem);yield return Frames(20);yield return Shot(folder,"stage1-5-refused.bmp",5);moveMode=false;previewX=-1;}}
  {var fog=world.tiles.Where(t=>t.realm==0&&!world.nations[0].known[t.y*world.Width+t.x]).OrderBy(t=>world.Distance(t.x,t.y,warrior.x,warrior.y)).Select(t=>new{t,p=world.RoutePlan(warrior,t.x,t.y)}).FirstOrDefault(a=>a.p.problem==""&&a.p.unknown);
   if(fog!=null){moveMode=true;previewX=fog.t.x;previewY=fog.t.y;FocusTile(fog.t.x,fog.t.y);foreach(var line in RoutePlateText(fog.p,world.MaxMoves(warrior)))Debug.Log("STAGE1 fog: "+line);yield return Frames(20);yield return Shot(folder,"stage1-6-unexplored.bmp",5);moveMode=false;previewX=-1;}}
  previewPinned=false;
  // 3. An explorer recovering: its card says so.
  warrior.exploring=true;warrior.recover=true;warrior.hp=6;FocusTile(warrior.x,warrior.y);
  Probe("a recovering explorer's card says so",world.ExploreActivity(warrior).StartsWith("Recovering (6/10)"));
  yield return Frames(20);yield return Shot(folder,"stage1-7-recovering.bmp",5);
  Application.Quit();
 }
}
}