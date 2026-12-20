using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Orders for a gateway inside your borders, given from the Realms screen (owner order, 20 Dec 2026: "the user and AI if they
// have the gate within their borders they should be able to make changes and orders to the gate from the realms UI"). Designed
// with ChatGPT (Design/Realms-Gateways-2026-12-20): borders give command of the place from the screen; the work itself still
// needs the people it always needed, so every order here sends the nearest fitting unit or sets the nearest fitting town to
// work, through the same guarded rules the map uses (Order, ChooseProject, BeginApproach, BeginClose). Nothing is saved.
// Rivals do the same through their gateway errands (DimensionAI.GateErrand): gateways in their own land first, and a spare
// soldier posted beside an open one.
public partial class World {
 public const int GateOrderReach=40,GateGuardReach=14;
 public bool GateInBorders(int owner,Tile g){if(g==null||g.gateLink<=0)return false;if(g.owner==owner)return true;var twin=GateTwin(g);return twin!=null&&twin.owner==owner&&RealmDiscovered(owner,twin.realm);}
 // The end of the pair that stands in this people's land (the end given first).
 public Tile GateEndInBorders(int owner,Tile g){if(g==null)return null;if(g.owner==owner)return g;var twin=GateTwin(g);return twin!=null&&twin.owner==owner?twin:g;}
 static bool Walkable(Tile t){return t!=null&&!PixelArt.IsWater(t.terrain)&&!IsImpassable(t.terrain);}
 bool LastSoldierInTown(Unit u){return cities.Any(c=>c.owner==u.owner&&c.x==u.x&&c.y==u.y)&&!units.Any(a=>a.id!=u.id&&a.owner==u.owner&&Power[a.type]>0&&!IsNaval(a.type)&&a.x==u.x&&a.y==u.y);}
 // ---- someone to study an unexplained place ----
 // Nearest first, so a way is searched for one unit or two, not for every unit of the realm (20 Dec 2026, night: the page was slow).
 Unit InvestigatorFor(int owner,Tile g){foreach(var u in units.Where(a=>a.owner==owner&&Investigator(a.type)&&!a.refitting&&At(a.x,a.y).realm==g.realm&&Distance(a.x,a.y,g.x,g.y)<=GateOrderReach).OrderBy(a=>Distance(a.x,a.y,g.x,g.y)).ThenBy(a=>a.id)){if(Distance(u.x,u.y,g.x,g.y)==0||Route(u,g.x,g.y).Count>0)return u;}return null;}
 public string SendInvestigatorReason(int owner,Tile g){
  if(g==null||g.gateLink<=0)return "Nothing to study.";if(GateExplained(owner,g))return "Your people already know what this place is.";
  if(units.Any(u=>u.owner==owner&&Investigator(u.type)&&u.x==g.x&&u.y==g.y))return "One of your people is studying it now: "+GateApproach.StudyTurns+" turns on the spot.";
  return InvestigatorFor(owner,g)==null?"No Scout, Medic or Priest of yours can reach it.":"";}
 public string SendInvestigator(int owner,Tile g){var why=SendInvestigatorReason(owner,g);if(why!="")return why;var u=InvestigatorFor(owner,g);return Order(u,g.x,g.y)?"":"No way there.";}
 public string InvestigatorName(int owner,Tile g){var u=InvestigatorFor(owner,g);return u==null?"":UnitName(u);}
 // ---- a town to investigate or repair it ----
 public City GateWorkCity(int owner,Tile g,int project){City best=null;int least=int.MaxValue;foreach(var c in cities){if(c.owner!=owner)continue;var target=project==InvestigateProject?GateToInvestigate(c):GateToRepair(c);if(target!=g)continue;int d=Distance(c.x,c.y,g.x,g.y);if(d<least){least=d;best=c;}}return best;}
 public City GateWorkUnderWay(int owner,Tile g,int project){return cities.FirstOrDefault(c=>c.owner==owner&&(c.build==project||c.buildingProject==project)&&(project==InvestigateProject?GateToInvestigate(c):GateToRepair(c))==g);}
 public string GateWorkReason(int owner,Tile g,int project){
  var doing=GateWorkUnderWay(owner,g,project);if(doing!=null)return doing.name+" is already at work on it.";
  var c=GateWorkCity(owner,g,project);if(c==null)return project==InvestigateProject?(GateExplained(owner,g)?"Your people already know what this place is.":"No town of yours lies within "+DimensionSettings.InvestigateRange+" tiles of it."):"No town of yours lies within "+DimensionSettings.InvestigateRange+" tiles, or it is not damaged.";
  var why=GateProjectReason(c,project);if(why!="")return why;return BuildReason(c,project);}
 public string OrderGateWork(int owner,Tile g,int project){var why=GateWorkReason(owner,g,project);if(why!="")return why;var c=GateWorkCity(owner,g,project);return ChooseProject(c,project,false)?"":"The town could not begin it.";}
 // ---- a soldier to hold a shut gateway, or to stand guard beside an open one (stepping onto an open one would carry him through) ----
 public bool GateGuarded(int owner,Tile g){foreach(var u in units)if(u.owner==owner&&Power[u.type]>0&&!IsNaval(u.type)&&At(u.x,u.y).realm==g.realm&&Distance(u.x,u.y,g.x,g.y)<=(GateOpen(g)?1:0)&&(!GateOpen(g)||u.x!=g.x||u.y!=g.y||true))return true;return false;}
 Tile GuardPost(int owner,Tile g,Unit u){
  if(!GateOpen(g))return g;Tile best=null;int score=int.MaxValue;
  for(int k=0;k<6;k++){var n=Nb(g,k);if(!Walkable(n)||n.realm!=g.realm||n.gateLink>0||units.Any(o=>o.owner!=owner&&o.x==n.x&&o.y==n.y))continue;if(!(u.x==n.x&&u.y==n.y)&&Route(u,n.x,n.y).Count==0)continue;
   int s=(n.owner==owner?0:10)+Distance(u.x,u.y,n.x,n.y);if(s<score){score=s;best=n;}}
  return best;}
 Unit GuardFor(int owner,Tile g,int reach){foreach(var u in units.Where(a=>a.owner==owner&&Power[a.type]>0&&!IsNaval(a.type)&&!Investigator(a.type)&&!a.refitting&&a.job==0&&At(a.x,a.y).realm==g.realm&&Distance(a.x,a.y,g.x,g.y)<=reach).OrderBy(a=>Distance(a.x,a.y,g.x,g.y)).ThenBy(a=>a.id)){if(LastSoldierInTown(u))continue;if(GuardPost(owner,g,u)!=null)return u;}return null;}
 public string SendGuardReason(int owner,Tile g){
  if(g==null||g.gateLink<=0)return "Nothing to guard.";if(GateGuarded(owner,g))return GateOpen(g)?"One of your soldiers already stands guard beside it.":"One of your soldiers already holds it.";
  return GuardFor(owner,g,GateOrderReach)==null?"No soldier of yours can be spared and reach it (a town's last soldier stays).":"";}
 public string SendGuard(int owner,Tile g){var why=SendGuardReason(owner,g);if(why!="")return why;var u=GuardFor(owner,g,GateOrderReach);var post=GuardPost(owner,g,u);return Order(u,post.x,post.y)?"":"No way there.";}
 public string GuardName(int owner,Tile g){var u=GuardFor(owner,g,GateOrderReach);return u==null?"":UnitName(u);}
 // A rival's spare soldier nearest an open gateway in its own land goes to stand beside it and stays (called from GateErrand).
 bool GuardErrand(Unit u){
  if(Investigator(u.type)||u.refitting)return false;
  foreach(var home in HomeGates()){
   if(!GateOpen(home))continue;var g=GateEndInBorders(u.owner,home);if(g.owner!=u.owner||g.realm!=At(u.x,u.y).realm)continue;int d=Distance(u.x,u.y,g.x,g.y);if(d>GateGuardReach)continue;
   if(units.Any(o=>o!=u&&o.owner==u.owner&&Power[o.type]>0&&!IsNaval(o.type)&&At(o.x,o.y).realm==g.realm&&Distance(o.x,o.y,g.x,g.y)<=1))continue;
   if(d<=1&&!(u.x==g.x&&u.y==g.y)){u.fortified=true;return true;}
   if(LastSoldierInTown(u)||GuardFor(u.owner,g,GateGuardReach)!=u)continue;var post=GuardPost(u.owner,g,u);if(post==null)continue;if(Order(u,post.x,post.y))return true;}
  return false;}
 // What this people knows of the place: 1 a landmark nobody has explained, 2 its seal read, 3 open.
 public int GateKnowledge(int owner,Tile g){return GateOpen(g)||GateSteady(g)?3:GateExplained(owner,g)?2:1;}
}
}
