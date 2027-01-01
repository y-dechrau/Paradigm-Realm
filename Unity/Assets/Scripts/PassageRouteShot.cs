using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -wayOnly": a rival asks to cross, its way is dragged across our land with the real mouse
// and agreed; then we ask to cross theirs, and the way they would lead us is shown (PassageRoute.cs).
public partial class RealmGame {
 System.Collections.IEnumerator WayShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;openingStory=false;yield return Frames(20);
  System.Action quiet=()=>{for(int k=0;k<world.met.Length;k++)world.met[k]=true;while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();world.buildPrompts.Clear();world.researchPrompts.Clear();if(world.buildNotices!=null)world.buildNotices.Clear();};quiet();
  var town=world.Found(world.units.First(u=>u.owner==0&&u.type==0));int cx=town.x,cy=town.y;
  foreach(var n in world.TilesAround(cx,cy,14)){n.terrain=n.rememberedTerrain=0;n.woods=0;n.resource=n.rememberedResource=0;n.village=false;n.farm=n.mine=n.road=false;n.oldSite=n.oldWay=0;n.seen=true;n.gateLink=0;}
  world.units.RemoveAll(u=>world.Distance(u.x,u.y,cx,cy)<=14);world.cities.RemoveAll(c=>c!=town&&world.Distance(c.x,c.y,cx,cy)<=14);if(world.animals!=null)world.animals.Clear();world.seeAll=true;
  var spot=world.At(cx+8,cy);var theirs=world.Found(world.Add(1,0,spot.x,spot.y));if(theirs==null)theirs=world.cities.First(c=>c.owner==1);town.pop=theirs.pop=6;world.Relation(0,1).contact=true;world.gold=world.nations[0].gold=900;world.nations[1].gold=900;world.RebuildTerritory();world.Reveal();ClearIso();quiet();world.rivalCalls.Clear();
  // They ask; the call's Answer leads to the page where the way is marked.
  var ask=new DiplomaticOffer{id=99101,from=1,to=0,kind=TreatyKind.Trade,duration=15,askPassage=true,giveGold=40,created=world.turn,expires=world.turn+3,why="The road we need runs through your land."};world.offers.Add(ask);world.AddCallForChecks(1,ask.id,World.CallText(ask));
  yield return Frames(15);{var call=CallRect;float bw2=(call.width-78)/2;var at=wideMatrix.MultiplyPoint3x4(new Vector3(call.x+64+bw2/2,call.y+66+callMore+12,0));yield return ClickAt(at.x,at.y);yield return Frames(15);}
  Probe("the way: Answer opens the proposal",detailsScreen=="Diplomacy"&&diplomacyDiscuss);yield return Shot(folder,"way-asked.bmp",15);
  isoWidth=96;StartWay(WayAnswer,0,1,null,ask.id);FocusTile(cx,cy);yield return Frames(15);
  System.Func<int,Vector2> on=c=>{float sx,sy;IsoScreen(world.tiles[c].x,world.tiles[c].y,out sx,out sy);return wideMatrix.MultiplyPoint3x4(new Vector3(MapX+sx,MapY+sy,0));};
  List<int> way;string why;world.Relation(0,1).contact=true;bool ok=world.TheirWay(0,1,-1,out way,out why);if(way.Count==0){var w2=world.TilesAround(cx,cy,2).Where(t=>t.owner==0&&t.y==cy-1).OrderBy(t=>t.x).Select(t=>t.y*world.Width+t.x).ToList();way=w2;}
  Debug.Log("PROBE the way to drag: "+ok+" "+why+" "+way.Count);yield return DragThrough(way.Select(on).ToList());yield return Frames(8);
  Probe("the way: a drag marks it ("+wayTiles.Count+" of "+way.Count+" tiles; "+WayTrouble(0,1,wayTiles)+")",wayTiles.Count>=way.Count);yield return Shot(folder,"way-marking.bmp",10);
  {var bar=ComposeBarRect;var done=wideMatrix.MultiplyPoint3x4(new Vector3(bar.xMax-60,bar.y+27,0));yield return ClickAt(done.x,done.y);yield return Frames(8);}
  Probe("the way: Done returns to the proposal with it",detailsScreen=="Diplomacy"&&diplomacyDiscuss&&wayAnswers.ContainsKey(ask.id)&&wayAnswers[ask.id].Count>=way.Count);yield return Shot(folder,"way-marked.bmp",15);
  var wayAnswer=wayAnswers[ask.id];string said=world.GrantPassage(ask.id,wayAnswer);var deal=world.PassageAgreement(1,0);var off=world.tiles.First(t=>t.owner==0&&!World.IsImpassable(t.terrain)&&!wayAnswer.Contains(t.y*world.Width+t.x));
  Probe("the way: agreed, and they may walk it and nothing else ("+said+")",deal!=null&&deal.route.All(c=>world.CanEnter(1,world.tiles[c]))&&!world.CanEnter(1,off));
  // The deal table: both clauses, each with its way.
  deal.status=2;world.offers.Clear();world.rivalCalls.Clear();world.ForgetPassageForChecks();OpenCourt(1);diplomacyDiscuss=false;customDeal=true;dealGivePassage=dealAskPassage=true;dealGiveWay=new List<int>(way);yield return Frames(20);yield return Shot(folder,"way-deal.bmp",15);
  Debug.Log("PROBE their way: "+dealAskOk+" "+dealAskWay.Count+" "+dealAskWhy);Probe("the way: they choose ours",dealAskOk&&dealAskWay.Count>0);
  var goal=world.TilesAround(theirs.x,theirs.y,6).Where(t=>t.owner!=1).OrderByDescending(t=>world.Distance(t.x,t.y,cx,cy)).First();
  StartWay(WayGoal,1,0,dealAskWay);FocusTile(theirs.x,theirs.y);yield return Frames(12);{var p=on(goal.y*world.Width+goal.x);yield return ClickAt(p.x,p.y);yield return Frames(8);}
  Probe("the way: a click names the goal ("+dealAskWhy+")",dealGoal>=0&&dealAskOk&&wayTiles.Count>0);yield return Shot(folder,"way-theirs.bmp",10);FinishWay();yield return Frames(8);Probe("the way: back at the deal table",customDeal&&detailsScreen=="Diplomacy");
  var sent=world.Propose(new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Trade,duration=15,askPassage=true,askRoute=new List<int>(dealAskWay),giveGold=500});Probe("the way: they agree ("+sent.answer+")",sent.status==1);
  world.met[1]=true;diplomacyChooser=true;councilPick=1;councilView=2;detailsScreen="Diplomacy";yield return Frames(15);yield return Shot(folder,"way-agreements.bmp",15);
  detailsScreen="";var scout=world.Add(0,0,world.tiles[dealAskWay[0]].x,world.tiles[dealAskWay[0]].y);selected=scout.id;FocusTile(theirs.x,theirs.y);yield return Frames(12);yield return Shot(folder,"way-walking.bmp",10);
 }
}
public partial class World {internal void AddCallForChecks(int from,int offer,string text){AddRivalCall(from,offer,text);}internal void ForgetPassageForChecks(){ResetPassage();}}
}
