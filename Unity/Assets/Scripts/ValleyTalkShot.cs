using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -valleyOnly" plays the valley encounter in the built game at 1280 x 800:
// the neighbour's call answered by a real click, the talk, asking why, promising to leave the place, and the map twelve turns
// later. The farmland case follows: asking why gets the land, Show the land and Back to the talk are pressed. Since 13 Dec 2026
// no talk about land names timber or offers a timber answer, and both cases check it. PROBE lines say what was tested.
public partial class RealmGame {
 IEnumerator ValleyTalkShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  foreach(string variant in new[]{"lasting","farmland"}){
   string scenario=Path.Combine(Application.temporaryCachePath,"valley-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario(variant)));LoadFile(scenario);activeSavePath=null;autoSaveFolder=folder;mainMenu=false;nameSetup=false;viewRealm=0;isoWidth=96;
   selected=-1;cityId=-1;int turns=0;
   while(world.OpenIssue(1)==null&&turns<6){EndTurn();while(turnRunning)yield return null;yield return Frames(3);if(world.researchPrompts!=null)world.researchPrompts.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();if(world.wayChoices!=null)world.wayChoices.Clear();if(world.OpenIssue(1)==null)world.rivalCalls.Clear();else world.rivalCalls.RemoveAll(c=>!c.text.Contains("talk about"));turns++;}
   world.nations[0].faith=0;var issue=world.OpenIssue(1);Probe(variant+": the neighbour raises the ford after "+turns+" turns",issue!=null);if(issue==null)continue;
   Debug.Log("PROBE "+variant+" reasoning: "+world.ValleyReasoningText(1));
   var s=world.tiles[issue.site];FocusTile(s.x,s.y);yield return Frames(20);yield return Shot(folder,"valley-"+variant+"-call.bmp",20);
   // Answer the call with a real click.
   var call=CallRect;{var at=wideMatrix.MultiplyPoint3x4(new Vector3(call.x+64+60,call.y+66+12,0));yield return ClickAt(at.x,at.y);}yield return Frames(15);Probe(variant+": clicking Answer opens the talk",ValleyTalkOpen());
   yield return Shot(folder,"valley-"+variant+"-talk.bmp",20);
   valleyWhy=true;yield return Frames(10);Debug.Log("PROBE "+variant+" why: "+world.ValleyWhy(issue));yield return Shot(folder,"valley-"+variant+"-why.bmp",20);
   if(variant=="lasting"){
    // The land is wanted for its woods: the talk still never names timber and has no timber answer (owner, 13 Dec 2026).
    Probe("lasting: a talk about land wanted for its woods never names timber",!world.LandTalkWords(issue).ToLowerInvariant().Contains("timber"));
    string agreed=world.AcceptValley(issue);valleyReply=agreed==""?"Agreed.":agreed;Probe("lasting: promising to leave the ford is agreed and paid",issue.status==1&&world.valleyAccords.Any(a=>a.keeper==0&&a.site==issue.site));
    yield return Frames(10);yield return Shot(folder,"valley-lasting-agreed.bmp",20);valleyTalk=-1;
    Probe("lasting: your Settler is warned off the promised land",world.KeepPromiseWarning(0,s.x,s.y)!="");
    for(int k=0;k<12;k++){world.nations[0].faith=0;EndTurn();while(turnRunning)yield return null;yield return Frames(2);ClosePrompts();world.rivalCalls.Clear();world.nations[0].faith=0;}
    var theirs=world.cities.Where(c=>c.owner==1).ToList();Debug.Log("PROBE lasting: neighbour towns "+string.Join("; ",theirs.Select(c=>c.name+" at "+world.Distance(c.x,c.y,s.x,s.y)+" tiles from the ford").ToArray()));
    Probe("lasting: twelve turns on no promise is broken",world.valleyAccords.All(a=>a.status!=2));
    isoWidth=64;FocusTile(s.x,s.y);yield return Frames(30);yield return Shot(folder,"valley-lasting-12-turns-later.bmp",20);
   }else{

    Probe("farmland: the talk never names timber",!world.LandTalkWords(issue).ToLowerInvariant().Contains("timber"));
    // Show the land, then come back to the leader with a real click on the bar (owner request, 13 Dec 2026).
    ShowValleyLand(issue);yield return Frames(20);Probe("farmland: 'Show the land' steps the talk aside and shows the way back",!ValleyTalkOpen()&&ValleyMarkBarShown());yield return Shot(folder,"valley-farmland-land.bmp",20);
    {var bar=ValleyMarkBarRect;var back=wideMatrix.MultiplyPoint3x4(new Vector3(bar.xMax-194,bar.y+27,0));yield return ClickAt(back.x,back.y);yield return Frames(10);}
    Probe("farmland: 'Back to the talk' returns to the leader with what was said kept",ValleyTalkOpen()&&valleyTalk==issue.id&&valleyWhy);yield return Shot(folder,"valley-farmland-back.bmp",20);
    // Your own terms, pressed for real from the land talk: only the two land proposals, no timber choice (owner, 13 Dec 2026).
    composeKind=3;// a timber proposal chosen earlier in the Court must not carry over
    {var box=new Rect(150,70,980,660);var at=centredMatrix.MultiplyPoint3x4(new Vector3(box.xMax-408+95,box.yMax-37,0));yield return ClickAt(at.x,at.y);yield return Frames(10);}
    Probe("farmland: 'Your own terms' from a land talk offers land proposals only",ComposeOpen()&&ComposeKindsShown()==2&&composeKind<2);
    {bool pok;string said=world.JudgeProposal(1,0,composeArea,0,0,20,out pok)+world.JudgeProposal(1,1,composeArea,0,0,20,out pok);Probe("farmland: the leader's answers to those proposals do not name timber",!said.ToLowerInvariant().Contains("timber"));}yield return Shot(folder,"valley-farmland-own-terms.bmp",20);composeWith=-1;valleyTalk=-1;valleyMarked=false;
   }
  }
  // Your own terms (27 Nov 2026): the composer with a place named, then a timber purchase; and a plain pact answered in the call box.
  {valleyTalk=-1;world.rivalCalls.Clear();var home=world.cities.First(c=>c.owner==0);var place=world.tiles.First(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&world.Distance(t.x,t.y,home.x,home.y)==4);
   OpenCompose(1);composeKind=0;composeGold=20;isoWidth=96;FocusTile(home.x,home.y);yield return Frames(20);
   // Paint the land with a real drag: press "Mark on map", then drag across a row of tiles and back down the next.
   composePicking=true;yield return Frames(10);
   {var pts=new System.Collections.Generic.List<Vector2>();System.Func<int,int,Vector2> at=(tx,ty)=>{float sx,sy;IsoScreen(tx,ty,out sx,out sy);return wideMatrix.MultiplyPoint3x4(new Vector3(MapX+sx,MapY+sy,0));};
    // Round the city through the land beside it, in screen order, as a player would sweep the pointer.
    var ring=world.KeepTiles(home.y*world.Width+home.x,1).Where(t=>!PixelArt.IsWater(t.terrain)).ToList();var c0=at(home.x,home.y);ring=ring.OrderBy(t=>{var p=at(t.x,t.y)-c0;return Mathf.Atan2(p.y,p.x);}).ToList();
    foreach(var t in ring)pts.Add(at(t.x,t.y));
    yield return DragThrough(pts);yield return Frames(5);Debug.Log("PROBE compose: painted "+composeArea.Count+" tiles of "+ring.Count+" land tiles swept");Probe("compose: a drag paints every land tile it crosses",composeArea.Count>=ring.Count&&ring.Count>=3);
    yield return Shot(folder,"valley-compose-painting.bmp",10);
    // Starting a drag on a painted tile removes tiles.
    int before=composeArea.Count;yield return DragThrough(new System.Collections.Generic.List<Vector2>{at(ring[0].x,ring[0].y),at(ring[1].x,ring[1].y)});yield return Frames(3);Probe("compose: dragging over marked land removes it ("+before+" to "+composeArea.Count+")",composeArea.Count<before);
    var bar=ComposeBarRect;var done=wideMatrix.MultiplyPoint3x4(new Vector3(bar.xMax-60,bar.y+27,0));yield return ClickAt(done.x,done.y);yield return Frames(5);Probe("compose: Done returns to the proposal",ComposeOpen()&&composeSite>=0);}
   Probe("compose: the composer is open",ComposeOpen());yield return Shot(folder,"valley-compose-place.bmp",20);
   {bool ok;string said=world.JudgeProposal(1,0,composeArea,0,0,400,out ok);Debug.Log("PROBE compose answer: "+said);if(ok){world.gold=world.nations[0].gold=600;world.MakeProposal(1,0,composeArea,0,0,400);var a=world.valleyAccords.Last();var inside=world.tiles[composeArea[0]];var outside=world.tiles.First(t=>t.realm==0&&!composeArea.Contains(t.y*world.Width+t.x)&&world.Distance(t.x,t.y,world.tiles[a.site].x,world.tiles[a.site].y)==4);
     Probe("compose: the promise covers the painted tiles and not others",world.AccordCovers(a,inside.x,inside.y)&&!world.AccordCovers(a,outside.x,outside.y)&&a.area.Count==composeArea.Count);}}
   composeKind=3;composeAmount=3;composeTurns=8;composeGold=12;yield return Frames(5);yield return Shot(folder,"valley-compose-timber.bmp",10);composeWith=-1;
   foreach(var o in world.offers.Where(o=>o.to==0&&o.status==0))o.status=2;
   world.diplomacyByTech=false;/* this pact is laid by hand to try the box; in play it waits for Writing (21 Dec 2026) */
   var pact=new DiplomaticOffer{id=world.nextDiplomaticId++,from=1,to=0,kind=Pacts.Kind[Pacts.NonAggression],created=world.turn,expires=world.turn+5,status=0};world.offers.Add(pact);
   world.rivalCalls.Add(new RivalCall{from=1,offer=pact.id,text="offers a non-aggression pact."});yield return Frames(10);Probe("call: a plain pact is answered in the box",World.PlainPact(pact));yield return Shot(folder,"valley-call-pact.bmp",10);
   var call=CallRect;{var at=wideMatrix.MultiplyPoint3x4(new Vector3(call.x+64+40,call.y+66+12,0));yield return ClickAt(at.x,at.y);}yield return Frames(5);Probe("call: Accept agrees the pact ("+pact.status+")",pact.status==1&&world.Pact(0,1,Pacts.NonAggression));
   yield return Shot(folder,"valley-call-pact-accepted.bmp",10);}
  Application.Quit();
 }
}
}

