using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The highways of the old world (owner order, 26 Dec 2026: "uncharicteristcally straight portions of hexes that would kind of
// symbolise ancient highways"). Nothing else on the map is straight, so a dead straight broken line of pale slabs says that somebody
// built it. Tile.oldWay holds the directions in which one crosses the tile: bit 0 west-east, bit 1 north-west to south-east, bit 2
// north-east to south-west. A line leaves an old-world city where there is one, lies only on level open land and is missing under
// woods, hills and water, so that its pieces point at each other. Its rules (owner, 29 Dec 2026) are in OldRoadRules.cs. Hexagon maps of the
// kingdoms' home world only. Saved as World.oldWays (OldWorld.cs); painted by OldRoadGround.cs.
public static class OldRoads {
 public const string Folk="The Giants' Road",Name="Highway of the old world",Tech="engineering";
 // Level open land with nothing on it that a highway could not lie under.
 public static bool Ground(int terrain){return terrain==0||terrain==3||terrain==8||terrain==10||terrain==16||terrain==20;}
}
public partial class World {
 bool OldRoadBed(Tile t){return OldRoads.Ground(t.terrain)&&t.woods==0&&t.gateLink==0&&t.oldSite==0&&!t.village&&!t.ruin;}
 // Lays them once: in a new game, and in a save from before 26 Dec 2026. It draws on random numbers of its own.
 public void LayOldRoads(){
  if(tiles==null||!hexGrid||FantasyLand||tiles.Any(t=>t.oldWay!=0))return;
  Func<Tile,bool> home=t=>t!=null&&t.realm==0&&t.y<mapHeight;var beds=tiles.Where(t=>home(t)&&OldRoadBed(t)).ToList();if(beds.Count<60)return;
  var r=new Random(seed^0x4a17);int land=tiles.Count(t=>home(t)&&!IsWater(t.terrain)&&!Barren(t.terrain)),room=Math.Max(8,land/50),lines=Math.Max(2,land/320),laid=0;var axisUsed=new int[3];
  // From the old cities first, then from anywhere.
  var from=new Queue<Tile>(tiles.Where(t=>home(t)&&(t.oldSite==OldWorld.City||t.oldSite==OldWorld.SandCity)).OrderBy(t=>Lattice(seed+57,t.x,t.y,5)).ThenBy(t=>t.y*Width+t.x));
  for(int tries=0;tries<lines*12&&laid<lines&&room>4;tries++){
   Tile start=from.Count>0?from.Dequeue():beds[r.Next(beds.Count)];bool city=start.oldSite>0;List<Tile> best=null;int bestAxis=0,bestGood=0,first=r.Next(6);
   for(int n=0;n<6;n++){
    int k=(first+n)%6;var line=new List<Tile>();int length=Math.Min(14+r.Next(17),Width/2),good=0,run=0,longest=0;var t=city?Step(start.x,start.y,HexDi[k],HexDj[k]):start;bool near=false;
    for(int i=0;i<length&&home(t);i++){if(OldRoadNear(t)){near=true;break;}line.Add(t);if(OldRoadBed(t)){good++;run++;longest=Math.Max(longest,run);}else run=0;t=Step(t.x,t.y,HexDi[k],HexDj[k]);}
    if(near&&line.Count<9||longest<5)continue;/* one piece of five at least, or it does not read as a line */
    int score=good*4-axisUsed[k%3]*6;if(best==null||score>bestGood){best=line;bestAxis=k%3;bestGood=score;}}
   if(best==null)continue;
   // Whole pieces with worn-away stretches between them; the first is never short.
   int left=5+r.Next(4),gap=0,put=0;var piece=new List<Tile>();Action end=()=>{if(piece.Count>1)foreach(var p in piece){p.oldWay|=1<<bestAxis;put++;}piece.Clear();};
   foreach(var t in best){if(put+piece.Count>=room)break;if(gap>0){gap--;continue;}if(!OldRoadBed(t)){end();continue;}piece.Add(t);if(--left<=0){end();gap=1+r.Next(3);left=3+r.Next(6);}}
   end();if(put==0)continue;room-=put;laid++;axisUsed[bestAxis]++;}
  ClearOldRoadResources(turn>1);/* OldRoadClear.cs */}
 // Another highway within three tiles: none run side by side, cross or make triangles, which would look like the grid.
 bool OldRoadNear(Tile t){for(int dj=-3;dj<=3;dj++)for(int di=-3;di<=3;di++){var n=StepIn(t.x,t.y,di,dj,3);if(n!=null&&n.oldWay!=0)return true;}return false;}
 // Whether the highway of a tile is to be seen there: known is the tile as the player knows it. A field or a hill's change hides it.
 public bool OldRoadShown(Tile t,Tile known){return t!=null&&t.oldWay!=0&&known!=null&&known.seen&&!known.farm&&OldRoads.Ground(known.terrain)&&!FantasyLand;}
 public string OldRoadText(int owner){return HasTech(owner,OldRoads.Tech)?OldRoads.Name:OldRoads.Folk;}
}
}
