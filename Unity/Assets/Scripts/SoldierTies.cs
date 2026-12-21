using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Stage three of the soldiers proposal (owner order "Build stage three", 21 Dec 2026; Unity/Design/Military-Units-2026-12-21):
// three ties that need no pictures. All three apply only with national forces (every game from the menu) and to every people.
//  B. Arms from research. The technologies that give a class of soldier +1 attack or defence (MinorTechnologies.cs, "A:" and
//     "D:" effects) used to reach every soldier the turn they were learned. A land formation now carries what it was issued
//     (Unit.kitA, kitD): a new formation is issued everything known, one in the field gets later arms by the Refit order in
//     one of its towns ("re-equip": the same order, the same soldier, a quarter of its price in arms). No number is new.
//  4. A word from the home town. A land soldier (not an engine, not a healer) takes one word, once, from the town that raised
//     it (Unit.homeWord): Highlanders, Rangers or Marines. It is kept through refits and whatever becomes of the town.
//  8. Upkeep in kind. A formation whose resource no longer reaches the capital, or a rider beyond what the pastures, deer or
//     kennels keep, is under-supplied (Unit.shortSupply): 1 attack less until it is restored. Nobody is disbanded.
public partial class World {
 // ---- B: arms from research ----
 public bool CarriesArms(Unit u){return nationalForces&&u!=null&&ForcesRules.Formation(u.type)&&!IsNaval(u.type);}
 int ArmsNow(int owner,int type,bool defending){if(nations==null||owner<0||owner>=civCount||owner>=nations.Length||nations[owner]==null||nations[owner].tech==null)return 0;var m=Minors(owner);int v;return (defending?m.defence:m.attack).TryGetValue(UnitClass(type),out v)?v:0;}
 public void IssueArms(Unit u){if(u==null)return;u.kitA=ArmsNow(u.owner,u.type,false);u.kitD=ArmsNow(u.owner,u.type,true);u.kit=1;}
 // What a soldier's arms add: for a formation what it has been issued (never more than its people now know for its class).
 public int ArmsStrength(Unit u,bool defending){if(!CarriesArms(u))return MinorStrength(u,defending);if(u.kit==0)IssueArms(u);return Math.Min(defending?u.kitD:u.kitA,ArmsNow(u.owner,u.type,defending));}
 public int ArmsDueAttack(Unit u){return CarriesArms(u)&&u.kit!=0?Math.Max(0,ArmsNow(u.owner,u.type,false)-u.kitA):0;}
 public int ArmsDueDefence(Unit u){return CarriesArms(u)&&u.kit!=0?Math.Max(0,ArmsNow(u.owner,u.type,true)-u.kitD):0;}
 public bool ArmsDue(Unit u){return ArmsDueAttack(u)>0||ArmsDueDefence(u)>0;}
 public string ArmsDueText(Unit u){int a=ArmsDueAttack(u),d=ArmsDueDefence(u);return a>0&&d>0?"attack +"+a+", defence +"+d:a>0?"attack +"+a:d>0?"defence +"+d:"";}
 // What a Refit order would make of this formation: the later soldier of its line when that can be fielded now; otherwise the
 // same soldier with the arms research has since given; otherwise the later soldier, so the screen can say what is missing.
 public int RefitGoal(Unit u){
  if(u==null)return -1;int t=UpgradeTarget(u);
  if(t>=0&&(UnitTech[t]<0||nations[u.owner].tech[UnitTech[t]])){int r=UnitResource[t];if((r<=0||r==ForcesRules.HorseResource||HasResource(u.owner,r))&&EliteReason(u.owner,u,t)==""&&(!ArmsDue(u)||(ForcesRules.Service[t]<=ForcesRules.Service[u.type]||ForcesRules.Service[t]-ForcesRules.Service[u.type]<=ServiceRoom(u.owner))&&!(ForcesRules.Mounted(t)&&!ForcesRules.Mounted(u.type)&&HorsesCommitted(u.owner)>=HorseSupport(u.owner))))return t;}
  return ArmsDue(u)?u.type:t;}
 // ---- 4: a word from the home town ----
 public const int WordNone=1,WordHighland=2,WordRanger=3,WordMarine=4,HighlandTiles=4,RangerTiles=6;
 public static readonly string[] HomeWordNames={"","","Highlanders","Rangers","Marines"};
 public static string HomeWordText(int w){switch(w){
  case WordHighland:return "Highlanders: +1 attack and defence while standing on hills or mountains.";
  case WordRanger:return "Rangers: +1 attack and defence while standing in woodland.";
  case WordMarine:return "Marines: +1 attack against an enemy standing beside the sea.";default:return "";}}
 public static string HomeWordShort(int w){return w==WordHighland?"Highlanders: +1 on hills and mountains.":w==WordRanger?"Rangers: +1 in woodland.":w==WordMarine?"Marines: +1 attack against the shore.":"";}
 public static bool TakesHomeWord(int type){return type>=0&&type<Power.Length&&ForcesRules.Formation(type)&&Power[type]>0&&!IsNaval(type)&&!IsSiege(type)&&!IsHealer(type);}
 bool BySea(Tile t){return TilesAround(t.x,t.y,1).Any(n=>n!=t&&(n.terrain==4||n.terrain==12));}
 internal static bool WetForChecks(int t){return IsWater(t);}
 internal List<Tile> RingForChecks(int x,int y){return TilesAround(x,y,1).ToList();}
 internal void TownWordsForChecks(){townWord=null;}
 static bool HighLand(int terrain){return terrain==2||terrain==5||terrain==17;}
 [NonSerialized] Dictionary<int,int> townWord;[NonSerialized] int townWordTurn=-1;
 // The word a town gives the soldiers it raises: a town on a hill or with four hills or mountains in its land, Highlanders;
 // else one with six woodland tiles, Rangers; else one beside the sea, Marines; else none.
 public int TownWord(City c){
  if(c==null)return WordNone;if(townWord==null||townWordTurn!=turn){townWord=new Dictionary<int,int>();townWordTurn=turn;}int w;if(townWord.TryGetValue(c.id,out w))return w;
  var at=At(c.x,c.y);var land=Workable(c);
  w=at!=null&&HighLand(at.terrain)||land.Count(t=>HighLand(t.terrain))>=HighlandTiles?WordHighland:land.Count(t=>Wooded(t))>=RangerTiles?WordRanger:at!=null&&BySea(at)?WordMarine:WordNone;
  townWord[c.id]=w;return w;}
 public void GiveHomeWord(Unit u){if(u==null||u.homeWord!=0||!TakesHomeWord(u.type)||u.homeCity<=0)return;var c=cities.Find(x=>x.id==u.homeCity);if(c!=null)u.homeWord=TownWord(c);}
 public int HomeStrength(Unit u,Unit enemy,bool defending){
  if(!nationalForces||u==null||u.homeWord<WordHighland)return 0;var t=At(u.x,u.y);if(t==null)return 0;
  switch(u.homeWord){
   case WordHighland:return HighLand(t.terrain)?1:0;
   case WordRanger:return Wooded(t)?1:0;
   case WordMarine:{if(defending||enemy==null)return 0;var e=At(enemy.x,enemy.y);return e!=null&&BySea(e)?1:0;}}
  return 0;}
 // ---- 8: upkeep in kind ----
 // Why this formation is under-supplied ("" if it is not): worked out from the map as it stands.
 string SupplyLack(int owner,Unit u,ref int horses,ref int stags,ref int wolves,int horseSupport,int stagSupport,int wolfSupport){
  if(ForcesRules.Mounted(u.type))return ++horses>horseSupport?"horses":"";
  if(u.type==StagRiderUnit||u.type==WildHuntUnit)return ++stags>stagSupport?"deer":"";
  if(u.type==WolfRiderUnit)return ++wolves>wolfSupport?"wolves":"";
  int r=UnitResource[u.type];return r>0&&r!=ForcesRules.HorseResource&&!HasResource(owner,r)?ResourceNames[r].ToLowerInvariant():"";}
 // Once a turn for each people: who is under-supplied now. The oldest riders keep their mounts; the newest go short.
 public void SoldierTiesTurn(int owner){
  if(!nationalForces||owner<0||owner>=civCount)return;
  int horses=0,stags=0,wolves=0,hs=HorseSupport(owner),ss=StagSupport(owner),ws=WolfSupport(owner),newly=0,restored=0;Unit first=null;var lacks=new List<string>();
  foreach(var u in units.Where(x=>x.owner==owner&&ForcesRules.Formation(x.type)).OrderBy(x=>x.id).ToList()){
   if(u.kit==0)IssueArms(u);GiveHomeWord(u);
   string lack=SupplyLack(owner,u,ref horses,ref stags,ref wolves,hs,ss,ws);bool now=lack!="";
   if(now&&!u.shortSupply){newly++;if(first==null)first=u;if(!lacks.Contains(lack))lacks.Add(lack);}else if(!now&&u.shortSupply)restored++;
   u.shortSupply=now;}
  if(owner!=0)return;
  if(newly>0)NoteAt(first,(newly==1?UnitName(first)+" is":newly+" formations are")+" under-supplied (no "+string.Join(", no ",lacks.ToArray())+" for "+(newly==1?"it":"them")+"): 1 attack less until the supply is joined to your capital again.");
  if(restored>0)Note(restored==1?"A formation is supplied again and fights at full strength.":restored+" formations are supplied again and fight at full strength.");}
 public string SupplyWord(Unit u){return nationalForces&&u!=null&&u.shortSupply?"under-supplied":"";}
 // What an under-supplied formation lacks, for the Forces page.
 public string SupplyLackText(Unit u){
  if(u==null||!u.shortSupply)return "";string what=ForcesRules.Mounted(u.type)?"horse support":u.type==StagRiderUnit||u.type==WildHuntUnit?"a Deer pasture":u.type==WolfRiderUnit?"a Kennel":UnitResource[u.type]>0?"connected "+ResourceNames[UnitResource[u.type]]:"supply";
  return "Under-supplied: 1 attack less until it has "+what+" again.";}
 public string SupplyShort(Unit u){if(u==null||!u.shortSupply)return "";return "Under-supplied (no "+(ForcesRules.Mounted(u.type)?"horses":u.type==StagRiderUnit||u.type==WildHuntUnit?"deer":u.type==WolfRiderUnit?"Kennel":UnitResource[u.type]>0?ResourceNames[UnitResource[u.type]]:"supply")+"): attack -1.";}
 // The words after a soldier's rank on its card: home word, under-supply, arms waiting for a refit.
 public string TieText(Unit u){if(u==null||!nationalForces)return "";string s="";if(u.homeWord>=WordHighland)s+=" | "+HomeWordNames[u.homeWord];if(u.shortSupply)s+=" | under-supplied";if(ArmsDue(u))s+=" | new arms due";return s;}
}
}
