using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -raiderOnly" places a raider in sight, walks it one tile east and one west and
// photographs it mid-stride, with PROBE lines for the glide, the walking frames and the facing.
public partial class RealmGame {
 IEnumerator RaiderShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"raider-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  selected=-1;cityId=-1;isoWidth=192;world.barbarians=true;var home=world.cities.First(c=>c.owner==0);
  var spot=world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,home.x,home.y)==2&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)&&world.Visible(t.x,t.y)).FirstOrDefault();
  Probe("raider: a visible tile beside the city",spot!=null);if(spot==null){Application.Quit();yield break;}
  var r=new Raider{id=99201,x=spot.x,y=spot.y,camp=-1};world.raiders.Add(r);FocusTile(spot.x,spot.y);yield return Frames(60);yield return Shot(folder,"raider-standing.bmp",30);
  Probe("raider: walking frames load",RaiderWalkFrame(0)!=null);
  foreach(int dir in new[]{1,-1}){
   var next=world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,r.x,r.y)==1&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Visible(t.x,t.y)&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)&&(t.x-r.x)*dir>0).FirstOrDefault();
   if(next==null){Probe("raider: a step "+(dir>0?"east":"west"),false);continue;}
   r.x=next.x;r.y=next.y;yield return Frames(4);Probe("raider: glides "+(dir>0?"east":"west"),RaiderGliding(r));Probe("raider: faces "+(dir>0?"right":"left"),raiderFacingLeft.Contains(r.id)==(dir<0));
   yield return Shot(folder,"raider-walk-"+(dir>0?"east":"west")+".bmp",0);yield return Frames(40);Probe("raider: stops gliding on arrival",!RaiderGliding(r));
  }
  yield return Shot(folder,"raider-arrived.bmp",10);Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -forcesOnly" photographs Military > Forces in the owner's new look: an empty
// programme, five orders (as in the picture), a chosen formation, the mobilise question, and presses Units and Back for real.
public partial class RealmGame {
 System.Collections.IEnumerator ForcesShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"forces-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.nationalForces=true;var home=world.cities.First(c=>c.owner==0);home.pop=Math.Max(home.pop,8);world.nations[0].tech[TechnologyCatalog.Index("bronze")]=true;
  detailsScreen="Military";militaryTab=0;yield return Frames(20);yield return Shot(folder,"forces-empty.bmp",10);
  for(int k=0;k<5;k++)world.Raise(0,k%2==0?2:7,home);world.Add(0,2,home.x,home.y);world.Add(0,7,home.x,home.y);
  yield return Frames(10);yield return Shot(folder,"forces-orders.bmp",10);
  var f=world.units.First(u=>u.owner==0&&ForcesRules.Formation(u.type));forcesPick=f.id;yield return Frames(5);yield return Shot(folder,"forces-picked.bmp",10);
  AskMobilise(true);yield return Frames(5);yield return Shot(folder,"forces-mobilise.bmp",10);forcesConfirm=null;forcesConfirmDo=null;
  // Soldiers stage one (21 Dec 2026): the new soldiers on the raise list, first with saltpetre and no iron (the Bombard dearer), then with iron.
  for(int t=16;t<World.UnitNames.Length;t++)Probe("soldiers: "+World.UnitNames[t]+" has its own picture",Art("unit-"+t)!=null&&people[t]==Art("unit-"+t));Probe("soldiers: the Stable has its icon",BuildingArt(World.StableBuilding)!=null);
  world.Orders0ForShots();for(int t=16;t<World.UnitNames.Length;t++)world.nations[0].tech[World.UnitTech[t]]=true;world.nations[0].tech[TechnologyCatalog.Index("chivalry")]=true;home.pop=20;world.MineBesideCapitalForChecks(0,World.SaltpetreResource);forcesPick=-1;
  for(int k=0;k<3;k++){forcesRaiseScroll=new Vector2(0,k*400);yield return Frames(5);yield return Shot(folder,"soldiers-no-iron-"+k+".bmp",10);}
  world.MineBesideCapitalForChecks(0,World.IronResource);for(int t=16;t<23;t++)world.Add(0,t,home.x,home.y);
  for(int k=0;k<3;k++){forcesRaiseScroll=new Vector2(0,k*400);yield return Frames(5);yield return Shot(folder,"soldiers-iron-"+k+".bmp",10);}
  {var b=world.units.First(u=>u.owner==0&&u.type==World.PikemanUnit);forcesPick=b.id;forcesUnitScroll=new Vector2(0,400);yield return Frames(5);yield return Shot(folder,"soldiers-picked.bmp",10);forcesPick=-1;}
  // Soldiers stage three (21 Dec 2026): a formation with a home word, under-supplied and owed arms, and the town picker.
  {var b=world.units.First(u=>u.owner==0&&u.type==World.SwordsmanUnit);b.x=home.x;b.y=home.y;b.homeWord=World.WordHighland;b.shortSupply=true;b.kit=1;b.kitA=0;b.kitD=0;world.nations[0].tech[TechnologyCatalog.Index("feudalism")]=true;
   Probe("soldier ties: arms are owed and the card says so ("+world.TieText(b)+")",world.ArmsDue(b)&&world.TieText(b).Contains("Highlanders")&&world.TieText(b).Contains("under-supplied")&&world.TieText(b).Contains("new arms due"));
   Probe("soldier ties: the refit offered is a re-equipping ("+world.RefitGoal(b)+")",world.RefitGoal(b)==b.type);
   forcesPick=b.id;forcesUnitScroll=new Vector2(0,0);yield return Frames(5);yield return Shot(folder,"ties-picked.bmp",10);
   int goal=world.RefitGoal(b);string why=world.Refit(0,b);Probe("soldier ties: the order is taken ("+why+")",why==""&&b.refitting);yield return Frames(5);yield return Shot(folder,"ties-ordered.bmp",10);forcesPick=-1;
   Probe("soldier ties: the home town's word is one of the four ("+world.TownWord(home)+")",world.TownWord(home)>=World.WordNone&&world.TownWord(home)<=World.WordMarine);
   forcesTownPick=-1;yield return Frames(5);yield return Shot(folder,"ties-town-picker.bmp",10);forcesTownPick=0;yield return Frames(3);}
  // Soldiers stage four (21 Dec 2026): the soldiers after Rifling on the raise list.
  {foreach(var id in new[]{"industrialisation","chemistry","rifling","military_science","printing"})world.nations[0].tech[TechnologyCatalog.Index(id)]=true;world.MineBesideCapitalForChecks(0,World.CoalResource);world.MineBesideCapitalForChecks(0,World.OilResource);if(!home.buildings.Contains(World.FactoryBuilding))home.buildings.Add(World.FactoryBuilding);world.Orders0ForShots();
   foreach(int t in new[]{38,39,40,42})Probe("late soldiers: the "+World.UnitNames[t]+" is on the raise list",world.FormationKnown(0,t)&&!world.IsObsolete(0,t));Probe("late soldiers: the Ironclad leaves the list once a Battleship can be built",world.IsObsolete(0,41));
   Probe("late soldiers: Rifleman, Bombard and Cavalry have left the list",world.IsObsolete(0,6)&&world.IsObsolete(0,World.BombardUnit)&&world.IsObsolete(0,World.CavalryUnit));
   for(int k=0;k<3;k++){forcesRaiseScroll=new Vector2(0,k*420);yield return Frames(5);yield return Shot(folder,"late-"+k+".bmp",10);}
   var tk=world.Add(0,World.TankUnit,home.x,home.y);forcesPick=tk.id;forcesUnitScroll=new Vector2(0,9999);yield return Frames(5);yield return Shot(folder,"late-picked.bmp",10);forcesPick=-1;forcesRaiseScroll=Vector2.zero;forcesUnitScroll=Vector2.zero;}
  // Learned from others (21 Dec 2026): a learned soldier on the raise list and the line that says so.
  {world.nations[0].tech[TechnologyCatalog.Index("archery")]=true;Probe("foreign arms: the Greenwood Bow is refused before it is learned",world.Barred(0,World.GreenwoodBowUnit)&&world.RaceReason(0,World.GreenwoodBowUnit).Contains("It can be learned"));
   world.Learn(0,World.GreenwoodBowUnit,"by fighting it");var seenBand=new Unit{owner=1,type=World.WarbandUnit};var own=world.units.First(u=>u.owner==0);
   int orc=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Orcs).First();int was=world.nations[1].civ;bool born=world.nations[1].homeBorn;world.nations[1].civ=orc;world.nations[1].homeBorn=true;for(int k=0;k<3;k++)world.StudyFight(own,seenBand);world.nations[1].civ=was;world.nations[1].homeBorn=born;world.Orders0ForShots();
   Probe("foreign arms: the Greenwood Bow is learned and on the raise list",world.Learned(0,World.GreenwoodBowUnit)&&world.FormationKnown(0,World.GreenwoodBowUnit)&&!world.Barred(0,World.GreenwoodBowUnit));
   Probe("foreign arms: the page says what is learned and studied",world.ForeignArmsLine(0).Contains("learned Greenwood Bow")&&world.ForeignArmsLine(0).Contains("Warband 3/5"));
   forcesRaiseScroll=Vector2.zero;yield return Frames(5);yield return Shot(folder,"arms-top.bmp",10);
   for(int k=1;k<4;k++){forcesRaiseScroll=new Vector2(0,k*420);yield return Frames(5);yield return Shot(folder,"arms-"+k+".bmp",10);}forcesRaiseScroll=Vector2.zero;world.nations[0].learnedUnits.Clear();world.nations[0].studiedUnits.Clear();world.nations[0].studiedCount.Clear();world.Orders0ForShots();}
  // Soldiers stage two (21 Dec 2026): the Forces page as an elf, an orc and a dwarf people see it.
  Probe("race soldiers: the Kennel has its icon",BuildingArt(World.KennelBuilding)!=null);
  foreach(int sp in new[]{SpeciesPeoples.Elves,SpeciesPeoples.Orcs,SpeciesPeoples.Dwarves}){
   world.units.RemoveAll(u=>u.owner==0&&ForcesRules.Formation(u.type));world.Orders0ForShots();
   world.nations[0].civ=CivilisationCatalog.FantasyPeoples(sp).First(c=>{int b=CivLore.Of(c).UnitBase;return b!=2&&b!=4&&b!=5&&b!=8;});world.nations[0].homeBorn=true;World.ViewerRace=sp;
   foreach(int b in new[]{30,33,36,38,42,World.KennelBuilding})if(!home.buildings.Contains(b))home.buildings.Add(b);
   world.MineBesideCapitalForChecks(0,World.DeerResource);foreach(var d in world.tiles)if(d.owner==0&&d.resource==World.DeerResource)d.farm=true;
   string word=World.RaceWord(sp);var mine=Enumerable.Range(24,14).Where(t=>World.UnitRace[t]==sp).ToList();
   Probe("race soldiers: the "+word+" are offered only their own",mine.Where(ForcesRules.Formation).Where(t=>!World.PromotedOnly(t)).All(t=>world.FormationKnown(0,t))&&Enumerable.Range(24,14).Where(t=>World.UnitRace[t]!=sp).All(t=>!world.FormationKnown(0,t)));
   foreach(int t in mine)if(ForcesRules.Formation(t))world.Add(0,t,home.x,home.y);
   for(int k=0;k<3;k++){forcesRaiseScroll=new Vector2(0,k*400);yield return Frames(5);yield return Shot(folder,"race-"+word+"-"+k+".bmp",10);}
   {var b=world.units.First(u=>u.owner==0&&u.type==mine[1]);b.promotion=2;forcesPick=b.id;forcesUnitScroll=Vector2.zero;yield return Frames(5);yield return Shot(folder,"race-"+word+"-picked.bmp",10);forcesPick=-1;}}
  {var mtx=MilMatrix();var p=mtx.MultiplyPoint3x4(new Vector3(517,161,0));yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("forces: the Units tab opens the list",militaryTab==1);yield return Shot(folder,"forces-units.bmp",10);}
  militaryTab=0;yield return Frames(3);{var p=MilMatrix().MultiplyPoint3x4(new Vector3(1485,106,0));yield return ClickAt(p.x,p.y);yield return Frames(5);Probe("forces: Back closes the screen",detailsScreen=="");}
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (owner request, 27 Nov 2026): "-hudShot <folder> -courtOnly" photographs the Imperial Court as the game draws
// it for every civilisation that can appear in a game (CivilisationCatalog.Offered), one at a time worn by the first rival, as
// court-NNN.bmp with NNN the catalogue number. Frostpeak Realm, the owner's example, is left out.
public partial class RealmGame {
 System.Collections.IEnumerator CourtShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"court-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();world.rivalCalls.Clear();world.met[1]=true;var n=world.nations[1];int frost=Array.IndexOf(CivilisationCatalog.Names,"Frostpeak Realm");
  var list=CivilisationCatalog.Offered().Where(c=>c!=frost).ToList();var names=new System.Text.StringBuilder();
  foreach(int c in list){
   n.civ=c;n.name=CivilisationCatalog.Names[c];n.leader=CivilisationCatalog.Leaders[c];n.portrait=CivilisationCatalog.Portraits[c];n.traits=(int[])CivilisationCatalog.Traits[c].Clone();
   // A flag of its own for each picture, made as the game makes a rival's flag (FlagArt.Generated), so no two leaders share one.
   {int o=c+1;var g=FlagArt.Generated(world.seed,o,FlagArt.OwnerColour[o%FlagArt.OwnerColour.Length]);n.flagPattern=g[0];n.flagA=g[1];n.flagB=g[2];n.flagEmblem=g[3];n.flagInk=g[4];n.flagC=(g[1]+5+o)%FlagArt.ColourNames.Length;if(n.flagC==g[2])n.flagC=g[1];}
   detailsScreen="Diplomacy";diplomacyPartner=1;diplomacyChooser=false;ResetDiplomacyUI();yield return Frames(6);
   yield return Shot(folder,"court-"+c.ToString("000")+".bmp",8);names.AppendLine(c.ToString("000")+"\t"+CivilisationCatalog.Names[c]+"\t"+CivilisationCatalog.Leaders[c]);}
  System.IO.File.WriteAllText(System.IO.Path.Combine(folder,"names.txt"),names.ToString());Debug.Log("PROBE court shots: "+list.Count);
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -roadOnly" lays roads through and around your first city and photographs them in
// every age, close up and at the usual zoom: the narrower road, and the town's own tile where roads stop at its edge.
public partial class RealmGame {
 System.Collections.IEnumerator RoadShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"road-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();world.rivalCalls.Clear();var home=world.cities.First(c=>c.owner==0);
  foreach(var t in world.KeepTiles(home.y*world.Width+home.x,3))if(!PixelArt.IsWater(t.terrain)&&(t.y==home.y||t.x==home.x||world.Distance(t.x,t.y,home.x,home.y)<=1))t.road=true;
  selected=-1;cityId=-1;
  foreach(int zoom in new[]{192,96}){isoWidth=zoom;FocusTile(home.x,home.y);yield return Frames(60);yield return Shot(folder,"roads-"+zoom+".bmp",30);}
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -treasuryOnly" empties the treasury, ends a turn and photographs the treasurer.
public partial class RealmGame {
 System.Collections.IEnumerator TreasuryShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"treasury-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();var n=world.nations[0];n.militaryRate=20;n.luxury=1;{var away=world.tiles.First(t=>t.realm==0&&t.owner<0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain));world.Add(0,2,away.x,away.y);world.Add(0,7,away.x,away.y);}
  world.gold=n.gold=0;n.arrears=1;EndTurn();while(turnRunning)yield return null;yield return Frames(10);world.rivalCalls.Clear();if(world.researchPrompts!=null)world.researchPrompts.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();if(world.wayChoices!=null)world.wayChoices.Clear();
  if(!DebtAdviserOpen()){world.gold=n.gold=0;n.arrears=Math.Max(1,n.arrears);CheckTreasurer();}
  Probe("treasury: the treasurer opens when the treasury is empty",DebtAdviserOpen());yield return Shot(folder,"treasurer.bmp",20);
  debtAdviserOpen=false;detailsScreen="Economy";empireTab=0;yield return Frames(10);yield return Shot(folder,"treasurer-empire.bmp",10);
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (27 Nov 2026): "-hudShot <folder> -realmMenuOnly" starts a game, lets you know two parallel worlds, right-clicks
// Realms for real, photographs the list, then picks the first parallel world and photographs the map there.
public partial class RealmGame {
 System.Collections.IEnumerator RealmMenuShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  foreach(int r in new[]{1,3})if(world.RealmsHere>=r&&world.WorldMade(r)){var t=world.tiles.First(x=>x.realm==r&&x.gateLink>0);foreach(var n in world.tiles.Where(x=>x.realm==r&&world.Distance(x.x,x.y,t.x,t.y)<=3))n.seen=true;}
  int i=System.Array.IndexOf(RailScreens,"Atlas");var rail=RailRect;var bar=new Rect(rail.x+5,rail.y+5+i*RailItem,rail.width-10,RailItem-3);
  var p=wideMatrix.MultiplyPoint3x4(new Vector3(bar.center.x,bar.center.y,0));yield return ClickAt(p.x,p.y,1);yield return Frames(5);
  Probe("realm menu: a right-click on Realms opens the list of "+KnownRealms().Count+" worlds",realmMenuOpen&&KnownRealms().Count>=2);yield return Shot(folder,"realm-menu.bmp",10);
  var menu=RealmMenuRect;int want=KnownRealms()[1];var q=wideMatrix.MultiplyPoint3x4(new Vector3(menu.x+60,menu.y+6+RealmMenuRow*1.5f,0));yield return ClickAt(q.x,q.y);yield return Frames(30);
  Probe("realm menu: choosing a world shows it ("+viewRealm+")",viewRealm==want&&!realmMenuOpen);yield return Shot(folder,"realm-menu-chosen.bmp",30);
  yield return ClickAt(p.x,p.y,1);yield return Frames(5);var home=wideMatrix.MultiplyPoint3x4(new Vector3(menu.x+60,menu.y+6+RealmMenuRow*.5f,0));yield return ClickAt(home.x,home.y);yield return Frames(10);
  Probe("realm menu: the home world is first on the list",viewRealm==0);
  yield return ClickAt(p.x,p.y,1);yield return Frames(5);var away=wideMatrix.MultiplyPoint3x4(new Vector3(MapW/2,400,0));yield return ClickAt(away.x,away.y);yield return Frames(5);Probe("realm menu: a click elsewhere closes it",!realmMenuOpen);
  // The strip above the tile card, there and back, by real presses (owner report, 27 Dec 2026).
  System.Func<float,Vector3> strip=dx=>wideMatrix.MultiplyPoint3x4(new Vector3(RealmBannerRect.xMax-dx,RealmBannerRect.center.y,0));
  {int to=QuickRealm();var s=strip(90);yield return ClickAt(s.x,s.y);yield return Frames(30);Probe("world strip: its button at home shows the other world ("+viewRealm+")",to>0&&viewRealm==to);yield return Shot(folder,"world-strip-there.bmp",30);
   s=strip(60);yield return ClickAt(s.x,s.y);yield return Frames(30);Probe("world strip: Home world leads back",viewRealm==0);yield return Shot(folder,"world-strip-home.bmp",30);}
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (28 Nov 2026): "-hudShot <folder> -campOnly" puts barbarian camps on wooded and open tiles in sight and
// photographs them close up, then the mini-map's Resources view.
public partial class RealmGame {
 System.Collections.IEnumerator CampShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(10);
  world.barbarians=true;var home=world.units.First(u=>u.owner==0);selected=-1;int id=99500;
  foreach(int[] kinds in new[]{new[]{11,13},new[]{1,19},new[]{0,16,3}}){
   var spot=world.tiles.Where(t=>t.realm==0&&kinds.Contains(t.terrain)&&t.owner<0&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();if(spot==null)continue;
   foreach(var n in world.tiles.Where(n=>n.realm==0&&world.Distance(n.x,n.y,spot.x,spot.y)<=3))n.seen=true;world.Add(0,3,spot.x,spot.y+1);world.Reveal();world.camps.Add(new BarbarianCamp{id=id++,x=spot.x,y=spot.y,seen=true});
   isoWidth=192;FocusTile(spot.x,spot.y);yield return Frames(40);yield return Shot(folder,"camp-"+World.TerrainNames[spot.terrain].Replace(' ','-')+".bmp",20);}
  foreach(var n in world.tiles)if(n.realm==0&&n.gateLink==0)n.seen=true;int keepLayer=MiniLayer;isoWidth=96;MiniLayer=7;miniBuilt=-99;yield return Frames(20);miniKeyAlways=true;yield return Frames(10);gateScene=null;yield return CleanShot(folder,"minimap-resources.bmp");miniKeyAlways=false;MiniLayer=keepLayer;// the player's own choice of layer is kept
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (1 Dec 2026): "-hudShot <folder> -animalOnly" lays the seven wild animals (the repainted art) out beside your units
// round the capital and photographs them at the normal zoom and close up, to compare their look and size with the soldiers.
public partial class RealmGame {
 System.Collections.IEnumerator AnimalShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"animal-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  selected=-1;cityId=-1;world.wildlife=true;if(world.animals==null)world.animals=new System.Collections.Generic.List<Animal>();world.animals.Clear();var home=world.cities.First(c=>c.owner==0);
  var free=world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,home.x,home.y)>=1&&world.Distance(t.x,t.y,home.x,home.y)<=3&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink==0&&!world.cities.Any(c=>c.x==t.x&&c.y==t.y)&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).ThenBy(t=>t.x).ToList();
  for(int k=0;k<HomeAnimalKinds&&k<free.Count;k++)world.animals.Add(new Animal{id=99300+k,kind=k,x=free[k].x,y=free[k].y,hp=10});
  if(free.Count>HomeAnimalKinds+1){world.Add(0,2,free[HomeAnimalKinds].x,free[HomeAnimalKinds].y);world.Add(0,8,free[HomeAnimalKinds+1].x,free[HomeAnimalKinds+1].y);}
  if(free.Count>HomeAnimalKinds+2){if(world.dens==null)world.dens=new System.Collections.Generic.List<AnimalDen>();world.dens.Add(new AnimalDen{id=99400,kind=3,x=free[HomeAnimalKinds+2].x,y=free[HomeAnimalKinds+2].y,seen=true});Probe("animals: a den is placed",world.DenAt(free[HomeAnimalKinds+2].x,free[HomeAnimalKinds+2].y)!=null);}
  world.Reveal();Probe("animals: every kind placed in sight",world.animals.Count==HomeAnimalKinds);
  FocusTile(home.x,home.y);isoWidth=128;yield return Frames(60);yield return Shot(folder,"animals-normal.bmp",20);
  isoWidth=192;yield return Frames(30);yield return Shot(folder,"animals-close.bmp",20);
  // Every kind's art loads and is matched (2 Dec 2026), then all seven walk one tile at once and are photographed mid-stride,
  // then all strike at once and are photographed mid-blow.
  for(int k=0;k<HomeAnimalKinds;k++){string why;Probe("animals: "+AnimalCatalog.Names[k]+" has its picture, walk and attack",AnimalArtComplete(k,out why));if(why!="")Debug.Log("PROBE detail: "+why);}
  isoWidth=128;yield return Frames(10);
  foreach(var a in world.animals){for(int d=0;d<6;d++){var n=world.Step(a.x,a.y,World.HexDi[d],World.HexDj[d]);if(n!=null&&!PixelArt.IsWater(n.terrain)&&!World.IsImpassable(n.terrain)&&!world.cities.Any(c=>c.x==n.x&&c.y==n.y)&&!world.animals.Any(b=>b!=a&&b.x==n.x&&b.y==n.y)){a.x=n.x;a.y=n.y;break;}}}
  yield return null;yield return null;Probe("animals: walking after a move",world.animals.Any(a=>AnimalGliding(a.id)));yield return Shot(folder,"animals-walking.bmp",0);
  yield return Frames(90);
  if(world.animalStrikeLog==null)world.animalStrikeLog=new System.Collections.Generic.List<int[]>();
  foreach(var a in world.animals){var to=world.Step(a.x,a.y,World.HexDi[3],World.HexDj[3])??world.Step(a.x,a.y,1,0);if(to!=null)world.animalStrikeLog.Add(new[]{a.id,to.x,to.y});}
  yield return null;Probe("animals: striking",animalStrikes.Count>0);yield return Frames(8);yield return Shot(folder,"animals-striking.bmp",0);
  yield return Frames(90);yield return Shot(folder,"animals-after.bmp",10);Application.Quit();
 }
}
}
