using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The ancient highways' rules and the ruins nothing is built on (OldRoadRules.cs; owner order, 29 Dec 2026).
public static class OldRoadRuleChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Ancient roads: "+what);}
 public static void Run(){
  var w=World.New(733,"Verdant Union",0,1,2,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay);w.Found(w.units.First(u=>u.owner==0&&u.type==0));if(w.animals!=null)w.animals.Clear();w.wildlife=w.barbarians=false;
  var me=w.nations[0];for(int k=0;k<me.tech.Length;k++)me.tech[k]=false;Action<string> learn=id=>me.tech[TechnologyCatalog.Index(id)]=true;
  Func<Tile,int,Tile> next=(t,k)=>w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);Func<Tile,bool> open=t=>t!=null&&!World.WetForChecks(t.terrain)&&!World.IsImpassable(t.terrain)&&t.oldSite==0&&t.gateLink==0&&t.owner<0;
  Tile a=null,b=null,side=null;int axis=0;foreach(var t in w.tiles.Where(t=>w.OldRoadHere(t)&&t.owner<0&&!t.road))for(int k=0;k<3&&a==null;k++){if((t.oldWay>>k&1)==0)continue;var n=next(t,k);if(!w.OldRoadHere(n)||n.owner>=0||!open(next(t,(k+1)%6))||w.OldRoadHere(next(t,(k+1)%6)))continue;a=t;b=n;axis=k;side=next(t,(k+1)%6);}
  Check(a!=null,"a world has an open stretch of highway");side.terrain=0;side.cleared=true;side.woods=0;
  foreach(var t in w.tiles)w.nations[0].known[t.y*w.Width+t.x]=true;foreach(var t in new[]{a,b,side}){t.seen=true;t.owner=0;t.resource=0;t.cleared=true;}
  // A road for everyone, without the Wheel.
  var walker=w.Add(0,2,a.x,a.y);var worker=w.Add(0,1,a.x,a.y);Check(w.StepCost(walker,a.x,a.y,b)==1&&w.StepCost(walker,a.x,a.y,side)==2,"a step along it costs what a step on a road costs");
  Check(w.OldRoadMoves(walker)==World.OldRoadBonus&&World.OldRoadBonus==3,"it gives 3");int plain=w.MaxMoves(walker);w.EndTurn();Check(w.At(walker.x,walker.y)==a&&walker.moves==plain+3&&w.MaxMoves(walker)==plain+3&&w.Valid(),"a unit beginning its turn there has 3 more movement ("+plain+" to "+walker.moves+")"+w.WhyInvalid());
  walker.x=side.x;walker.y=side.y;w.EndTurn();Check(walker.moves==plain,"and the usual movement once it has left");Check(w.RoadUpkeep(0)==w.RoadUpkeep(0)&&w.OldRoadTold(0).Contains("+3"),"the player is told of it");
  // No road on top of it; one beside it joins it.
  learn("wheel");learn("agriculture");worker.moves=w.MaxMoves(worker);worker.job=0;string why=w.JobReason(worker,1);Check(why.Contains("+3")&&!w.StartJob(worker,1),"a road on top of it is refused, and the reason tells of the 3: "+why);
  worker.x=side.x;worker.y=side.y;worker.moves=w.MaxMoves(worker);Check(w.JobReason(worker,1)=="","a road beside it is not: "+w.JobReason(worker,1));side.road=true;w.Reveal();Check(w.StepCost(walker,side.x,side.y,a)==1&&w.RoadConnects(side,World.HexDi[(axis+4)%6],World.HexDj[(axis+4)%6]),"and it joins the highway");
  Check(w.NewRoadTiles(new[]{side,a,b})==0,"a road plotted over it needs nothing new there");
  // A plotted road runs on over it and ends as it should.
  worker.roadPath.Clear();string told=w.PlanRoad(worker,new List<Tile>{a,b});for(int k=0;k<6&&worker.roadOrder;k++)w.EndTurn();Check(!worker.roadOrder&&w.At(worker.x,worker.y)==b&&!a.road&&!b.road,"a Worker plotting a road walks over it and lays none ("+told+")");
  // A farm puts it out of use; anything else leaves it.
  a.mine=true;a.fort=true;Check(w.OldRoadHere(a),"a mine and a fort stand beside it");a.mine=a.fort=false;a.farm=true;Check(!w.OldRoadHere(a)&&w.OldRoadMoves(new Unit{type=2,x=a.x,y=a.y})==0,"a field lies over it");
  worker.x=a.x;worker.y=a.y;worker.moves=w.MaxMoves(worker);worker.job=0;Check(w.JobReason(worker,1)=="","and there a road may be laid: "+w.JobReason(worker,1));a.farm=false;Check(w.OldRoadHere(a),"it is there again when the field is gone");
  // Its picture ends at the painted shore (owner, 29 Dec 2026: "should not overlap water"), and the water it runs into has the ruin of a bridge.
  int beside=0,wetBefore=0;foreach(var t in w.tiles.Where(t=>t.oldWay!=0)){
   var land=new int[SeaGround.Count];bool wet=false;for(int k=0;k<SeaGround.Count;k++){var n=t;int di=k%SeaGround.Cols-3,dj=k/SeaGround.Cols-2;for(int step=0;step<Math.Abs(dj)&&n!=null;step++)n=w.Step(n.x,n.y,0,dj>0?1:-1);for(int step=0;step<Math.Abs(di)&&n!=null;step++)n=w.Step(n.x,n.y,di>0?1:-1,0);land[k]=n==null?-1:n.terrain;if(n!=null&&PixelArt.IsWater(n.terrain)&&w.Distance(n.x,n.y,t.x,t.y)==1)wet=true;}if(!wet)continue;beside++;
   Func<int[],int> onSea=known=>{var s=new OldRoadGround.Site{col=t.x,row=t.y,width=w.Width,axes=t.oldWay,arms=63,terrain=t.terrain,scale=2,land=known};var px=OldRoadGround.Paint(s);var size=new SandGround.Site{scale=2};int across=SandGround.Wide(size),n=0;var sea=new SeaGround.Site{col=t.x,row=t.y,width=w.Width,land=land,scale=1};for(int k=0;k<px.Length;k++)if(px[k]!=0&&SeaGround.IsSea(sea,(k%across+.5)/2-FarmFields.Side,(k/across+.5)/2-FarmFields.High))n++;return n;};
   wetBefore+=onSea(null);int now=onSea(land);Check(now==0,"no part of a highway lies on water ("+now+" pixels at "+t.x+","+t.y+")");}
  Check(beside>0&&wetBefore>0,"which is worth asking: "+beside+" tiles of it lie beside water, "+wetBefore+" pixels were wet");
  // One made for certain: its shore piece, then the same with that piece not yet seen, and with a road of today over it.
  var pier=w.tiles.First(t=>World.WetForChecks(t.terrain)&&t.realm==0&&Enumerable.Range(0,6).Any(k=>open(next(t,k))));int inland=Enumerable.Range(0,6).First(k=>open(next(pier,k)));var bank=next(pier,inland);int bankWay=bank.oldWay,bankLand=bank.terrain;bool bankSeen=bank.seen,pierSeen=pier.seen,bankFarm=bank.farm;
  bank.terrain=bank.rememberedTerrain=0;bank.oldWay=1<<(inland%3);bank.farm=bank.rememberedFarm=false;bank.seen=pier.seen=true;Check((w.OldBridgeWays(pier,pier)>>((inland+3)%6)&1)!=0,"a highway running into the water has the ruin of its bridge there");
  bank.seen=false;Check((w.OldBridgeWays(pier,pier)>>((inland+3)%6)&1)==0,"which tells nothing of a highway not yet seen");bank.oldWay=bankWay;bank.terrain=bankLand;bank.farm=bankFarm;bank.seen=bankSeen;pier.seen=pierSeen;
  foreach(var t in w.tiles)if(w.OldBridgeWays(t,t)!=0)Check(World.WetForChecks(t.terrain)||t.terrain==7,"a ruined bridge stands in water only");
  // Left to itself a Worker keeps its fields off.
  foreach(var t in w.tiles.Where(t=>t.owner==0&&t!=a))t.farm=!World.WetForChecks(t.terrain)&&t!=b;b.owner=-1;w.CancelActivity(worker);worker.autoWork=true;for(int k=0;k<6;k++)w.EndTurn();Check(!a.farm,"a Worker on auto lays no field over it");worker.autoWork=false;w.CancelActivity(worker);
  // Roads laid on one in an older game are lifted, and cost nothing more.
  a.road=true;w.UpgradeSave();Check(!a.road&&w.Paved(a)&&w.Valid(),"a road from an older game lying on it is lifted"+w.WhyInvalid());
  worker.x=a.x;worker.y=a.y;worker.job=1;worker.jobTurns=2;w.UpgradeSave();Check(worker.job==0,"a road begun on one in an older game is given up");
  me.known[a.y*w.Width+a.x]=false;Check(w.NewRoadTile(a)==1,"a plotted road tells nothing of a highway not yet seen");me.known[a.y*w.Width+a.x]=true;
  // Ruins: nothing at all, and a road goes round.
  var site=w.tiles.First(t=>OldWorld.Is(t.oldSite)&&!World.WetForChecks(t.terrain)&&t.owner<0&&Enumerable.Range(0,3).Any(k=>open(next(t,k))&&open(next(t,k+3))));int way=Enumerable.Range(0,3).First(k=>open(next(site,k))&&open(next(site,k+3)));
  site.road=false;foreach(int k in Enumerable.Range(0,6)){var n=next(site,k);if(n!=null&&n.oldSite==0){n.terrain=0;n.gateLink=0;}}site.owner=0;worker.x=site.x;worker.y=site.y;worker.moves=w.MaxMoves(worker);for(int k=0;k<me.tech.Length;k++)me.tech[k]=true;
  foreach(int job in new[]{1,2,3,4,5,World.CampJob})Check(w.JobReason(worker,job)!=""&&!w.StartJob(worker,job),"job "+job+" is refused on a ruin");Check(w.JobReason(worker,1)==World.OldSiteBlocks,"a road too");
  Tile p=next(site,way),q=next(site,way+3);var course=w.RoadCourse(0,p.x,p.y,q.x,q.y);Check(course.Count>0&&!course.Contains(site),"a plotted road goes round it ("+course.Count+" tiles)");Check(w.Route(new Unit{owner=0,type=2,x=p.x,y=p.y,moves=4},q.x,q.y).Count>0,"and people still walk there");
  // A ruin come to light on a plotted way: the Worker goes round it and never walks through as if it were road.
  worker.x=p.x;worker.y=p.y;worker.job=0;worker.moves=w.MaxMoves(worker);w.PlanRoad(worker,new List<Tile>{site,q});bool through=false;for(int k=0;k<60&&worker.roadOrder;k++){w.EndTurn();through|=worker.x==site.x&&worker.y==site.y;}Check(!worker.roadOrder&&!through&&worker.x==q.x&&worker.y==q.y,"a ruin found on a plotted way is gone round ("+worker.x+","+worker.y+")");
  // And water: the order ends, it does not hang for ever.
  var lake=next(q,way+3);if(lake!=null&&lake.oldSite==0&&!w.units.Any(u=>u.x==lake.x&&u.y==lake.y)){lake.terrain=4;worker.moves=w.MaxMoves(worker);w.PlanRoad(worker,new List<Tile>{lake});for(int k=0;k<8&&worker.roadOrder;k++)w.EndTurn();Check(!worker.roadOrder,"a road plotted into water is given up");}
  Check(w.RoadRoute(worker,site.x,site.y)==World.OldSiteBlocks||worker.x==site.x,"a road into it is refused with the reason");
 }
}
}
