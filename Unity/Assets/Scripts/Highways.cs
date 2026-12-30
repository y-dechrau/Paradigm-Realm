using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Highways (owner order, 30 Dec 2026: "do you think that certain roads should be highways? they are the main arteries of the empire and
// should cost, but smaller roads shouldnt"; then "Both: roads count over unclaimed land; free roads, paid highways, economy tested").
//  - A road is free to keep, everywhere, bridges too, and joins towns as before: also over land nobody owns (TradeRules.RoadJoins).
//  - A highway is a road the player has chosen to make one, with a Worker, from Engineering. It costs 1 gold a turn for every tile and 2
//    for a bridge, paid by whoever owns the land, or by its builder on land nobody owns. The game never makes a road into one by itself.
//  - A land unit that begins its turn on one has 2 more movement that turn; an enemy of those who pay for it has not. A highway of the old
//    world (OldRoadRules.cs) still gives 3, costs nothing and carries a highway on.
//  - A town joined to its capital by highway the whole way makes a quarter more Trade.
//  - The +1 Trade of a road on flat land comes from highways only (and from a town's own tile): with roads free it would have paid to pave
//    every field, and the owner's save went from -17 to +176 gold a turn.
//  - The player can turn a stretch back into a plain road at once (GiveUpHighway).
// Tile.highway: 0, or one more than the number of the people that built it. Saved as the short list World.highways. A road that is pillaged
// takes the highway with it (HighwayHere asks for the road too, and laying a road anew clears it).
public static class HighwayRules {
 public const string Tech="engineering";
/* development runs only: the automatic workers of the seat of the player build highways as rivals do */ public static readonly bool Bot=Environment.GetCommandLineArgs().Contains("-highwayBot");
 public const int Job=7,Work=2,Moves=2,TileGold=1,BridgeGold=2,TradePercent=25;
}
public partial class World {
 [SerializeField] List<int> highways=new List<int>();/* tile * 256 + highway * 2 + 1 where the player remembers one */
 void PackHighways(){highways=new List<int>();for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t!=null&&(t.highway>0||t.rememberedHighway))highways.Add(i*256+t.highway*2+(t.rememberedHighway?1:0));}}
 void UnpackHighways(){if(highways!=null)foreach(int s in highways){int cell=s>>8;if(cell<0||cell>=tiles.Length||tiles[cell]==null)continue;tiles[cell].highway=(s>>1)&127;tiles[cell].rememberedHighway=(s&1)!=0;}}
 bool HighwaysValid(){foreach(var t in tiles)if(t!=null&&(t.highway<0||t.highway>civCount))return false;return true;}
 public bool HighwayHere(Tile t){return t!=null&&t.highway>0&&t.road;}
 // Who pays for it: the land's owner, or its builder on land nobody owns.
 public int HighwayPayer(Tile t){return t.owner>=0?t.owner:t.highway-1;}
 int HighwayGoldAt(Tile t){return t.terrain==7&&HasBridges(HighwayPayer(t))?HighwayRules.BridgeGold:HighwayRules.TileGold;}
 // What carries a highway on: one of today or of the old world.
 public bool HighwayGround(Tile t){return HighwayHere(t)||OldRoadHere(t);}
 // The same for one people: a highway that people at war with it pay for joins none of its towns, as it speeds none of its units.
 bool HighwayCarries(int owner,Tile t){if(OldRoadHere(t))return true;if(!HighwayHere(t))return false;int payer=HighwayPayer(t);return payer==owner||!AtWar(owner,payer);}
 // A tile as this people knows it: the player's plans must not tell what has changed out of sight. Rivals keep no such memory.
 Tile Told(int owner,Tile t){return owner==0?KnownTile(t):t;}
 bool Explored(int owner,Tile t){return nations[owner].known[t.y*Width+t.x];}
 [NonSerialized] Dictionary<int,int[]> highwayCount;[NonSerialized] int highwayCountTurn=-1;
 int[] HighwayCount(int owner){
  if(highwayCount==null||highwayCountTurn!=turn){highwayCount=new Dictionary<int,int[]>();highwayCountTurn=turn;var centres=CityCentres();
   foreach(var t in tiles){if(t.highway==0||!HighwayHere(t)||centres.Contains(t.y*Width+t.x))continue;int o=HighwayPayer(t);int[] n;if(!highwayCount.TryGetValue(o,out n))highwayCount[o]=n=new int[2];n[0]++;n[1]+=HighwayGoldAt(t);}}
  int[] found;return highwayCount.TryGetValue(owner,out found)?found:new int[2];}
 public int HighwayTiles(int owner){return HighwayCount(owner)[0];}
 public int HighwayUpkeep(int owner){return HighwayCount(owner)[1];}
 // Movement a road gives a unit that begins its turn on it.
 public int HighwayMoves(Unit u){if(IsNaval(u.type))return 0;var t=At(u.x,u.y);if(OldRoadHere(t))return OldRoadBonus;if(!HighwayHere(t))return 0;int payer=HighwayPayer(t);return payer!=u.owner&&AtWar(u.owner,payer)?0:HighwayRules.Moves;}
 public string HighwayTold(){return "A unit that begins its turn on it has +"+HighwayRules.Moves+" movement, and a town with a highway all the way to its capital makes "+HighwayRules.TradePercent+"% more trade.";}
 // ---------- a town joined to its capital by highway ----------
 [NonSerialized] Dictionary<int,KeyValuePair<HashSet<int>,HashSet<int>>> highNets;
 // The tiles a highway joins to the capital, worked out again whenever the people's network is.
 HashSet<int> HighwayNetwork(int owner){
  var net=Network(owner);if(highNets==null)highNets=new Dictionary<int,KeyValuePair<HashSet<int>,HashSet<int>>>();KeyValuePair<HashSet<int>,HashSet<int>> had;
  if(highNets.TryGetValue(owner,out had)&&ReferenceEquals(had.Key,net))return had.Value;
  var capital=CapitalCity(owner);var set=new HashSet<int>();if(capital!=null){var plan=PlanJoins(owner);plan.ports=new List<City>();plan.sailing=false;plan.highways=true;set=Joined(plan,capital);}
  highNets[owner]=new KeyValuePair<HashSet<int>,HashSet<int>>(net,set);return set;}
 public bool OnHighway(City c){if(c==null||!modernRules)return false;var capital=CapitalCity(c.owner);return capital!=null&&capital!=c&&HighwayNetwork(c.owner).Contains(c.y*Width+c.x);}
 // More Trade for a town with a highway all the way: a quarter, rounded down, but at least 1.
 public int HighwayTrade(City c,int trade){return trade>0&&OnHighway(c)?Math.Max(1,trade*HighwayRules.TradePercent/100):0;}
 // ---------- building one ----------
 public string HighwayTechMissing(int owner){return !HasTech(owner,"wheel")?"Requires "+TechnologyCatalog.Called("wheel")+".":!HasTech(owner,HighwayRules.Tech)?"Requires "+TechnologyCatalog.Called(HighwayRules.Tech)+".":"";}
 string HighwayReason(Unit u,Tile t){
  if(OldRoadHere(t))return OldRoadTaken(u.owner);if(Barren(t.terrain))return "Requires passable land free of polar ice.";string tech=HighwayTechMissing(u.owner);if(tech!="")return tech;
  if(!CanEnter(u.owner,t))return "Requires access to this territory.";if(t.owner>=0&&t.owner!=u.owner)return "A highway is built on your own land, or on land nobody owns.";return HighwayHere(t)?"A highway already runs here.":"";}
 // Whether a highway plotted here has nothing to build on this tile: one runs here, or a town stands here.
 bool HighwayLaid(Tile t){return HighwayGround(t)||CityCentres().Contains(t.y*Width+t.x);}
 public int NewHighwayTiles(IEnumerable<Tile> course,int owner=0){int n=0;foreach(var t in course)if(NewHighwayTile(t,owner))n++;return n;}
 // Land not explored counts as plain ground, as for a road (NewRoadTile).
 public bool NewHighwayTile(Tile t,int owner=0){if(!Explored(owner,t))return true;var s=Told(owner,t);return !IsWater(s.terrain)&&!HighwayLaid(s);}
 public int NewHighwayGold(IEnumerable<Tile> course,int owner=0){int n=0;foreach(var t in course)if(NewHighwayTile(t,owner))n+=Explored(owner,t)&&Told(owner,t).terrain==7&&HasBridges(owner)?HighwayRules.BridgeGold:HighwayRules.TileGold;return n;}
 // What a plotted highway builds begins with the tile its Worker stands on, which the course leaves out.
 public List<Tile> WithStart(Unit u,List<Tile> course){var all=course.Distinct().ToList();/* a bent course may cross itself */var here=At(u.x,u.y);if(all.Count>0&&here.oldSite==0&&!all.Contains(here))all.Insert(0,here);return all;}
 // The first tile of the course where another people is known to hold the land.
 public Tile HighwayForeign(int owner,IEnumerable<Tile> course){return course.FirstOrDefault(t=>{if(!Explored(owner,t))return false;var s=Told(owner,t);return s.owner>=0&&s.owner!=owner&&!HighwayLaid(s);});}
 // Worker's work for it: an upgrade takes 2 turns, and the road first where there is none.
 public int NewHighwayWork(Unit u,IEnumerable<Tile> course){int n=0;foreach(var t in course)if(NewHighwayTile(t,u.owner)){var s=Explored(u.owner,t)?Told(u.owner,t):null;n+=HighwayRules.Work+(s==null?RoadWork(u.owner,-1,0):s.road?0:RoadWork(u.owner,s.owner,s.terrain));}return n;}
 // The towns a plotted highway would join to the capital, and the Trade all the people's towns together would gain: worked out as if it lay
 // there, and undone. Before and after are both reckoned without enemy units out of sight, whose blockade the answer would betray.
 [NonSerialized] bool seenBlocksOnly;
 public int HighwayGain(List<Tile> course,int owner,List<City> towns){
  var kept=networks;var laid=new List<KeyValuePair<Tile,KeyValuePair<bool,int>>>();var own=cities.Where(c=>c.owner==owner).ToList();int gain=0;
  try{seenBlocksOnly=true;networks=null;highNets=null;gain=-own.Sum(c=>Trade(c));var before=new HashSet<int>(own.Where(OnHighway).Select(c=>c.id));
  foreach(var t in course.Distinct()){if(!Explored(owner,t)||!NewHighwayTile(t,owner)||HighwayForeign(owner,new[]{t})!=null)continue;laid.Add(new KeyValuePair<Tile,KeyValuePair<bool,int>>(t,new KeyValuePair<bool,int>(t.road,t.highway)));t.road=true;t.highway=owner+1;}
  networks=null;highNets=null;foreach(var c in own){if(!before.Contains(c.id)&&OnHighway(c))towns.Add(c);gain+=Trade(c);}}
  finally{seenBlocksOnly=false;foreach(var e in laid){e.Key.road=e.Value.Key;e.Key.highway=e.Value.Value;}networks=kept;highNets=null;linkTurn=-1;highwayCountTurn=-1;}
  return gain;}
 public string PlanHighway(Unit u,List<Tile> course){
  if(u==null||u.type!=1)return "Only workers build highways.";string tech=HighwayTechMissing(u.owner);if(tech!="")return tech;if(course==null||course.Count==0)return "No land route to that destination.";
  var all=WithStart(u,course);var foreign=HighwayForeign(u.owner,all);if(foreign!=null)return "That way crosses the land of "+NationName(Told(u.owner,foreign).owner)+": a highway is built on your own land, or on land nobody owns.";
  int fresh=NewHighwayTiles(all,u.owner),gold=NewHighwayGold(all,u.owner);PlanRoad(u,course,true);return "Highway ordered: "+fresh+(fresh==1?" tile, ":" tiles, ")+gold+" gold a turn once it is built.";}
 // ---------- giving one up ----------
 // The stretch of highway this tile belongs to, from town to town, that the people pays for.
 public List<Tile> HighwayStretch(int owner,Tile t){
  var list=new List<Tile>();if(t==null||!HighwayHere(t)||HighwayPayer(t)!=owner)return list;var centres=CityCentres();var seen=new HashSet<int>{t.y*Width+t.x};var q=new Queue<Tile>();q.Enqueue(t);
  while(q.Count>0){var at=q.Dequeue();if(centres.Contains(at.y*Width+at.x))continue;list.Add(at);foreach(var n in Neighbours(at))if(HighwayHere(n)&&HighwayPayer(n)==owner&&seen.Add(n.y*Width+n.x))q.Enqueue(n);}
  return list;}
 public int HighwayGold(IEnumerable<Tile> stretch){return stretch.Sum(t=>HighwayGoldAt(t));}
 public int GiveUpHighway(int owner,List<Tile> stretch){int n=0;foreach(var t in stretch)if(HighwayHere(t)&&HighwayPayer(t)==owner){t.highway=0;if(owner==0)t.rememberedHighway=false;n++;}if(n>0){networks=null;ResetRoadCount();}return n;}
}
}
