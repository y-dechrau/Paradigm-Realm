using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// "-hudShot <folder> -realmOnly": the State of the Realm screen photographed page by page, its tabs and directive cards
// pressed with real events, and its figures held to the rules (12 Dec 2026).
public partial class RealmGame {
 System.Collections.IEnumerator RealmShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"realm-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();world.rivalCalls.Clear();var n=world.nations[0];
  // Before anyone is met: nothing may be compared.
  var metKeep=(bool[])world.met.Clone();for(int o=1;o<world.met.Length;o++)world.met[o]=false;
  realmTab=0;OpenRealmForShot();yield return Frames(10);
  Probe("realm: the screen opens with its advisers",detailsScreen=="Civics"&&realmAdvice!=null&&realmAdvice.Count>=3);
  Probe("realm: nobody met, so nothing is compared",civicsRivals.Count==0&&realmMet.Count==0);
  {string you,place,best,mean;StandingCells(0,out you,out place,out best,out mean);Probe("realm: no standing is claimed before contact",place=="—"&&best=="—"&&mean=="—");}
  yield return Shot(folder,"realm-1-overview-unmet.bmp",20);
  realmTab=1;yield return Shot(folder,"realm-2-society-unmet.bmp",20);realmTab=3;yield return Shot(folder,"realm-3-military-unmet.bmp",20);
  for(int o=0;o<world.met.Length;o++)world.met[o]=metKeep[o];
  // Forty turns on, so there is a record to draw.
  detailsScreen="";int start=world.turn;for(int i=0;i<40&&world.result=="";i++){world.EndTurn();world.rivalCalls.Clear();if(world.researchPrompts!=null)world.researchPrompts.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();if(world.wayChoices!=null)world.wayChoices.Clear();}
  Probe("realm: one line of history for each turn played",world.realmHistory.Count==world.turn-start&&world.realmHistory[world.realmHistory.Count-1].turn==world.turn);
  realmTab=0;realmAdvice=null;OpenRealmForShot();yield return Frames(10);
  {var s=world.StatsFor(0);Probe("realm: the figures shown are the rules' own",realmNow.people==s.population&&realmNow.goods==s.goods&&realmNow.science==s.science&&realmNow.food==world.cities.Where(c=>c.owner==0).Sum(c=>world.Yield(c)[0])&&realmBudget.Net==world.BudgetDetail(0).Net);}
  Probe("realm: a trend can be drawn from the record",TrendPicture(0,3,200,80,true,true)!=null);
  if(realmMet.Count>0){string you,place,best,mean;StandingCells(0,out you,out place,out best,out mean);Probe("realm: among those met, a standing is given and no foreign figure is stated",place.Contains(" of ")&&!best.Any(char.IsDigit)&&!mean.Any(char.IsDigit)&&(best=="ours"||best.EndsWith("ours")));
   StandingCells(11,out you,out place,out best,out mean);Probe("realm: foreign army strength is never stated",best=="not known"&&mean=="—");}
  yield return Shot(folder,"realm-4-overview.bmp",20);
  // The pages, opened by pressing their tabs.
  for(int tab=1;tab<6;tab++){var c=realmTabRects[tab].center;yield return ClickCentred(c.x,c.y);yield return Frames(4);Probe("realm: pressing the "+RealmTabs[tab]+" tab opens it",realmTab==tab);realmTab=tab;yield return Shot(folder,"realm-"+(4+tab)+"-"+RealmTabs[tab].ToLower().Replace(" ","-")+".bmp",20);}
  // A directive chosen by pressing its card, and what it then does.
  realmTab=4;yield return Frames(4);{var c=realmDirectiveRects[4].center;yield return ClickCentred(c.x+52,c.y+180);yield return Frames(4);bool pressed=n.priority==4;
   Probe("realm: pressing Pursue Knowledge makes it the directive",pressed);SetDirective(4);yield return Shot(folder,"realm-10-court-directive.bmp",20);
   detailsScreen="";world.EndTurn();world.rivalCalls.Clear();Probe("realm: under Pursue Knowledge every city turns to science",world.cities.Where(k=>k.owner==0).All(k=>k.focus==3));SetDirective(0);}
  // The advisers answer to the state of the realm.
  {int goldKeep=world.gold,arrearsKeep=n.arrears,researchKeep=world.research;world.gold=n.gold=0;n.arrears=2;world.research=-1;realmAdvice=null;realmWorld=null;RealmRefresh();
   Probe("realm: with the treasury empty the treasurer speaks first",realmAdvice[0].who=="Treasurer"&&realmAdvice[0].go!=null);
   Probe("realm: with nothing chosen the scholar asks for a subject",world.AvailableTech().Count==0||realmAdvice.Any(a=>a.who=="Scholar"&&a.action=="Choose research"));
   realmTab=0;OpenRealmForShot();yield return Shot(folder,"realm-11-overview-troubled.bmp",20);
   world.gold=n.gold=goldKeep;n.arrears=arrearsKeep;world.research=researchKeep;realmAdvice=null;}
  // Back leaves the screen.
  realmTab=0;OpenRealmForShot();yield return Frames(4);yield return ClickCentred(1187,94);yield return Frames(4);Probe("realm: Back closes the screen",detailsScreen=="");
  yield return LedgerShots(folder);yield return TechInfoShots(folder);yield return HeraldryShots(folder);
  Application.Quit();
 }
 // Extra cities of the player's on open land near the capital, so the ledger has something to order.
 int FoundTestCities(int want){
  var cap=world.cities.First(c=>c.owner==0);int made=0;
  foreach(var t in world.tiles.Where(t=>t.realm==0&&t.owner<0&&t.gateLink==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Distance(cap.x,cap.y,t.x,t.y)>=4&&world.Distance(cap.x,cap.y,t.x,t.y)<=11).OrderBy(t=>world.Distance(cap.x,cap.y,t.x,t.y)).ToList()){
   if(made>=want)break;if(world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<4))continue;
   int before=world.units.Count;world.Add(0,0,t.x,t.y);if(world.units.Count==before)continue;var u=world.units[world.units.Count-1];if(world.Found(u)!=null)made++;else world.units.Remove(u);}
  return made;
 }
 System.Collections.IEnumerator LedgerShots(string folder){
  var n=world.nations[0];detailsScreen="Cities";citiesPick=-1;ledger=null;yield return Frames(10);
  Probe("ledger: the Cities screen opens as the ledger",ledger!=null&&ledger.Count==world.cities.Count(c=>c.owner==0));
  yield return Shot(folder,"ledger-1-one-city.bmp",20);
  int made=FoundTestCities(4);world.EndTurn();world.rivalCalls.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();cityScreen=false;detailsScreen="Cities";ledgerCompact=false;LedgerRefresh(true);yield return Frames(6);
  Probe("ledger: every city has a line ("+ledger.Count+")",made>=2&&ledger.Count==world.cities.Count(c=>c.owner==0));
  {bool same=true;foreach(var l in ledger){bool idle;float done;string text=LedgerLineText(l.c,false,out idle,out done);var t=world.LineTurns(l.c,false);if(!idle&&t.Count>0&&!text.Contains(Several(t[0],"turn"))&&!text.Contains("waiting"))same=false;if(l.y[0]!=world.Yield(l.c)[0]||l.growth!=world.GrowthTurns(l.c))same=false;}Probe("ledger: yields, growth and turns are the rules' own",same);}
  yield return Shot(folder,"ledger-2-cards.bmp",20);
  // A line pressed for real opens its list; an item pressed is chosen for that line only.
  {var c=ledger[0].c;int buildingWas=c.buildingProject;var queueWas=c.buildingQueue.ToList();c.build=-1;c.queue.Clear();LedgerRefresh(true);yield return Frames(4);
   var r=ledgerUnitRects[c.id];float px=52+r.center.x,py=140+120+r.center.y-ledgerScroll.y;yield return ClickCentred(px,py);yield return Frames(4);bool opened=citiesPick==c.id&&!citiesPickBuilding;
   Probe("ledger: pressing a city's unit line opens its list",opened);citiesPick=c.id;citiesPickBuilding=false;yield return Frames(4);yield return Shot(folder,"ledger-3-picker.bmp",20);
   var o=ledgerFirstOption;if(o.width>0){yield return ClickCentred(52+o.center.x,140+120+o.center.y-ledgerScroll.y);yield return Frames(4);}
   Probe("ledger: pressing an item starts it on that line",o.width>0&&c.build>=0&&citiesPick==-1);
   Probe("ledger: the other line and its queue are untouched",c.buildingProject==buildingWas&&c.buildingQueue.SequenceEqual(queueWas));
   if(c.build>=0){int first=c.build;var units=Enumerable.Range(0,World.UnitNames.Length).Select(World.UnitBuild).Where(p=>world.TechAllows(c,p)&&world.BuildReason(c,p)=="").ToList();int extra=units.Count>0?units[units.Count-1]:-1;
    if(extra>=0){bool ok=world.ChooseProject(c,extra,true);Probe("ledger: adding to the queue keeps what is under way",ok&&c.build==first&&c.queue.Count==1&&c.queue[0]==extra);c.queue.Clear();}}}
  {var orderWas=world.cities.Select(c=>c.id).ToList();ledgerCompact=true;ledgerCompactChosen=true;ledgerSort=2;LedgerRefresh(true);yield return Frames(4);
   Probe("ledger: ordered by size, largest first, and the world's own list is not reordered",ledger.Zip(ledger.Skip(1),(a,b)=>a.c.pop>=b.c.pop).All(x=>x)&&world.cities.Select(c=>c.id).SequenceEqual(orderWas));}
  yield return Shot(folder,"ledger-4-compact.bmp",20);
  ledgerCompact=false;ledgerSort=5;LedgerRefresh(true);{var worst=ledger[ledger.Count-1].c;worst.build=-1;worst.queue.Clear();worst.buildingProject=-1;worst.buildingQueue.Clear();LedgerRefresh(true);
   Probe("ledger: a city making nothing comes first when ordered by attention",ledger[0].c.id==worst.id&&ledger[0].issues.Contains("Making nothing"));}
  yield return Shot(folder,"ledger-5-attention.bmp",20);ledgerSort=0;
  detailsScreen="Cities";yield return Frames(4);yield return ClickCentred(52+4*154+8+60,140+38);yield return Frames(4);Probe("ledger: the World Atlas shortcut opens the Atlas",detailsScreen=="Atlas");
  if(world.HasRealms){bool hiddenFirst=world.ColoniesOf(0).Count>0||KnownRealms().Count>1||!GatesShortcutShown();var far=world.tiles[world.RealmTop(1)*world.Width];bool was=far.seen;far.seen=true;gatesShownTurn=-1;bool shownAfter=GatesShortcutShown();far.seen=was;gatesShownTurn=-1;
   Probe("ledger: Gates & Colonies is offered only once another world has been found",hiddenFirst&&shownAfter);}
  detailsScreen="";
 }
 System.Collections.IEnumerator TechInfoShots(string folder){
  int farm=TechnologyCatalog.Index("agriculture");var groups=TechGroups(farm);var res=TechResources(farm);
  Probe("tech: Agriculture gives farms, as the rules say",groups[2].Any(b=>b.Contains("farms")));
  Probe("tech: Agriculture is not said to give a Settler or horses",!groups[1].Contains("Settler")&&!res.Contains("Horses"));
  Probe("tech: every unit and building listed is one the rules tie to it",Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>TechnologyCatalog.Active[t]).All(t=>{var g=TechGroups(t);return g[1].All(u=>Array.IndexOf(World.UnitNames,u)>=0&&World.UnitTech[Array.IndexOf(World.UnitNames,u)]==t)&&g[0].All(b=>Array.IndexOf(World.BuildingNames,b)>=0&&World.BuildingTech[Array.IndexOf(World.BuildingNames,b)]==t);}));
  bool knew=world.tech[farm];world.tech[farm]=false;world.nations[0].tech[farm]=false;
  detailsScreen="";cityScreen=false;researchScreen=true;researchEra=TechnologyCatalog.Eras[farm];inspectedTech=farm;techUnlocksView=true;techUnlockScroll=Vector2.zero;yield return Frames(10);
  Probe("tech: the page lists what Agriculture needs and leads to",techInfoLinks.Count==World.Requirements[farm].Length+Enumerable.Range(0,TechnologyCatalog.Count).Count(t=>TechnologyCatalog.Active[t]&&World.Requirements[t].Contains(farm))&&techInfoLinks.Count>=2);
  yield return Shot(folder,"tech-1-agriculture.bmp",20);techUnlockScroll=new Vector2(0,Mathf.Max(0,techInfoHeight-470));yield return Shot(folder,"tech-2-agriculture-lower.bmp",20);
  world.tech[farm]=knew;world.nations[0].tech[farm]=knew;
  int late=Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>TechnologyCatalog.Active[t]&&!world.tech[t]&&TechnologyCatalog.Eras[t]==1&&World.Requirements[t].Any(p=>!world.tech[p])).DefaultIfEmpty(-1).First();
  if(late>=0){researchEra=1;inspectedTech=late;techUnlocksView=true;techUnlockScroll=Vector2.zero;yield return Frames(6);yield return Shot(folder,"tech-3-locked.bmp",20);}
  techUnlocksView=false;inspectedTech=farm;researchEra=TechnologyCatalog.Eras[farm];yield return Frames(4);yield return Shot(folder,"tech-4-overview.bmp",20);
  {int writing=TechnologyCatalog.Index("writing");if(writing>=0){inspectedTech=writing;researchEra=TechnologyCatalog.Eras[writing];yield return Frames(4);yield return Shot(folder,"tech-5-overview-long-lines.bmp",20);}}
  // A discovered technology whose requirement is ticked (owner report, 27 Dec 2026).
  {int pre=TechnologyCatalog.Index("bronze");int metal=pre<0?-1:Enumerable.Range(0,TechnologyCatalog.Count).Where(t=>TechnologyCatalog.Active[t]&&World.Requirements[t].Contains(pre)).DefaultIfEmpty(-1).First();
   if(metal>=0){bool a=world.tech[pre],b=world.tech[metal];world.tech[pre]=world.tech[metal]=true;kitTickArt=null;/* so that only these pages can make it */inspectedTech=metal;researchEra=TechnologyCatalog.Eras[metal];techUnlocksView=true;techUnlockScroll=new Vector2(0,120);yield return Frames(6);yield return Shot(folder,"tech-6-ticks.bmp",20);inspectedTech=pre;yield return Frames(6);yield return Shot(folder,"tech-7-ticks-leads-to.bmp",20);world.tech[pre]=a;world.tech[metal]=b;techUnlocksView=false;}Probe("tech: the page with a ticked requirement was drawn",metal>=0&&kitTickArt!=null);}
  researchScreen=false;
 }
 // A real press at a point given in the centred 1280 x 800 frame the full pages are drawn in (the press itself is sent in
 // window pixels).
 System.Collections.IEnumerator ClickCentred(float x,float y){var p=centredMatrix.MultiplyPoint3x4(new Vector3(x,y,0));yield return ClickAt(p.x,p.y);}
 void OpenRealmForShot(){detailsScreen="Civics";researchScreen=false;cityScreen=false;}
}
}
