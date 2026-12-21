using System.Collections;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (21 Dec 2026): "-hudShot <folder> -dipTechOnly" opens the Court early in a real game and photographs what the
// pacts and actions say before and after the technologies behind them, and exchanges maps by the rule the button uses.
public partial class RealmGame {
 IEnumerator DipTechShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;selected=-1;
  Probe("diplomacy by technology: a game from the menu has the rule on",world.diplomacyByTech);
  var s=world.units.FirstOrDefault(u=>u.owner==0);Debug.Log("PROBEINFO start row "+world.cities.First(c=>c.owner==0).y+" of "+world.Height);
  world.met[1]=true;diplomacyPartner=1;diplomacyChooser=false;diplomacyDiscuss=false;detailsScreen="Diplomacy";yield return Frames(20);
  var co=new DiplomaticOffer{from=0,to=1,kind=Pacts.Kind[Pacts.Commercial]};
  Probe("diplomacy by technology: at the start the commercial pact waits for Banking ("+world.OfferProblem(co)+")",world.OfferProblem(co).Contains(TechnologyCatalog.Called("banking")));
  Probe("diplomacy by technology: and maps for Mathematics ("+world.MapExchangeReason(0,1)+")",world.MapExchangeReason(0,1).Contains(TechnologyCatalog.Called("maths")));
  yield return Shot(folder,"diptech-early.bmp",10);courtScroll=new Vector2(0,9999);yield return Frames(10);yield return Shot(folder,"diptech-early-actions.bmp",10);
  foreach(var id in new[]{"writing","laws","currency","maths","bronze","feudalism","education","banking"}){int k=TechnologyCatalog.Index(id);world.nations[0].tech[k]=true;world.tech[k]=true;world.nations[1].tech[k]=true;}
  world.AddOpinion(1,0,OpinionMods.Dealings,30);
  Probe("diplomacy by technology: with the technologies no pact is refused for want of one",Enumerable.Range(0,Pacts.Count).All(k=>world.PactTechProblem(0,1,k)==""));
  courtScroll=Vector2.zero;yield return Frames(10);yield return Shot(folder,"diptech-late.bmp",10);courtScroll=new Vector2(0,9999);yield return Frames(10);yield return Shot(folder,"diptech-late-actions.bmp",10);
  int gain=world.MapNews(0,1),seen=world.tiles.Count(t=>t.seen);bool ok=world.ExchangeMaps(0,1);
  Probe("diplomacy by technology: maps are exchanged and the player's map grows by what was promised ("+gain+")",ok&&world.tiles.Count(t=>t.seen)==seen+gain&&gain>0);
  detailsScreen="";ClearIso();isoWidth=32;var theirs=world.cities.FirstOrDefault(c=>c.owner==1);if(theirs!=null)FocusTile(theirs.x,theirs.y);yield return Frames(30);yield return Shot(folder,"diptech-map.bmp",10);
  Application.Quit();
 }
}
}
