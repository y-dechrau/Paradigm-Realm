using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Rivals build roads as part of their development (owner request, 27 Nov 2026). Before, a rival worker scored a road lowest of all
// jobs and built one only to a port or an improved resource, so in a 150-turn test game no rival joined a single town to its
// capital. Now each civilisation plans, every few turns, a road from every town not yet joined to the nearest town that is (its
// capital first): the land route its own worker would walk, inside its own borders (only roads on its own land join a network).
// Its workers take those tiles before other roads (CityRoadNeeds in ImproveAI). Since 30 Dec 2026 a road is free to keep and may cross
// land nobody owns; the player's own automatic workers plan by the same lists, and roads to resources are planned too.
public partial class World {
 [NonSerialized] Dictionary<int,HashSet<int>> cityRoads;[NonSerialized] Dictionary<int,int> cityRoadsTurn;
 public const int CityRoadReach=10,CityRoadEvery=3;
 // A people whose towns go hungry farms before it builds roads.
 bool hungerNow(int owner){return aiHunger;}
 public HashSet<int> CityRoadNeeds(int owner){
  if(cityRoads==null){cityRoads=new Dictionary<int,HashSet<int>>();cityRoadsTurn=new Dictionary<int,int>();}
  HashSet<int> have;int when;if(cityRoads.TryGetValue(owner,out have)&&cityRoadsTurn.TryGetValue(owner,out when)&&turn-when<CityRoadEvery){have.RemoveWhere(i=>Explored(owner,tiles[i])&&Paved(Told(owner,tiles[i])));return have;}
  var needs=new HashSet<int>();cityRoads[owner]=needs;cityRoadsTurn[owner]=turn;
  if(!HasTech(owner,"wheel"))return needs;
  var own=cities.Where(c=>c.owner==owner).OrderBy(c=>c.id).ToList();if(own.Count<2)return needs;
  var joined=own.Where(Connected).ToList();if(joined.Count==0)return needs;
  foreach(var c in own){if(joined.Contains(c))continue;
   var to=joined.OrderBy(j=>Distance(j.x,j.y,c.x,c.y)).First();if(Distance(to.x,to.y,c.x,c.y)>CityRoadReach)continue;
   var course=RoadCourse(owner,to.x,to.y,c.x,c.y);if(course==null||course.Count==0)continue;
   // A road through another people's land joins nothing, so such a course is not worth starting.
   // Land not explored counts as open ground, and land out of the player's sight as it was last seen: the choice gives nothing away.
   if(course.Any(t=>Explored(owner,t)&&!TradeRules.RoadJoins(owner,Told(owner,t).owner)))continue;
   foreach(var t in course){var s=Told(owner,t);if(!Explored(owner,t)||!Paved(s)&&!IsWater(s.terrain))needs.Add(t.y*Width+t.x);}}
  return needs;
 }
 // Roads that bring in a worked resource the people's network does not reach: the shortest way to it, of a few tiles at most.
 [NonSerialized] Dictionary<int,HashSet<int>> goodsRoads;[NonSerialized] Dictionary<int,int> goodsRoadsTurn;public const int GoodsRoadReach=6,GoodsRoadEvery=5;
 public HashSet<int> ResourceRoadNeeds(int owner){
  if(goodsRoads==null){goodsRoads=new Dictionary<int,HashSet<int>>();goodsRoadsTurn=new Dictionary<int,int>();}
  HashSet<int> have;int when;if(goodsRoads.TryGetValue(owner,out have)&&goodsRoadsTurn.TryGetValue(owner,out when)&&turn-when<GoodsRoadEvery){have.RemoveWhere(i=>Paved(tiles[i]));return have;}
  var needs=new HashSet<int>();goodsRoads[owner]=needs;goodsRoadsTurn[owner]=turn;if(!HasTech(owner,"wheel"))return needs;
  var net=Network(owner);if(net.Count==0)return needs;bool sailing=HasTech(owner,"sailing");
  foreach(var t in TilesOwnedBy(owner)){int cell=t.y*Width+t.x;if(t.resource<=0||net.Contains(cell)||!Improved(t,t.resource)||!ResourceKnown(owner,t.resource)||!RoadGround(owner,t))continue;
   var course=CourseFrom(owner,cell,net,sailing,GoodsRoadReach*18);if(course==null)continue;var lay=course.Where(c=>!CarriesTrade(owner,c,sailing)).ToList();if(!CarriesTrade(owner,t,sailing)&&!lay.Contains(t))lay.Add(t);
   if(lay.Count<=GoodsRoadReach&&lay.All(c=>nations[owner].known[c.y*Width+c.x]))foreach(var c in lay)needs.Add(c.y*Width+c.x);}
  return needs;}
 // ---------- a rival's highways ----------
 // The way a highway would take from a town to what its people's highways already join, over roads that lie there: town last; null when
 // no road leads there.
 public List<Tile> HighwayCourse(City town){
  int owner=town.owner;var net=HighwayNetwork(owner);int start=town.y*Width+town.x;if(net.Count==0||net.Contains(start))return null;
  var best=new Dictionary<int,int>{{start,0}};var from=new Dictionary<int,int>();var open=new SortedSet<long>{start};int goal=-1;
  while(open.Count>0){long top=open.Min;open.Remove(top);int cost=(int)(top>>32),at=(int)(top&0x7fffffff);if(best[at]!=cost)continue;if(net.Contains(at)){goal=at;break;}
   foreach(var n in Neighbours(tiles[at])){int c=n.y*Width+n.x;if(!TradeRules.RoadJoins(owner,n.owner)||!Paved(n)&&!net.Contains(c))continue;int all=cost+(HighwayLaid(n)?1:n.terrain==7?20:10),had;if(best.TryGetValue(c,out had)&&had<=all)continue;best[c]=all;from[c]=at;open.Add(((long)all<<32)|(uint)c);}}
  if(goal<0)return null;var way=new List<Tile>();for(int at=goal;at!=start;at=from[at])way.Add(tiles[at]);way.Add(tiles[start]);return way;}
 [NonSerialized] Dictionary<int,HashSet<int>> highwayPlans;[NonSerialized] Dictionary<int,int> highwayPlansTurn;public const int HighwayEvery=5;
 // A rival makes a highway of the road to one town at a time: the one whose Trade pays best for it, while its budget has the gold to spare.
 public HashSet<int> HighwayNeeds(int owner){
  if(highwayPlans==null){highwayPlans=new Dictionary<int,HashSet<int>>();highwayPlansTurn=new Dictionary<int,int>();}
  HashSet<int> have;int when;if(highwayPlans.TryGetValue(owner,out have)&&highwayPlansTurn.TryGetValue(owner,out when)&&turn-when<HighwayEvery){have.RemoveWhere(i=>HighwayLaid(tiles[i]));return have;}
  var needs=new HashSet<int>();highwayPlans[owner]=needs;highwayPlansTurn[owner]=turn;if(!modernRules||HighwayTechMissing(owner)!=""||IsNativeNation(owner))return needs;
  int spare=Budget(owner)[2]-2,most=0;if(spare<=0)return needs;
  foreach(var c in cities){if(c.owner!=owner||!Connected(c)||OnHighway(c))continue;var way=HighwayCourse(c);if(way==null)continue;var lay=way.Where(t=>!HighwayLaid(t)).ToList();int gold=NewHighwayGold(lay,owner),gain=Trade(c)*HighwayRules.TradePercent/100;
   if(lay.Count==0||gold>spare||gain<gold||gain-gold+1<=most)continue;most=gain-gold+1;needs.Clear();foreach(var t in lay)needs.Add(t.y*Width+t.x);}
  return needs;}
 // A rival whose treasury is empty and still losing gold lets its highways go back to plain roads, stops work on any other, and plans none
 // for a while.
 public const int HighwayRest=25;
 void RivalHighwayUpkeep(int owner){if(owner==0||HighwayUpkeep(owner)==0||nations[owner].gold>0||Budget(owner)[2]>=0)return;GiveUpHighway(owner,tiles.Where(t=>HighwayHere(t)&&HighwayPayer(t)==owner).ToList());
  foreach(var u in units)if(u.owner==owner&&u.type==1){if(u.job==HighwayRules.Job){u.job=0;u.jobTurns=0;}if(u.sentJob==HighwayRules.Job)u.sentJob=u.sentCell=0;}
  if(highwayPlans==null){highwayPlans=new Dictionary<int,HashSet<int>>();highwayPlansTurn=new Dictionary<int,int>();}highwayPlans[owner]=new HashSet<int>();highwayPlansTurn[owner]=turn+HighwayRest-HighwayEvery;}
}
}
