using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Worker order: Connect (owner order, 20 Dec 2026: "in addition to build road there should be a 'connect city' option for the
// workers this will set them to join cities together by which ever measure"). The worker joins your cut-off towns to the
// capital's network, one after another, until none is left that it can join:
//  - it takes the town it stands in if that town is cut off, otherwise the cut-off town that costs least in walking and building;
//  - the way runs from that town to the nearest point already joined to the capital, by the trade rules themselves
//    (TradeNetwork.cs): existing roads, other towns and, with Sailing, rivers carry trade and need nothing built,
//    so the worker lays road only on the gaps between them;
//  - only land that would count is crossed (TradeRules.RoadJoins), and never a tile where no road can be built;
//  - it stops, and says why, when every town is joined or no way exists. Any other order to the worker ends it.
// Saved on the unit: connectOrder and connectCity. Everything else is worked out again whenever the worker is free, so a
// pillaged road, a captured town or a loaded game needs no repair. The rivals plan their own town roads (RivalRoads.cs).
public partial class World {
 bool RoadGround(int owner,Tile t){return t!=null&&!IsWater(t.terrain)&&!Barren(t.terrain)&&SeaOf(t)==0&&(t.oldSite==0||t.road)&&CanEnter(owner,t);}
 bool CarriesTrade(int owner,Tile t,bool sailing){return Paved(t)||sailing&&RiverCarries(owner,t)||cities.Any(c=>c.x==t.x&&c.y==t.y&&c.owner==owner);}
 // The cheapest way from a cut-off town to the capital's network, town first; empty when it is joined, null when there is none.
 public List<Tile> ConnectCourse(City town){
  if(town==null)return null;var net=Network(town.owner);if(net.Contains(town.y*Width+town.x))return new List<Tile>();return CourseTo(town,net,HasTech(town.owner,"sailing"));}
 // The cheapest way for a road from a town to any tile of a set, town first; null when there is none.
 List<Tile> CourseTo(City town,HashSet<int> net,bool sailing){return CourseFrom(town.owner,town.y*Width+town.x,net,sailing);}
 // The same from any tile, giving up beyond a cost.
 List<Tile> CourseFrom(int owner,int start,HashSet<int> net,bool sailing,int most=int.MaxValue){
  var best=new Dictionary<int,int>();var from=new Dictionary<int,int>();var open=new SortedSet<long>();
  best[start]=0;open.Add(start);int goal=-1;
  while(open.Count>0){long top=open.Min;open.Remove(top);int cost=(int)(top>>24),at=(int)(top&0xFFFFFF);if(best[at]!=cost)continue;if(net.Contains(at)){goal=at;break;}if(cost>most)break;
   var t=tiles[at];
   for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){if(dx==0&&dy==0)continue;var n=Step(t.x,t.y,dx,dy);if(n==null)continue;/* a river carries trade through other peoples' land, and nothing is built on it there */if(!(sailing&&RiverCarries(owner,n))&&(!TradeRules.RoadJoins(owner,n.owner)||!RoadGround(owner,n)))continue;
    int c=n.y*Width+n.x,total=cost+(CarriesTrade(owner,n,sailing)?1:10+(Wooded(n)?2:0)+(n.terrain==7?6:0));int old;if(best.TryGetValue(c,out old)&&old<=total)continue;best[c]=total;from[c]=at;open.Add(((long)total<<24)|(uint)c);}}
  if(goal<0)return null;var course=new List<Tile>();for(int at=goal;;){course.Add(tiles[at]);if(at==start)break;at=from[at];}course.Reverse();return course;}
 // The gaps in a course: each run of neighbouring tiles that still needs a road.
 List<List<Tile>> ConnectRuns(int owner,List<Tile> course,int rivers=-1){
  var runs=new List<List<Tile>>();if(course==null)return runs;bool sailing=rivers<0?HasTech(owner,"sailing"):rivers>0;List<Tile> run=null;
  foreach(var t in course){if(CarriesTrade(owner,t,sailing)){run=null;continue;}if(run==null){run=new List<Tile>();runs.Add(run);}run.Add(t);}
  return runs;}
 static int RunsWork(List<List<Tile>> runs){int n=0;foreach(var r in runs)n+=r.Count;return n;}
 public int ConnectWork(City town){var course=ConnectCourse(town);return course==null?-1:RunsWork(ConnectRuns(town.owner,course));}
 bool WorkerReaches(Unit u,Tile t){return u.x==t.x&&u.y==t.y||Route(u,t.x,t.y).Count>0;}
 // The next gap for this worker among these: the run whose nearer end is closest, turned to start there.
 List<Tile> NearestRun(Unit u,List<List<Tile>> runs){
  List<Tile> best=null;int least=int.MaxValue;
  foreach(var r in runs){int a=Distance(u.x,u.y,r[0].x,r[0].y),b=Distance(u.x,u.y,r[r.Count-1].x,r[r.Count-1].y);var run=r;if(b<a){run=new List<Tile>(r);run.Reverse();}int d=Math.Min(a,b);
   if(d<least&&WorkerReaches(u,run[0])){least=d;best=run;}}
  return best;}
 List<Tile> ConnectRun(Unit u,City town){return NearestRun(u,ConnectRuns(u.owner,ConnectCourse(town)));}
 List<City> CutOffTowns(int owner){var capital=CapitalCity(owner);if(capital==null)return new List<City>();int realm=At(capital.x,capital.y).realm;return cities.Where(c=>c.owner==owner&&c!=capital&&At(c.x,c.y).realm==realm&&!Connected(c)).ToList();}
 // The town this worker should join next, or null. One search for a way for each cut-off town (ChatGPT's review, 20 Dec 2026).
 public City ConnectTarget(Unit u){
  City best=null;int least=int.MaxValue;
  foreach(var c in CutOffTowns(u.owner)){var runs=ConnectRuns(u.owner,ConnectCourse(c));int work=RunsWork(runs);if(work<=0||NearestRun(u,runs)==null)continue;
   /* another worker already on this town: go to one nobody is joining, if there is one */int others=0;foreach(var o in units)if(o.owner==u.owner&&o.connectOrder&&o.connectCity==c.id&&o!=u&&(u.workerGroup==0||o.workerGroup!=u.workerGroup))others++;
   int score=(u.x==c.x&&u.y==c.y?-1:work*3+Distance(u.x,u.y,c.x,c.y))+others*60;if(score<least||score==least&&best!=null&&c.id<best.id){least=score;best=c;}}
  return best;}
 // "" when the order can be given; otherwise why not, for the button.
 public string ConnectReason(Unit u){
  if(u==null||u.type!=1)return "Only workers build roads.";if(!HasTech(u.owner,"wheel"))return "Requires "+TechnologyCatalog.Called("wheel")+".";
  if(CapitalCity(u.owner)==null)return "You have no capital to join towns to.";if(cities.Count(c=>c.owner==u.owner)<2)return "You have only one town.";
  var open=CutOffTowns(u.owner);if(open.Count==0)return "Every town is already joined to your capital.";
  if(ConnectTarget(u)==null)return "No way for a road from "+(open.Count==1?open[0].name:"any cut-off town")+" to the capital's roads that this worker can reach.";
  return "";}
 public string OrderConnect(Unit u){
  string why=ConnectReason(u);if(why!="")return why;var town=ConnectTarget(u);
  foreach(var a in WorkerTeam(u)){CancelOrder(a);a.autoWork=false;a.roadOrder=false;if(a.roadPath!=null)a.roadPath.Clear();a.connectOrder=true;a.connectCity=town.id;a.connectGoal=-1;a.blockedTurns=0;}
  int work=ConnectWork(town);ConnectStep(u);return "Joining "+town.name+" to your capital: "+work+(work==1?" tile":" tiles")+" of road to lay. The worker goes on to the next cut-off town after it.";}
 void EndConnect(Unit u,string note){foreach(var a in WorkerTeam(u)){a.connectOrder=false;a.connectCity=-1;a.connectGoal=-1;}if(u.owner==0&&note!="")Note(note,u.y*Width+u.x);}
 // A job or road given by hand replaces the order: it does not come back when that job is done (ChatGPT's review).
 public void EndConnectOrder(Unit u){if(u==null)return;foreach(var a in WorkerTeam(u)){if(!a.connectOrder)continue;a.connectOrder=false;a.connectCity=-1;a.connectGoal=-1;a.roadOrder=false;if(a.roadPath!=null)a.roadPath.Clear();}}
 // Called each turn, and when the order is given: start the next piece of work whenever the worker is free.
 public void ConnectStep(Unit u){
  if(u==null||!u.connectOrder||u.flee!=0)return;if(u.job>0||u.hasOrder){u.blockedTurns=0;return;}
  // On a road run and not building: it steps on this turn, unless something stands in the way. Three turns of that and the way
  // is thought out again, so an enemy on the road never holds the worker for ever (ChatGPT's review).
  if(u.roadOrder){if(++u.blockedTurns<3)return;foreach(var a in WorkerTeam(u)){a.roadOrder=false;if(a.roadPath!=null)a.roadPath.Clear();}}
  u.blockedTurns=0;
  var town=cities.Find(c=>c.id==u.connectCity&&c.owner==u.owner);List<Tile> run=null;
  // The road into one town (CaravanRoads.cs): that road and no other.
  if(u.connectGoal>0){if(town==null){EndConnect(u,"");return;}run=TownRoadRun(u,town);if(run==null)return;}
  else run=town!=null&&!Connected(town)?ConnectRun(u,town):null;
  if(run==null){town=ConnectTarget(u);if(town==null){EndConnect(u,CutOffTowns(u.owner).Count==0?"Every town is joined to your capital: the worker's task is done.":"The worker can join no more towns to your capital: no way is left for a road.");return;}
   foreach(var a in WorkerTeam(u))a.connectCity=town.id;run=ConnectRun(u,town);if(run==null){EndConnect(u,"");return;}}
  var first=run[0];var team=WorkerTeam(u).ToList();int id=town.id,goal=u.connectGoal;
  // Everyone in the team walks to the start of the gap; the road is begun once they are all there.
  var away=team.Where(m=>m.x!=first.x||m.y!=first.y).ToList();
  if(away.Count>0){bool leader=away.Contains(u);foreach(var m in away){if(m.hasOrder)continue;if(!Order(m,first.x,first.y)){m.connectOrder=false;m.connectCity=-1;m.connectGoal=-1;continue;}m.connectOrder=true;m.connectCity=id;m.connectGoal=goal;}
   if(leader&&!u.connectOrder&&u.owner==0)Note("The worker cannot reach the road it was to lay for "+town.name+".",u.y*Width+u.x);return;}
  if(u.moves>0){string why=JobReason(u,1);if(why!=""){EndConnect(u,"The road to "+town.name+" stopped: "+why);return;}}
  PlanRoad(u,run);foreach(var a in team){a.connectOrder=true;a.connectCity=id;a.connectGoal=goal;}
 }
}
}
