using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The fourteen kingdoms' own soldiers (23 Dec 2026, KingdomUnits.cs): the table, and one check for each signature rule.
// Run with -ruleChecks; rule checks only, not a played game.
public static class KingdomUnitChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Kingdom units: "+what);}
 static World w;static City cap;static Tile spot;static Unit foe;
 static void Realm(int civ,int seed){
  w=World.New(seed,"Kingdom",0,1,1,0,1,2,3,civChoice:-2,hex:true,natives:false,rations:true);w.nations[0].civ=civ;w.nations[1].civ=-1;w.nations[2].civ=-1;w.nationalForces=true;
  cap=w.Found(w.units.First(u=>u.owner==0&&u.type==0));Check(cap!=null,"a capital for the checks");
  spot=w.tiles.Where(t=>t.realm==0&&t.y>6&&t.y<w.Height-6&&w.Distance(t.x,t.y,cap.x,cap.y)==6&&!w.cities.Any(c=>w.Distance(c.x,c.y,t.x,t.y)<=4)).OrderBy(t=>t.y*w.Width+t.x).First();Level();}
 static IEnumerable<Tile> Round(int reach){return w.tiles.Where(t=>t.realm==spot.realm&&w.Distance(t.x,t.y,spot.x,spot.y)<=reach);}
 // Open grassland that nobody owns, three tiles deep, with nobody on it.
 static void Level(){foreach(var t in Round(3).ToList()){t.terrain=0;t.resource=0;t.road=false;t.owner=-1;t.woods=0;t.fort=false;t.farm=false;t.cleared=true;}w.units.RemoveAll(u=>w.Distance(u.x,u.y,spot.x,spot.y)<=3);foe=new Unit{id=-5,owner=1,type=2,hp=10,x=spot.x,y=spot.y};}
 static Tile Next(){return Round(1).First(t=>t!=spot);}
 static Unit Own(string name){var k=KingdomUnits.Of(w.nations[0].civ).First(x=>x.Name==name);var u=w.Add(0,k.Base,spot.x,spot.y);Check(w.UnitName(u)==name,name+" is named on its unit ("+w.UnitName(u)+")");return u;}
 static int A(Unit u){return w.KingdomStrength(u,foe,false);}
 static int D(Unit u){return w.KingdomStrength(u,foe,true);}
 static void Gone(Unit u){w.units.Remove(u);}
 public static void Run(){
  // ---- the table ----
  int count=0;
  foreach(int civ in KingdomUnits.Kingdoms){var l=KingdomUnits.Of(civ);string who=civ<CivilisationCatalog.Names.Length?CivilisationCatalog.Names[civ]:"civilisation "+civ;
   Check(l.Length==5&&l.Select(k=>k.Base).Distinct().Count()==5&&l.Select(k=>k.Name).Distinct().Count()==5,who+" has five units on five different common units");
   foreach(var k in l){count++;int edge=k.Attack+k.Defence+(k.Moves+1)/2;
    Check(k.Base>=2&&k.Base<World.UnitNames.Length&&World.UnitRace[k.Base]==0,k.Name+" stands on a common unit");
    Check(edge>=0&&edge<=2&&(edge>0||k.Rule!=0),k.Name+" has an edge of at most two points ("+edge+")");
    Check((k.Rule==0)==(k.RuleText==""),k.Name+" says its rule and only a rule it has");
    Check(!World.UnitNames.Contains(k.Name),k.Name+" shares no name with a common or race soldier");
    Check(k.Text.StartsWith("Replaces the "+World.UnitNames[k.Base]),k.Name+" says what it replaces ("+k.Text+")");}}
  Check(count==70&&KingdomUnits.Kingdoms.Count()==14,"seventy units for fourteen kingdoms ("+count+")");
  Check(KingdomUnits.Kingdoms.SelectMany(c=>KingdomUnits.Of(c)).Select(k=>k.Name).Distinct().Count()==70,"seventy different names");
  foreach(int civ in KingdomUnits.Kingdoms){var e=CivLore.Of(civ);if(e!=null)Check(KingdomUnits.Of(civ).Any(k=>k.Name==e.Unit&&k.Base==e.UnitBase&&k.Attack==e.UnitAttack&&k.Defence==e.UnitDefence&&k.Moves==e.UnitMoves&&k.Era==e.UnitEra),"the unit "+e.Unit+" had before is one of the five, unchanged");}
  // ---- Azure Crown ----
  Realm(0,601);
  {var common=w.Add(1,7,spot.x,spot.y);Check(w.UnitName(common)=="Spearman"&&w.KingdomUnitOf(common)==null&&w.CivStrength(common,foe,true)==0,"another people's Spearman is a Spearman");Gone(common);
   var u=Own("Harbour Watch");int dry=D(u);int whole=w.Strength(u,foe,true);w.nations[0].civ=-1;int plain=w.Strength(u,foe,true);w.nations[0].civ=0;Check(dry==1&&whole-plain==1,"the Harbour Watch defends 1 better than a Spearman, in the fight itself ("+plain+" > "+whole+")");
   Next().terrain=4;Check(D(u)==2&&A(u)==0,"and 1 more beside water");Gone(u);
   u=Own("Marine Crossbowman");Check(A(u)==2,"a Marine Crossbowman beside water attacks 2 better");Level();Check(A(u)==1,"and 1 better inland");
   Gone(u);u=Own("Admiralty Fusilier");Check(w.KingdomStartMoves(u)==0,"an Admiralty Fusilier inland has the usual movement");Next().terrain=4;Check(w.KingdomStartMoves(u)==2,"and 2 more beginning a turn beside water");
   u.extraMove=w.KingdomStartMoves(u);u.moves=w.MaxMoves(u);Check(u.moves==World.Moves[6]+2&&w.Valid(),"which the save rules accept ("+w.WhyInvalid()+")");Level();Gone(u);
   u=Own("Crown Convoy Escort");Check(A(u)==0&&D(u)==1&&w.MaxMoves(u)==World.Moves[23]+2,"a Crown Convoy Escort: +1 defence, +2 movement");var galley=w.Add(0,13,Next().x,Next().y);Check(A(u)==1,"and +1 attack beside a Galley");Check(w.UnitName(galley)=="Carrack"&&w.MaxMoves(galley)==World.Moves[13]+2,"whose kingdom calls it a Carrack");Gone(galley);Gone(u);}
  // ---- Oasis Sultanate ----
  Realm(1,602);
  {var u=Own("Well Warden");spot.terrain=3;Check(D(u)==1,"a Well Warden on dry desert: +1 defence");Next().terrain=7;Check(D(u)==3,"on desert beside a river: +3");spot.terrain=0;Check(D(u)==1,"beside a river but not on desert: +1");Level();Gone(u);
   u=Own("Dune Rifleman");Check(A(u)==0&&D(u)==1,"a Dune Rifleman off the desert");spot.terrain=3;Check(A(u)==1,"and +1 attack on it");Gone(u);
   u=Own("Astronomer's Battery");int far=w.SightRange(u);spot.terrain=0;Check(far-w.SightRange(u)==1,"an Astronomer's Battery sees a tile further from desert");Gone(u);
   u=Own("Salt Caravan");Check(w.KingdomRouteGold(u)==World.RouteGoldMore&&w.MaxMoves(u)==World.Moves[11]+2,"a Salt Caravan: +2 movement and +2 gold for a route");Gone(u);
   u=Own("Camel Rider");Check(A(u)==1&&D(u)==1,"the Camel Rider as before");Gone(u);}
  // ---- Holy Imperium ----
  Realm(3,603);
  {var u=Own("Pilgrim Militia");int abroad=w.HealAmount(u);spot.owner=0;Check(w.HealAmount(u)-abroad==1,"a Pilgrim Militia heals 1 more inside its borders");Level();Gone(u);
   u=Own("Cathedral Bishop");Check(w.KingdomSermons(0)==1&&w.KingdomPreachReach(u)==2&&w.KingdomSermons(1)==0,"a Cathedral Bishop: one more sermon, from two tiles");Gone(u);
   u=Own("Imperial Grenadier");w.nations[0].founded=0;w.nations[1].founded=1;Check(A(u)==2,"an Imperial Grenadier against another state faith: +2 attack");w.nations[1].founded=0;Check(A(u)==1,"against its own faith: +1");Gone(u);
   u=Own("Cathedral Bombard");Check(A(u)==2&&D(u)==0,"a Cathedral Bombard alone");var p=w.Add(0,15,Next().x,Next().y);Check(D(u)==1,"and +1 defence beside a Priest");Gone(p);Gone(u);u=Own("Templar");Check(D(u)==2,"the Templar as before");Gone(u);}
  // ---- Sahel Empire ----
  Realm(4,604);
  {var u=Own("Tonjon Bowman");Check(A(u)==1,"a Tonjon Bowman against a whole unit");foe.hp=6;Check(A(u)==2,"and against a wounded one");foe.hp=10;Gone(u);
   u=Own("Farari Horseman");Check(A(u)==1&&D(u)==1,"a Farari Horseman on grassland");spot.terrain=3;Check(A(u)==0,"and off it");Level();Gone(u);
   u=Own("Sofa Rifleman");var wood=Next();wood.terrain=1;wood.cleared=false;var other=w.Add(1,6,spot.x,spot.y);Check(w.StepCost(u,spot.x,spot.y,wood)==2&&w.StepCost(other,spot.x,spot.y,wood)>2,"woodland costs a Sofa Rifleman no more than open land ("+w.StepCost(u,spot.x,spot.y,wood)+" against "+w.StepCost(other,spot.x,spot.y,wood)+")");Gone(other);Level();Gone(u);
   u=Own("Gold Road Guard");Check(A(u)==0&&D(u)==2,"a Gold Road Guard alone");var cv=w.Add(0,11,Next().x,Next().y);Check(A(u)==1,"and beside a Caravan");Gone(cv);Gone(u);u=Own("Mandekalu Spearman");Check(A(u)==1,"the Mandekalu Spearman as before");Gone(u);}
  // ---- Hellenic League ----
  Realm(5,605);
  {var u=Own("Peltast");var common=w.Add(1,4,spot.x,spot.y);Check(w.KingdomAfterShot(u,6)==3&&w.KingdomAfterShot(common,6)==0,"a Peltast keeps half its movement after a shot; an Archer none");Gone(common);
   // The shot itself, through the order a player gives.
   w.met[1]=true;w.SetWar(1,true);var mark=w.Add(1,2,Next().x,Next().y);w.Reveal();u.moves=w.MaxMoves(u);int had=u.moves;bool shot=w.Ranged(u,mark.id);Check(shot&&u.moves==had/2&&u.struck==w.turn+1,"a Peltast that shoots keeps half its movement ("+had+" > "+u.moves+"; shot "+shot+", war "+w.AtWar(0,1)+", seen "+w.VisibleTo(0,mark.x,mark.y)+", targets "+w.RangedTargets(u).Count+", result "+w.result+")");w.units.Remove(mark);w.SetWar(1,false);Gone(u);
   u=Own("Hemiolia");Check(w.KingdomAfterStrike(u,10,5)==8&&w.KingdomAfterStrike(u,3,1)==1,"a Hemiolia attacking alone loses 2 movement, not half");Gone(u);
   u=Own("Evzone");Check(D(u)==1,"an Evzone on the level");spot.terrain=2;Check(D(u)==2,"and on hills");Gone(u);u=Own("Academy Gunners");Check(A(u)==2&&D(u)==1,"Academy Gunners on hills");spot.terrain=0;Check(A(u)==1,"and off them");Gone(u);u=Own("Phalanx");Check(D(u)==1,"the Phalanx as before");Gone(u);}
  // ---- Frostpeak Realm ----
  Realm(7,606);
  {var u=Own("Shieldwall Thane");Check(D(u)==1,"a Shieldwall Thane on the level");spot.terrain=5;Check(D(u)==2,"and on a mountain");spot.terrain=0;Gone(u);
   u=Own("Goat Rider");var hill=Next();hill.terrain=2;var other=w.Add(1,8,spot.x,spot.y);Check(w.StepCost(u,spot.x,spot.y,hill)==2&&w.StepCost(other,spot.x,spot.y,hill)>2,"hills cost a Goat Rider no more than open land");Gone(other);Level();Gone(u);
   u=Own("Crossbow Warden");Check(u.type==18&&A(u)==1&&D(u)==1&&w.UnitNameFor(0,4)=="Archer","the Crossbow Warden now stands in the Crossbowman's place, and Frostpeak's Archer is an Archer");Gone(u);
   u=Own("Frostpeak Bombard");Check(A(u)==1,"a Frostpeak Bombard against a unit in the open");foe.fortified=true;Check(A(u)==2,"and against a fortified one");foe.fortified=false;Gone(u);
   u=Own("Ironhold Guard");Check(A(u)==0&&D(u)==2,"an Ironhold Guard");foe.type=9;Check(A(u)==1,"and against a siege engine");foe.type=2;Gone(u);}
  // ---- Aurelian Republic ----
  Realm(8,607);
  {var u=Own("Velite");Check(D(u)==0,"a Velite against a man on foot");foe.type=8;Check(D(u)==1,"and against a rider");foe.type=2;Gone(u);
   Check(w.KingdomUnitOf(0,2)==null&&w.UnitNameFor(0,2)=="Warrior","no Legionaries in the Dawn Age");for(int i=0;i<TechnologyCatalog.Count;i++)if(TechnologyCatalog.Eras[i]==0)w.nations[0].tech[i]=true;w.tech=w.nations[0].tech;
   u=Own("Legionary");Check(A(u)==1&&D(u)==1,"Legionaries from the Classical Age");Gone(u);
   u=Own("Scorpio Battery");Check(A(u)==2,"a Scorpio Battery against a unit in the open");foe.x=cap.x;foe.y=cap.y;Check(A(u)==1,"and against one in a town");foe.x=spot.x;foe.y=spot.y;Gone(u);
   u=Own("Praetorian Fusilier");Check(D(u)==1,"a Praetorian Fusilier away from the capital");u.x=cap.x;u.y=cap.y;Check(D(u)==2,"and in it");Gone(u);
   u=Own("Consular Cavalry");Check(A(u)==1&&D(u)==1,"Consular Cavalry alone");var foot=w.Add(0,2,Next().x,Next().y);Check(D(u)==2,"and beside a foot soldier");Gone(foot);var horse=w.Add(0,8,Next().x,Next().y);Check(D(u)==1,"another rider does not count");Gone(horse);Gone(u);}
  // ---- Lutetian Empire ----
  Realm(9,608);
  {var u=Own("Fleurmont Archer");Check(A(u)==1,"a Fleurmont Archer alone");var horse=w.Add(0,8,Next().x,Next().y);Check(A(u)==2,"and beside a rider");
   var bat=Own("Lucien's Grand Battery");Check(A(bat)==3,"Lucien's Grand Battery beside a rider");Gone(horse);Check(A(bat)==2,"and alone");Gone(bat);Gone(u);
   u=Own("Lucienne Cuirassier");Check(A(u)==2,"a Lucienne Cuirassier's first attack of the turn");u.struck=w.turn+1;Check(A(u)==1,"and its second");u.struck=w.turn;Check(A(u)==2,"and next turn its first again");Gone(u);
   u=Own("Gendarme");Check(w.KingdomArms(0,5,110)==121&&w.KingdomArms(1,5,110)==110&&w.ArmsPrice(null,0,5)>World.UnitCosts[5],"a Gendarme costs a tenth more arms");Gone(u);
   Check(w.KingdomVeteran(0,6)&&!w.KingdomVeteran(0,5)&&!w.KingdomVeteran(1,6),"the Grenadier of the Guard is raised a Veteran");}
  // ---- Rising Isles ----
  Realm(10,609);
  {var u=Own("Yumi Bowman");Check(A(u)==1,"a Yumi Bowman on the level");spot.terrain=2;Check(A(u)==2,"and on a hill");spot.terrain=0;Gone(u);
   u=Own("Atakebune");foe.type=14;Check(A(u)==1&&D(u)==1,"an Atakebune against a ship beside land");foreach(var t in Round(3))t.terrain=4;Check(A(u)==0,"and against one in open water");foe.type=2;Level();Gone(u);
   u=Own("Teppo Ashigaru");Check(A(u)==1,"one Teppo Ashigaru");var two=Own("Teppo Ashigaru");Check(A(u)==2,"and two together");Gone(two);Gone(u);Check(w.KingdomVeteran(0,22),"the Shogun's Horse Guard is raised a Veteran");u=Own("Samurai");Check(A(u)==2,"the Samurai as before");Gone(u);}
  // ---- Steppe Horde ----
  Realm(11,610);
  {var u=Own("Steppe Outrider");int near=w.SightRange(u);spot.terrain=3;Check(near-w.SightRange(u)==1,"a Steppe Outrider sees a tile further from grassland");spot.terrain=0;Gone(u);
   u=Own("Mangudai");Check(w.KingdomAfterShot(u,6)==3,"a Mangudai keeps half its movement after a shot");Gone(u);
   u=Own("Steppe Carbineer");int loose=w.Strength(u,foe,true);u.fortified=true;Check(w.KingdomNoFortify(u)&&w.Strength(u,foe,true)==loose,"a Steppe Carbineer gains nothing from fortifying");{var fb=new Unit{owner=1,type=21,hp=10,x=spot.x,y=spot.y};w.nations[1].civ=7;Check(w.KingdomStrength(fb,u,false)==1,"and is never counted as fortified by a Frostpeak Bombard");w.nations[1].civ=-1;}Gone(u);
   u=Own("Grassland Trebuchet");Check(A(u)==1,"a Grassland Trebuchet on grassland");spot.terrain=3;Check(A(u)==0,"and off it");spot.terrain=0;Gone(u);u=Own("Keshig");Check(A(u)==1&&D(u)==1,"the Keshig as before");Gone(u);}
  // ---- Northmarch Kingdom ----
  Realm(12,611);
  {var u=Own("Northmarch Berserker");Check(A(u)==2&&D(u)==-1,"a Northmarch Berserker: +2 attack, -1 defence");u.hp=4;Check(A(u)==3,"and +1 more below half health");Gone(u);
   int before=w.BudgetDetail(0).army;u=Own("Huscarl");var plain=w.Add(0,7,cap.x,cap.y);w.units.Remove(u);int one=w.BudgetDetail(0).army;w.units.Remove(plain);w.units.Add(u);u.x=cap.x;u.y=cap.y;Check(w.KingdomUpkeep(0)==1,"a Huscarl costs 1 gold more a turn");u.x=spot.x;u.y=spot.y;Gone(u);
   u=Own("Northmarch Jaeger");var wood=Next();wood.terrain=1;wood.cleared=false;Check(w.StepCost(u,spot.x,spot.y,wood)==2,"woodland costs a Northmarch Jaeger no more than open land");Level();Gone(u);
   u=Own("Jarl's Privateer");int gold=w.nations[0].gold;w.KingdomStruck(u,new Unit{owner=1,type=14,hp=0});Check(w.nations[0].gold-gold==World.PrivateerGold,"a Jarl's Privateer takes 5 gold from a warship it sinks");w.KingdomStruck(u,new Unit{owner=1,type=14,hp=3});w.KingdomStruck(u,new Unit{owner=1,type=13,hp=0});Check(w.nations[0].gold-gold==World.PrivateerGold,"and nothing from one still afloat or from a transport");w.KingdomSank(u,new Unit{owner=1,type=23,hp=0});Check(w.nations[0].gold-gold==2*World.PrivateerGold,"and is paid for a warship that dies attacking it");Gone(u);}
  // ---- Sunspire Emirate ----
  Realm(13,612);
  {var u=Own("Sunspire Archer");Check(D(u)==0&&A(u)==1,"a Sunspire Archer off the desert");spot.terrain=3;Check(D(u)==1,"and on it");spot.terrain=0;Gone(u);
   u=Own("Dawn Lancer");Check(w.KingdomStartMoves(u)==0,"a Dawn Lancer off the road");spot.road=true;Check(w.KingdomStartMoves(u)==2,"and beginning a turn on one");spot.road=false;Gone(u);
   u=Own("Naffatun");Check(A(u)==1,"a Naffatun against a unit in the open");foe.x=cap.x;foe.y=cap.y;Check(A(u)==2,"and against one in a town");foe.x=spot.x;foe.y=spot.y;Gone(u);
   u=Own("Brasswell Musketeer");Check(w.KingdomUpkeep(0)==0,"a Brasswell Musketeer abroad costs the usual");spot.owner=0;Check(w.KingdomUpkeep(0)==-1,"and 1 gold less at home");spot.owner=-1;Gone(u);
   u=Own("Lantern Fleet Escort");Check(A(u)==0,"a Lantern Fleet Escort far from any town");u.x=cap.x;u.y=cap.y;Check(A(u)==1,"and near one");Gone(u);}
  // ---- Lionmarch Kingdom ----
  Realm(14,613);
  {var u=Own("Yeoman Militia");Check(D(u)==1,"a Yeoman Militia standing");u.fortified=true;Check(D(u)==2,"and fortified");Gone(u);
   u=Own("Lionmarch Longbowman");Check(A(u)==1,"a Lionmarch Longbowman against foot");foe.type=5;Check(A(u)==2,"and against riders");foe.type=2;Gone(u);
   u=Own("Pride Knight");Check(A(u)==1,"a Pride Knight abroad");spot.owner=0;Check(A(u)==2,"and attacking from its own land");spot.owner=-1;Gone(u);
   u=Own("Redcoat Line");Check(D(u)==1,"a Redcoat Line alone");var mate=w.Add(0,2,Next().x,Next().y);Check(D(u)==2,"and with a soldier beside it");Gone(mate);Gone(u);
   u=Own("Lion Banner Pikeman");Check(A(u)==1&&D(u)==1,"a Lion Banner Pikeman alone");var p=w.Add(0,15,Next().x,Next().y);Check(D(u)==2,"and beside a Priest");Gone(p);Gone(u);}
  // ---- Zarevan Crown ----
  Realm(FantasyKingdoms.First,614);
  {var u=Own("Sun Throne Archer");Check(A(u)==1,"a Sun Throne Archer in the field");u.x=cap.x;u.y=cap.y;Check(A(u)==1,"in a town without Gardens");cap.buildings.Add(World.GardensBuilding);Check(A(u)==2,"and in one with them");Gone(u);
   u=Own("Gilded Lancer");spot.road=true;Check(w.KingdomStartMoves(u)==2&&A(u)==1,"a Gilded Lancer beginning a turn on a road");spot.road=false;Gone(u);
   u=Own("Silk and Dye Caravan");Check(w.KingdomRouteGold(u)==2,"a Silk and Dye Caravan: +2 gold for a route");Gone(u);
   u=Own("Peacock Guard");Check(A(u)==1&&D(u)==1,"a Peacock Guard");spot.resource=World.SilkResource;Check(D(u)==2,"on silk");spot.resource=World.DyeResource;Check(D(u)==2,"and on dyes");spot.resource=0;Gone(u);u=Own("Lion Guard");Check(A(u)==1&&D(u)==1,"the Lion Guard as before");Gone(u);}
 }
}
}
