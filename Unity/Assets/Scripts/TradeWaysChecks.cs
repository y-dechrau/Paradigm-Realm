using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The mini-map's trade routes as lines (TradeWays.cs, 30 Dec 2026). Run with -ruleChecks; which lines there are, not how they look.
public static class TradeWaysChecks {
 public static void Run(){Action<bool,string> check=(ok,what)=>{if(!ok)throw new Exception(what);};
  var w=World.New(253,"Lines",0,1,1,0,1,1,3,hex:true,natives:false,rations:true);var a=w.Found(w.units.First(u=>u.owner==0&&u.type==0));
  var land=w.tiles.First(t=>!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&w.Distance(t.x,t.y,a.x,a.y)==7&&!w.cities.Any(c=>w.Distance(c.x,c.y,t.x,t.y)<6));
  var b=w.Found(w.Add(0,0,land.x,land.y));w.RebuildTerritory();var walker=w.Add(0,3,a.x,a.y);var path=w.Route(walker,b.x,b.y,true);w.units.Remove(walker);
  foreach(var t in w.tiles){t.road=false;t.oldWay=0;if(t.terrain==7)t.terrain=0;}w.nations[0].tech[TechnologyCatalog.Index("wheel")]=true;w.nations[0].tech[TechnologyCatalog.Index("sailing")]=false;w.tech=w.nations[0].tech;
  Func<City,int> cell=c=>c.y*w.Width+c.x;Func<Tile,int> at=t=>t.y*w.Width+t.x;var between=path.Where(t=>at(t)!=cell(a)&&at(t)!=cell(b)).ToList();foreach(var t in between){t.owner=0;t.road=true;}
  // A spur of road that leads nowhere, off the middle of the way.
  var mid=between[between.Count/2];Func<Tile,IEnumerable<Tile>> round=t=>Enumerable.Range(0,6).Select(k=>w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Where(n=>n!=null);
  var spur=round(mid).FirstOrDefault(n=>!between.Contains(n)&&at(n)!=cell(a)&&at(n)!=cell(b)&&round(n).Count(m=>between.Contains(m)||at(m)==cell(a)||at(m)==cell(b))<=2);if(spur!=null){spur.owner=0;spur.road=true;}w.ResetLinks();
  Func<Dictionary<int,int>> known=()=>{var d=new Dictionary<int,int>();foreach(var t in w.tiles)if(w.Paved(t)||t.terrain==7)d[at(t)]=t.owner*2+(w.Paved(t)?1:0);return d;};
  Action<List<TradeWay>,string> whole=(l,when)=>{foreach(var line in l)for(int i=1;i<line.cells.Count;i++)check(round(w.tiles[line.cells[i-1]]).Any(n=>at(n)==line.cells[i]),"trade lines: every step of a line goes to the next tile "+when);};
  var ways=w.FindTradeWays(known(),0);var joined=ways.Where(l=>l.joined).ToList();whole(ways,"by road");
  check(joined.Count==1&&joined[0].cells[0]==cell(a)&&joined[0].cells.Last()==cell(b),"trade lines: one line runs from the capital to its joined town ("+joined.Count+")");
  check(known().Keys.All(c=>ways.Any(l=>l.cells.Contains(c))),"trade lines: every known road is on a line");
  if(spur!=null)check(ways.Any(l=>!l.joined&&l.cells.Contains(at(spur)))&&!joined[0].cells.Contains(at(spur)),"trade lines: a road that leads nowhere is another road");
  // A stretch the player does not know leaves no line across it.
  {var part=known();foreach(var t in round(mid).Concat(new[]{mid}))part.Remove(at(t));var l=w.FindTradeWays(part,0);whole(l,"with a gap");check(!l.Any(x=>x.joined)&&!l.Any(x=>x.cells.Contains(at(mid))),"trade lines: nothing is drawn over ground that is not known");}
  // A river carries the line only with Sailing.
  foreach(var t in between){t.road=false;t.terrain=7;}if(spur!=null)spur.road=false;w.ResetLinks();check(!w.FindTradeWays(known(),0).Any(l=>l.joined),"trade lines: a river joins nothing before Sailing");
  w.nations[0].tech[TechnologyCatalog.Index("sailing")]=true;w.tech=w.nations[0].tech;w.ResetLinks();{var l=w.FindTradeWays(known(),0);whole(l,"by river");check(l.Count(x=>x.joined)==1&&!l.Any(x=>!x.joined),"trade lines: with Sailing the river is one line, and no river is another road");}
  // Over land nobody owns too, as the rules have it.
  foreach(var t in between){t.owner=-1;w.nations[0].known[at(t)]=true;}w.ResetLinks();{var l=w.FindTradeWays(known(),0);whole(l,"by river over unclaimed land");check(l.Count(x=>x.joined)==1,"trade lines: a river over unclaimed land carries the line");}
 }
}
}
