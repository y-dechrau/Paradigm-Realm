using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Five soldiers of their own for each of the fourteen Earth kingdoms (owner order, 23 Dec 2026: "Rules now, art later";
// Unity/Design/Kingdom-Units-2026-12-23). A kingdom's unit IS its common unit in the save and in every rule that asks a unit
// type: it is only named, strengthened and given one signature rule by its owner's kingdom. No unit type number is new, so a
// kingdom unit is drawn and animated as its common unit until its own art is made.
// Movement is in the game's own points (an open tile costs 2), as the older unique units' texts count it.
public sealed class KingdomUnit {
 public string Name,RuleText="";public int Base,Era,Attack,Defence,Moves,Rule;
 // "Replaces the Spearman: +1 defence. Beside water: +1 defence more."
 public string Text{get{var p=new List<string>();if(Attack!=0)p.Add((Attack>0?"+":"")+Attack+" attack");if(Defence!=0)p.Add((Defence>0?"+":"")+Defence+" defence");if(Moves!=0)p.Add((Moves>0?"+":"")+Moves+" movement");
  return "Replaces the "+World.UnitNames[Base]+(Era>0?" from the "+TechnologyCatalog.EraNames[Era]:"")+(p.Count>0?": "+string.Join(", ",p.ToArray()):"")+"."+(RuleText!=""?" "+RuleText:"");}}
}
public static class KingdomUnits {
 // The signature rules. Each is one case in World's hooks below and one check in KingdomUnitChecks.
 public const int None=0,CoastDefence=1,CoastAttack=2,CoastStart=3,BesideTransport=4,DesertRiver=5,RouteGold=6,DesertAttack=7,DesertSight=8,
  HealsAtHome=9,Bishop=10,OtherFaith=11,BesidePriest=12,Wounded=13,GrassAttack=14,Woodsman=15,BesideCaravan=16,ShootAndMove=17,StrikeAndSail=18,
  HillDefence=19,HillAttack=20,HighDefence=21,HillWalker=22,AgainstFortified=23,AgainstSiege=24,ShieldFromRiders=25,OpenField=26,BesideCapital=27,
  BesideFoot=28,BesideRiders=29,Charge=30,Dearer=31,Veteran=32,HighGroundShot=33,ShipsBesideLand=34,Massed=35,GrassSight=36,NoFortify=37,
  GrassShot=38,Wrath=39,Upkeep=40,Privateer=41,DesertDefence=42,RoadStart=43,TownBurner=44,CheapAtHome=45,NearTown=46,FortifiedMore=47,
  AgainstRiders=48,FromOwnLand=49,Shoulder=50,BesideGardens=51,SilkAndDye=52;
 static KingdomUnit U(string name,int unit,int a,int d,int m,int rule=None,string text="",int era=0){return new KingdomUnit{Name=name,Base=unit,Attack=a,Defence=d,Moves=m,Rule=rule,RuleText=text,Era=era};}
 static readonly Dictionary<int,KingdomUnit[]> table=new Dictionary<int,KingdomUnit[]>{
  {0,new[]{U("Harbour Watch",7,0,1,0,CoastDefence,"Beside water: +1 defence more."),U("Carrack",13,0,1,2),
   U("Marine Crossbowman",18,1,0,0,CoastAttack,"Beside water: +1 attack more."),U("Admiralty Fusilier",6,1,0,0,CoastStart,"+2 movement on a turn it begins beside water."),
   U("Crown Convoy Escort",23,0,1,2,BesideTransport,"+1 attack beside one of your Boats or Galleys.")}},
  {1,new[]{U("Well Warden",7,0,1,0,DesertRiver,"On desert beside a river: +2 defence more."),U("Camel Rider",8,1,1,0),
   U("Salt Caravan",11,0,0,2,RouteGold,"+2 gold when it founds a trade route."),U("Dune Rifleman",6,0,1,0,DesertAttack,"+1 attack while it stands on desert."),
   U("Astronomer's Battery",21,1,0,2,DesertSight,"Sees one tile further from desert.")}},
  {3,new[]{U("Pilgrim Militia",2,0,1,0,HealsAtHome,"Heals 1 more each turn inside your borders."),U("Cathedral Bishop",15,0,0,0,Bishop,"Three sermons, not two, and preaches from two tiles away."),
   U("Templar",5,0,2,0),U("Imperial Grenadier",6,1,0,0,OtherFaith,"+1 attack against a people of another state faith."),
   U("Cathedral Bombard",21,2,0,0,BesidePriest,"+1 defence beside one of your Priests.")}},
  {4,new[]{U("Mandekalu Spearman",7,1,0,0),U("Tonjon Bowman",4,1,0,0,Wounded,"Poisoned arrows: +1 attack against a wounded unit."),
   U("Farari Horseman",5,0,1,0,GrassAttack,"+1 attack while it stands on savanna or grassland."),U("Sofa Rifleman",6,0,0,2,Woodsman,"Woodland costs it no extra movement."),
   U("Gold Road Guard",17,0,2,0,BesideCaravan,"+1 attack beside one of your Caravans.")}},
  {5,new[]{U("Peltast",4,0,0,2,ShootAndMove,"Javelins: keeps half its movement after it shoots."),U("Phalanx",7,0,1,0),
   U("Hemiolia",14,0,0,2,StrikeAndSail,"Attacking alone it loses only 2 movement, not half."),U("Evzone",6,0,1,0,HillDefence,"On hills: +1 defence more."),
   U("Academy Gunners",21,1,1,0,HillAttack,"+1 attack while it stands on hills.")}},
  {7,new[]{U("Shieldwall Thane",2,0,1,0,HighDefence,"On hills and mountains: +1 defence more."),U("Goat Rider",8,0,1,0,HillWalker,"Hills cost it no extra movement."),
   U("Crossbow Warden",18,1,1,0),U("Frostpeak Bombard",21,1,0,0,AgainstFortified,"+1 attack against a fortified unit."),
   U("Ironhold Guard",38,0,2,0,AgainstSiege,"+1 attack against siege engines.")}},
  {8,new[]{U("Velite",4,0,0,2,ShieldFromRiders,"Skirmisher: +1 defence when a rider attacks."),U("Legionary",2,1,1,0,None,"",1),
   U("Scorpio Battery",9,1,0,0,OpenField,"+1 attack against a unit outside any town."),U("Praetorian Fusilier",6,0,1,0,BesideCapital,"In or beside your capital: +1 defence more."),
   U("Consular Cavalry",22,1,1,0,BesideFoot,"+1 defence beside one of your foot soldiers.")}},
  {9,new[]{U("Fleurmont Archer",4,1,0,0,BesideRiders,"+1 attack beside one of your riders."),U("Lucienne Cuirassier",22,1,0,0,Charge,"Charge: +1 attack more on its first attack each turn."),
   U("Gendarme",5,1,1,0,Dearer,"Costs a tenth more arms."),U("Grenadier of the Guard",6,1,0,0,Veteran,"Raised as a Veteran."),
   U("Lucien's Grand Battery",39,2,0,0,BesideRiders,"+1 attack beside one of your riders.")}},
  {10,new[]{U("Yumi Bowman",4,1,0,0,HighGroundShot,"+1 attack while it stands on hills or in woodland."),U("Samurai",7,2,0,0),
   U("Atakebune",14,0,1,0,ShipsBesideLand,"+1 attack against a ship that lies beside land."),U("Teppo Ashigaru",20,1,0,0,Massed,"+1 attack with another Teppo Ashigaru on its tile."),
   U("Shogun's Horse Guard",22,1,0,2,Veteran,"Raised as a Veteran.")}},
  {11,new[]{U("Steppe Outrider",3,0,0,2,GrassSight,"Sees one tile further from grassland or dry steppe."),U("Keshig",8,1,1,0),
   U("Mangudai",4,0,0,2,ShootAndMove,"Keeps half its movement after it shoots."),U("Steppe Carbineer",22,0,0,2,NoFortify,"Never fortifies."),
   U("Grassland Trebuchet",19,0,0,2,GrassShot,"+1 attack while it stands on grassland or dry steppe.")}},
  {12,new[]{U("Northmarch Berserker",2,2,-1,0,Wrath,"Below half health: +1 attack more."),U("Huscarl",7,1,1,0,Upkeep,"Costs 1 gold more a turn to keep."),
   U("Longship",14,1,0,2),U("Northmarch Jaeger",6,0,0,2,Woodsman,"Woodland costs it no extra movement."),
   U("Jarl's Privateer",23,1,0,2,Privateer,"5 gold for each enemy warship it sinks.")}},
  {13,new[]{U("Sunspire Archer",4,1,0,0,DesertDefence,"+1 defence on desert."),U("Dawn Lancer",8,1,0,0,RoadStart,"+2 movement on a turn it begins on a road."),
   U("Naffatun",9,1,0,0,TownBurner,"Fire pots: +1 attack against a unit in a town."),U("Brasswell Musketeer",20,0,1,0,CheapAtHome,"Costs 1 gold less a turn to keep inside your borders."),
   U("Lantern Fleet Escort",23,0,1,2,NearTown,"+1 attack within two tiles of one of your towns.")}},
  {14,new[]{U("Yeoman Militia",2,0,1,0,FortifiedMore,"Fortified: +1 defence more."),U("Lionmarch Longbowman",4,1,0,0,AgainstRiders,"Volley: +1 attack against riders."),
   U("Pride Knight",5,1,0,0,FromOwnLand,"+1 attack when it attacks from your own land."),U("Redcoat Line",6,0,1,0,Shoulder,"+1 defence with another of your soldiers on or beside its tile."),
   U("Lion Banner Pikeman",17,1,1,0,BesidePriest,"+1 defence beside one of your Priests.")}},
  {FantasyKingdoms.First,new[]{U("Sun Throne Archer",4,1,0,0,BesideGardens,"+1 attack in or beside one of your towns with Gardens."),U("Lion Guard",7,1,1,0),
   U("Gilded Lancer",5,1,0,0,RoadStart,"+2 movement on a turn it begins on a road."),U("Silk and Dye Caravan",11,0,0,2,RouteGold,"+2 gold when it founds a trade route."),
   U("Peacock Guard",20,1,1,0,SilkAndDye,"+1 defence on a tile with silk or dyes.")}}};
 public static KingdomUnit[] Of(int civ){KingdomUnit[] l;return table.TryGetValue(civ,out l)?l:null;}
 public static IEnumerable<int> Kingdoms{get{return table.Keys;}}
 public static KingdomUnit For(int civ,int type){var l=Of(civ);if(l!=null)foreach(var k in l)if(k.Base==type)return k;return null;}
}
public partial class World {
 public const int SilkResource=57,DyeResource=64,GardensBuilding=33,PrivateerGold=5,RouteGoldMore=2;
 // The kingdom unit that stands in the place of this common unit for this owner now, or null.
 public KingdomUnit KingdomUnitOf(int owner,int type){if(owner<0||owner>=civCount)return null;var k=KingdomUnits.For(nations[owner].civ,type);return k!=null&&(k.Era<=0||Era(owner)>=k.Era)?k:null;}
 public KingdomUnit KingdomUnitOf(Unit u){return u==null?null:KingdomUnitOf(u.owner,u.type);}
  // What the kingdom adds to the common unit's attack (0), defence (1) or movement (2), for screens.
 public int KingdomEdge(int owner,int type,int which){var k=KingdomUnitOf(owner,type);return k==null?0:which==0?k.Attack:which==1?k.Defence:k.Moves;}
 public int KingdomRule(Unit u){var k=KingdomUnitOf(u);return k==null?0:k.Rule;}
 bool OwnBeside(Unit u,Func<Unit,bool> which,bool sameTileOnly=false){foreach(var a in units)if(a.id!=u.id&&a.owner==u.owner&&which(a)&&(sameTileOnly?a.x==u.x&&a.y==u.y:Distance(a.x,a.y,u.x,u.y)<=1))return true;return false;}
 bool RiverBeside(Tile t){if(t==null)return false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n.terrain==7)return true;}return false;}
 bool LandBeside(Tile t){if(t==null)return false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&!IsWater(n.terrain))return true;}return false;}
 static bool FootSoldier(int type){return Power[type]>0&&!IsNaval(type)&&!Mounted(type)&&!IsSiege(type)&&type!=TankUnit;}
 // What the signature rule adds to this unit's attack or defence here and now. Read by Strength (through CivStrength), so
 // previews, rivals and the fight itself all see the same number.
 public int KingdomStrength(Unit u,Unit enemy,bool defending){
  var k=KingdomUnitOf(u);if(k==null)return 0;int s=defending?k.Defence:k.Attack;var here=At(u.x,u.y);if(here==null)return s;var foe=enemy!=null?At(enemy.x,enemy.y):null;
  switch(k.Rule){
   case KingdomUnits.CoastDefence:if(defending&&NextToWater(here))s++;break;
   case KingdomUnits.CoastAttack:if(!defending&&NextToWater(here))s++;break;
   case KingdomUnits.BesideTransport:if(!defending&&OwnBeside(u,a=>CargoSpace(a.type)>0))s++;break;
   case KingdomUnits.DesertRiver:if(defending&&here.terrain==3&&RiverBeside(here))s+=2;break;
   case KingdomUnits.DesertAttack:if(!defending&&here.terrain==3)s++;break;
   case KingdomUnits.DesertDefence:if(defending&&here.terrain==3)s++;break;
   case KingdomUnits.OtherFaith:if(!defending&&enemy!=null&&enemy.owner<civCount){int mine=StateReligion(u.owner),theirs=StateReligion(enemy.owner);if(mine>=0&&theirs>=0&&mine!=theirs)s++;}break;
   case KingdomUnits.BesidePriest:if(defending&&OwnBeside(u,a=>a.type==PriestUnit))s++;break;
   case KingdomUnits.Wounded:if(!defending&&enemy!=null&&enemy.hp<10)s++;break;
   case KingdomUnits.GrassAttack:if(!defending&&(here.terrain==16||here.terrain==0))s++;break;
   case KingdomUnits.BesideCaravan:if(!defending&&OwnBeside(u,a=>a.type==11))s++;break;
   case KingdomUnits.HillDefence:if(defending&&here.terrain==2)s++;break;
   case KingdomUnits.HillAttack:if(!defending&&here.terrain==2)s++;break;
   case KingdomUnits.HighDefence:if(defending&&(here.terrain==2||here.terrain==5))s++;break;
   case KingdomUnits.AgainstFortified:if(!defending&&enemy!=null&&enemy.fortified&&!KingdomNoFortify(enemy))s++;break;
   case KingdomUnits.AgainstSiege:if(!defending&&enemy!=null&&IsSiege(enemy.type))s++;break;
   case KingdomUnits.ShieldFromRiders:if(defending&&enemy!=null&&Mounted(enemy.type))s++;break;
   case KingdomUnits.OpenField:if(!defending&&enemy!=null&&!cities.Any(c=>c.x==enemy.x&&c.y==enemy.y))s++;break;
   case KingdomUnits.TownBurner:if(!defending&&enemy!=null&&cities.Any(c=>c.x==enemy.x&&c.y==enemy.y))s++;break;
   case KingdomUnits.BesideCapital:if(defending){var cap=CapitalOf(u.owner);if(cap!=null&&Distance(cap.x,cap.y,u.x,u.y)<=1)s++;}break;
   case KingdomUnits.BesideFoot:if(defending&&OwnBeside(u,a=>FootSoldier(a.type)))s++;break;
   case KingdomUnits.BesideRiders:if(!defending&&OwnBeside(u,a=>Mounted(a.type)))s++;break;
   case KingdomUnits.Charge:if(!defending&&u.struck!=turn+1)s++;break;
   case KingdomUnits.HighGroundShot:if(!defending&&(here.terrain==2||Wooded(here)))s++;break;
   case KingdomUnits.ShipsBesideLand:if(!defending&&enemy!=null&&IsNaval(enemy.type)&&LandBeside(foe))s++;break;
   case KingdomUnits.Massed:if(!defending&&OwnBeside(u,a=>a.type==u.type,true))s++;break;
   case KingdomUnits.GrassShot:if(!defending&&(here.terrain==0||here.terrain==20))s++;break;
   case KingdomUnits.Wrath:if(!defending&&u.hp<5)s++;break;
   case KingdomUnits.NearTown:if(!defending&&cities.Any(c=>c.owner==u.owner&&Distance(c.x,c.y,u.x,u.y)<=2))s++;break;
   case KingdomUnits.FortifiedMore:if(defending&&u.fortified)s++;break;
   case KingdomUnits.AgainstRiders:if(!defending&&enemy!=null&&Mounted(enemy.type))s++;break;
   case KingdomUnits.FromOwnLand:if(!defending&&here.owner==u.owner)s++;break;
   case KingdomUnits.Shoulder:if(defending&&OwnBeside(u,a=>Power[a.type]>0&&!IsNaval(a.type)))s++;break;
   case KingdomUnits.BesideGardens:if(!defending&&cities.Any(c=>c.owner==u.owner&&Distance(c.x,c.y,u.x,u.y)<=1&&HasBuilding(c,GardensBuilding)))s++;break;
   case KingdomUnits.SilkAndDye:if(defending&&(here.resource==SilkResource||here.resource==DyeResource))s++;break;}
  return s;}
 // Movement: woodland or hills at the cost of open land.
 public bool KingdomEasyStep(Unit u,Tile t){int r=KingdomRule(u);return r==KingdomUnits.Woodsman?Wooded(t.terrain):r==KingdomUnits.HillWalker&&t.terrain==2;}
 // The movement a unit is given for this turn by where it begins it (kept on the unit, so its movement is never above its limit).
 public int KingdomStartMoves(Unit u){var t=At(u.x,u.y);if(t==null)return 0;switch(KingdomRule(u)){case KingdomUnits.CoastStart:return NextToWater(t)?2:0;case KingdomUnits.RoadStart:return Paved(t)?2:0;}return 0;}
 public int KingdomSight(Unit u,Tile here){if(here==null)return 0;switch(KingdomRule(u)){case KingdomUnits.DesertSight:return here.terrain==3?1:0;case KingdomUnits.GrassSight:return here.terrain==0||here.terrain==20?1:0;}return 0;}
 public int KingdomHeal(Unit u){var t=At(u.x,u.y);return KingdomRule(u)==KingdomUnits.HealsAtHome&&t!=null&&t.owner==u.owner?1:0;}
 public bool KingdomNoFortify(Unit u){return KingdomRule(u)==KingdomUnits.NoFortify;}
 // Movement left after a blow struck alone, or after a shot.
 public int KingdomAfterStrike(Unit u,int movesBefore,int usual){return KingdomRule(u)==KingdomUnits.StrikeAndSail?Math.Max(usual,movesBefore-2):usual;}
 public int KingdomAfterShot(Unit u,int movesBefore){return KingdomRule(u)==KingdomUnits.ShootAndMove?movesBefore/2:0;}
 // Called once a real blow has been struck (never from a preview): the charge is spent and a privateer is paid.
 public void KingdomStruck(Unit attacker,Unit defender){
  if(attacker==null)return;attacker.struck=turn+1;
  KingdomSank(attacker,defender);}
 // A privateer is paid for a warship it sinks, whether it struck first or was struck.
 public void KingdomSank(Unit victor,Unit sunk){if(victor==null||sunk==null||sunk.hp>0||!IsWarship(sunk.type)||KingdomRule(victor)!=KingdomUnits.Privateer)return;nations[victor.owner].gold+=PrivateerGold;if(victor.owner==0){gold=nations[0].gold;Note("Your "+UnitName(victor)+" took "+PrivateerGold+" gold from the wreck.");}}
 public bool KingdomVeteran(int owner,int type){var k=KingdomUnitOf(owner,type);return k!=null&&k.Rule==KingdomUnits.Veteran;}
 public int KingdomArms(int owner,int type,int cost){var k=KingdomUnitOf(owner,type);return k!=null&&k.Rule==KingdomUnits.Dearer?cost+(cost+9)/10:cost;}
 public int KingdomRouteGold(Unit u){return KingdomRule(u)==KingdomUnits.RouteGold?RouteGoldMore:0;}
 public int KingdomSermons(int owner){var k=KingdomUnitOf(owner,PriestUnit);return k!=null&&k.Rule==KingdomUnits.Bishop?1:0;}
 public int KingdomPreachReach(Unit u){return KingdomRule(u)==KingdomUnits.Bishop?2:1;}
 // Gold a turn the kingdom's units add to (or take from) the army's upkeep.
 public int KingdomUpkeep(int owner){if(owner<0||owner>=civCount)return 0;{var l=KingdomUnits.Of(nations[owner].civ);if(l==null||!l.Any(k=>k.Rule==KingdomUnits.Upkeep||k.Rule==KingdomUnits.CheapAtHome))return 0;}int g=0;foreach(var u in units)if(u.owner==owner){int r=KingdomRule(u);if(r==KingdomUnits.Upkeep)g++;else if(r==KingdomUnits.CheapAtHome&&AtHome(u))g--;}return g;}
 // One line for a card or a hover: what this people's unit is and does ("" for a common unit).
 public string KingdomLine(int owner,int type){var k=KingdomUnitOf(owner,type);return k==null?"":k.Name+". "+k.Text;}
 public static string KingdomRoster(int civ){var l=KingdomUnits.Of(civ);return l==null?"":string.Join(", ",l.Select(k=>k.Name).ToArray());}
}
}
