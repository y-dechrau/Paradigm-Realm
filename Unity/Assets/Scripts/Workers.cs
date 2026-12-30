using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Worker orders (owner request, 31 Oct 2026): a road route builds a road on every tile of the cheapest way to a destination
// (R, then click; Shift-click bends), and auto develop hands the worker to the same planner the rival workers use (ImproveAI).
public partial class World {
 // A worker on a city's own tile has nothing to develop there (owner request, 8 Nov 2026): the interface greys out its jobs.
 // A unit with nothing to do: no route, exploring, sentry, fortification, job, road route, auto develop or flight.
 public bool UnitIdle(Unit u){return u!=null&&!u.hasOrder&&!u.exploring&&!u.sentry&&!u.fortified&&u.job==0&&!u.roadOrder&&!u.autoWork&&u.flee==0&&!u.recover&&!u.connectOrder&&!AsleepAboard(u);}
 public bool WorkerInCity(Unit u){return u!=null&&u.type==1&&cities.Any(c=>c.x==u.x&&c.y==u.y);}
 public string RoadRoute(Unit u,int x,int y){
  if(u==null||u.type!=1)return "Only workers build roads.";if(!HasTech(u.owner,"wheel"))return "Requires "+TechnologyCatalog.Called("wheel")+".";
  var goal=At(x,y);if(goal==null)return "That is beyond the edge of the world.";
  if(goal.oldSite>0&&!goal.road&&nations[u.owner].known[goal.y*Width+goal.x])return OldSiteBlocks;if(!(u.x==goal.x&&u.y==goal.y)&&RoadCourse(u.owner,u.x,u.y,goal.x,goal.y).Count==0)return "No land route to that destination.";
  foreach(var a in WorkerTeam(u)){CancelOrder(a);a.autoWork=false;a.connectOrder=false;a.connectGoal=-1;a.roadOrder=true;a.roadHigh=false;a.roadX=goal.x;a.roadY=goal.y;}
  foreach(var a in WorkerTeam(u))RoadStep(a);
  return "Road ordered: the worker builds along the way.";
 }
 // One turn of a road route: build here if there is no road yet, otherwise take one step on the way and start building.
 public void RoadStep(Unit u){
  if(!u.roadOrder||u.job>0)return;
  var here=At(u.x,u.y);bool high=u.roadHigh;int lay=high?HighwayRules.Job:1;Func<Tile,bool> laid=t=>high?HighwayLaid(t):Paved(t);
  if(!laid(here)&&here.oldSite==0){string why=JobReason(u,lay);if(why=="")StartJob(u,lay);else{u.roadOrder=false;if(high&&u.owner==0)NoteAt(u,"Highway stopped: "+why);}return;}/* an ancient highway is a road already, and beside a ruin the Worker walks on */
  if(u.x==u.roadX&&u.y==u.roadY){u.roadOrder=false;if(u.roadPath!=null)u.roadPath.Clear();if(u.owner==0)NoteAt(u,high?"Highway finished.":"Road finished.");return;}
  // A plotted road is followed tile by tile; anything else takes the cheapest way.
  Tile next=null;if(u.roadPath!=null&&u.roadPath.Count>0){int here2=u.y*Width+u.x;int at=u.roadPath.IndexOf(here2);if(at>=0)u.roadPath.RemoveRange(0,at+1);if(u.roadPath.Count>0){var wanted=tiles[u.roadPath[0]];if(Distance(u.x,u.y,wanted.x,wanted.y)==1)next=wanted;}
   /* a ruin or water come to light on the way since it was plotted: the way round is looked for */if(next!=null&&nations[u.owner].known[next.y*Width+next.x]&&(next.oldSite>0&&!next.road||!Passable(u,next,next.terrain))){next=null;u.roadPath.Clear();}}
  if(next==null){List<Tile> path;roadPlanning=true;try{path=Route(u,u.roadX,u.roadY);}finally{roadPlanning=false;}if(path.Count==0){u.roadOrder=false;if(u.owner==0)NoteAt(u,(high?"Highway":"Road")+" stopped: no route.");return;}next=path[0];}
  if(u.moves<StepCost(u,u.x,u.y,next))return;if(!Move(u,next.x,next.y)){if(u.roadPath!=null)u.roadPath.Clear();return;}/* barred: another way next turn, or the order ends with a note */
  if(!laid(At(u.x,u.y))&&u.moves>0&&JobReason(u,lay)=="")StartJob(u,lay);
 }
 public void SetAutoWork(Unit u,bool on){if(u==null||u.type!=1)return;foreach(var a in WorkerTeam(u)){CancelOrder(a);a.roadOrder=false;a.connectOrder=false;a.connectGoal=-1;a.autoWork=on;}if(on&&u.moves>0)ImproveAI(u);}
}
}
namespace ParadigmRealm {
// Sight (owner request, 31 Oct 2026): units see 2 tiles (scouts 4). The first Settler sees 4 from its standing start until it
// moves. A unit on a hill sees one tile further, except where the next tile towards the target is itself a hill or mountain:
// then it sees only that tile in that direction.
public partial class World {
 public int SightRange(Unit u){int r=(u.type==3?4:2)+(CivId(u.owner)==30?1:0)+(CivId(u.owner)>=SealedPeoples.First?PeopleSight(Civ(u.owner)):0)+KingdomSight(u,At(u.x,u.y));r=Math.Max(1,r);if(u.type==0&&turn==1&&u.moves==Moves[0]&&!u.hasOrder)r=Math.Max(r,4);var here=At(u.x,u.y);if(here!=null&&here.terrain==2)r++;return r;}
 static bool HighGround(int terrain){return terrain==2||terrain==5||terrain==15||terrain==17;}
 public bool CanSee(Unit u,Tile t){
  if(t==null)return false;int d=Distance(u.x,u.y,t.x,t.y);if(d>SightRange(u))return false;if(d<=1)return true;
  var here=At(u.x,u.y);if(here==null||here.terrain!=2)return true;
  Tile next=null;int best=int.MaxValue;for(int dj=-1;dj<=1;dj++)for(int di=-1;di<=1;di++){if(di==0&&dj==0)continue;var n=Step(u.x,u.y,di,dj);if(n==null)continue;int nd=Distance(n.x,n.y,t.x,t.y);if(nd<best){best=nd;next=n;}}
  return next==null||!HighGround(next.terrain);
 }
 void SeeAround(Unit u,Action<Tile> seen){int r=SightRange(u);for(int dj=-r;dj<=r;dj++)for(int di=-r;di<=r;di++){var t=StepIn(u.x,u.y,di,dj,r);if(t!=null&&CanSee(u,t))seen(t);}}
}
}
namespace ParadigmRealm {
// Ruins (owner request, 31 Oct 2026): rare, scattered at random on open land away from the starts. On the home world they are works of the
// old world since 25 Dec 2026 (OldWorld.cs); what follows here is the relic sites of the fantasy world and the other worlds. The first land
// unit to step in explores them once: gold, research, a map of the surroundings, or battle-hardened veterans.
public partial class World {
 public void SeedRuins(){
  if(IsEarth&&!FantasyLand){SeedEarthRuins();return;}
  var r=new Random(seed^0x51ad);int wanted=Math.Max(2,tiles.Length/320),made=0;wanted-=SeedChosen(wanted);
  foreach(var t in tiles.OrderBy(t=>Lattice(seed+77,t.x,t.y,9))){
   if(made>=wanted)break;if(IsWater(t.terrain)||IsImpassable(t.terrain)||Barren(t.terrain)||t.village||t.ruin||!FantasyLand&&!OldSiteGround(t))continue;
   if(cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<5)||units.Any(u=>Distance(u.x,u.y,t.x,t.y)<4)||tiles.Any(o=>o.ruin&&Distance(o.x,o.y,t.x,t.y)<8))continue;
   if(r.Next(3)==0)continue;t.ruin=true;made++;
  }
  NameOldSites();LayOldRoads();
 }
 void ExploreRuin(Unit u){
  var t=At(u.x,u.y);if(t==null||!t.ruin||IsNaval(u.type)!=(t.oldSite==OldWorld.Sunken))return;if(t.oldSite>0){SearchOldSite(u,t);return;}t.ruin=false;GateRuinFound(u.owner,t);var n=nations[u.owner];int roll=Math.Abs(seed*31+t.x*17+t.y*13+turn)%4;string what;int k=RealmBonus(t.realm);// relics in the parallel worlds are richer (x2, or x3 in the Ashen Waste and Infernal Depths)
  if(roll==0){int g=(25+Math.Abs(t.x*7+t.y)%4*10)*k;n.gold+=g;if(u.owner==0)gold=n.gold;what="a buried treasury: "+g+" gold";}
  else if(roll==1&&n.research>=0){int gain=Math.Max(10,ResearchCost(n.research,u.owner)/2)*k;FindResearch(u.owner,gain);what="old scrolls: +"+gain+" towards "+TechNames[n.research];}
  else if(roll==2){for(int dj=-6;dj<=6;dj++)for(int di=-6;di<=6;di++){var s=StepIn(u.x,u.y,di,dj,6);if(s!=null)LearnTile(u.owner,s);}what="an ancient map of the land around";}
  else{if(Power[u.type]>0){u.victories=Math.Max(u.victories,2);u.promotion=Math.Max(u.promotion,1);what="a war shrine: the "+UnitNames[u.type]+" becomes a Veteran";}else{n.gold+=30*k;if(u.owner==0)gold=n.gold;what="old trade goods: "+(30*k)+" gold";}}
  if(u.owner==0)Note(UnitNames[u.type]+" explored "+(t.realm>0?"a relic site of the "+RealmNames[t.realm]:"a relic site")+" and found "+what+".");
 }
}
}
namespace ParadigmRealm {
// Trees count as woodland wherever they stand (owner request, 31 Oct 2026): forests, jungle, arctic forest and mangrove, the
// acacias of the savanna and the groves on some grassland. A worker clears them before a farm or mine; savanna and grassland
// keep their terrain and lose only the trees (Tile.cleared).
public partial class World {
 public static bool GroveTrees(int x,int y){unchecked{int h=x*83492791^y*1640531527;return (h&0x7fffffff)%8<4;}}
 public static bool Wooded(Tile t){return t!=null&&(Forested(t.terrain)||HillWoods(t)||!t.cleared&&!t.farm&&(t.terrain==16||t.terrain==0&&!t.road&&GroveTrees(t.x,t.y)));}
}
}
