using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Soldiers come from towns (owner order, 20 Dec 2026: "military units and their feasibility to be raised should be linked to
// population ... older more populous cities can raise more units ... there still needs to be a hard limit that a civ can raise
// military in relation to the civs economy, military and civilian happiness. military being in a city helps with happiness, but
// at the same time the more military thats raised could lead to lower happiness as the civ is forcing people to serve").
// Designed with ChatGPT (Design/Forces-Muster-2026-12-20). One currency throughout, the service point of Forces.cs:
//  - a town's MUSTER is the service it can supply: 1, +1 for every two citizens, +1 once it is Established, +1 with a Barracks,
//    never more than its size (the capital at least 2). A formation is raised AT a town and that town is its home for good:
//    its service counts against the town while it lives, wherever it marches. A town in disorder or under occupation gives none;
//  - the realm's HARD LIMIT is the population's service capacity (Forces.cs) less 1 for every two unhappy citizens in the realm,
//    less the gold the treasury loses each turn beyond what a tenth of its savings covers. It only stops new soldiers: nobody
//    is ever disbanded by it, and a realm with a town and no soldier at all may always raise one Warrior;
//  - CONSCRIPTION: a town bears one service point for every three citizens without complaint (every two when mobilised); every
//    two points beyond that cost it one content place. A garrison still steadies a town as before (Garrison.cs).
// Nothing new is saved: a unit's homeCity and an order's city already exist. Soldiers from before this rule, and those whose
// home town is lost, are given the nearest town with room.
public static class MusterRules {
 public const int Base=1,CitizensPerPoint=2,EstablishedAge=25,EstablishedBonus=1,BarracksBonus=1,CapitalLeast=2;
 public const int UnhappyPerPlace=2;     // unhappy citizens in the realm that take one place off the limit
 public const int SavingsShare=10;       // a tenth of the treasury covers one turn's loss before the limit falls
 public const int BornePeace=3,BorneMobilised=2; // citizens for each service point a town bears without complaint
 public const int PressurePerPlace=2;    // service points beyond that for each content place lost
 public const int LevyType=2;            // the Warrior a soldierless realm may always raise
}
public partial class World {
 [NonSerialized] Dictionary<int,int> homeServing;[NonSerialized] long homeKey=-1;[NonSerialized] public int musterEpoch;
 void HomeIndex(){
  long key=((long)turn<<40)^((long)units.Count<<20)^((long)nextId<<4)^(uint)musterEpoch;if(key==homeKey&&homeServing!=null)return;homeKey=key;
  homeServing=new Dictionary<int,int>();foreach(var u in units){int s=ForcesRules.Service[u.type];if(s<=0||u.homeCity<=0)continue;int n;homeServing.TryGetValue(u.homeCity,out n);homeServing[u.homeCity]=n+s;}
 }
 public bool Established(City c){return c!=null&&c.age>=MusterRules.EstablishedAge;}
 // Service points this town can supply in all.
 public int MusterOf(City c){
  if(c==null)return 0;int m=MusterRules.Base+c.pop/MusterRules.CitizensPerPoint+(Established(c)?MusterRules.EstablishedBonus:0)+(HasBuilding(c,32)?MusterRules.BarracksBonus:0);
  m=Math.Min(m,c.pop);if(c.owner>=0&&c.owner<nations.Length&&nations[c.owner].capital==c.id)m=Math.Max(m,MusterRules.CapitalLeast);return Math.Max(0,m);}
 // Service of the formations raised from this town that still live, and of the orders being raised there.
 public int HomeServing(City c){if(c==null)return 0;HomeIndex();int n;return homeServing.TryGetValue(c.id,out n)?n:0;}
 public int HomeReserved(City c){if(c==null)return 0;int n=0;foreach(var o in Orders(c.owner))if(o.kind==0&&o.city==c.id)n+=o.service;return n;}
 public int MusterFree(City c){return MusterOf(c)-HomeServing(c)-HomeReserved(c);}
 public string MusterText(City c){return "1 + "+c.pop/MusterRules.CitizensPerPoint+" (size "+c.pop+")"+(Established(c)?" + 1 (established)":"")+(HasBuilding(c,32)?" + 1 (Barracks)":"")+" = "+MusterOf(c)+"; "+HomeServing(c)+" serving, "+HomeReserved(c)+" being raised";}
 // Why this town cannot give the service asked of it now; "" when it can. except: an order already counted there.
 public string MusterReason(City c,int need,ForceOrder except=null){
  if(c==null)return "No town to raise it in.";if(Disorder(c))return c.name+" is in disorder: nobody there will serve.";if(c.occupation>0)return c.name+" is under occupation: its people will not serve you yet.";
  int free=MusterFree(c)+(except!=null&&except.kind==0&&except.city==c.id?except.service:0);
  if(need>free)return c.name+" can spare "+Math.Max(0,free)+" more service, not "+need+" ("+HomeServing(c)+" serving and "+HomeReserved(c)+" being raised of its "+MusterOf(c)+"). Larger, older towns and a Barracks give more.";
  return "";}
 // ---- the realm's hard limit ----
 public int ServiceMoodLoss(int owner){int unhappy=0;foreach(var c in cities)if(c.owner==owner)unhappy+=UnhappyCitizens(c);return unhappy/MusterRules.UnhappyPerPlace;}
 public int ServiceMoneyLoss(int owner){if(!cities.Any(c=>c.owner==owner))return 0;int net=BudgetDetail(owner).Net;return Math.Max(0,-net-Math.Max(0,Treasury(owner))/MusterRules.SavingsShare);}
 public int ServiceLimit(int owner){return Math.Max(ForcesRules.BaseService,ServiceCapacity(owner)-ServiceMoodLoss(owner)-ServiceMoneyLoss(owner));}
 // Places left under the hard limit for new soldiers (ServiceFree stays the population's own count, which the shortfall charge uses).
 public int ServiceRoom(int owner){return ServiceLimit(owner)-ServiceServing(owner)-ServiceReserved(owner);}
 public string ServiceLimitText(int owner){int mood=ServiceMoodLoss(owner),money=ServiceMoneyLoss(owner);
  return ServiceText(owner)+(mood>0?"\nUnrest: -"+mood+" (every "+MusterRules.UnhappyPerPlace+" unhappy citizens in your towns take one place)":"")+(money>0?"\nTreasury: -"+money+" (you lose more gold a turn than a tenth of your savings covers)":"")+(mood+money>0?"\nLimit for new soldiers: "+ServiceLimit(owner):"");}
 // A realm with a town and no soldier, none being raised, may always raise one Warrior, whatever its limit or its towns' mood.
 public bool EmergencyLevy(int owner,int type){return type==Fielded(owner,MusterRules.LevyType)&&cities.Any(c=>c.owner==owner)&&!units.Any(u=>u.owner==owner&&ForcesRules.Formation(u.type)&&!IsNaval(u.type))&&!Orders(owner).Any(o=>o.kind==0);}
 // ---- conscription ----
 public int ConscriptionBorne(City c){return Math.Max(1,c.pop/(nations[c.owner].mobilised?MusterRules.BorneMobilised:MusterRules.BornePeace));}
 // Content places a town loses to the soldiers taken from it (a negative number, or 0).
 public int ConscriptionContent(City c){if(!nationalForces||c==null)return 0;int over=HomeServing(c)-ConscriptionBorne(c);return over<=0?0:-((over+MusterRules.PressurePerPlace-1)/MusterRules.PressurePerPlace);}
 // What raising this formation here would cost the town in content places (0 or more), for the player and the rivals' choice.
 public int ConscriptionAfter(City c,int service){int over=HomeServing(c)+HomeReserved(c)+service-ConscriptionBorne(c);int then=over<=0?0:(over+MusterRules.PressurePerPlace-1)/MusterRules.PressurePerPlace;return then;}
 // ---- which town ----
 // The player's towns for a formation, best first: those that can raise it now, then by service to spare, size, age.
 public List<City> MusterTowns(int owner,int type){int need=ForcesRules.Service[type];
  return cities.Where(c=>c.owner==owner).OrderBy(c=>HomeReason(c,type)==""&&MusterReason(c,need)==""?0:1).ThenByDescending(c=>MusterFree(c)).ThenByDescending(c=>c.pop).ThenByDescending(c=>c.age).ThenBy(c=>c.id).ToList();}
 public string TownRaiseReason(City c,int type,ForceOrder except=null){var why=HomeReason(c,type);return why!=""?why:MusterReason(c,ForcesRules.Service[type],except);}
 // ---- homes ----
 // Formations with no living home town of their own people (from before this rule, or the town was lost) take the nearest town
 // with room for them, else the nearest town.
 void RehomeForces(int owner){
  if(!nationalForces)return;List<City> mine=null;
  foreach(var u in units){if(u.owner!=owner||!ForcesRules.Formation(u.type))continue;if(u.homeCity>0&&cities.Any(c=>c.id==u.homeCity&&c.owner==owner))continue;
   if(mine==null)mine=cities.Where(c=>c.owner==owner).ToList();if(mine.Count==0){u.homeCity=0;continue;}int need=ForcesRules.Service[u.type];
   var home=mine.OrderBy(c=>MusterFree(c)>=need?0:1).ThenBy(c=>Distance(u.x,u.y,c.x,c.y)).ThenBy(c=>c.id).First();u.homeCity=home.id;musterEpoch++;}
 }
 internal void RehomeForChecks(int owner){RehomeForces(owner);}
 // Save version 49: in older games every formation was raised at one town (the capital, mostly), which would now carry them
 // all. Once, on loading such a save, a town's soldiers beyond what it can supply are counted to the nearest towns with room.
 void SpreadHomesForUpgrade(){
  if(!nationalForces||nations==null)return;
  // First so that no town is pressed where another can take the soldier without being pressed; then down to what each can supply.
  for(int pass=0;pass<2;pass++)foreach(var c in cities.OrderBy(x=>x.id)){
   int over=HomeServing(c)-(pass==0?ConscriptionBorne(c):MusterOf(c));if(over<=0)continue;
   foreach(var u in units.Where(x=>x.owner==c.owner&&x.homeCity==c.id&&ForcesRules.Formation(x.type)).OrderByDescending(x=>x.id).ToList()){
    if(over<=0)break;int need=ForcesRules.Service[u.type];
    var to=cities.Where(x=>x.owner==c.owner&&x!=c&&MusterFree(x)>=need&&!Disorder(x)&&(pass==1||HomeServing(x)+need<=ConscriptionBorne(x))).OrderBy(x=>Distance(c.x,c.y,x.x,x.y)).ThenBy(x=>x.id).FirstOrDefault();if(to==null)continue;
    u.homeCity=to.id;musterEpoch++;over-=need;}}
 }
}
}
