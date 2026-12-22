using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (18 Dec 2026): "-hudShot <folder> -makeWayOnly" puts a rival's soldier on a shut gateway in your sight, opens the
// Court's request panel on "Make way", photographs it, sends the request and photographs the map afterwards.
public partial class RealmGame {
 System.Collections.IEnumerator MakeWayShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  // A game has one gateway since 22 Dec 2026, and it may be the Iris out at sea, with no land beside it: take the first seed whose
  // gateway has ground next to it.
  for(int seed=421;seed<440;seed++){seedText=seed.ToString();setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();
   if(world.AllGates().Any(g=>g.realm==0&&!world.GateOpen(g)&&world.SeaOf(g)==0&&!PixelArt.IsWater(g.terrain)&&world.tiles.Any(t=>t.realm==0&&world.Distance(t.x,t.y,g.x,g.y)==1&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink==0)))break;}
  hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.met[1]=true;
  var gate=world.AllGates().Where(g=>g.realm==0&&!world.GateOpen(g)).OrderBy(g=>PixelArt.IsWater(g.terrain)||world.SeaOf(g)>0?1:0).First();/* a game has one gateway since 22 Dec 2026; it may be the Iris */gate.owner=0;world.units.RemoveAll(u=>u.x==gate.x&&u.y==gate.y);var theirs=world.Add(1,2,gate.x,gate.y);
  var beside=world.tiles.First(t=>t.realm==0&&world.Distance(t.x,t.y,gate.x,gate.y)==1&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink==0);world.units.RemoveAll(u=>u.x==beside.x&&u.y==beside.y);world.Add(0,2,beside.x,beside.y);world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  isoWidth=128;FocusTile(gate.x,gate.y);yield return Frames(30);yield return Shot(folder,"makeway-0-before.bmp",20);
  detailsScreen="Diplomacy";diplomacyPartner=1;diplomacyChooser=false;ResetDiplomacyUI();requestsView=true;reqKind=RequestKinds.MakeWay;reqGate=0;yield return Frames(20);yield return Shot(folder,"makeway-1-panel.bmp",10);
  var draft=new DiplomaticRequest{from=0,to=1,kind=RequestKinds.MakeWay,gate=gate.y*world.Width+gate.x,duration=10};
  Probe("make way: the panel can ask it ("+world.RequestProblem(draft)+"), score "+world.RequestScore(draft,null),world.RequestProblem(draft)=="");
  var sent=world.ProposeRequest(draft);Probe("make way: agreed, and their unit has stepped aside ("+sent.answer+")",sent.status==RequestStatus.Active&&!world.StandsOn(1,gate));
  requestsView=false;detailsScreen="";yield return Frames(30);yield return Shot(folder,"makeway-2-after.bmp",20);
  Application.Quit();
 }
}
}
