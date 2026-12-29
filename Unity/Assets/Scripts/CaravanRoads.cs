using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Owner orders, 21 Dec 2026: "caravans can only travel along roads. a city cannot produce a caravan if it is not connected to
// another city", "there should say somewhere that a city is connected to another city by road/river/sea" and "when a worker is in
// a city the user can select road construction into the city, this ensures that the road is formed connecting the city to the road".
//  - A caravan steps only onto a road or a town: no open country, no ships. One that already stands off the road (an older save)
//    may walk until it reaches one, so none is stranded.
//  - A town builds a Caravan only when a road leads from it to another town: one of its people's own, or a road that comes up
//    beside a foreign one (a caravan trades from the next tile). One already being built waits until the road is there.
//  - JoinLine says how a town is joined, for the town's card.
//  - The Road order given to a worker standing in a town lays the road that joins that town: to the capital's roads when no road
//    leads there yet, otherwise to the nearest roads of another of your towns. Roads only: rivers and the sea join trade, but
//    this order is about the road. It ends when that one road is laid (Unit.connectGoal; ConnectTowns.cs does the walking).
public partial class World {
 public const int CaravanUnit=11;
 bool CaravanGround(Tile t){return t!=null&&(Paved(t)||CityCentres().Contains(t.y*Width+t.x));}
 bool CaravanMayEnter(Unit u,Tile t){if(CaravanGround(t))return true;if(IsWater(t.terrain))return false;/* off the road already (an older save), or aboard a ship: it may walk on land until it reaches a road */var on=At(u.x,u.y);return on!=null&&(IsWater(on.terrain)||!CaravanGround(on));}
 [NonSerialized] Dictionary<int,bool> caravanMemo;[NonSerialized] object caravanMemoFor;[NonSerialized] int caravanMemoTurn=-1;
 // Does a road a caravan could walk lead from this town to another town?
 public bool RoadToAnotherTown(City c){
  if(c==null)return false;Network(c.owner);
  if(caravanMemo==null||!ReferenceEquals(caravanMemoFor,networks)||caravanMemoTurn!=turn){caravanMemo=new Dictionary<int,bool>();caravanMemoFor=networks;caravanMemoTurn=turn;}
  bool known;if(caravanMemo.TryGetValue(c.id,out known))return known;
  var centres=CityCentres();int start=c.y*Width+c.x;var seen=new HashSet<int>{start};var q=new Queue<Tile>();q.Enqueue(tiles[start]);bool found=false;
  while(q.Count>0&&!found){var t=q.Dequeue();
   foreach(var n in Neighbours(t)){int at=n.y*Width+n.x;if(seen.Contains(at))continue;
    if(centres.Contains(at)){var other=cities.Find(o=>o.x==n.x&&o.y==n.y);if(other==null)continue;
     /* a foreign town is traded with from the road beside it; one of your own is walked into, and through */
     if(other.owner!=c.owner){if(!AtWar(c.owner,other.owner)){found=true;break;}continue;}
     found=true;break;}
    if(!Paved(n)||IsWater(n.terrain)||!CanEnter(c.owner,n))continue;seen.Add(at);q.Enqueue(n);}}
  caravanMemo[c.id]=found;return found;}
 public string CaravanReason(City c){return RoadToAnotherTown(c)?"":"Requires a road from "+c.name+" to another town: caravans keep to the roads";}
 // How a town is joined to the rest, in a few words; "" when there is nothing to say yet (one town, or no Wheel and no Sailing).
 public string JoinLine(City c){
  if(c==null||!CanJoinTowns(c.owner))return "";var capital=CapitalCity(c.owner);if(capital==null)return "";
  var own=cities.Where(o=>o.owner==c.owner&&o!=capital&&At(o.x,o.y).realm==At(capital.x,capital.y).realm).ToList();
  if(c==capital){if(own.Count==0)return "";int joined=own.Count(Connected);return "Capital: "+joined+" of "+own.Count+(own.Count==1?" town":" towns")+" joined to it";}
  if(At(c.x,c.y).realm!=At(capital.x,capital.y).realm){var near=RoadMates(c);return near.Count>0?"Joined by road to "+Names(near):"In another world than "+capital.name+": joined to no town";}
  string by=JoinedBy(c);if(by!="")return "Joined to "+capital.name+" by "+by;
  var mates=RoadMates(c);return "Cut off from "+capital.name+(mates.Count>0?"; road to "+Names(mates):"");}
 static string Names(List<City> list){return list.Count==1?list[0].name:list.Count==2?list[0].name+" and "+list[1].name:list[0].name+" and "+(list.Count-1)+" more";}
 HashSet<int> RoadJoined(City from){var plan=PlanJoins(from.owner);plan.ports=new List<City>();plan.sailing=false;return Joined(plan,from);}
 List<City> RoadMates(City c){var set=RoadJoined(c);return cities.Where(o=>o!=c&&o.owner==c.owner&&set.Contains(o.y*Width+o.x)).OrderBy(o=>Distance(o.x,o.y,c.x,c.y)).ToList();}
 // The road that would join this town: to the capital's roads first, else to the nearest roads of another of your towns.
 // Town first; null when no such road can be laid or none is wanted.
 public List<Tile> TownRoadCourse(City town){
  if(town==null)return null;int owner=town.owner;var mine=RoadJoined(town);var capital=CapitalCity(owner);int realm=At(town.x,town.y).realm;
  if(capital!=null&&capital!=town&&At(capital.x,capital.y).realm==realm&&!mine.Contains(capital.y*Width+capital.x)){var course=CourseTo(town,RoadJoined(capital),false);if(course!=null&&course.Count>1)return course;}
  var others=new HashSet<int>();foreach(var o in cities){int at=o.y*Width+o.x;if(o.owner!=owner||o==town||At(o.x,o.y).realm!=realm||mine.Contains(at)||others.Contains(at))continue;others.UnionWith(RoadJoined(o));}
  if(others.Count==0)return null;var way=CourseTo(town,others,false);return way!=null&&way.Count>1?way:null;}
 City WorkerTown(Unit u){return u==null?null:cities.Find(c=>c.x==u.x&&c.y==u.y&&c.owner==u.owner);}
 // "" when a worker standing in a town can be told to lay the road into it.
 public string TownRoadReason(Unit u){
  if(u==null||u.type!=1)return "Only workers build roads.";if(!HasTech(u.owner,"wheel"))return "Requires "+TechnologyCatalog.Called("wheel")+".";var town=WorkerTown(u);if(town==null)return "The worker is not in one of your towns.";
  if(cities.Count(c=>c.owner==u.owner)<2)return "You have only one town.";
  var course=TownRoadCourse(town);if(course==null)return town.name+" already has a road to every town a road can reach.";
  if(NearestRun(u,ConnectRuns(u.owner,course,0))==null)return "The worker cannot reach where the road must be laid.";return "";}
 public string OrderTownRoad(Unit u){
  string why=TownRoadReason(u);if(why!="")return why;var town=WorkerTown(u);var course=TownRoadCourse(town);var goal=course[course.Count-1];int work=RunsWork(ConnectRuns(u.owner,course,0));
  var capital=CapitalCity(u.owner);bool toCapital=capital!=null&&RoadJoined(capital).Contains(goal.y*Width+goal.x);
  foreach(var a in WorkerTeam(u)){CancelOrder(a);a.autoWork=false;a.roadOrder=false;if(a.roadPath!=null)a.roadPath.Clear();a.connectOrder=true;a.connectCity=town.id;a.connectGoal=goal.y*Width+goal.x;a.blockedTurns=0;}
  ConnectStep(u);return "Laying the road out of "+town.name+" to "+(toCapital?capital.name+"'s roads":"the nearest road to another town")+": "+work+(work==1?" tile":" tiles")+" of road.";}
 // The next piece of that one road for this worker; null (with the order ended) when it is laid or cannot be.
 List<Tile> TownRoadRun(Unit u,City town){
  if(RoadJoined(town).Contains(u.connectGoal)){EndConnect(u,"The road into "+town.name+" is laid.");return null;}
  var course=CourseTo(town,new HashSet<int>{u.connectGoal},false);var run=course==null?null:NearestRun(u,ConnectRuns(u.owner,course,0));
  if(run==null)EndConnect(u,"The road into "+town.name+" stopped: no way is left for it.");return run;}
}
}
