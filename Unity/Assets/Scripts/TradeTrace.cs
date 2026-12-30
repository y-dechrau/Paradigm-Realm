using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (30 Dec 2026): part of "-hudShot <folder> -blurOnly -blurSave <save> -blurTrade". For each town of the player's: is it
// joined, how, and if not, the shortest way of roads to the capital's network whoever's land it lies on, with what breaks it.
public partial class World {
 internal void TraceJoins(Action<string> say){
  var net=Network(0);var cap=CapitalCity(0);var b=BudgetDetail(0);say("capital "+cap.name+" "+cap.x+","+cap.y+"; sailing "+HasTech(0,"sailing")+", wheel "+HasTech(0,"wheel")+"; gold "+nations[0].gold+", income "+b.Income+", net "+b.Net+", road tiles "+RoadTiles(0)+" cost "+b.roads+", cut off costs "+b.cutOff);
  foreach(var c in cities.Where(c=>c.owner==0)){int at=c.y*Width+c.x;string line=c.name+" "+c.x+","+c.y+" pop "+c.pop+": "+(net.Contains(at)?"joined by "+JoinedBy(c)+" +"+JoinedGold(c)+" gold":"NOT joined"+(Isolated(c)?", loses "+IsolationLoss(c,Trade(c)*2)+" trade":""));
   if(!net.Contains(at)){
    // A step costs 1 on ground that joins, 1000 where it does not.
    var cost=new Dictionary<int,int>{{at,0}};var from=new Dictionary<int,int>();var next=new SortedSet<long>{at};int end=-1;
    while(next.Count>0&&end<0){long top=next.Min;next.Remove(top);int here=(int)(top&0x7fffffff),k=(int)(top>>32);if(k>cost[here])continue;if(net.Contains(here)){end=here;break;}
     foreach(var n in Neighbours(tiles[here])){if(IsWater(n.terrain)&&n.terrain!=7)continue;int to=n.y*Width+n.x,all=k+(Joins(n)?1:Paved(n)?100:1000),had;if(cost.TryGetValue(to,out had)&&had<=all)continue;cost[to]=all;from[to]=here;next.Add(((long)all<<32)|(uint)to);}}
    if(end>=0){var way=new List<int>();for(int q=end;q!=at;q=from[q])way.Add(q);way.Reverse();line+="; way of "+way.Count+": "+string.Join(" ",way.Select(q=>{var t=tiles[q];return t.x+","+t.y+(Joins(t)?"":"["+(Paved(t)?"road":t.terrain==7?"river":"NO ROAD")+" owner "+t.owner+" "+TerrainNames[t.terrain]+(units.Any(u=>u.owner!=0&&AtWar(0,u.owner)&&u.x==t.x&&u.y==t.y)?" ENEMY":"")+"]")+(net.Contains(q)?"*":"");}).ToArray());}}
   say(line);}
  // What the player pays for: the ways to the capital against every other road, and the same with roads over nobody's land counted.
  Func<int> main=()=>{var known=new Dictionary<int,int>();foreach(var t in tiles)if(t.realm==0&&t.seen&&(Paved(t)||t.terrain==7))known[t.y*Width+t.x]=t.owner*2+(Paved(t)?1:0);networks=null;
   return FindTradeWays(known,0).Where(w=>w.joined&&tiles[w.cells[0]].owner==0).SelectMany(w=>w.cells).Distinct().Count(c=>tiles[c].road&&!cities.Any(k=>k.y*Width+k.x==c));};
  int now=main();var nobodys=tiles.Where(t=>t.realm==0&&t.owner<0&&t.road).ToList();foreach(var t in nobodys)t.owner=0;int then=main();say("road tiles on ways to the capital "+now+" of "+RoadTiles(0)+"; with the "+nobodys.Count+" road tiles on nobody's land counted "+then+", towns still cut off: "+string.Join(", ",cities.Where(c=>c.owner==0&&!Connected(c)).Select(c=>c.name).ToArray()));foreach(var t in nobodys)t.owner=-1;networks=null;
  for(int o=1;o<civCount;o++){if(!cities.Any(c=>c.owner==o))continue;var x=BudgetDetail(o);say("rival "+o+": towns "+cities.Count(c=>c.owner==o)+" cut off "+cities.Count(c=>c.owner==o&&Isolated(c))+", gold "+nations[o].gold+", net "+x.Net+", roads "+x.roads);}
 }
 bool Joins(Tile t){return TradeRules.RoadJoins(0,t.owner)&&(Paved(t)||HasTech(0,"sailing")&&RiverCarries(0,t)||cities.Any(c=>c.owner==0&&c.x==t.x&&c.y==t.y))&&!units.Any(u=>u.owner!=0&&AtWar(0,u.owner)&&u.x==t.x&&u.y==t.y);}
}
}
