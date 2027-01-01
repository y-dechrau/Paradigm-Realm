using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Nothing worth gathering lies on an ancient highway (owner, 1 Jan 2027: "no resource types should be on ancient roads").
//  - In a new game a resource that a highway was laid over moves to the nearest like ground beside it.
//  - In a game already begun it moves too where nobody owns the land; where a town owns it, and may live by it, the highway is
//    worn away there instead, and an ordinary road takes its place so that no link is cut.
//  - Where there is no like ground near, the highway gives way: no resource is ever lost.
public partial class World {
 const int OldRoadReach=5;
 internal void ClearOldRoadResources(bool begun){
  if(tiles==null||FantasyLand)return;HashSet<int> towns=null;
  foreach(var t in tiles){
   if(t.oldWay==0||t.resource==0)continue;if(towns==null)towns=new HashSet<int>(CityCentres());
   var to=begun&&t.owner>=0?null:BesideOldRoad(t,towns);if(to==null){WearOldRoad(t,begun);continue;}
   // What the player had seen here is seen there, if that ground is known.
   to.resource=t.resource;if(to.seen)to.rememberedResource=t.rememberedResource>0||!begun?t.resource:0;t.resource=t.rememberedResource=0;}
  if(towns!=null){networks=null;ResetRoadCount();}}
 Tile BesideOldRoad(Tile t,HashSet<int> towns){
  for(int ring=1;ring<=OldRoadReach;ring++){
   var fit=TilesAround(t.x,t.y,ring).Where(n=>Distance(n.x,n.y,t.x,t.y)==ring&&n.realm==t.realm&&n.terrain==t.terrain&&(!IsEarth||EarthHas(t.resource,n))&&n.woods==0&&n.resource==0&&n.oldWay==0&&n.oldSite==0&&n.gateLink==0&&!n.village&&!n.ruin&&!n.farm&&!n.mine&&!n.fort&&(n.owner==t.owner||n.owner<0)&&!towns.Contains(n.y*Width+n.x))
    .OrderBy(n=>n.owner==t.owner?0:1).ThenBy(n=>Lattice(seed+91,n.x,n.y,7)).ThenBy(n=>n.y*Width+n.x).FirstOrDefault();if(fit!=null)return fit;}
  return null;}
 // The highway is gone from a tile, and from a neighbour that would be left as a single slab.
 void WearOldRoad(Tile t,bool begun){
  int k=t.oldWay==1?0:t.oldWay==2?1:2,way=t.oldWay;WornAway(t,begun);
  foreach(int side in new[]{k,k+3}){var n=Step(t.x,t.y,HexDi[side],HexDj[side]);if(n==null||n.oldWay!=way)continue;var on=Step(n.x,n.y,HexDi[side],HexDj[side]);if(on==null||on.oldWay!=way)WornAway(n,begun);}}
 void WornAway(Tile t,bool begun){bool walked=begun&&OldRoadHere(t);/* on nobody's land too: trade may go by it */t.oldWay=0;if(walked&&!t.road){t.road=true;if(t.seen&&Visible(t.x,t.y))t.rememberedRoad=true;}}
}
}
