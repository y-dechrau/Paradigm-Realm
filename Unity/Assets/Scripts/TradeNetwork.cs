using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Owner order, 18 Dec 2026: roads, rivers and the sea decide what a town is worth. One network joins a civilisation's towns:
// roads and, once it knows Sailing, every river its towns stand on or beside (the river is the road), and the sea between its
// coastal towns once it knows Sailing. A town not joined to its capital keeps only half its Trade. After Civilization IV (rivers
// and coast carry trade with Sailing), Civilization V (a joined town pays by its size) and Old World (roads, rivers and open
// water are one network). Every number is in TradeRules.
public static class TradeRules {
 public const int SeaReach=12;        // tiles between two coastal towns that trade by sea; a Harbour or linked Port at either end has no limit
 public const int JoinedGoldBase=1,JoinedGoldPerSize=3,JoinedGoldCap=5; // gold from a town joined to the capital: 1 + size/3, at most 5
 public const int HarbourGold=2;      // more for a joined coastal town with a Harbour
 public const int IsolatedKeeps=2;    // a town not joined keeps 1/2 of its Trade, rounded up
 // Whose land a road must lie on to carry trade for a people: its own, or land nobody owns (owner order, 30 Dec 2026, after a town two
 // tiles beyond the border was held to be cut off from the capital its road led to).
 public static bool RoadJoins(int owner,int landOwner){return landOwner==owner||landOwner<0;}
}
public partial class World {
 [NonSerialized] Dictionary<int,bool> joinedBefore;
 // A people can join its towns once it knows The Wheel (roads) or Sailing (rivers and the sea); before that nobody expects it.
 public bool CanJoinTowns(int owner){return HasTech(owner,"wheel")||HasTech(owner,"sailing");}
 public bool HasHarbour(City c){return HasBuilding(c,43)||c.portLinked;}
 public bool SeaTown(City c){return c.portLinked||NextToBigWater(c.x,c.y);}
 // An enemy warship beside a coastal town (or its port) closes its sea lanes.
 public bool Blockaded(City c){
  if(!AtWarWithAnyone(c.owner))return false;int px=c.portLinked?c.portX:c.x,py=c.portLinked?c.portY:c.y;
  foreach(var u in units)if(u.owner!=c.owner&&IsNaval(u.type)&&Power[u.type]>0&&AtWar(c.owner,u.owner)&&(Distance(u.x,u.y,c.x,c.y)<=1||Distance(u.x,u.y,px,py)<=1))return true;return false;}
 HashSet<int> SeasOf(City c){
  var seas=new HashSet<int>();int px=c.portLinked&&c.portX>=0?c.portX:c.x,py=c.portLinked&&c.portX>=0?c.portY:c.y;
  for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(px,py,dx,dy);if(n!=null&&IsWater(n.terrain)&&WaterBodySize(n.x,n.y)>=BigWater)seas.Add(SeaRegionOf(n.y*Width+n.x));}
  return seas;}
 sealed class JoinPlan {public int owner;public bool sailing,highways;/* by highway only, for HighwayNetwork */public Dictionary<int,City> cityAt=new Dictionary<int,City>();public HashSet<int> blocked;public List<City> ports=new List<City>();public Dictionary<int,HashSet<int>> seas=new Dictionary<int,HashSet<int>>();}
 JoinPlan PlanJoins(int owner){
  var plan=new JoinPlan{owner=owner,sailing=HasTech(owner,"sailing")};
  foreach(var c in cities)if(c.owner==owner)plan.cityAt[c.y*Width+c.x]=c;
  if(AtWarWithAnyone(owner)){plan.blocked=new HashSet<int>();foreach(var u in units)if(u.owner!=owner&&AtWar(owner,u.owner)&&(!seenBlocksOnly||VisibleTo(owner,u.x,u.y)))plan.blocked.Add(u.y*Width+u.x);}
  if(plan.sailing&&plan.cityAt.Count>1)foreach(var c in plan.cityAt.Values)if(SeaTown(c)&&!Blockaded(c)){var seas=SeasOf(c);if(seas.Count>0){plan.ports.Add(c);plan.seas[c.id]=seas;}}
  return plan;}
 // Does a river tile carry this people's trade, once it knows Sailing? The whole river does (owner, 1 Jan 2027: "once sailing is discovered
 // any cities that are constructed next to or on the same river, this will act as a connected trade route"): through other peoples' land
 // as well, unless they are at war, and along stretches nobody has walked. Boats need no road laid and no leave to pass.
 public bool RiverCarries(int owner,Tile t){return t.terrain==7&&(TradeRules.RoadJoins(owner,t.owner)||!AtWar(owner,t.owner));}
 // Every tile joined to this town: roads, towns, rivers with Sailing and sea lanes; never through a
 // tile an enemy unit stands on.
 HashSet<int> Joined(JoinPlan plan,City start){
  var set=new HashSet<int>();var q=new Queue<Tile>();int home=start.y*Width+start.x;set.Add(home);q.Enqueue(tiles[home]);
  while(q.Count>0){
   var t=q.Dequeue();City here;
   if(plan.ports.Count>1&&plan.cityAt.TryGetValue(t.y*Width+t.x,out here)&&plan.seas.ContainsKey(here.id)){
    var mine=plan.seas[here.id];bool harbour=HasHarbour(here);
    foreach(var other in plan.ports){int cell=other.y*Width+other.x;if(other==here||set.Contains(cell)||!plan.seas[other.id].Overlaps(mine))continue;
     if(!harbour&&!HasHarbour(other)&&Distance(here.x,here.y,other.x,other.y)>TradeRules.SeaReach)continue;set.Add(cell);q.Enqueue(tiles[cell]);}}
   for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
    var n=Step(t.x,t.y,dx,dy);if(n==null)continue;int at=n.y*Width+n.x;
    if(!(plan.sailing&&RiverCarries(plan.owner,n))&&(!TradeRules.RoadJoins(plan.owner,n.owner)||!(plan.highways?HighwayCarries(plan.owner,n):Paved(n))&&!plan.cityAt.ContainsKey(at)))continue;
    if(plan.blocked!=null&&plan.blocked.Contains(at))continue;if(set.Add(at))q.Enqueue(n);}}
  return set;}
 // A town that could be joined to its capital and is not: it keeps half its Trade and has one content citizen fewer.
 // Never the capital, never before the people can join towns, never a town in another world than its capital, and never
 // the peoples of the other worlds (their towns are not planned around roads; owner to decide).
 public bool Isolated(City c){
  if(!modernRules||c==null||!CanJoinTowns(c.owner)||IsNativeNation(c.owner))return false;var capital=CapitalCity(c.owner);
  if(capital==null||capital==c||At(capital.x,capital.y).realm!=At(c.x,c.y).realm)return false;return !Connected(c);}
 public int IsolationLoss(City c,int trade){return trade>0&&Isolated(c)?trade-(trade+TradeRules.IsolatedKeeps-1)/TradeRules.IsolatedKeeps:0;}
 // Gold a town earns the treasury for being joined to the capital.
 public int JoinedGold(City c){
  var capital=CapitalCity(c.owner);if(capital==null||capital==c||!Connected(c))return 0;if(!modernRules)return 3;
  return Math.Min(TradeRules.JoinedGoldCap,TradeRules.JoinedGoldBase+c.pop/TradeRules.JoinedGoldPerSize)+(HasBuilding(c,43)&&NextToBigWater(c.x,c.y)?TradeRules.HarbourGold:0);}
 // How this town is joined, for the player: "road", "river", "sea" or "" when it is not.
 public string JoinedBy(City c){
  var capital=CapitalCity(c.owner);if(capital==null||capital==c||!Connected(c))return "";
  var plan=PlanJoins(c.owner);var sea=plan.ports;var saved=plan.sailing;plan.ports=new List<City>();plan.sailing=false;if(Joined(plan,capital).Contains(c.y*Width+c.x))return "road";
  plan.sailing=saved;if(Joined(plan,capital).Contains(c.y*Width+c.x))return "river";return "sea";}
 // The player hears when a town is cut off from the capital or joined to it again (pillaged road, blockade, new road).
 void NoteJoinChanges(){
  if(!modernRules||!CanJoinTowns(0))return;var now=new Dictionary<int,bool>();
  foreach(var c in cities)if(c.owner==0)now[c.id]=!Isolated(c);
  if(joinedBefore!=null)foreach(var c in cities){bool was;if(c.owner!=0||!joinedBefore.TryGetValue(c.id,out was)||was==now[c.id])continue;
   Note(now[c.id]?c.name+" is joined to your capital again: its trade flows freely.":c.name+" is cut off from your capital"+(SeaTown(c)&&Blockaded(c)?" (its sea lanes are blockaded)":"")+": half its trade is lost until a road, river or sea lane joins it.");}
  joinedBefore=now;}
}
}
namespace ParadigmRealm { public partial class World {
 // Checks only: whether two shore tiles look onto the same large body of water.
 internal bool SameSeaForChecks(Tile a,Tile b){Func<Tile,System.Collections.Generic.HashSet<int>> seas=t=>{var s=new System.Collections.Generic.HashSet<int>();for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&IsWater(n.terrain)&&WaterBodySize(n.x,n.y)>=BigWater)s.Add(SeaRegionOf(n.y*Width+n.x));}return s;};return seas(a).Overlaps(seas(b));}
} }
