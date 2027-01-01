using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Stage two of the soldiers proposal (owner order, 21 Dec 2026; Unity/Design/Military-Units-2026-12-21, section 4): the elves,
// orcs and dwarves that live on the home map fight in their own way. Fourteen soldiers appended after the Frigate:
//  elves 24 Greenwood Bow, 25 Stag Rider, 26 Wild Hunt, 27 Mist-Singer; orcs 28 Warband, 29 Wolf Rider, 30 Berserker,
//  31 Arena Champion, 32 War Drummer; dwarves 33 Hearthguard, 34 Sapper, 35 War Wagon, 36 Forge Bombard, 37 Runesmith.
// A people raises its race's soldier in the place of a common one (SwapFor) or does without (-1); a people's own written unit
// (CivEntry.UnitBase) keeps its common soldier. Everything that asks "may this people have that soldier" goes through Barred.
public partial class World {
 public const int GreenwoodBowUnit=24,StagRiderUnit=25,WildHuntUnit=26,MistSingerUnit=27,WarbandUnit=28,WolfRiderUnit=29,BerserkerUnit=30,ArenaChampionUnit=31,WarDrummerUnit=32,HearthguardUnit=33,SapperUnit=34,WarWagonUnit=35,ForgeBombardUnit=36,RunesmithUnit=37;
 public const int KennelBuilding=49,DeerResource=43,StagsPerSource=2,WolvesPerKennel=2,SapTurns=3,EliteRank=2;
 // Whose soldier a unit type is: 0 anyone's, else SpeciesPeoples.Elves (1), Orcs (2) or Dwarves (7).
 public static readonly int[] UnitRace={0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0, 0,0,0,0,0,0,0,0, 1,1,1,1, 2,2,2,2,2, 7,7,7,7,7, 0,0,0,0,0};
 // The race of the player's people, for texts that have no world to ask (technology benefits). Set by SyncLandSkin.
 public static int ViewerRace;public static bool ViewerHushed;/* the player has seen the Hushed Land (HushedLand.cs) */public static System.Collections.Generic.List<int> ViewerLearned;
 public static string RaceWord(int race){return race==SpeciesPeoples.Elves?"elves":race==SpeciesPeoples.Orcs?"orcs":race==SpeciesPeoples.Dwarves?"dwarves":"kingdoms";}
 // Elves, orcs and dwarves of the home map only: the peoples of the locked worlds keep the common soldiers.
 public int RaceOf(int owner){if(owner<0||owner>=civCount||nations[owner].civ<0||IsNativeNation(owner))return 0;return CivilisationCatalog.FantasySpeciesOf(nations[owner].civ);}
 // What a race fields in the place of a common soldier: the same type, its own, or -1 for none.
 public static int SwapFor(int race,int type){
  if(race==SpeciesPeoples.Elves)switch(type){case 4:case CrossbowmanUnit:return GreenwoodBowUnit;case 8:case 5:case CavalryUnit:return StagRiderUnit;case 10:return MistSingerUnit;case BombardUnit:case FieldArtilleryUnit:return -1;}
  if(race==SpeciesPeoples.Orcs)switch(type){case 2:case SwordsmanUnit:return WarbandUnit;case 8:return WolfRiderUnit;case 10:return WarDrummerUnit;case CrossbowmanUnit:return -1;}
  if(race==SpeciesPeoples.Dwarves)switch(type){case SwordsmanUnit:return HearthguardUnit;case 8:case 5:case CavalryUnit:return WarWagonUnit;case TrebuchetUnit:case BombardUnit:return ForgeBombardUnit;case 10:return RunesmithUnit;}
  return type;}
 public int Fielded(int owner,int type){if(type<0)return type;int race=RaceOf(owner);if(race==0)return type;var e=Civ(owner);if(e!=null&&e.UnitBase==type)return type;return SwapFor(race,type);}
 public bool Barred(int owner,int type){if(type<0||type>=UnitRace.Length)return false;if(UnitRace[type]!=0)return UnitRace[type]!=RaceOf(owner)&&!Learned(owner,type);return Fielded(owner,type)!=type;}
 public string RaceReason(int owner,int type){if(!Barred(owner,type))return "";if(UnitRace[type]!=0)return "Only the "+RaceWord(UnitRace[type])+" raise the "+UnitNames[type]+"."+LearnHint(owner,type);int f=Fielded(owner,type);return f<0?"Your people do not field the "+UnitNames[type]+".":"Your people raise the "+UnitNames[f]+" in its place.";}
 // Elites are made, not raised: the refit of a formation that has reached Elite rank.
 public static bool PromotedOnly(int type){return type==WildHuntUnit||type==BerserkerUnit;}
 public static int EliteOf(int type){return type==StagRiderUnit?WildHuntUnit:type==WarbandUnit?BerserkerUnit:-1;}
 public static bool IsHealer(int type){return type==10||type==MistSingerUnit||type==RunesmithUnit;}
 public int EliteTarget(Unit u){if(u==null)return -1;int t=EliteOf(u.type);if(t<0||Barred(u.owner,t)||u.promotion<EliteRank||UnitTech[t]>=0&&!nations[u.owner].tech[UnitTech[t]])return -1;return t;}
 public int WildHuntLimit(int owner){return Math.Max(1,cities.Count(c=>c.owner==owner)/3);}
 public string EliteReason(int owner,Unit u,int target){if(target!=WildHuntUnit)return "";int have=units.Count(x=>x.owner==owner&&x.type==WildHuntUnit)+Orders(owner).Count(o=>o.kind==1&&o.type==WildHuntUnit&&!units.Any(x=>x.id==o.unit&&x.type==WildHuntUnit)),lim=WildHuntLimit(owner);return have>=lim?"One Wild Hunt for every three towns: "+have+" of "+lim+".":"";}
 // ---- beasts: the horse rule made general ----
 public int DeerSources(int owner){int n=0;foreach(int cell in Network(owner)){var t=tiles[cell];if(t.owner==owner&&t.resource==DeerResource&&t.farm)n++;}if(ImportedResource(owner,DeerResource))n++;return n;}
 public int StagSupport(int owner){return DeerSources(owner)*StagsPerSource;}
 public int StagsCommitted(int owner){return units.Count(u=>u.owner==owner&&(u.type==StagRiderUnit||u.type==WildHuntUnit))+Orders(owner).Count(o=>o.kind==0&&o.type==StagRiderUnit);}
 public int WolfSupport(int owner){return cities.Count(c=>c.owner==owner&&HasBuilding(c,KennelBuilding))*WolvesPerKennel;}
 public int WolvesCommitted(int owner){return units.Count(u=>u.owner==owner&&u.type==WolfRiderUnit)+Orders(owner).Count(o=>o.kind==0&&o.type==WolfRiderUnit);}
 public string BeastReason(int owner,int type){
  if(type==StagRiderUnit){int s=StagSupport(owner);if(s==0)return "Requires stags: a pasture on Deer joined to your capital by road.";if(StagsCommitted(owner)>=s)return "Requires 1 free stag herd; all "+s+" are committed.";}
  if(type==WolfRiderUnit){int k=WolfSupport(owner);if(k==0)return "Requires a Kennel in the town that raises them.";if(WolvesCommitted(owner)>=k)return "Each Kennel keeps "+WolvesPerKennel+" Wolf Rider formations; all "+k+" are committed.";}
  if(type==ArenaChampionUnit){int rings=cities.Count(c=>c.owner==owner&&HasBuilding(c,42)),have=units.Count(u=>u.owner==owner&&u.type==type)+Orders(owner).Count(o=>o.kind==0&&o.type==type);if(rings>0&&have>=rings)return "One Arena Champion for each town with a Colosseum: "+have+" of "+rings+".";}
  return "";}
 // ---- what the home town must have ----
 [NonSerialized] Dictionary<int,int> landCount;[NonSerialized] int landCountTurn=-1;
 int LandCount(City c,bool mines){if(landCount==null||landCountTurn!=turn){landCount=new Dictionary<int,int>();landCountTurn=turn;}int key=c.id*2+(mines?1:0),n;if(!landCount.TryGetValue(key,out n)){n=mines?Workable(c).Count(t=>t.mine):Workable(c).Count(t=>Wooded(t));landCount[key]=n;}return n;}
 public string TownNeed(City c,int type){
  if(c==null)return "";
  if(ForcesRules.Mounted(type)&&!HasBuilding(c,StableBuilding))return c.name+" has no Stable: riders are raised where there is one.";
  switch(type){
   case GreenwoodBowUnit:return LandCount(c,false)>=3?"":c.name+" has fewer than 3 woodland tiles in its land: Greenwood Bows come from the woods.";
   case MistSingerUnit:return HasBuilding(c,33)?"":"Requires Gardens in this town";
   case WolfRiderUnit:return HasBuilding(c,KennelBuilding)?"":c.name+" has no Kennel: Wolf Riders are raised where there is one.";
   case ArenaChampionUnit:return HasBuilding(c,42)?"":c.name+" has no Colosseum: champions are made in the ring.";
   case WarDrummerUnit:return HasBuilding(c,36)?"":"Requires a Temple in this town";
   case HearthguardUnit:case ForgeBombardUnit:return HasBuilding(c,30)?"":c.name+" has no Workshop: the "+UnitNames[type]+" is forged where there is one.";
   case TankUnit:return HasBuilding(c,FactoryBuilding)?"":c.name+" has no Factory: Tanks are built where there is one.";
   case SapperUnit:return LandCount(c,true)>=1?"":c.name+" has no mine in its land: Sappers are miners first.";
   case RunesmithUnit:return HasBuilding(c,30)&&HasBuilding(c,38)?"":"Requires a Workshop and a University in this town";}
  return "";}
 // Whether this people could raise the soldier somewhere now (for taking older soldiers off the list).
 public bool CanField(int owner,int t){if(t<0||Barred(owner,t)||PromotedOnly(t))return false;if(UnitTech[t]>=0&&!nations[owner].tech[UnitTech[t]])return false;if(!HasResource(owner,UnitResource[t]))return false;if(UnitRace[t]==0&&!ForcesRules.Mounted(t)&&t!=TankUnit)return true;return cities.Any(c=>c.owner==owner&&TownNeed(c,t)=="");}
 // ---- strength, healing and the turn ----
 public int RaceStrength(Unit u,Unit enemy,bool defending){
  int s=!defending&&nationalForces&&IsCopy(u)?-CopyAttackLoss:0;
  switch(u.type){
   case GreenwoodBowUnit:if(Wooded(At(u.x,u.y)))s+=1;break;
   case WildHuntUnit:if(!defending&&enemy!=null&&enemy.hp<10)s+=2;break;
   case WarbandUnit:if(!defending&&units.Any(a=>a.id!=u.id&&a.owner==u.owner&&a.x==u.x&&a.y==u.y&&Power[a.type]>0))s+=1;break;
   case BerserkerUnit:if(!defending&&u.hp<5)s+=2;if(defending&&u.fortified)s-=1;break;
   case HearthguardUnit:if(defending&&u.fortified)s+=1;break;}
  if(!defending&&Power[u.type]>0&&RaceOf(u.owner)==SpeciesPeoples.Orcs&&units.Any(a=>a.type==WarDrummerUnit&&a.owner==u.owner&&a.x==u.x&&a.y==u.y))s+=1;
  return s;}
 public void RaceSoldiersTurn(int owner){
  // The orcs open with a Warband where others have a Warrior.
  if(turn<=2&&RaceOf(owner)==SpeciesPeoples.Orcs&&Fielded(owner,2)==WarbandUnit)foreach(var u in units)if(u.owner==owner&&u.type==2&&u.victories==0)u.type=WarbandUnit;
  if(RaceOf(owner)!=SpeciesPeoples.Dwarves)return;
  foreach(var u in units){
   if(u.owner!=owner)continue;
   // A Runesmith keeps the arms of the soldiers on its tile as new and well made.
   if(u.type==RunesmithUnit){foreach(var m in units)if(m.owner==owner&&m.x==u.x&&m.y==u.y&&Power[m.type]>0){m.wear=0;if(m.gear<2)m.gear=2;}}
   // A Sapper beside the same walled enemy town for three of its turns running brings the walls down.
   if(u.type==SapperUnit){var town=cities.Find(c=>c.walls&&c.owner!=owner&&AtWar(owner,c.owner)&&Distance(u.x,u.y,c.x,c.y)<=1);
    if(town==null){u.sap=0;u.sapCity=0;continue;}
    if(u.sapCity==town.id+1)u.sap++;else{u.sap=1;u.sapCity=town.id+1;}
    if(u.sap>=SapTurns){town.walls=false;u.sap=0;u.sapCity=0;if(owner==0||town.owner==0||Visible(town.x,town.y))Note("Sappers have brought down the walls of "+town.name+".",town.y*Width+town.x);}}}
 }
 public static string[] RaceCardWords(int type){switch(type){
  case GreenwoodBowUnit:return new[]{"Ranged","Woodland"};case StagRiderUnit:return new[]{"Mounted","Woodland"};case WildHuntUnit:return new[]{"Mounted","Elite"};
  case WarbandUnit:return new[]{"Infantry","Pack"};case WolfRiderUnit:return new[]{"Mounted","Rough ground"};case BerserkerUnit:return new[]{"Infantry","Elite"};case ArenaChampionUnit:return new[]{"Infantry"};
  case HearthguardUnit:return new[]{"Infantry","Guard"};case SapperUnit:return new[]{"Infantry","Undermines"};case WarWagonUnit:return new[]{"Ranged","Against mounted"};case ForgeBombardUnit:return new[]{"Siege","Ranged"};}
  return null;}
 public static string RaceCardText(int type,string word){switch(word){
  case "Woodland":return type==GreenwoodBowUnit?"Woodland: +1 strength while it stands in woodland.":"Woodland: woods cost it no extra movement.";
  case "Elite":return type==WildHuntUnit?"Elite: never raised new, the refit of an Elite Stag Rider; +2 attack against a wounded enemy.":"Elite: never raised new, the refit of an Elite Warband; +2 attack below half health; gains nothing from fortifying.";
  case "Pack":return "Pack: +1 attack when another of your soldiers shares its tile.";
  case "Rough ground":return "Rough ground: hills and woods cost it no extra movement.";
  case "Guard":return "Guard: +1 more defence when fortified.";
  case "Undermines":return "Undermines: "+SapTurns+" turns running beside a walled enemy town bring its walls down.";}
  return null;}
}
}
