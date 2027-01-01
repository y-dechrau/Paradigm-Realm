using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Rivals look for land overseas and settle it (owner, 1 Jan 2027: "All far lands: rivals learn to scout and settle any land overseas; makes
// them stronger everywhere"). Until then a rival's exploring Boat never left its harbour (AutoExplore is for the player's units only), no
// ship ever crossed open water to look, a Settler with nowhere to go waited where it stood, often inland where no ship could fetch it, and
// nobody trained a Settler for land across the sea.
//   looking    Boats follow their own shores and a Galley with nothing else to do crosses the open sea, as the player's do by themselves;
//              a port town at peace and in funds builds one Galley for it while there is sea left to see.
//   the place  the best piece of coast they have SEEN on another landmass than their capital's. What lies in the fog stays unknown: a town
//              or a border there counts only if one of their people has seen it.
//   towns      past the number they settle at home, a few overseas (SeaTowns by level), one Settler at a time.
//   the way    the Settler walks to a linked port, boards, sails, lands on the chosen coast and founds.
// Only the home world's peoples; the same rules, prices, movement and sight as the player's. Nothing is saved: after loading they plan anew.
public static class RivalSeaRules{
 public const int Rest=12,DoneFor=40,Treasury=30,WarTreasury=60,Income=2,Farthest=90,ScoutTreasury=60,Quay=12,Patience=30,GiveUp=20,Keep=6,LeastKnown=8,Near=4;
 public static readonly int[] SeaTowns={1,1,2,2,3,3,4,4};
 public static bool Old;// "-oldSeas", for measuring only
}
public partial class World {
 sealed class FarPlan{public int cell=-1,until;}
 [NonSerialized] Dictionary<int,int> seaRest,seasDone,seaWait,seaQuiet,seaLanded,ferryOff;[NonSerialized] HashSet<int> seaBound;[NonSerialized] Dictionary<int,FarPlan> farPlans;[NonSerialized] Dictionary<int,HashSet<int>> farTowns;[NonSerialized] Dictionary<int,Dictionary<int,int>> farFailed;
 void SeaMemory(){if(seaBound!=null)return;seaBound=new HashSet<int>();seaRest=new Dictionary<int,int>();seasDone=new Dictionary<int,int>();seaWait=new Dictionary<int,int>();seaQuiet=new Dictionary<int,int>();seaLanded=new Dictionary<int,int>();ferryOff=new Dictionary<int,int>();farPlans=new Dictionary<int,FarPlan>();farTowns=new Dictionary<int,HashSet<int>>();farFailed=new Dictionary<int,Dictionary<int,int>>();}
 internal bool SeaRival(int o){return !RivalSeaRules.Old&&modernRules&&o>0&&o<civCount&&!IsNativeNation(o)&&ActiveRival(o);}
 bool Until(Dictionary<int,int> list,int key){int t;return list.TryGetValue(key,out t)&&turn<t;}

 // Of a people without a town, a colony or anybody ashore only ships are left: they put in somewhere and are seen no more. (A people lives
 // while it has a unit at all, so one ship looking for shores would have kept a conquered rival in the game for ever.)
 bool LastShips(Unit s){
  int o=s.owner;if(!SeaRival(o))return false;foreach(var c in cities)if(c.owner==o)return false;foreach(var u in units)if(u.owner==o&&!IsNaval(u.type))return false;if(colonies!=null&&colonies.Any(c=>c.owner==o))return false;
  units.Remove(s);SeaNote(o,"its last ships are gone");return true;}

 // ---------- looking ----------

 // A ship with nothing else to do looks for new shores. False when it rests.
 bool SeaScout(Unit s){
  if(!SeaRival(s.owner)||s.moves<=0)return false;SeaMemory();if(Until(seaRest,s.id)||s.hp<=4)return false;
  if(s.hasOrder)CancelOrder(s);int moves=s.moves;s.exploring=true;ExploreStep(s);if(!units.Contains(s))return true;
  if(!s.exploring&&s.moves==moves&&!VisibleThreat(s)){seaRest[s.id]=turn+RivalSeaRules.Rest;if(s.type==GalleyUnit)seasDone[s.owner]=turn+RivalSeaRules.DoneFor;}
  s.exploring=false;SeeTowns(s);return true;}
 // Foreign towns this ship has in sight are remembered, so that nobody sails to a coast already taken.
 void SeeTowns(Unit s){SeaMemory();HashSet<int> seen;if(!farTowns.TryGetValue(s.owner,out seen))farTowns[s.owner]=seen=new HashSet<int>();foreach(var c in cities)if(c.owner!=s.owner&&Distance(c.x,c.y,s.x,s.y)<=6&&VisibleTo(s.owner,c.x,c.y))seen.Add(c.y*Width+c.x);}
 bool SeaLeftToSee(int o){int home=0,unseen=0;var known=nations[o].known;for(int i=0;i<tiles.Length;i++)if(tiles[i].realm==0&&tiles[i].terrain!=14&&tiles[i].terrain!=15){home++;if(!known[i])unseen++;}return unseen*12>home;}
 // Whether a port town should build a Galley to look across the sea.
 bool SeaScoutWanted(int o){
  if(!SeaRival(o)||SeaPressed(o)||nations[o].rationShort>0)return false;SeaMemory();if(Until(seasDone,o))return false;
  int net=Budget(o)[2];return (net>=RivalSeaRules.Income||net>=0&&nations[o].gold>=RivalSeaRules.ScoutTreasury)&&SeaLeftToSee(o);}

 // ---------- the place ----------

 // What the people can know of a place they have seen once: the ground always, towns and borders only in sight or as last seen.
 string FarReason(int o,Tile t){
  string ground=GroundReason(o,t);if(ground!="")return ground;
  foreach(var c in cities)if(Distance(c.x,c.y,t.x,t.y)<4&&(c.owner==o||VisibleTo(o,c.x,c.y)))return "Too close to a town.";
  if(VisibleTo(o,t.x,t.y)){if(t.owner>=0&&t.owner!=o)return "Another people's land.";foreach(var u in units)if(u.owner!=o&&u.x==t.x&&u.y==t.y)return "Somebody stands there.";}
  HashSet<int> seen;if(farTowns!=null&&farTowns.TryGetValue(o,out seen))foreach(int cell in seen)if(Distance(cell%Width,cell/Width,t.x,t.y)<=4)return "A town was seen there.";
  return "";}
 internal Tile FarSite(int o){
  if(!SeaRival(o))return null;SeaMemory();FarPlan plan;if(!farPlans.TryGetValue(o,out plan))farPlans[o]=plan=new FarPlan();
  if(plan.cell>=0&&FarOpen(o,tiles[plan.cell]))return tiles[plan.cell];if(plan.cell<0&&turn<plan.until)return null;
  plan.cell=-1;plan.until=turn+RivalSeaRules.Keep;var best=FindFarSite(o);if(best!=null)plan.cell=best.y*Width+best.x;return best;}
 bool ShoreFailed(int o,Tile t){Dictionary<int,int> failed;return farFailed.TryGetValue(o,out failed)&&Until(failed,t.y*Width+t.x);}
 bool FarOpen(int o,Tile t){if(ShoreFailed(o,t))return false;return FarReason(o,t)==""&&!SettlementThreat(o,t.x,t.y);}
 void FarFailed(int o,Tile t){SeaMemory();Dictionary<int,int> failed;if(!farFailed.TryGetValue(o,out failed))farFailed[o]=failed=new Dictionary<int,int>();failed[t.y*Width+t.x]=turn+RivalSeaRules.GiveUp;FarPlan plan;if(farPlans.TryGetValue(o,out plan)){plan.cell=-1;plan.until=0;}}
 Tile FindFarSite(int o){
  var capital=CapitalCity(o);if(capital==null)return null;int home=Landmass(capital.x,capital.y);
  var berths=new List<Tile>();foreach(var c in cities)if(c.owner==o&&c.portLinked&&Landmass(c.x,c.y)==home){var berth=LaunchTile(c,GalleyUnit);if(berth!=null)berths.Add(berth);}if(berths.Count==0)return null;var ways=SeaWays(o,berths);
  var known=nations[o].known;var found=new List<KeyValuePair<int,Tile>>();
  for(int i=0;i<tiles.Length;i++){
   var t=tiles[i];if(!known[i]||t.realm!=0||IsWater(t.terrain)||IsImpassable(t.terrain)||Barren(t.terrain)||Landmass(t.x,t.y)==home||!NextToSea(t.x,t.y))continue;
   int way=WayBeside(ways,t);if(way<0||way>RivalSeaRules.Farthest||FarReason(o,t)!="")continue;
   int score=FarWorth(o,t);if(score>int.MinValue)found.Add(new KeyValuePair<int,Tile>(score-way/2,t));}
  foreach(var f in found.OrderByDescending(f=>f.Key).ThenBy(f=>f.Value.y*Width+f.Value.x))if(FarOpen(o,f.Value))return f.Value;return null;}
 // How far a ship of this people sails from a place to every water it knows and may enter; -1 where it cannot get. One sweep for all shores.
 int[] SeaWays(int o,List<Tile> from){
  var way=new int[tiles.Length];for(int i=0;i<way.Length;i++)way[i]=-1;var known=nations[o].known;var queue=new Queue<Tile>();foreach(var f in from){way[f.y*Width+f.x]=0;queue.Enqueue(f);}
  while(queue.Count>0){var t=queue.Dequeue();int d=way[t.y*Width+t.x]+1;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n==null)continue;int j=n.y*Width+n.x;if(way[j]>=0||!known[j]||!Sailable(n.terrain)||n.owner>=0&&n.owner!=o&&!CanEnter(o,n)&&VisibleTo(o,n.x,n.y))continue;way[j]=d;queue.Enqueue(n);}}
  return way;}
 int WayBeside(int[] ways,Tile land){int best=-1;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(land.x,land.y,dx,dy);if(n==null||!Sailable(n.terrain))continue;int w=ways[n.y*Width+n.x];if(w>=0&&(best<0||w<best))best=w;}return best;}
 readonly Tile farScratch=new Tile();
 // A tile as the people remember it: the land and what it has learned to see there, not who has built on it since.
 Tile AsSeen(int o,Tile t){var k=farScratch;k.x=t.x;k.y=t.y;k.realm=t.realm;k.terrain=t.terrain;k.blight=t.blight;k.oldSite=t.oldSite;k.owner=-1;k.resource=t.resource>0&&ResourceSeen(o,t.resource)?t.resource:0;return k;}
 int FarWorth(int o,Tile t){
  int seen=0,score=0;bool fresh=false;var yields=new List<int>();var kinds=new HashSet<int>();var cells=new HashSet<int>();
  for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){
   var n=StepIn(t.x,t.y,dx,dy,2);if(n==null||!cells.Add(n.y*Width+n.x)||!nations[o].known[n.y*Width+n.x])continue;seen++;
   if(Distance(n.x,n.y,t.x,t.y)<=1&&(n.terrain==6||n.terrain==7))fresh=true;if(n==t)continue;
   var y=TileYield(AsSeen(o,n));yields.Add(y[0]*3+y[1]*2+y[2]);if(n.resource>0&&ResourceSeen(o,n.resource))kinds.Add(n.resource);}
  if(seen<RivalSeaRules.LeastKnown)return int.MinValue;yields.Sort();for(int k=yields.Count-1,n=0;k>=0&&n<5;k--,n++)score+=yields[k];
  foreach(int r in kinds)score+=ResourceNeedValue(o,r);if(fresh)score+=8;
  foreach(var c in cities)if(c.owner==o&&Distance(c.x,c.y,t.x,t.y)<=8){score+=6;break;}// beside a town it has there already
  return score;}

 // ---------- towns ----------

 // A war far off keeps nobody from the sea; enemies near a town do.
 bool SeaPressed(int o){return AtWarWithAnyone(o)&&PressedTowns(o)>0;}
 internal int SeaTownsHeld(int o){var capital=CapitalCity(o);if(capital==null)return 0;int home=Landmass(capital.x,capital.y),n=0;foreach(var c in cities)if(c.owner==o&&At(c.x,c.y).realm==0&&Landmass(c.x,c.y)!=home)n++;return n;}
 // Its towns at home are as many as it wants, and its purse, its peace and a known coast allow another across the sea.
 // A people that sails and has a town on the coast wants a port, and so Engineering, before other things: without one no ship leaves for far
 // land (measured 1 Jan 2027: Sailing about turn 68, Engineering only about turn 146).
 internal bool SeaPortLonged(int o){return SeaRival(o)&&HasTech(o,"sailing")&&!HasTech(o,"engineering")&&PortReach(o);}
 internal int SeaExtra(int o){return SeaRival(o)?Math.Min(SeaTownsHeld(o),RivalSeaRules.SeaTowns[Level]):0;}
 bool SeaFarer(Unit u){return SeaRival(u.owner)&&(seaBound!=null&&seaBound.Contains(u.id)||AtSea(u));}
 internal bool SeaTownWanted(int o){return SeaTownProblem(o)=="";}
 internal string SeaTownProblem(int o){
  if(!SeaRival(o))return "not a home rival";if(StatecraftStopsSettling(o))return "statecraft";if(SeaPressed(o))return "enemies at the gate";if(nations[o].rationShort>0)return "hunger";SeaMemory();if(Until(seaQuiet,o))return "resting";
  int have=0;bool port=false;foreach(var c in cities)if(c.owner==o){have++;port|=c.portLinked;if(Happiness(c)<0)return "disorder";}
  if(!port)return "no port";if(have<2)return "one town";if(nations[o].gold<(AtWarWithAnyone(o)?RivalSeaRules.WarTreasury:RivalSeaRules.Treasury))return "gold";if(Budget(o)[2]<RivalSeaRules.Income)return "income";
  int held=SeaTownsHeld(o);if(held>=RivalSeaRules.SeaTowns[Level])return "enough overseas";if(have-held<UsualCities(o))return "home first";return FarSite(o)==null?"no coast known":"";}
 City SeaPort(int o,int x,int y){int land=Landmass(x,y);City best=null;int near=int.MaxValue;foreach(var c in cities){if(c.owner!=o||!c.portLinked||Landmass(c.x,c.y)!=land)continue;int d=Distance(c.x,c.y,x,y);if(d<near||d==near&&c.id<best.id){near=d;best=c;}}return best;}
 // Whether this town should train the Settler.
 bool SeaSettlerWanted(City c){
  if(!SeaRival(c.owner)||c.pop<3||Yield(c)[0]<=0||BuildReason(c,0)!=""||SettlersOut(c.owner)>0||units.Any(u=>u.owner==c.owner&&u.type==0&&SeaFarer(u))||!SeaTownWanted(c.owner))return false;
  var port=SeaPort(c.owner,c.x,c.y);return port!=null&&Distance(port.x,port.y,c.x,c.y)<=RivalSeaRules.Quay;}

 // ---------- the way ----------

 // A Settler bound for the sea: to the quay, and aboard. True when its turn is taken.
 bool SeaErrand(Unit u){
  if(!SeaRival(u.owner)||AtSea(u))return false;SeaMemory();
  // Ashore where it was to go, with no movement left to found that turn: now.
  {int cell;if(seaLanded.TryGetValue(u.id,out cell)){seaLanded.Remove(u.id);string why=u.y*Width+u.x==cell?FoundReason(u):"elsewhere";if(why==""){Found(u);SeaNote(u.owner,"founds the turn after");return true;}SeaNote(u.owner,"landed but cannot found: "+why);FarFailed(u.owner,tiles[cell]);}}
  if(!seaBound.Contains(u.id)){if(u.hasOrder||At(u.x,u.y).realm!=0||cities.Count(c=>c.owner==u.owner)<RivalTargetCities(u.owner)/* good land nearer home comes first; with none left PlanSettler sends it here */||!SeaTownWanted(u.owner)||!BindToSea(u))return false;}
  return SeaWalk(u);}
 bool BindToSea(Unit u){
  var capital=CapitalCity(u.owner);if(capital==null||Landmass(capital.x,capital.y)!=Landmass(u.x,u.y)||Until(seaQuiet,u.owner)||VisibleThreat(u)||units.Any(a=>a!=u&&a.owner==u.owner&&a.type==0&&SeaFarer(a))/* one at a time */||SeaPort(u.owner,u.x,u.y)==null||FarSite(u.owner)==null)return false;
  seaBound.Add(u.id);seaWait[u.id]=turn;SeaNote(u.owner,"settler bound for the sea");return true;}
 void UnbindFromSea(Unit u,bool quiet){seaBound.Remove(u.id);seaWait.Remove(u.id);if(u.hasOrder)CancelOrder(u);FerryWanted.Remove(u.owner);if(quiet)seaQuiet[u.owner]=turn+RivalSeaRules.GiveUp;}
 bool SeaWalk(Unit u){
  var port=SeaPort(u.owner,u.x,u.y);int since;if(!seaWait.TryGetValue(u.id,out since))seaWait[u.id]=since=turn;
  if(port==null||VisibleThreat(u)||FarSite(u.owner)==null||turn-since>RivalSeaRules.Patience){SeaNote(u.owner,"gives up: "+(port==null?"no port":VisibleThreat(u)?"enemies":FarSite(u.owner)==null?"no coast":"no ship came"));UnbindFromSea(u,!VisibleThreat(u));return false;}
  if(SettlerBoards(u)){seaBound.Remove(u.id);SeaNote(u.owner,"aboard, "+Distance(u.x,u.y,FarSite(u.owner).x,FarSite(u.owner).y)+" tiles to go");return true;}// aboard
  var quay=PortTile(port);if(u.x==quay.x&&u.y==quay.y){if(u.hasOrder)CancelOrder(u);return true;}
  if(u.hasOrder&&u.destinationX==quay.x&&u.destinationY==quay.y)ContinueOrder(u);else if(!Order(u,quay.x,quay.y)||!u.hasOrder&&Distance(u.x,u.y,quay.x,quay.y)>1){UnbindFromSea(u,true);return false;}
  if(u.moves>0&&SettlerBoards(u))seaBound.Remove(u.id);return true;}
 // Steps aboard a Galley alongside; without a known coast to go to nobody does.
 bool SettlerBoards(Unit u){return FarSite(u.owner)!=null&&SettlerAwaitsFerry(u);}
 // The Galley that serves the Settlers, one at a time; any other is free for war or for looking.
 Unit FerryOf(int o){Unit best=null;foreach(var g in units){if(g.owner!=o||g.type!=GalleyUnit||ferryOff!=null&&Until(ferryOff,g.id)&&!Cargo(g).Any(a=>a.type==0))continue;var cargo=Cargo(g);if(cargo.Any(a=>a.type==0))return g;if(cargo.Count==0&&(best==null||g.id<best.id))best=g;}return best;}
 int FerriesOff(int o){SeaMemory();int n=0;foreach(var g in units)if(g.owner==o&&g.type==GalleyUnit&&Until(ferryOff,g.id))n++;return n;}// shut in another sea
 bool FerryTaken(Unit g){return SeaRival(g.owner)&&FerryWanted.Contains(g.owner)&&FerryOf(g.owner)==g;}// not to be borrowed for an invasion
 bool SomebodyBoundForSea(int o){if(seaBound!=null)foreach(var u in units)if(u.owner==o&&u.type==0&&seaBound.Contains(u.id))return true;return false;}
 // For the whole-game probes: what was done, and how things stand.
 [NonSerialized] internal List<string> seaDiary;void SeaNote(int o,string what){if(seaDiary!=null)seaDiary.Add("turn "+turn+" people "+o+" "+what);}
 [NonSerialized] internal int[] foundedForChecks;// towns founded by each people, counted for the probes only
 internal bool SeaScoutWantedForChecks(int o){return SeaScoutWanted(o);}
 [NonSerialized] Dictionary<string,int> seaTally;
 [NonSerialized] HashSet<string> seaFirsts;
 void SeaFirst(int o,string what,bool now){if(!now)return;if(seaFirsts==null)seaFirsts=new HashSet<string>();if(seaFirsts.Add(o+what))SeaNote(o,"FIRST "+what);}
 internal void SeaTallyForChecks(){for(int o=1;o<civCount;o++)if(SeaRival(o)){SeaFirst(o,"sailing",HasTech(o,"sailing"));SeaFirst(o,"engineering",HasTech(o,"engineering"));SeaFirst(o,"coast town",PortReach(o));SeaFirst(o,"port building begun",cities.Any(c=>c.owner==o&&c.buildingProject==PortBuilding));SeaFirst(o,"port built",cities.Any(c=>c.owner==o&&HasBuilding(c,PortBuilding)));SeaFirst(o,"port linked",cities.Any(c=>c.owner==o&&c.portLinked));SeaFirst(o,"galley",units.Any(u=>u.owner==o&&u.type==GalleyUnit));SeaFirst(o,"far coast",FarSite(o)!=null);}if(seaTally==null)seaTally=new Dictionary<string,int>();for(int o=1;o<civCount;o++)if(SeaRival(o)&&CapitalCity(o)!=null){string why=SeaTownProblem(o);if(why=="")why=SettlersOut(o)>0?"(ready, a Settler is out)":cities.Any(c=>c.owner==o&&SeaSettlerWanted(c))?"(ready)":"(ready, no town can train)";why="p"+o+" "+why;int n;seaTally.TryGetValue(why,out n);seaTally[why]=n+1;}}
 internal string SeaTallyText(){return seaTally==null?"":string.Join("; ",seaTally.OrderBy(p=>p.Key.Substring(0,3)).ThenByDescending(p=>p.Value).Select(p=>p.Key+" "+p.Value));}
 internal string SeaStandingForChecks(){int all=tiles.Count(t=>t.realm==0);return string.Join(" | ",Enumerable.Range(1,Math.Max(0,civCount-1)).Where(o=>!IsNativeNation(o)&&CapitalCity(o)!=null).Select(o=>"p"+o+" towns "+cities.Count(c=>c.owner==o)+" overseas "+SeaTownsHeld(o)+" world seen "+Enumerable.Range(0,tiles.Length).Count(i=>tiles[i].realm==0&&nations[o].known[i])*100/all+"% galleys "+units.Count(u=>u.owner==o&&u.type==GalleyUnit)+" settlers "+units.Count(u=>u.owner==o&&u.type==0)+" at sea "+units.Count(u=>u.owner==o&&u.type==0&&AtSea(u))));}
 // One turn of a Galley. True when it had something to do.
 bool SeaFerry(Unit g){
  if(!SeaRival(g.owner))return false;SeaMemory();SeeTowns(g);var aboard=Cargo(g).FirstOrDefault(a=>a.type==0);
  if(aboard==null){
   if(FerryWanted.Contains(g.owner)&&!units.Any(a=>a.owner==g.owner&&a.type==0))FerryWanted.Remove(g.owner);
   if(Cargo(g).Count>0||!FerryWanted.Contains(g.owner)||FerryOf(g.owner)!=g)return false;
   // To the quay, where the Settler is or is going; one that waits on another shore is fetched there.
   var settler=units.Where(a=>a.owner==g.owner&&a.type==0&&!AtSea(a)&&(seaBound.Contains(a.id)||!a.hasOrder)).OrderBy(a=>seaBound.Contains(a.id)?0:1).ThenBy(a=>Distance(a.x,a.y,g.x,g.y)).ThenBy(a=>a.id).FirstOrDefault();if(settler==null)return false;
   var land=At(settler.x,settler.y);if(seaBound.Contains(settler.id)){var port=SeaPort(g.owner,settler.x,settler.y);if(port==null)return false;land=PortTile(port);}else if(!NextToSea(land.x,land.y))return false;
   // A Galley that cannot get there (another sea) leaves it to the next.
   if(!SailBeside(g,land)&&!g.hasOrder&&g.moves>0&&units.Contains(g)){ferryOff[g.id]=turn+RivalSeaRules.GiveUp;return false;}return true;}
  seaBound.Remove(aboard.id);var site=FarSite(g.owner);
  if(site==null){/* nowhere left: home again, and ashore */
   FerryWanted.Remove(g.owner);seaQuiet[g.owner]=turn+RivalSeaRules.GiveUp;SeaNote(g.owner,"nowhere left, sails home");
   foreach(var c in cities.Where(c=>c.owner==g.owner&&c.portLinked&&!ShoreFailed(g.owner,PortTile(c))).OrderBy(c=>Distance(c.x,c.y,g.x,g.y)).ThenBy(c=>c.id).ToList()){if(SailBeside(g,PortTile(c))){if(aboard.moves>0){GoAshore(aboard);if(units.Contains(aboard)&&AtSea(aboard))FarFailed(g.owner,PortTile(c));}return true;}if(g.hasOrder||g.moves<=0||!units.Contains(g))return true;}
   // No port left or none within reach: the nearest shore the ship can lie beside, to settle on if the land allows it.
   var ways=SeaWays(g.owner,new List<Tile>{At(g.x,g.y)});Tile shore=null;int near=int.MaxValue;foreach(var t in tiles){if(t.realm!=0||!nations[g.owner].known[t.y*Width+t.x]||IsWater(t.terrain)||IsImpassable(t.terrain)||ShoreFailed(g.owner,t)||VisibleTo(g.owner,t.x,t.y)&&!CanEnter(g.owner,t))continue;int way=WayBeside(ways,t);if(way<0)continue;way=way*2+(FarReason(g.owner,t)==""?0:25);if(way<near){near=way;shore=t;}}
   if(shore==null)return true;if(!SailBeside(g,shore)){if(units.Contains(g)&&!g.hasOrder&&g.moves>0)FarFailed(g.owner,shore);return true;}
   if(aboard.moves<=0)return true;if(!Move(aboard,shore.x,shore.y)){FarFailed(g.owner,shore);return true;}
   if(units.Contains(aboard)&&FoundReason(aboard)=="")Found(aboard);return true;}
  if(!SailBeside(g,site)){if(!g.hasOrder&&g.moves>0)FarFailed(g.owner,site);return true;}
  if(FarReason(g.owner,site)!=""){FarFailed(g.owner,site);return true;}
  if(aboard.moves<=0)return true;SeaNote(g.owner,"lands at "+site.x+","+site.y+" ("+LandName(site.terrain,site.x,site.y)+", blight "+site.blight+")");if(!Move(aboard,site.x,site.y)){FarFailed(g.owner,site);return true;}
  FerryWanted.Remove(g.owner);FarPlan plan;if(farPlans.TryGetValue(g.owner,out plan)){plan.cell=-1;plan.until=turn+1;}
  if(units.Contains(aboard)&&aboard.x==site.x&&aboard.y==site.y&&FoundReason(aboard)==""){Found(aboard);SeaNote(g.owner,"founds at once");}else if(units.Contains(aboard))seaLanded[aboard.id]=site.y*Width+site.x;return true;}
 // Sails to the water beside a piece of land; true when it lies there.
 bool SailBeside(Unit g,Tile land){
  if(AtSea(g)&&Distance(g.x,g.y,land.x,land.y)<=1)return true;
  if(g.hasOrder&&Distance(g.destinationX,g.destinationY,land.x,land.y)<=1)ContinueOrder(g);
  else{var water=AdjacentWater(land,g);if(water==null){if(g.hasOrder)CancelOrder(g);return false;}Order(g,water.x,water.y);}
  return units.Contains(g)&&AtSea(g)&&Distance(g.x,g.y,land.x,land.y)<=1;}
}
}
