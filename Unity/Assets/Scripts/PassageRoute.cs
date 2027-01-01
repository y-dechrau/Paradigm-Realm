using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The way through (owner, 1 Jan 2027: "when a civilisation wants to cross through a territory the civilisation giving permission can dictate
// the route of passage"). A passage agreement may carry a marked way: the host's tiles the guest may use. An empty way is all the land, so
// every older agreement stands as it was.
//  - You are the host: you mark the way on the map (PassageRouteUI.cs). It must be one unbroken way over your land, outside your towns, with
//    an opening at each end. A rival at war takes it only if it leads towards its enemy.
//  - A rival is the host: you say where you wish to go, and it chooses the way: by its roads where it has them, clear of its towns where it
//    can. A friend opens all its land. One way costs less than all the land.
//  - Between rivals passage is still over all the land.
public partial class World {
 public const int RouteMax=60;
 public static bool HasWay(List<int> way){return way!=null&&way.Count>0;}
 static long WayKey(int guest,int host){return guest*100000L+host;}
 [NonSerialized] Dictionary<long,HashSet<int>> passageWays;
 bool WayGround(int host,Tile t,HashSet<int> towns){return t!=null&&t.owner==host&&!IsImpassable(t.terrain)&&!towns.Contains(t.y*Width+t.x);}
 HashSet<int> TownCells(int owner){var s=new HashSet<int>();foreach(var c in cities)if(c.owner==owner)s.Add(c.y*Width+c.x);return s;}
 // The ground beyond the host's border that a guest on this tile could step to.
 IEnumerable<Tile> Beyond(int guest,int host,Tile t){foreach(var n in TilesAround(t.x,t.y,1))if(n!=t&&n.owner!=host&&n.realm==t.realm&&!IsImpassable(n.terrain)&&CanEnter(guest,n))yield return n;}
 // What is wrong with a way through the host's land ("" when it will do). Only the player draws one; a rival's own way is its own affair.
 public string WayProblem(int host,int guest,List<int> way){
  if(!HasWay(way))return "";string whose=host==0?"your":NationName(host)+"'s";
  if(way.Count>RouteMax)return "A way may be "+RouteMax+" tiles long at most.";
  var towns=TownCells(host);foreach(int c in way)if(c<0||c>=tiles.Length||!WayGround(host,tiles[c],towns))return "The way must lie on "+whose+" own land, outside the towns.";
  var all=new HashSet<int>(way);var seen=new HashSet<int>{way[0]};var q=new Queue<int>();q.Enqueue(way[0]);
  while(q.Count>0){var t=tiles[q.Dequeue()];foreach(var n in TilesAround(t.x,t.y,1)){int c=n.y*Width+n.x;if(all.Contains(c)&&seen.Add(c))q.Enqueue(c);}}
  if(seen.Count<all.Count)return "The way is broken: every tile must touch the next.";
  if(host!=0)return "";
  Tile a,b;if(!WayEnds(guest,host,way,out a,out b))return "The way must reach your border at both ends, so they can come in and go out.";
  return "";}
 // The two openings that lie furthest apart; false when there is only one.
 bool WayEnds(int guest,int host,List<int> way,out Tile a,out Tile b){
  a=b=null;var open=new List<Tile>();foreach(int c in way)foreach(var n in Beyond(guest,host,tiles[c]))if(!open.Contains(n))open.Add(n);
  int best=1;foreach(var p in open)foreach(var q in open){int d=Distance(p.x,p.y,q.x,q.y);if(d>best&&(d>2||Apart(host,p,q))){best=d;a=p;b=q;}}return a!=null;}
 // Two tiles on either side of land one tile wide: nothing but the host's land, or ground nobody walks, lies between them.
 bool Apart(int host,Tile p,Tile q){foreach(var n in TilesAround(p.x,p.y,1))if(n!=p&&n!=q&&n.owner!=host&&!IsImpassable(n.terrain)&&Distance(n.x,n.y,q.x,q.y)<=1)return false;return true;}
 // Does this way take a guest at war nearer to an enemy? With no war, any true crossing is of use.
 public bool WayServes(int guest,int host,List<int> way){
  if(!HasWay(way))return true;var home=CapitalOf(guest);if(home==null)return false;
  var open=way.SelectMany(c=>Beyond(guest,host,tiles[c])).ToList();if(open.Count==0)return false;
  var enter=open.OrderBy(t=>Distance(t.x,t.y,home.x,home.y)).First();bool war=false;
  for(int x=0;x<civCount;x++){if(x==guest||x==host||!AtWar(guest,x))continue;var foe=CapitalOf(x);if(foe==null||At(foe.x,foe.y).realm!=enter.realm)continue;war=true;int from=Distance(enter.x,enter.y,foe.x,foe.y);if(open.Any(t=>Distance(t.x,t.y,foe.x,foe.y)+2<=from))return true;}
  return !war;}
 // Your answer to a rival that asks to cross: agreed, by the way you marked (none marked: all your land). "" when it is settled.
 public string GrantPassage(int id,List<int> way){
  var o=offers.Find(x=>x.id==id&&x.to==0&&x.status==0);if(o==null||!o.askPassage)return "That proposal has lapsed.";
  string why=WayProblem(0,o.from,way);if(why!="")return why;
  if(!WayServes(o.from,0,way))return NationName(o.from)+": \"That way does not bring us nearer our enemy. Mark another.\"";
  o.askRoute=HasWay(way)?new List<int>(way):null;return RespondToOffer(id,true)?"":o.answer==""?"It could not be agreed.":o.answer;}
 // The way a rival would let this guest take towards a goal (-1: to its far side). False, with the reason, when it has none to offer;
 // true with no tiles when it opens all its land.
 public bool TheirWay(int host,int guest,int goal,out List<int> way,out string why){
  way=new List<int>();why="";int mood=Attitude(host,guest);if(mood==Attitudes.Friendly||mood==Attitudes.Loyal){why="They are your friends: all their land is open to you.";return true;}
  var seat=CapitalOf(host);var home=CapitalOf(guest);if(seat==null||home==null){why="They have no land to cross.";return false;}
  int realm=At(seat.x,seat.y).realm;City near=cities.Where(c=>c.owner==guest&&At(c.x,c.y).realm==realm).OrderBy(c=>Distance(c.x,c.y,seat.x,seat.y)).ThenBy(c=>c.id).FirstOrDefault();if(near==null)near=home;
  var towns=TownCells(host);var close=new HashSet<int>();foreach(int c in towns)foreach(var n in TilesAround(tiles[c].x,tiles[c].y,1))close.Add(n.y*Width+n.x);
  // The land, and its openings.
  var land=new List<int>();var gates=new Dictionary<int,List<Tile>>();
  for(int c=0;c<tiles.Length;c++){var t=tiles[c];if(t.owner!=host||t.realm!=realm||!WayGround(host,t,towns))continue;land.Add(c);var b=Beyond(guest,host,t).ToList();if(b.Count>0)gates[c]=b;}
  if(gates.Count==0){why="Their land has no open border on this side.";return false;}
  bool inside=goal>=0&&goal<tiles.Length&&tiles[goal].owner==host;
  if(inside&&!WayGround(host,tiles[goal],towns)){why="They will lead no one into their towns. Choose a place beside it.";return false;}
  if(goal>=0&&tiles[goal].realm!=realm){why="That place is in another world.";return false;}
  if(goal<0){int far=-1;foreach(var g in gates)foreach(var t in g.Value){int d=Distance(t.x,t.y,near.x,near.y);if(d>far){far=d;goal=t.y*Width+t.x;}}}
  var aim=tiles[goal];
  int end=-1;var from=new Dictionary<int,int>();
  // The cheapest way in may be a side door that brings nobody nearer: then, for each opening out, nearest the goal first, only doors that
  // lie far enough behind it are tried.
  var exits=new List<int>{int.MinValue};if(!inside)exits.AddRange(gates.Values.Select(g=>g.Min(t=>Distance(t.x,t.y,aim.x,aim.y))).Distinct().OrderBy(d=>d));
  foreach(int nearest in exits){if(end>=0)break;
  var cost=new Dictionary<int,int>();from.Clear();var root=new Dictionary<int,int>();var open=new SortedSet<long>();
  Action<int,int,int,int> reach=(c,v,before,entry)=>{int old;if(cost.TryGetValue(c,out old)){if(old<=v)return;open.Remove(((long)old<<32)|(uint)c);}cost[c]=v;from[c]=before;root[c]=entry;open.Add(((long)v<<32)|(uint)c);};
  foreach(var g in gates){if(nearest!=int.MinValue&&g.Value.Max(t=>Distance(t.x,t.y,aim.x,aim.y))<nearest+3)continue;int d=int.MaxValue;foreach(var t in g.Value)d=Math.Min(d,Distance(t.x,t.y,near.x,near.y));reach(g.Key,4*d,-1,g.Value.Max(t=>Distance(t.x,t.y,aim.x,aim.y)));}
  int least=int.MaxValue;
  while(open.Count>0){long top=open.Min;open.Remove(top);int c=(int)(top&0xffffffff),v=(int)(top>>32);if(v>=least)break;var t=tiles[c];
   if(inside){if(c==goal){end=c;break;}}
   else{List<Tile> outs;if(gates.TryGetValue(c,out outs)){int d=outs.Min(x=>Distance(x.x,x.y,aim.x,aim.y));if(d+3<=root[c]&&v+4*d<least){least=v+4*d;end=c;}}}
   foreach(var n in TilesAround(t.x,t.y,1)){int k=n.y*Width+n.x;if(k==c||!WayGround(host,n,towns))continue;reach(k,v+(Paved(t)&&Paved(n)?2:RoughGround(n)?6:4)+(close.Contains(k)?8:0),c,root[c]);}}}
  if(end<0){why=inside?"No way of theirs leads there.":"No way across their land brings you nearer that place.";return false;}
  for(int c=end;c>=0;c=from[c])way.Add(c);way.Reverse();
  if(way.Count>RouteMax){way.Clear();why="That is further than they would lead you: "+RouteMax+" tiles at most.";return false;}
  return true;}
 // A strip one tile wide has an opening on each side; a dent in a border has not.
 internal static void StripForChecks(){
  var w=World.New(341,"Strip",0,1,1,0,1,2,3,hex:true,rations:true);var at=w.tiles.First(t=>t.realm==0&&t.y>10&&t.y<w.MainHeight-10&&w.cities.All(c=>w.Distance(c.x,c.y,t.x,t.y)>9));
  foreach(var t in w.TilesAround(at.x,at.y,5)){t.terrain=0;t.owner=-1;}var a=w.Step(at.x,at.y,HexDi[0],HexDj[0]);var b=w.Step(at.x,at.y,-HexDi[0],-HexDj[0]);foreach(var t in w.TilesAround(at.x,at.y,1))if(t!=a&&t!=b)t.owner=0;
  var way=new List<int>{at.y*w.Width+at.x};string why=w.WayProblem(0,1,way);if(why!="")throw new Exception("Way: a strip one tile wide may be crossed ("+why+")");
  foreach(var t in w.TilesAround(at.x,at.y,1))t.owner=t==at?0:-1;foreach(var t in w.TilesAround(a.x,a.y,2))if(w.Distance(t.x,t.y,b.x,b.y)<=1&&t!=b)t.owner=0;
  foreach(var t in w.TilesAround(at.x,at.y,1))if(t!=at)t.owner=w.Distance(t.x,t.y,a.x,a.y)<=1?-1:0;if(w.WayProblem(0,1,way)=="")throw new Exception("Way: openings side by side are one border, not two");}
 public static string WayText(List<int> way){return HasWay(way)?"by one marked way of "+way.Count+" tile"+(way.Count==1?"":"s"):"";}
}
}
