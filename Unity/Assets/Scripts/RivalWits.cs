using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Rivals that weigh what they do (owner, 1 Jan 2027: "make the AI in the game smarter"; order of work agreed with ChatGPT). Until then a
// town built from one fixed list and then whatever was cheapest, research went to the cheapest technology, a town kept one scientist
// however large it grew, every people stopped at four towns, and nobody noticed a neighbour's army at the gate before war was declared.
//   buildings    each is tried on the town for a moment (as the city screen does for the player) and weighed by what it brings there
//                against the turns it takes; in want of gold, order or room to grow, those count for more.
//   citizens     at its size limit, or with a library, a town turns fields it no longer needs into scientists or merchants.
//   research     what it aims at now includes the next buildings its towns lack, a better soldier when in danger, and its own bent.
//   towns        past the usual number it settles on, while the treasury, the peace and the mood of its towns can bear it.
//   danger       foreign soldiers it can see near a town count, at war or not, unless they are friends: walls, then soldiers.
//   treasury     a full one pays for science before the rate is cut.
// The same rules, prices and sight as the player's; no gifts. The player's own automatic towns and the "next building" hint use the same
// judgement. Nothing is saved.
public partial class World {
 // For the measuring runs only (EconomyProbe.cs): 1 and 2 keep the odd or the even peoples on the old judgement, 3 all of them.
 [NonSerialized] internal int witsTest;
 internal bool Wits(int o){return witsTest==0||witsTest==1&&(o&1)==0||witsTest==2&&(o&1)==1;}

 // ---------- danger ----------

 // How hard foreign soldiers in sight press on a town, in per cent of what its own soldiers can answer for: an enemy's count whole, a
 // stranger's half and only from the second one (one passes by; several have come for something).
 internal int Pressure(City c){
  int o=c.owner,foes=0,strangers=0,count=0,own=0;
  foreach(var u in units){if(u.owner==o||u.hp<=0||Power[u.type]<=0||u.type==3||IsNaval(u.type))continue;int d=Distance(u.x,u.y,c.x,c.y);if(d>5||Friends(o,u.owner)||!VisibleTo(o,u.x,u.y))continue;int v=MilitaryValue(u.type)*(6-d);if(AtWar(o,u.owner))foes+=v;else{strangers+=v;count++;}}
  if(count>=2)foes+=strangers/2;if(foes==0)return 0;
  foreach(var u in units)if(u.owner==o&&Power[u.type]>0&&!IsNaval(u.type)&&Distance(u.x,u.y,c.x,c.y)<=2)own+=MilitaryValue(u.type);
  return foes*100/Math.Max(6,own*3);}
 internal int PressedTowns(int o){int n=0;foreach(var c in cities)if(c.owner==o&&Pressure(c)>100)n++;return n;}

 // ---------- buildings ----------
 static int SlotsOf(int b){return b==33||b==36?2:b==42?3:0;}
 int WisestBuilding(City c,List<int> available){
  int o=c.owner;foreach(int b in available)if(IsProject(b))return b;
  if(WantsKennel(c)&&available.Contains(KennelBuilding))return KennelBuilding;
  if(available.Contains(StableBuilding)&&HorseSupport(o)>0&&(!Barred(o,8)||!Barred(o,5)||!Barred(o,CavalryUnit))&&!cities.Any(x=>x.owner==o&&(HasBuilding(x,StableBuilding)||x.buildingProject==StableBuilding||x.buildingQueue.Contains(StableBuilding)))&&(c.id==nations[o].capital||!cities.Any(x=>x.owner==o&&x.id==nations[o].capital)))return StableBuilding;
  var n=nations[o];bool war=AtWarWithAnyone(o);int danger=Pressure(c);if(danger>60&&available.Contains(9))return 9;
  if(available.Contains(PortBuilding)&&AIWantsPort(c))return PortBuilding;
  int net=Budget(o)[2],mood=Happiness(c),limit=GrowthLimit(c);var was=Yield(c);bool disorder=mood<0,full=c.pop>=limit;int goldWeight=net<0?5:net<3?3:2,foodWeight=was[0]<=0?6:full?1:3;
  int pace=Math.Max(1,was[1]);long best=0;int chosen=-1;
  foreach(int b in available){
   int gain=0,limitNow,slots=SlotsOf(b);int[] now;PreviewSet(c,b,true);try{now=Yield(c);limitNow=GrowthLimit(c);}finally{PreviewSet(c,b,false);}
   gain+=(now[0]-was[0])*foodWeight+(now[1]-was[1])*4+(now[2]-was[2])*3+(now[3]-was[3])*goldWeight;
   if(b==31&&!disorder)gain+=2*goldWeight;if(b==34)gain+=Math.Min(2,c.pop/4+1)*goldWeight;gain-=(IsWonder(b)?0:BuildingUpkeep(b))*goldWeight;
   if(slots>0)gain+=Math.Min(slots,Math.Max(0,2-mood))*(disorder?14:mood<1?10:4);
   if(limitNow>limit)gain+=Math.Min(4,limitNow-limit)*(full?9:c.pop==limit-1?7:c.pop==limit-2?3:1);
   if(b==7&&!full&&was[0]>0)gain+=Math.Min(10,4+was[0]);
   if(b==32)gain+=war?10:HasTrait(o,TraitMilitaristic)||Posture(o)==DiplomacyFlavours.Aggressor?6:2;
   if(b==9)gain+=war?6:danger>0?5:1;
   if(IsWonder(b))gain+=8+(HasTrait(o,TraitMonumental)?8:0)+(CivLore.Of(n.civ)!=null&&CivLore.Of(n.civ).Agenda==3?8:0);
   if(IsGateProject(b))gain+=12;if(b==ShrineBuilding)gain+=4;if(net<=0&&!IsWonder(b)&&BuildingUpkeep(b)>0&&b!=31&&b!=34&&b!=39&&!disorder)continue;/* nothing that deepens a loss, unless it brings gold or order */
   if(gain<=0)continue;
   int turns=(CostFor(c,b)*3/2+pace-1)/pace;long score=gain*3000L/(10+turns);if(buildingMaterials&&BuildingGold(b)>n.gold)score=score*6/10;/* it would wait for its gold */
   if(score>best||score==best&&chosen>=0&&b<chosen){best=score;chosen=b;}}
  return chosen;}

 // ---------- citizens ----------
 // Fields give way to scientists and merchants only while the town eats, keeps its temper and gains by it.
 void WiseCitizens(City c,int balance){
  if(c.pop<3||Happiness(c)<0)return;if(CapitalOf(c.owner)!=c&&(turn+c.id)%2!=0&&c.pop<6){if(balance<0)c.merchants=1;else if(c.library)c.scientists=1;if(Yield(c)[0]<0)c.merchants=c.scientists=0;return;}
  bool full=c.pop>=GrowthLimit(c);int most=full?c.pop/2:Math.Max(1,c.pop/4),gold=balance<0?5:2;var was=Yield(c);
  Func<int[],int> worth=v=>(v[0]<0?-1000:full?Math.Min(v[0],1)*2:Math.Min(v[0],3)*4+Math.Max(0,v[0]-3)*2)+v[1]*3+v[2]*3+v[3]*gold;int had=worth(was);
  for(int k=0;k<most;k++){
   c.scientists++;int a=Happiness(c)<0?int.MinValue:worth(Yield(c));c.scientists--;
   c.merchants++;int b=Happiness(c)<0?int.MinValue:worth(Yield(c));c.merchants--;
   if(Math.Max(a,b)<=had)break;if(a>=b){c.scientists++;had=a;}else{c.merchants++;had=b;}}}

 // ---------- research ----------
 static readonly int[] TownBuildings={8,30,31,37,39,38,40,41};
 static int TechFor(int building){return BuildingTech[Array.IndexOf(BuildingIds,building)];}
 void WiseAims(int o,List<City> own,List<int> wanted){
  int aims=0;foreach(int b in TownBuildings){int t=TechFor(b);if(nations[o].tech[t])continue;wanted.Add(t);if(++aims>=2)break;}
  bool war=AtWarWithAnyone(o);int pressed=PressedTowns(o);
  if(war||pressed>0||HasTrait(o,TraitMilitaristic)||Posture(o)==DiplomacyFlavours.Aggressor){int t=NextSoldierTech(o);if(t>=0){wanted.Add(t);if(war||pressed>0)wanted.Add(t);}}
  if(war||pressed>0)wanted.Add(TechFor(9));
  if(HasTrait(o,TraitScholarly))wanted.Add(TechFor(nations[o].tech[TechFor(8)]?38:8));if(HasTrait(o,TraitMercantile))wanted.Add(TechFor(nations[o].tech[TechFor(31)]?39:31));
  if(HasTrait(o,TraitSeafaring)&&own.Any(c=>AdjacentWater(c)))wanted.Add(TechnologyCatalog.Index("sailing"));}
 // The technology of the soonest soldier better than any it can field now.
 int NextSoldierTech(int o){
  int best=0;foreach(int t in LandFormations)if(!Barred(o,t)&&(UnitTech[t]<0||nations[o].tech[UnitTech[t]])&&HasResource(o,UnitResource[t]))best=Math.Max(best,MilitaryValue(t));
  int tech=-1,least=int.MaxValue;foreach(int t in LandFormations){if(UnitTech[t]<0||nations[o].tech[UnitTech[t]]||UnitRace[t]!=0||Barred(o,t)||MilitaryValue(t)<=best||UnitResource[t]>0&&!HasResource(o,UnitResource[t]))continue;int cost=ResearchCost(UnitTech[t],o);if(cost<least){least=cost;tech=UnitTech[t];}}
  return tech;}
 // How directly one technology leads to another: 1 for itself, less for every step between.
 double Leads(int from,int to){if(from==to)return 1;double most=0;foreach(int p in Requirements[to])most=Math.Max(most,.75*Leads(from,p));return most;}

 // ---------- towns ----------
 // A people that is at peace, in funds and content goes on settling past the usual number, a little further on the harder levels.
 int MoreTowns(int o,int usual){
  if(!Wits(o)||!ActiveRival(o)||!modernRules)return 0;int have=0;foreach(var c in cities)if(c.owner==o){have++;if(Happiness(c)<0)return 0;}
  if(have<usual||AtWarWithAnyone(o)||nations[o].gold<30)return 0;int net=Budget(o)[2];return net<2?0:Math.Min(1+net/4,Level<DifficultyTable.Steward?1+Level:4+usual/4);/* fewer on the gentler levels */}
 int SettlersOut(int o){int n=0;foreach(var u in units)if(u.owner==o&&u.type==0&&!SeaFarer(u))n++;/* one bound for the sea holds nobody up at home */foreach(var c in cities)if(c.owner==o&&c.build==0)n++;return n;}
 // More than one at a time only while there is room for them in its plan and none of them stands without a place to go.
 int SettlersAtOnce(int o){if(!Wits(o))return 1;int have=cities.Count(c=>c.owner==o);if(units.Any(u=>u.owner==o&&u.type==0&&!u.hasOrder&&!SeaFarer(u)))return 1;return Math.Max(1,Math.Min(Math.Min(3,1+have/4),RivalTargetCities(o)-have));}
}
}
