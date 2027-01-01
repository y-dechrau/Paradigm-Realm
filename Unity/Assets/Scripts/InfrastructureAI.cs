using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
 public partial class World {
  bool LeadsTo(int available,int target){return available==target||Requirements[target].Any(p=>LeadsTo(available,p));}
  public int PreferredResearch(int owner){
   var available=AvailableTech(owner);if(available.Count==0)return -1;
   var wanted=new List<int>();var own=cities.Where(c=>c.owner==owner).ToList();
   if(!HasTech(owner,"agriculture"))wanted.Add(TechnologyCatalog.Index("agriculture"));
   if(!HasTech(owner,"wheel")){wanted.Add(TechnologyCatalog.Index("wheel"));if(own.Count>=2){wanted.Add(TechnologyCatalog.Index("wheel"));wanted.Add(TechnologyCatalog.Index("wheel"));}}// with a second town, roads to join them come first (27 Nov 2026)
   // A town on a river or the coast that is not joined to the capital makes Sailing worth learning (18 Dec 2026: rivers and sea lanes join towns).
   if(own.Count>=2&&!HasTech(owner,"sailing")&&own.Any(c=>!Connected(c)&&(At(c.x,c.y).terrain==7||SeaTown(c)))){wanted.Add(TechnologyCatalog.Index("sailing"));wanted.Add(TechnologyCatalog.Index("sailing"));}
   if(!HasTech(owner,"mining"))wanted.Add(TechnologyCatalog.Index("mining"));
   if(own.Any(c=>c.pop>=GrowthLimit(c)-1))wanted.Add(BuildingTech[Array.IndexOf(BuildingIds,own.Any(c=>!HasBuilding(c,37))?37:41)]);
   if(own.Any(c=>Happiness(c)<1))wanted.Add(TechnologyCatalog.Index("mysticism"));
   if(Budget(owner)[2]<0)wanted.Add(BuildingTech[Array.IndexOf(BuildingIds,31)]);
   if(PortReach(owner)||FerryWanted.Contains(owner)){wanted.Add(TechnologyCatalog.Index("sailing"));wanted.Add(TechnologyCatalog.Index("engineering"));}
   if(SeaPortLonged(owner)){wanted.Add(TechnologyCatalog.Index("engineering"));wanted.Add(TechnologyCatalog.Index("engineering"));}// land overseas (RivalSeas.cs)
   if(Enumerable.Range(0,civCount).Any(other=>other!=owner&&Friends(owner,other))){wanted.Add(TechnologyCatalog.Index("writing"));wanted.Add(TechnologyCatalog.Index("laws"));}
   bool wise=Wits(owner);if(wise)WiseAims(owner,own,wanted);
   wanted=wanted.Where(t=>t>=0&&!nations[owner].tech[t]).ToList();
   if(wise)return available.OrderBy(t=>Math.Max(1,ResearchCost(t,owner)-nations[owner].progress[t])*(TechnologyCatalog.IsKeystone(t)?1.0:3.0)/(1.0+(ActiveTechBenefits(t).Length>0?1:0)+wanted.Sum(target=>Leads(t,target))*4)).ThenBy(t=>t).First();
   // Rivals favour keystones (they advance the era); minor technologies count as three times their cost.
   return available.OrderBy(t=>ResearchCost(t,owner)*(TechnologyCatalog.IsKeystone(t)?1.0:3.0)/(1.0+ (ActiveTechBenefits(t).Length>0?1:0)+wanted.Count(target=>LeadsTo(t,target))*4)).ThenBy(t=>t).First();
  }
  // Tiles beside a people's road network, worked out once per network (it is rebuilt whenever roads change) instead of
  // scanning the whole network for every tile a worker considers (owner report, 15 Nov 2026: a worker's choice took 30 ms).
  HashSet<int> aiNetFor,aiNetNear;static readonly int[] WorkerJobs={1,2,3,5};
  HashSet<int> NearNetwork(int owner){var net=Network(owner);if(ReferenceEquals(net,aiNetFor)&&aiNetNear!=null)return aiNetNear;var near=new HashSet<int>();
   foreach(int cell in net){int nx=cell%Width,ny=cell/Width;for(int dy=-1;dy<=1;dy++)for(int dx=-2;dx<=2;dx++){var t=Step(nx,ny,dx,dy);if(t!=null&&Distance(nx,ny,t.x,t.y)==1)near.Add(t.y*Width+t.x);}}
   aiNetFor=net;aiNetNear=near;return near;}
  int aiWorkOwner=-1,aiWorkTurn=-1;bool aiHunger;HashSet<Tile> aiWorked;HashSet<int> aiPortRoads;List<Tile> aiOwnTiles;
  // One walk over the map each turn sorts the tiles by owner, instead of one walk for every civilisation with a worker.
  [NonSerialized] Dictionary<int,List<Tile>> ownedTiles;[NonSerialized] int ownedTilesTurn=-1;
  List<Tile> TilesOwnedBy(int owner){if(ownedTiles==null||ownedTilesTurn!=turn){ownedTiles=new Dictionary<int,List<Tile>>();ownedTilesTurn=turn;foreach(var t in tiles){if(t.owner<0)continue;List<Tile> list;if(!ownedTiles.TryGetValue(t.owner,out list)){list=new List<Tile>();ownedTiles[t.owner]=list;}list.Add(t);}}List<Tile> found;return ownedTiles.TryGetValue(owner,out found)?found:new List<Tile>();}
  [NonSerialized] HashSet<int> aiCityRoads=new HashSet<int>(),aiResourceRoads=new HashSet<int>(),aiHighways=new HashSet<int>();
  // Whether an idle worker looks for work this turn; the search is the costliest part of a crowded turn.
  //  - Workers of a world behind a sealed gateway: one turn in four, since nobody can see them.
  //  - Every other civilisation's, once the early rush of building is over: one turn in three. A people that itself plans only one turn in
  //    three is spared this: both counts being threes, a worker whose number did not match its people's was never asked again (two in
  //    three of them, until 17 Dec 2026). That is a people at rest (SealedRest), one of a sleeping world (DormantSkips), and a quiet one
  //    (QuietPeoples.cs). Any new count here must share no factor with the pace its people plans at.
  internal bool WorkerLooks(Unit u,bool quiet){
   if(u.owner==0)return true;bool far=IsNativeNation(u.owner);if(gatesLocked&&far&&(turn+u.id)%4!=0)return false;
   return turn<=80||far&&(gatesLocked?SealedPace(u.owner)||Dormant(u.owner):quiet)||(turn+u.id)%3==0;
  }
  void ImproveAI(Unit u){
   if(u.moves<=0)return;
   if(!WorkerLooks(u,planningQuiet))return;u.sentJob=u.sentCell=0;
   // Short of timber or stone, a rival worker may set up a camp where it saves the most (SiteCompetition.cs), now and then.
   if(u.owner!=0&&(turn+u.id)%5==0&&P("camps",()=>CampAI(u)))return;
   // What the whole empire works and needs is the same for each of its workers this turn, so it is found once.
   if(u.owner==0||aiWorkOwner!=u.owner||aiWorkTurn!=turn){aiWorkOwner=u.owner;aiWorkTurn=turn;var empire=cities.Where(c=>c.owner==u.owner).ToList();aiWorked=new HashSet<Tile>(empire.SelectMany(Worked));aiHunger=empire.Any(c=>Yield(c)[0]<=0);aiPortRoads=PortRoadNeeds(u.owner);aiCityRoads=CityRoadNeeds(u.owner);aiResourceRoads=ResourceRoadNeeds(u.owner);aiHighways=u.owner==0&&!HighwayRules.Bot?new HashSet<int>():HighwayNeeds(u.owner);aiOwnTiles=TilesOwnedBy(u.owner).Where(t=>nations[u.owner].known[t.y*Width+t.x]&&!Barren(t.terrain)).ToList();}
   var worked=aiWorked;
   // Joining towns by road comes first (RivalRoads.cs; it costs nothing to keep since 30 Dec 2026), and then a highway the people has
   // decided on: the nearest planned tile no other worker has taken. A tile that cannot be reached or worked is dropped from the plan,
   // so no worker stands waiting on it. Your own workers do the same for roads that join your towns, and never lay a highway unasked.
   // Between the two come the tiles nobody owns on the way to a resource; those on the people's own land are weighed with its other work.
   for(int part=0;part<3;part++){int lay=part==2?HighwayRules.Job:1;var plan=part==0?aiCityRoads:part==2?aiHighways:new HashSet<int>(aiResourceRoads.Where(i=>Told(u.owner,tiles[i]).owner<0));if(plan.Count==0||hungerNow(u.owner)||part==2&&Budget(u.owner)[2]<0)continue;
    if(part==1)foreach(int cell in plan.Where(i=>Paved(Told(u.owner,tiles[i]))).ToList())plan.Remove(cell);
    var claimed=new HashSet<int>();foreach(var a in units)if(a.owner==u.owner&&a.type==1&&a.id!=u.id){if(a.job>0)claimed.Add(a.y*Width+a.x);if(a.hasOrder)claimed.Add(a.destinationY*Width+a.destinationX);}
    foreach(int cell in plan.Where(i=>!claimed.Contains(i)).OrderBy(i=>Distance(tiles[i].x,tiles[i].y,u.x,u.y)).Take(4).ToList()){var t=tiles[cell];
     if(Explored(u.owner,t)&&(lay==1?Paved(Told(u.owner,t)):HighwayLaid(t))){plan.Remove(cell);continue;}
     if(u.x==t.x&&u.y==t.y){if(StartJob(u,lay)){u.autoJob=lay;return;}plan.Remove(cell);if(part==1)aiResourceRoads.Remove(cell);continue;}
     if(Distance(u.x,u.y,t.x,t.y)>12)break;
     if(units.Any(a=>AtWar(u.owner,a.owner)&&Distance(t.x,t.y,a.x,a.y)<=2&&VisibleTo(u.owner,a.x,a.y)))continue;/* not under an enemy's nose */
     if(Order(u,t.x,t.y)){u.autoJob=lay;SendToJob(u,t,lay);return;}plan.Remove(cell);if(part==1)aiResourceRoads.Remove(cell);}
   }
   // Tiles another of this people's workers has taken, and whether any enemy is in play at all, are worked out once.
   var taken=new HashSet<int>();foreach(var a in units)if(a.owner==u.owner&&a.type==1&&a.id!=u.id){if(a.job>0)taken.Add(a.y*Width+a.x);if(a.hasOrder)taken.Add(a.destinationY*Width+a.destinationX);}
   bool enemies=AtWarWithAnyone(u.owner);var threats=enemies?units.Where(a=>AtWar(u.owner,a.owner)&&VisibleTo(u.owner,a.x,a.y)).ToList():null;var nearNet=NearNetwork(u.owner);
   bool hunger=aiHunger;
   Tile target=null;int chosenJob=0,best=int.MinValue;var portRoads=aiPortRoads;int homeLand=Landmass(u.x,u.y);
   // Your auto-developing workers never stand idle while a farm or mine is wanted in your territory (owner request, 9 Nov 2026). Roads are
   // laid only where they join a town, a port or a resource: now that they are free they would soon cover the map (30 Dec 2026).
   foreach(var tile in aiOwnTiles){
    if(taken.Contains(tile.y*Width+tile.x))continue;
    // Only land it can walk to (27 Nov 2026: a worker that chose a tile on another island stood idle, choosing it again each time).
    // Your workers too (12 Dec 2026, hundred-game run): six of them choosing tiles across the water cost five seconds a turn.
    if(Landmass(tile.x,tile.y)!=homeLand)continue;
    int noWay;if(u.owner==0&&autoNoWay!=null&&autoNoWay.TryGetValue(tile.y*Width+tile.x,out noWay)&&noWay>turn)continue;
    if(enemies&&threats.Any(a=>Distance(tile.x,tile.y,a.x,a.y)<=2))continue;
    var probe=new Unit{owner=u.owner,type=1,x=tile.x,y=tile.y,moves=u.moves};
    // A field over an ancient highway would put it out of use: a rival lays one only for a deposit, your own Worker only when told to.
    // Each job is scored first; the costly check that it is allowed is made only for one that would beat the best so far.
    foreach(int job in WorkerJobs){
     bool joinsTowns=job==1&&aiCityRoads.Contains(tile.y*Width+tile.x),joinsGoods=job==1&&aiResourceRoads.Contains(tile.y*Width+tile.x);
     if(job==1&&!joinsTowns&&!joinsGoods&&!portRoads.Contains(tile.y*Width+tile.x))continue;
     // Clearing woodland is worth a little less than the farm it makes room for.
     int value=job==1?4:job==5?(worked.Contains(tile)?18:6):worked.Contains(tile)?24:10;
     if(job==2&&hunger)value+=20;
     bool improvement=tile.resource>0&&tile.resource<ResourceRegistry.Count&&ResourceKnown(u.owner,tile.resource)&&(ResourceRegistry.Mined[tile.resource]?job==3:Wooded(tile)?job==1:job==2);
     if(improvement)value+=24;
     if(joinsGoods)value+=30;
     // A port only works while a road joins it to its city.
     if(job==1&&portRoads.Contains(tile.y*Width+tile.x))value+=60;
     // A road that joins a town to its capital (RivalRoads.cs): trade between them, and soldiers and settlers move faster.
     if(joinsTowns)value+=40;
     // Grow the existing road network rather than scattering isolated road tiles.
     if(job==1&&nearNet.Contains(tile.y*Width+tile.x))value+=10;
     value-=Distance(u.x,u.y,tile.x,tile.y)*2;
     if(value<=best||job==2&&Desert(tile)&&!HasTech(u.owner,DesertFarmTech)||job==2&&OldRoadHere(tile)&&(u.owner==0||!improvement)||JobReason(probe,job)!="")continue;
     best=value;target=tile;chosenJob=job;
    }
   }
   if(target==null)return;
   u.autoJob=chosenJob;if(u.x==target.x&&u.y==target.y)StartJob(u,chosenJob);
   else if(Order(u,target.x,target.y))SendToJob(u,target,chosenJob);
   else if(u.owner==0){if(autoNoWay==null)autoNoWay=new Dictionary<int,int>();autoNoWay[target.y*Width+target.x]=turn+NoWayTurns;}
  }
  // A rival worker begins the job it was sent for when it gets there (owner, 17 Dec 2026: "Every rival"). It used to stand there until its
  // next turn to look for work (three turns, up to twelve in the other worlds) and then often chose another tile, so distant workers spent
  // half their turns waiting (Documentation/Distant-Workers-2026-12-17). The job is bound to its tile, so an order that is cancelled, or
  // ends somewhere else, begins nothing; a worker that flees and comes back still does what it was sent for.
  public static bool BeginOnArrival=true;// off only in the measuring tool, to compare whole games (WorldsProbe -probeWait 1)
  void SendToJob(Unit u,Tile t,int job){if(u.owner==0)return;u.sentJob=job;u.sentCell=t.y*Width+t.x;}
  internal void BeginSentJobs(int owner){
   if(owner==0||!BeginOnArrival)return;
   foreach(var u in units.Where(a=>a.owner==owner&&a.type==1&&a.sentJob>0&&a.job==0&&a.nextJob==0&&!a.hasOrder&&a.flee==0&&!a.unfed&&a.moves>0&&a.sentCell==a.y*Width+a.x).ToList()){
    int job=u.sentJob;u.sentJob=u.sentCell=0;
    // Still wise? No enemy or beast it would run from, nobody already at work here, and a highway only while the treasury can bear it.
    if(!Guarded(u)&&(EnemyNear(u,FleeNear)||wildlife&&AnimalNear(u.x,u.y,FleeNear)&&!SafeFromBeasts(u)))continue;
    if(units.Any(a=>a.id!=u.id&&a.owner==owner&&a.type==1&&a.job>0&&a.x==u.x&&a.y==u.y)||job==HighwayRules.Job&&Budget(owner)[2]<0)continue;
    if(JobReason(u,job)=="")StartJob(u,job);
   }
  }
  // A tile one of your auto-developing workers could not walk to is left alone for a while, instead of being chosen again every turn.
  [NonSerialized] Dictionary<int,int> autoNoWay;const int NoWayTurns=10;
 }
}
