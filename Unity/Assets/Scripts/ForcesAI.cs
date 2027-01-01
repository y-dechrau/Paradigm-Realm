using System;
using System.Linq;
namespace ParadigmRealm {
// Rivals use the national forces rules too (owner brief, 20 Nov 2026). Once a turn, before its cities and units act, a rival:
//  - mobilises when at war and short of personnel, and stands down after the policy's minimum once at peace;
//  - keeps at most three orders, and only orders it can really fill (RaiseReason must pass);
//  - raises towards its old soldier limit (SoldierLimit: 3 + 2 per city, more at war), choosing the strongest formation it can
//    field, every fourth one ranged, mounted only with free horse support, deployed at the city nearest danger;
//  - refits one formation when nothing new is wanted.
public partial class World {
 static readonly int[] LandFormations={2,7,6,4,8,5,9,SwordsmanUnit,PikemanUnit,CrossbowmanUnit,TrebuchetUnit,MusketeerUnit,BombardUnit,CavalryUnit,GreenwoodBowUnit,StagRiderUnit,WarbandUnit,WolfRiderUnit,ArenaChampionUnit,HearthguardUnit,WarWagonUnit,ForgeBombardUnit,InfantryUnit,FieldArtilleryUnit,TankUnit};
 void ForcesAI(int owner){
  if(!nationalForces||owner==0)return;var n=nations[owner];var list=Orders(owner);bool war=AtWarWithAnyone(owner);
  // Orders it can no longer deploy or afford in personnel are given up (they would sit in the programme for ever).
  list.RemoveAll(o=>o.kind==0&&!o.held&&o.paid==0&&!FormationKnown(owner,o.type));
  // A finished warship with no port left to lie in is given up too: it would hold a place in the programme for ever.
  list.RemoveAll(o=>o.held&&IsNaval(o.type)&&!cities.Any(c=>c.owner==owner&&DeployReason(c,o.type)==""));
  int want=SoldierLimit(owner)+(Wits(owner)?Math.Min(3,PressedTowns(owner)):0)-SoldierCount(owner)-list.Count(o=>o.kind==0&&!IsNaval(o.type));
  if(war&&!n.mobilised&&want>0&&ServiceRoom(owner)<2)SetMobilised(owner,true);
  else if(!war&&n.mobilised)SetMobilised(owner,false);
  if(list.Count>=3)return;
  // It raises where a town can give the soldiers (Muster.cs); when none can, it turns to refits instead of waiting.
  if(want>0&&list.Count(o=>o.kind==0)<2){int type=FormationChoice(owner);if(type>=0){var at=ThreatenedCity(owner,type);if(Raise(owner,type,at)=="")return;}}
  WarshipAI(owner,war);if(list.Count==0){var u=units.FirstOrDefault(x=>x.owner==owner&&!x.refitting&&Formation(x)&&RefitGoal(x)>=0&&RefitReason(owner,x)=="");if(u!=null)Refit(owner,u);}
 }
 internal int FormationChoice(int owner){
  // The role it is shortest of against 40 line / 20 against mounted / 20 ranged / 10 mounted / 10 siege (the share of a role it
  // cannot field goes to the others), counting orders already given; then the strongest formation of that role.
  var able=LandFormations.Where(t=>!IsObsolete(owner,t)&&RaiseReason(owner,t,null)=="").ToList();if(able.Count==0)return -1;
  var have=new int[5];foreach(var u in units)if(u.owner==owner&&Power[u.type]>0&&!IsNaval(u.type))have[SoldierRole(u.type)]++;foreach(var o in Orders(owner))if(o.kind==0&&!IsNaval(o.type))have[SoldierRole(o.type)]++;
  int total=have.Sum()+1,share=able.Select(SoldierRole).Distinct().Sum(x=>RoleShare[x]),role=-1,gap=int.MinValue;
  foreach(int x in able.Select(SoldierRole).Distinct().OrderBy(x=>x)){int g=RoleShare[x]*total*100/share-have[x]*100;if(g>gap){gap=g;role=x;}}
  int best=-1,score=int.MinValue;
  foreach(int t in able){if(SoldierRole(t)!=role)continue;int s=MilitaryValue(t)*10-ForcesRules.Service[t]*3-(LacksSecond(owner,t)?8:0);if(s>score){score=s;best=t;}}
  return best;
 }
  // A warship for a rival at war with a port: before stage one of the soldiers work no rival under national forces raised any.
 void WarshipAI(int owner,bool war){var list=Orders(owner);if(!war||list.Count>=3||list.Any(o=>o.kind==0&&IsNaval(o.type)))return;int ports=cities.Count(c=>c.owner==owner&&c.portLinked);if(ports==0||units.Count(u=>u.owner==owner&&IsWarship(u.type))>=Math.Min(ports,3))return;foreach(int t in new[]{BattleshipUnit,IroncladUnit,FrigateUnit,WarGalleyUnit})if(Raise(owner,t,null)=="")return;}
 // The city with an enemy soldier nearest it, else the capital.
 City ThreatenedCity(int owner,int type){
  City best=null;int least=int.MaxValue;
  int need=ForcesRules.Service[type];bool levy=EmergencyLevy(owner,type);
  foreach(var c in cities){if(c.owner!=owner||!CanDeployAt(c,type)||HomeReason(c,type)!=""||!levy&&MusterReason(c,need)!="")continue;foreach(var u in units){if(Power[u.type]==0||u.owner==owner||!AtWar(owner,u.owner)||!VisibleTo(owner,u.x,u.y))continue;int d=Distance(u.x,u.y,c.x,c.y);if(d<least){least=d;best=c;}}}
  if(least<=8)return best;
  // No danger near: the town that can give them at the least cost to its mood, then the most service to spare.
  return cities.Where(c=>c.owner==owner&&CanDeployAt(c,type)&&HomeReason(c,type)==""&&MusterReason(c,need)=="").OrderBy(c=>ConscriptionAfter(c,need)).ThenBy(c=>TownTraining(c)?1:0).ThenByDescending(c=>MusterFree(c)).ThenBy(c=>c.id).FirstOrDefault()??DeployCity(owner,type);
 }
}
}
