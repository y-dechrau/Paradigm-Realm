using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The rules of roads and highways (Highways.cs; owner order, 30 Dec 2026).
public static class HighwayChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Highways: "+what);}
 static void Know(World w,int o,string id,bool on=true){w.nations[o].tech[TechnologyCatalog.Index(id)]=on;if(o==0)w.tech=w.nations[0].tech;w.ResetNetworksForChecks();w.ResetLinks();w.ResetRoadCount();}
 static void Fresh(World w){w.ResetNetworksForChecks();w.ResetLinks();w.ResetRoadCount();}
 public static void Run(){
  City cap,town;var w=RoadsChecks.TwoTowns(out cap,out town,601);Check(w!=null,"two towns could be founded for the test");cap.pop=town.pop=8;
  var course=w.RoadCourse(0,cap.x,cap.y,town.x,town.y);var between=course.Where(t=>!(t.x==town.x&&t.y==town.y)&&!(t.x==cap.x&&t.y==cap.y)).ToList();Check(between.Count>=3,"a way lies between them");
  foreach(var t in between)if(t.terrain==2||t.terrain==7)t.terrain=0;foreach(var t in between){t.oldWay=0;t.resource=0;}
  // 1. Roads are free, and join over land nobody owns, not through another people's.
  foreach(var t in between)t.road=true;Fresh(w);Check(w.BudgetDetail(0).roads==0&&w.RoadTiles(0)>=between.Count,"roads cost nothing to keep");Check(!w.Isolated(town),"the road joins the town");
  var mid=between[1];mid.owner=-1;Fresh(w);Check(!w.Isolated(town),"also over a tile nobody owns");mid.owner=1;Fresh(w);Check(w.Isolated(town),"but not over another people's land");
  mid.owner=-1;{bool was=w.war[1];w.war[1]=true;var foe=w.Add(1,2,mid.x,mid.y);Fresh(w);Check(w.Isolated(town),"an enemy unit standing there cuts it");w.units.Remove(foe);w.war[1]=was;}mid.owner=0;Fresh(w);
  int plainYield=w.TileYield(mid)[2],plainTrade=w.Trade(town),plainGold=w.BudgetDetail(0).Net;
  // 2. Engineering, own or unclaimed land, and the Worker's time.
  Know(w,0,HighwayRules.Tech,false);var hand=w.Add(0,1,mid.x,mid.y);hand.moves=4;Check(w.JobReason(hand,HighwayRules.Job).Contains(TechnologyCatalog.Called(HighwayRules.Tech)),"a highway waits for Engineering ("+w.JobReason(hand,HighwayRules.Job)+")");
  Know(w,0,HighwayRules.Tech);Check(w.JobReason(hand,HighwayRules.Job)==""&&w.JobWork(hand,HighwayRules.Job)==HighwayRules.Work,"with it a road is made one in "+HighwayRules.Work+" turns");
  mid.road=false;Check(w.JobWork(hand,HighwayRules.Job)>HighwayRules.Work,"and in more where there is no road yet");mid.road=true;
  mid.owner=1;Check(w.JobReason(hand,HighwayRules.Job)!="","not on another people's land");mid.owner=0;
  Check(w.StartJob(hand,HighwayRules.Job)&&hand.job==HighwayRules.Job,"the work begins");Check(w.Valid(),"and can be saved ("+w.WhyInvalid()+")");for(int k=0;k<HighwayRules.Work&&hand.job>0;k++)w.JobsForChecks(0);
  Check(w.HighwayHere(mid)&&mid.highway==1,"and is finished");Check(w.JobReason(hand,HighwayRules.Job)!=""&&w.JobReason(hand,1)!="","and not done twice");
  // 3. What it costs and who pays.
  w.ResetRoadCount();Check(w.HighwayUpkeep(0)==HighwayRules.TileGold&&w.BudgetDetail(0).roads==HighwayRules.TileGold,"one tile costs a gold a turn");
  if(World.RoadTrade(mid.terrain))Check(w.TileYield(mid)[2]==plainYield+1,"and brings a trade on flat land");
  mid.owner=-1;w.ResetRoadCount();Check(w.HighwayUpkeep(0)==HighwayRules.TileGold,"on land nobody owns its builder pays");mid.owner=1;w.ResetRoadCount();Check(w.HighwayUpkeep(0)==0&&w.HighwayUpkeep(1)==HighwayRules.TileGold,"and whoever takes the land pays from then on");mid.owner=0;w.ResetRoadCount();
  // 4. Movement.
  {var foot=w.Add(0,2,mid.x,mid.y);Check(w.HighwayMoves(foot)==HighwayRules.Moves,"a unit that begins its turn on it has "+HighwayRules.Moves+" movement more");foot.x=between[0].x;foot.y=between[0].y;Check(w.HighwayMoves(foot)==0,"and on a plain road none");w.units.Remove(foot);
   var other=w.Add(1,2,mid.x,mid.y);bool was=w.war[1];w.war[1]=false;Check(w.HighwayMoves(other)==HighwayRules.Moves,"others at peace may use it");w.war[1]=true;Check(w.HighwayMoves(other)==0,"an enemy may not");w.war[1]=was;w.units.Remove(other);}
  // 5. The town gains only once the highway reaches it all the way.
  Fresh(w);Check(!w.OnHighway(town),"part of a highway joins nothing");
  {var plan=new List<City>();int roadsWas=w.tiles.Count(t=>t.road),highWas=w.tiles.Count(t=>t.highway>0),gain=w.HighwayGain(course,0,plan);Check(plan.Contains(town)&&gain>=1,"plotting says what it would bring ("+gain+")");Check(w.tiles.Count(t=>t.road)==roadsWas&&w.tiles.Count(t=>t.highway>0)==highWas&&!w.OnHighway(town),"and leaves the land as it was");}
  foreach(var t in between)t.highway=1;Fresh(w);Check(w.OnHighway(town)&&!w.OnHighway(cap),"all the way it does");int with=w.Trade(town);Check(with>=plainTrade+1,"and the town makes more trade ("+plainTrade+" to "+with+")");Check(w.HighwayTrade(town,40)==40*HighwayRules.TradePercent/100&&w.HighwayTrade(cap,40)==0,"a quarter more, the capital none");
  Check(w.Yield(town)[2]>=0,"the yields can be worked out");between[0].highway=0;Fresh(w);Check(!w.OnHighway(town),"a gap ends it");between[0].highway=1;Fresh(w);
  // 6. A save keeps them.
  {foreach(var t in between)t.rememberedHighway=true;Check(w.Valid(),"the world is fit to be saved ("+w.WhyInvalid()+")");var back=JsonUtility.FromJson<World>(JsonUtility.ToJson(w));Check(between.All(t=>back.At(t.x,t.y).highway==1&&back.At(t.x,t.y).rememberedHighway)&&back.tiles.Count(t=>t.highway>0)==w.tiles.Count(t=>t.highway>0),"a save keeps the highways");}
  // 6b. What the plotting promises is what comes; the Worker's own tile is counted; nothing is told of land out of sight.
  {foreach(var t in between)t.highway=0;Fresh(w);var own=w.cities.Where(c=>c.owner==0).ToList();int was=own.Sum(c=>w.Trade(c));var plan=new List<City>();int told=w.HighwayGain(course,0,plan);foreach(var t in between)t.highway=1;Fresh(w);int now=own.Sum(c=>w.Trade(c));Check(now-was==told,"the trade foretold is the trade gained ("+told+" and "+(now-was)+")");
   foreach(var t in between)t.highway=0;Fresh(w);var start=w.Add(0,1,between[0].x,between[0].y);var rest=course.Where(t=>t!=between[0]).ToList();Check(w.NewHighwayTiles(w.WithStart(start,rest))==between.Count,"the tile the worker stands on is counted");w.units.Remove(start);
   foreach(var t in between)t.highway=1;Fresh(w);}
  // 6b2. A course that crosses itself leaves nothing behind, and an enemy out of sight is not betrayed.
  {foreach(var t in between)t.highway=0;Fresh(w);var twice=new List<Tile>(course);twice.AddRange(course);w.HighwayGain(twice,0,new List<City>());Check(between.All(t=>t.highway==0&&t.road),"a course that crosses itself builds nothing by being plotted");Check(w.WithStart(w.Add(0,1,cap.x,cap.y),twice).Count==course.Count+(course.Any(t=>t.x==cap.x&&t.y==cap.y)?0:1),"and counts each tile once");w.units.RemoveAt(w.units.Count-1);
   var free=new List<City>();int told=w.HighwayGain(course,0,free);Check(told>=1&&w.NewHighwayWork(w.units.First(u=>u.owner==0),new[]{between[0]})==HighwayRules.Work,"an upgrade is reckoned at its own work");foreach(var t in between)t.highway=1;Fresh(w);}
  // 6c. A highway an enemy pays for joins none of your towns; who pays is told anew when land changes hands.
  {mid.owner=-1;mid.highway=2;Fresh(w);bool was=w.war[1];w.war[1]=false;Fresh(w);Check(w.OnHighway(town),"a highway others built on open land carries yours on in peace");w.war[1]=true;Fresh(w);Check(!w.OnHighway(town)&&!w.Isolated(town),"and not in war, though it still is a road");w.war[1]=was;mid.highway=1;mid.owner=0;Fresh(w);
   int paid=w.HighwayUpkeep(0);mid.owner=1;w.ResetNetworksForChecks();Check(w.HighwayUpkeep(0)==paid-HighwayRules.TileGold,"land that changes hands takes its cost along at once");mid.owner=0;Fresh(w);}
  // 6d. The mini-map leads a town's trade along its highway, not along a plain road of the same length beside it.
  {var known=new Dictionary<int,int>();foreach(var t in w.tiles)if(t.road||t.owner==0&&t.terrain==7)known[t.y*w.Width+t.x]=t.owner*2+(t.road?1:0);var high=new HashSet<int>(between.Select(t=>t.y*w.Width+t.x));var ways=w.FindTradeWays(known,0,high);Check(high.All(c=>ways.Any(x=>x.joined&&x.cells.Contains(c))),"the mini-map's trade line follows the highway");}
  // 7. Given up, pillaged, laid again.
  var stretch=w.HighwayStretch(0,mid);Check(stretch.Count==between.Count,"the stretch runs from town to town ("+stretch.Count+" of "+between.Count+")");Check(w.HighwayGold(stretch)==between.Count,"and says what it costs");
  Check(w.GiveUpHighway(0,stretch)==between.Count&&between.All(t=>t.road&&t.highway==0)&&!w.OnHighway(town)&&!w.Isolated(town)&&w.HighwayUpkeep(0)==0,"given up, the road stays and joins the town, and costs nothing");
  // 8. Ordered along a road by plotting it.
  w.units.Remove(hand);var builder=w.Add(0,1,cap.x,cap.y);builder.moves=2;string said=w.PlanHighway(builder,course);Check(said.StartsWith("Highway ordered")&&builder.roadOrder&&builder.roadHigh,"a plotted highway sets the worker going ("+said+")");
  for(int k=0;k<60&&w.units.Contains(builder)&&builder.roadOrder;k++){w.JobsForChecks(0);builder.moves=2;w.RoadStepForChecks(builder);}Check(between.All(t=>w.HighwayHere(t)),"which lays it all the way ("+between.Count(t=>w.HighwayHere(t))+" of "+between.Count+")");Check(!builder.roadOrder,"and then stops");
  // 9. Automatic workers: no roads that lead nowhere, and never a highway for the player.
  {foreach(var t in between)t.highway=0;Fresh(w);var needs=w.CityRoadNeeds(0);Check(needs.Count==0,"joined towns ask for no more road");var auto=w.Add(0,1,cap.x,cap.y);auto.autoWork=true;for(int k=0;k<25&&w.units.Contains(auto);k++){auto.moves=2;w.ImproveForChecks(auto);w.JobsForChecks(0);}
   Check(w.tiles.All(t=>t.highway==0),"an automatic worker of yours never builds a highway");}
  // 9b. A rival that cannot pay gives its highways up, and the one being built too.
  {var land=w.tiles.First(t=>t.owner<0&&t.terrain==0&&t.realm==0&&t.oldWay==0&&t.oldSite==0);land.road=true;land.highway=2;w.nations[1].gold=0;for(int k=0;k<40;k++)w.Add(1,2,land.x,land.y);var digger=w.Add(1,1,land.x,land.y);digger.job=HighwayRules.Job;digger.jobTurns=1;Fresh(w);Check(w.Budget(1)[2]<0,"the rival loses gold");w.RivalHighwaysForChecks(1);Check(land.highway==0&&land.road&&digger.job==0&&w.HighwayNeeds(1).Count==0,"a rival without gold lets its highways go, and the work on them");}
  // 10. The work of the pictures: a highway is wider than a road, whole tones, and each age has its own.
  {int F=PixelArt.RoadFine;var seen=new HashSet<string>();for(int era=0;era<PixelArt.RoadEras;era++){var road=PixelArt.HexRoad(9,era,0,F);var high=PixelArt.HexRoad(9,era,0,F,9);int a=road.p.Count(p=>p!=0),b=high.p.Count(p=>p!=0);Check(b*10>a*13,"a highway is drawn wider than a road in age "+era+" ("+a+" to "+b+")");Check(high.p.All(p=>(p>>24)==0||(p>>24)==255),"in whole tones");seen.Add(string.Join(",",high.p.Where(p=>p!=0).Distinct().OrderBy(p=>p).Select(p=>p.ToString("x")).ToArray()));
    var half=PixelArt.HexRoad(9,era,0,F,8);int c=half.p.Count(p=>p!=0);Check(c>a&&c<b,"and one that ends in the middle of a tile goes on as a road");
    var lone=PixelArt.HexRoad(9,era,0,F,64);int d=lone.p.Count(p=>p!=0);Check(d>a&&d<b,"a highway of one tile is wide in its middle");for(int y=0;y<lone.h;y++)Check(lone.p[y*lone.w]==road.p[y*road.w]&&lone.p[y*lone.w+lone.w-1]==road.p[y*road.w+road.w-1],"and meets the road at its sides");}Check(seen.Count>=5,"each age builds its own ("+seen.Count+")");}
 }
}
public partial class World {
 internal void JobsForChecks(int owner){ProcessJobs(owner);}
 internal void RivalHighwaysForChecks(int o){RivalHighwayUpkeep(o);}
 internal void RoadStepForChecks(Unit u){if(u.job==0)RoadStep(u);}
 internal void ImproveForChecks(Unit u){if(u.job==0)ImproveAI(u);}
}
}
