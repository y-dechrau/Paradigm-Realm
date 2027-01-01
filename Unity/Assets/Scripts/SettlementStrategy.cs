using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
 public sealed class SettlementReport {
  public int shared;public string sharedWith="";// tiles its land would share with another of your cities (or one to be)
  public int x,y,score,food,production,gold,knownTiles,unknownTiles,housing,upkeep,distance;
  public bool freshWater,coastal,threat;
  public string reason="",diplomacyWarning="";
  public List<int> resources=new List<int>();
  public bool Suitable {get{return reason=="";}}
 }
 public partial class World {
  // The centre always has a road; it also gives 3 base Trade so every new city makes some science and gold. Measured in
  // Stage 5: with this, AI civilisations complete the Dawn around turn 40, the design's target.
  public static int[] CentreYield(int terrain){return new[]{terrain==7?3:2,terrain==2?3:2,TerrainTrade[terrain]+(RoadTrade(terrain)?1:0)+3};}
  public int[] CityCentreYield(City c){return CentreYield(At(c.x,c.y).terrain);}
  public bool FreshWater(int x,int y){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var t=Step(x,y,dx,dy);if(t!=null&&(t.terrain==6||t.terrain==7))return true;}return false;}
  // Player reports use remembered information. Rivals conservatively evaluate only
  // currently visible terrain: they have no per-tile memory record in save v6.
  Tile SettlementTile(int owner,int x,int y){var t=At(x,y);if(t==null)return null;x=t.x;y=t.y;if(owner==0)return t.seen?KnownTile(t):null;return nations[owner].known[y*Width+x]&&VisibleTo(owner,x,y)?t:null;}
  // What the ground itself says, whoever is there.
  string GroundReason(int owner,Tile t){
   if(IsImpassable(t.terrain))return "Cities require passable land.";
   {string sick=HushSiteReason(owner,t);if(sick!="")return sick;}
   if(t.oldSite>0)return "The ruins of the old world stand here; settle beside them.";
   if(t.terrain==14||t.terrain==15)return "Nothing grows on the polar ice; a city cannot survive here.";
   // Burning ground (the home world's volcanoes, the Depths' magma): everyone standing there burns every turn, a garrison included, so no town
   // is founded on it (soak test, 22 Dec 2026: demon peoples settled on magma and their guards never healed).
   if(t.terrain==17)return "The ground burns here ("+LandName(t.terrain,t.x,t.y)+"); a city cannot stand on it.";
   if((t.terrain==8||t.terrain==13)&&!HasTech(owner,"fire"))return "Research Fire before settling cold terrain.";
   return "";}
  string SiteReason(int owner,int x,int y,bool known){
   if(owner<0||owner>=nations.Length||At(x,y)==null)return "Outside the map.";
   var t=known?SettlementTile(owner,x,y):At(x,y);if(t==null)return "Explore this tile first.";
   {string ground=GroundReason(owner,t);if(ground!="")return ground;}


   if(t.owner>=0&&t.owner!=owner)return "Cannot found a city in another civilisation's territory.";
   if((!known||VisibleTo(owner,x,y))&&units.Any(u=>u.owner!=owner&&u.x==x&&u.y==y))return "The site is occupied by another civilisation.";
   if(!known){if(cities.Any(c=>Distance(x,y,c.x,c.y)<4))return "Keep at least 4 tiles between city centres.";}
   else {
    if(cities.Any(c=>c.owner==owner&&Distance(x,y,c.x,c.y)<4))return "Keep at least 4 tiles between city centres.";
    for(int dy=-3;dy<=3;dy++)for(int dx=-3;dx<=3;dx++){
     var near=StepIn(x,y,dx,dy,3);var k=near==null?null:SettlementTile(owner,near.x,near.y);if(k==null)continue;
     bool visible=VisibleTo(owner,k.x,k.y);
     if(visible?cities.Any(c=>c.x==k.x&&c.y==k.y):owner==0&&!string.IsNullOrEmpty(k.rememberedCity))return "Too close to a known city; scout again if the information is old.";
    }
   }
   return "";
  }
  int UnknownAround(int owner,Tile centre){int count=0;for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){var a=StepIn(centre.x,centre.y,dx,dy,2);if(a!=null&&Distance(centre.x,centre.y,a.x,a.y)<=2&&!nations[owner].known[a.y*Width+a.x])count++;}return count;}
  public string FoundReason(Unit u){
   if(result!="")return "The game has ended.";
   if(u==null||!units.Contains(u)||u.type!=0)return "Select a Settler.";
   if(u.moves<=0)return "The Settler needs movement remaining.";
   {var spot=At(u.x,u.y);if(spot!=null&&spot.gateLink>0)return "An ancient gateway stands here; settle beside it.";}
   return SiteReason(u.owner,u.x,u.y,false);
  }
  public SettlementReport AssessSettlement(int owner,int x,int y,int fromX,int fromY){
   var report=new SettlementReport{x=x,y=y,distance=Distance(fromX,fromY,x,y)};
   report.reason=SiteReason(owner,x,y,true);if(!report.Suitable)return report;
   var centre=SettlementTile(owner,x,y);var central=CentreYield(centre.terrain);
   var yields=new List<int[]>();var resources=new HashSet<int>();
   for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){
    var actual=StepIn(x,y,dx,dy,2);if(actual==null)continue;
    var t=SettlementTile(owner,actual.x,actual.y);if(t==null){report.unknownTiles++;continue;}report.knownTiles++;
    if(Math.Abs(dx)<=1&&Math.Abs(dy)<=1){if(t.terrain==6||t.terrain==7)report.freshWater=true;if(t.terrain==4||t.terrain==12)report.coastal=true;}
    if(t.owner>=0&&t.owner!=owner)continue;
    // Existing cities get first claim on tiles at the same distance (older id).
    bool shared=cities.Any(c=>c.owner==owner&&Distance(c.x,c.y,t.x,t.y)<=Distance(x,y,t.x,t.y));
    if(shared||dx==0&&dy==0)continue;
    yields.Add(TileYield(t));if(t.resource>0&&ResourceSeen(owner,t.resource))resources.Add(t.resource);
   }
   var best=yields.OrderByDescending(v=>v[0]*3+v[1]*2+v[2]).Take(3).ToList();
   report.food=central[0]+best.Sum(v=>v[0])-6;report.production=central[1]+best.Sum(v=>v[1]);report.gold=best.Sum(v=>v[2]);
   report.resources=resources.OrderBy(r=>r).ToList();report.housing=report.freshWater?8:6;
   var capital=cities.Where(c=>c.owner==owner).OrderBy(c=>c.id).FirstOrDefault();report.upkeep=1+(capital==null?0:Distance(x,y,capital.x,capital.y)/10);
   report.threat=SettlementThreat(owner,x,y);report.diplomacyWarning=SettlementDiplomacyWarning(owner,x,y);
   // Land two of your cities would both want (owner request, 25 Nov 2026): counted for the player's suggestions, against your own
   // cities and the places your other Settlers are walking to.
   if(owner==0)report.shared=SharedLand(x,y,out report.sharedWith);
   report.score=-report.shared*SharedCost-(report.shared>0?0:SharedLandWide(owner,x,y)/2)+report.food*4+report.production*2+report.gold*2+(modernRules?report.resources.Sum(r=>ResourceNeedValue(owner,r))+DistinctKinds(report.resources)*4:report.resources.Count*4)+(report.freshWater?8:0)+(report.coastal?2:0)-report.upkeep*3-report.distance*2-(report.threat?60:0)-(report.diplomacyWarning!=""?100:0);
   // A rival kingdom's strategic ambition tips the choice between similar places (StrategicAmbitions.cs; off unless switched on).
   if(owner!=0&&ambitionsOn)report.score+=AmbitionSiteBonus(owner,x,y,report);
   return report;
  }
  public const int SharedCost=2,SharedReach=3,SharedWideReach=4;
  // Tiles within a grown city's reach of this site that one of your cities (or a city to be) also reaches. Mountains and ice do not count.
  int SharedLand(int x,int y,out string with){with="";var rivals=SiteNeighbours(x,y,SharedReach);if(rivals.Count==0)return 0;int n=0,most=0;var counts=new Dictionary<string,int>();
   var seen=new HashSet<int>();for(int dy=-SharedReach;dy<=SharedReach;dy++)for(int dx=-SharedReach;dx<=SharedReach;dx++){var t=StepIn(x,y,dx,dy,SharedReach);if(t==null||!seen.Add(t.y*Width+t.x)||Distance(x,y,t.x,t.y)>SharedReach||IsImpassable(t.terrain)||Barren(t.terrain)&&!IsWater(t.terrain))continue;bool any=false;
    foreach(var c in rivals){if(Distance(c.Key.x,c.Key.y,t.x,t.y)>SharedReach)continue;any=true;int k;counts.TryGetValue(c.Value,out k);counts[c.Value]=k+1;}if(any)n++;}
   foreach(var kv in counts)if(kv.Value>most){most=kv.Value;with=kv.Key;}return n;}
  int SharedLandWide(int owner,int x,int y){if(owner!=0)return 0;var rivals=SiteNeighbours(x,y,SharedWideReach);if(rivals.Count==0)return 0;int n=0;var seen=new HashSet<int>();
   for(int dy=-SharedWideReach;dy<=SharedWideReach;dy++)for(int dx=-SharedWideReach;dx<=SharedWideReach;dx++){var t=StepIn(x,y,dx,dy,SharedWideReach);if(t==null||!seen.Add(t.y*Width+t.x)||Distance(x,y,t.x,t.y)>SharedWideReach||IsImpassable(t.terrain))continue;foreach(var c in rivals)if(Distance(c.Key.x,c.Key.y,t.x,t.y)<=SharedWideReach){n++;break;}}
   return n;}
  // Your cities, and where your other Settlers are bound, close enough for their land to meet this site's.
  List<KeyValuePair<Tile,string>> SiteNeighbours(int x,int y,int reach){var list=new List<KeyValuePair<Tile,string>>();
   foreach(var c in cities)if(c.owner==0&&Distance(c.x,c.y,x,y)<=reach*2)list.Add(new KeyValuePair<Tile,string>(At(c.x,c.y),c.name));
   foreach(var u in units)if(u.owner==0&&u.type==0&&u.hasOrder&&u.id!=siteFor&&Distance(u.destinationX,u.destinationY,x,y)<=reach*2)list.Add(new KeyValuePair<Tile,string>(At(u.destinationX,u.destinationY),"another Settler's city"));
   return list;}
  [NonSerialized] int siteFor=-1;// the Settler whose sites are being weighed
  static int DistinctKinds(List<int> resources){return resources.Where(r=>r>0&&r<ResourceKind.Length).Select(r=>ResourceKind[r]).Distinct().Count();}
  // One short line for the map prompt: why this site is suggested.
  public string SiteHighlights(SettlementReport r){
   var bits=new List<string>();if(r.freshWater)bits.Add("fresh water");if(r.coastal)bits.Add("coast");
   if(r.resources.Count>0)bits.Add(string.Join(", ",r.resources.Select(i=>ResourceNames[i])));
   bits.Add("food "+(r.food>=0?"+":"")+r.food+", shields "+r.production);if(r.shared>0)bits.Add("shares "+r.shared+(r.shared==1?" tile":" tiles")+" with "+r.sharedWith);return string.Join(" • ",bits);
  }
  bool SettlementThreat(int owner,int x,int y){return AnimalThreat(owner,x,y)||BarbarianNear(owner,x,y,3)||units.Any(u=>Power[u.type]>0&&Distance(u.x,u.y,x,y)<=3&&AtWar(owner,u.owner)&&VisibleTo(owner,u.x,u.y));}
  bool SafeSettlerPath(Unit u,List<Tile> route){return route.All(t=>!SettlementThreat(u.owner,t.x,t.y));}
  public List<SettlementReport> SettlementOptions(Unit u,int limit=5){
   if(u==null||u.type!=0||!units.Contains(u))return new List<SettlementReport>();
   var reports=new List<SettlementReport>();siteFor=u.id;
   // Local planning is bounded. The adviser can be reopened after moving/exploring.
   var scanned=new HashSet<int>();
   for(int sy=-12;sy<=12;sy++)for(int sx=-12;sx<=12;sx++){
    var cell=StepIn(u.x,u.y,sx,sy,12);if(cell==null||!scanned.Add(cell.y*Width+cell.x))continue;
    var t=SettlementTile(u.owner,cell.x,cell.y);if(t==null||IsImpassable(t.terrain))continue;
    var r=AssessSettlement(u.owner,cell.x,cell.y,u.x,u.y);if(r.Suitable&&!r.threat&&(u.owner==0||r.diplomacyWarning==""))reports.Add(r);
   }
   var result=new List<SettlementReport>();
   foreach(var r in reports.OrderByDescending(r=>r.score).ThenBy(r=>r.distance).ThenBy(r=>r.y*Width+r.x).Take(24)){
    if(units.Any(a=>a.id!=u.id&&a.owner==u.owner&&a.type==0&&a.hasOrder&&Distance(a.destinationX,a.destinationY,r.x,r.y)<4))continue;
    if(r.x!=u.x||r.y!=u.y){var path=Route(u,r.x,r.y);if(path.Count==0||!SafeSettlerPath(u,path))continue;}
    result.Add(r);if(result.Count>=limit)break;
   }
   return result;
  }
  public string SettlementSummary(SettlementReport r){
   if(!r.Suitable)return r.reason;
   return "Site ("+r.x+", "+r.y+") | early population limit "+r.housing+(r.freshWater?" — fresh water":" — no known fresh water")+
    "\nPotential at 3 citizens: net food "+r.food+", production "+r.production+", tile trade "+r.gold+". Uses the best 3 known tiles; excludes future improvements, buildings and policies."+
    "\nKnown nearby resources: "+(r.resources.Count==0?"none":string.Join(", ",r.resources.Select(i=>ResourceNames[i]+(modernRules?" ("+ResourceKindNames[ResourceKind[i]]+")":""))))+
    ". Initial city upkeep about "+r.upkeep+" gold/turn. Road connections still require workers."+
    "\n"+r.knownTiles+" tiles assessed; "+r.unknownTiles+" unexplored. "+(r.threat?"Enemy troops nearby!":"No currently visible military threat at this site.")+"\n"+r.diplomacyWarning;
  }
  public bool ShouldTrainSettler(City c){
   if(ColonySettlerWanted(c)||SeaSettlerWanted(c))return true;
   int owner=c.owner;if(StatecraftStopsSettling(owner))return false;return c.pop>=2&&Yield(c)[0]>0&&BuildReason(c,0)==""&&cities.Count(a=>a.owner==owner)<RivalTargetCities(owner)&&SettlersOut(owner)<SettlersAtOnce(owner)&&nations[owner].gold>=(cities.Count(a=>a.owner==owner)<2?(nations[owner].gold<=0&&Budget(owner)[2]<0?0:5)/* a people with one town, an empty treasury and a loss each turn does not wait for gold it will never have: one in debt to its own soldiers built nothing for good (trace, 22 Dec 2026) */:Math.Max(15,12-Budget(owner)[2]*3));
  }
  // A settler that found no site and no frontier rests before searching again (owner report, 21 Nov 2026: stuck settlers of the
  // parallel-world peoples searched the whole map every turn, about 100 ms each). Not saved; a loaded game simply searches once.
  [NonSerialized] Dictionary<int,int> settlerRestUntil;
  void PlanAISettlement(Unit u){
   if(u.moves>0&&SeaErrand(u))return;// bound for land across the sea (RivalSeas.cs)
   if(settlerRestUntil!=null&&!u.hasOrder){int until;if(settlerRestUntil.TryGetValue(u.id,out until)&&turn<until)return;}
   long tStart=System.Diagnostics.Stopwatch.GetTimestamp();try{PlanSettler(u);}finally{if(decisionTimes!=null)AddProfile(u.hasOrder?"settler (ordered)":"settler (searching or resting)",tStart);}
  }
  void PlanSettler(Unit u){
   if(u.moves<=0)return;
   if(AtSea(u))return; // aboard a galley: the galley decides where it lands
   if(ColonyErrand(u))return; // a colony beyond a gateway (DimensionAI.cs)
   long tKeep=System.Diagnostics.Stopwatch.GetTimestamp();bool hadOrder=u.hasOrder;
   if(u.hasOrder){
    long tOrder=System.Diagnostics.Stopwatch.GetTimestamp();var r=AssessSettlement(u.owner,u.destinationX,u.destinationY,u.x,u.y);if(decisionTimes!=null)AddProfile("settler: assess destination",tOrder);
    if(r.Suitable&&!r.threat&&r.diplomacyWarning==""&&((turn+u.id)%3!=0||SafeSettlerPath(u,Route(u,u.destinationX,u.destinationY)))){ContinueOrder(u);if(u.x==r.x&&u.y==r.y)Found(u);if(u.hasOrder||!units.Contains(u))return;}
    // Scouting for land with no site known yet: the order's end is only a lookout, so keep walking rather than turn back each turn.
    else if(!r.threat&&r.diplomacyWarning==""&&SettlementOptions(u,1).Count==0&&SafeSettlerPath(u,Route(u,u.destinationX,u.destinationY))){ContinueOrder(u);if(decisionTimes!=null)AddProfile("settler: keep scouting",tKeep);if(u.hasOrder||!units.Contains(u))return;}
    else CancelOrder(u);
    if(decisionTimes!=null)AddProfile("settler: keep or drop its order",tKeep);
   }
   long tOpt=System.Diagnostics.Stopwatch.GetTimestamp();var options=SettlementOptions(u,1);if(decisionTimes!=null)AddProfile("settler: site search",tOpt);if(options.Count>0){
    if(!SomebodyBoundForSea(u.owner))FerryWanted.Remove(u.owner);var r=options[0];if(r.x==u.x&&r.y==u.y){Found(u);return;}
    long tWalk=System.Diagnostics.Stopwatch.GetTimestamp();Order(u,r.x,r.y);if(decisionTimes!=null)AddProfile("settler: order to a site",tWalk);
    // A site it cannot reach (across water, behind a border) would be tried, and fail, again next turn: rest instead.
    if(!u.hasOrder&&!(u.x==r.x&&u.y==r.y)){if(settlerRestUntil==null)settlerRestUntil=new Dictionary<int,int>();settlerRestUntil[u.id]=turn+(IsNativeNation(u.owner)?8:4);}
    if(u.x==r.x&&u.y==r.y)Found(u);return;
   }
   // No known legal site: explore a safe, reachable local frontier rather than stall.
   long tFront=System.Diagnostics.Stopwatch.GetTimestamp();var frontierTiles=new List<Tile>();var frontierSeen=new HashSet<int>();
   for(int fy=-4;fy<=4;fy++)for(int fx=-4;fx<=4;fx++){
    var ft=StepIn(u.x,u.y,fx,fy,4);if(ft==null||!frontierSeen.Add(ft.y*Width+ft.x))continue;
    int fd=Distance(u.x,u.y,ft.x,ft.y);
    if(fd>0&&fd<=4&&SettlementTile(u.owner,ft.x,ft.y)!=null&&!IsImpassable(ft.terrain)&&CanEnter(u.owner,ft)&&!SettlementThreat(u.owner,ft.x,ft.y))frontierTiles.Add(ft);
   }
   var frontier=frontierTiles.Select(t=>new{Tile=t,Unknown=UnknownAround(u.owner,t)}).Where(a=>a.Unknown>0)
    .OrderByDescending(a=>a.Unknown).ThenBy(a=>Distance(u.x,u.y,a.Tile.x,a.Tile.y)).ThenBy(a=>a.Tile.y*Width+a.Tile.x);
   // One search per candidate, handed to the order (Order would search again, twice when a route fails), at most two candidates.
   foreach(var candidate in frontier.Take(2)){var route=Route(u,candidate.Tile.x,candidate.Tile.y);if(route.Count>0&&SafeSettlerPath(u,route)){OrderAlong(u,candidate.Tile,route);if(decisionTimes!=null)AddProfile("settler: frontier routes",tFront);return;}}
   if(decisionTimes!=null)AddProfile("settler: frontier routes",tFront);
   // Nowhere left to settle or explore on foot: wait on the shore for a galley, and do not search again for a few turns.
   if(settlerRestUntil==null)settlerRestUntil=new Dictionary<int,int>();settlerRestUntil[u.id]=turn+(IsNativeNation(u.owner)?8:4);
   if(SeaRival(u.owner)&&At(u.x,u.y).realm==0){SeaMemory();if(BindToSea(u)){SeaWalk(u);return;}}
   if(SeaRival(u.owner))SettlerBoards(u);else SettlerAwaitsFerry(u);
  }
 }
}
namespace ParadigmRealm {
public partial class World {
 // An order along a route the caller has already found (rival settlers, 21 Nov 2026), so the path is searched once, not again.
 void OrderAlong(Unit u,Tile goal,List<Tile> route){CancelOrder(u);u.fortified=false;orderPlan=route;orderPlanX=goal.x;orderPlanY=goal.y;u.destinationX=goal.x;u.destinationY=goal.y;u.hasOrder=true;ContinueOrder(u);}
}
}
