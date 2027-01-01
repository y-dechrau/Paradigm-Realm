using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Balanced resource placement (owner brief, 5 Dec 2026): scouting, settling, trade and rivalry should matter from the early game.
// The brief's worry is local oversupply: a capital that can claim three iron deposits, or two cities that make everything, leave
// nothing to compete for. So in a new world each resource group has its own rules, and above all one city site can reach at most
// one deposit of any strategic resource or luxury. Placement only: rules for working, developing and trading resources are
// unchanged, so saves are unaffected. "-oldResources" (or World.LegacyResources) keeps the placement used before.
//
// All the numbers are initial playtest targets, gathered here so they are easy to tune.
public static class ResourceTuning {
 // Share of eligible land and workable coast (water beside land) that holds a deposit, hidden deposits included. The map may
 // finish below it when the spacing rules leave no legal tile.
 public const double DensityShare=.20;
 // A new city works tiles within 2 (World.WorkRadius below size 10), a grown one within 3.
 public const int Catchment=2,GrownCatchment=3;
 // Two copies of one strategic or luxury type stand at least 5 apart, so no site can reach both with a new city's reach;
 // 7 apart (no site can reach both even when grown) is preferred where the land allows.
 public const int GuardedSpacing=2*Catchment+1,PreferredSpacing=2*GrownCatchment+1;
 // Ordinary foods and building materials only avoid touching a copy of themselves.
 public const int PlainSpacing=2;
 // The likely second cities: the best sites 4 to 6 tiles from the capital (cities stand at least 4 apart).
 public const int SecondSiteMin=4,SecondSiteMax=6,SecondSites=3;
 // Early strategic resources: copper, iron and horses. Copies of each = civilisations + 1, between 3 and 5 for small games.
 public static readonly int[] EarlyStrategic={79,2,4};
 public const int EarlyCopiesMin=3,EarlyCopiesMax=5;
 // Every civilisation gets one early strategic type in its capital's land and another beside its likely second city, and lacks
 // the third, which it must win at a frontier, trade for or do without. Patterns (near, outer, lacking), rotated by civilisation.
 public static readonly int[][] HomePatterns={new[]{79,2,4},new[]{4,79,2},new[]{4,2,79}};
 // Frontier prizes: a deposit both neighbours can reach overland within FrontierMaxTurns Settler turns, the nearer one about
 // FrontierNearShare of the combined travel (0.5 would be exactly halfway), never in either side's home land.
 public const int FrontierMaxTurns=14,FrontierMaxGap=4,FrontierMinFromCapital=5;
 public const double FrontierNearShare=.42;
 // Copies with no home or frontier role sit at least this far from every capital: a quiet frontier or an overlooked island.
 public const int DistantFromCapital=8;
 // Luxuries: 4 types plus one for every two civilisations beyond the first (5 for three), 3 to 5 copies of each, all Dawn or
 // Classical goods. Each type has a home region; one copy may lie far from it.
 public const int LuxuryTypesMin=4,LuxuryTypesMax=8,LuxuryCopiesMin=3,LuxuryCopiesMax=5,LuxuryRegion=12,LuxuryMaxEra=1;
 // Later strategic resources (revealed by Medieval or later technology): copies of each = civilisations - 1, between 2 and 4.
 public const int LateCopiesMin=2,LateCopiesMax=4;
 // Other Dawn-age strategic goods (tin, lead, zinc, camels): 2 copies, one more for every three civilisations beyond three.
 public const int OtherEarlyCopies=2;
 // Basic building materials: stone and the other quarry goods, and timber, hardwood and bamboo.
 public static readonly int[] Basic={69,72,73,75,76,77,78,53,54,55};
 // Weights for the original resources 1-19 (their own placement before), used when filling with food and materials.
 public static readonly Dictionary<int,int> LegacyWeight=new Dictionary<int,int>{{1,6},{16,4},{17,5},{18,4},{6,6},{9,3},{10,3},{11,2},{12,2},{13,2}};
 // Parallel worlds: a small set of materials of their own (Fae Wilds .. Stonehold Deeps), placed on this share of their land.
 public const double RealmShare=.05;
 public static readonly int[][] RealmThemes={new int[0],new[]{110,119,112,122},new[]{123,120,115},new[]{121,117,113},new[]{122,114,116},new[]{124,112,125},new[]{119,114,127},new[]{117,111,125,127}};
 public static int EarlyCopies(int civs){return Math.Max(EarlyCopiesMin,Math.Min(Math.Max(EarlyCopiesMax,civs+1),civs+1));}
 public static int LuxuryTypes(int civs){return Math.Max(LuxuryTypesMin,Math.Min(LuxuryTypesMax,4+(civs-1)/2));}
 public static int LuxuryCopies(int civs){return Math.Max(LuxuryCopiesMin,Math.Min(LuxuryCopiesMax,civs+1));}
 public static int LateCopies(int civs){return Math.Max(LateCopiesMin,Math.Min(LateCopiesMax,civs-1));}
 public static int OtherCopies(int civs){return OtherEarlyCopies+Math.Max(0,(civs-3)/3);}
}
public partial class World {
 public enum ResourceGroup{None,Food,Basic,EarlyStrategic,OtherStrategic,Luxury,LateStrategic,Realm}
 public static bool LegacyResources=Environment.GetCommandLineArgs().Contains("-oldResources");
 // The fixed demonstration scenarios (woodland, valley talks, the river valley, the granary) were built on maps made with the
 // old placement, so they keep it and still show what they were made to show.
 public static World WithOldResources(Func<World> make){bool was=LegacyResources;LegacyResources=true;try{return make();}finally{LegacyResources=was;}}
 // What the generator had to do differently on this map (not saved): read by the resource audit and the checks.
 [NonSerialized] public List<string> resourceNotes=new List<string>();
 // Era of the technology that reveals a resource (0 = Dawn, also for none).
 public static int ResourceEra(int r){if(r<=0||r>=ResourceTech.Length||ResourceTech[r]=="")return 0;int i=TechnologyCatalog.Index(ResourceTech[r]);return i<0?0:TechnologyCatalog.Eras[i];}
 public static ResourceGroup GroupOf(int r){
  var d=ResourceRegistry.Of(r);if(d==null)return ResourceGroup.None;if(d.place==ResourceRegistry.Place.Realm)return ResourceGroup.Realm;
  if(d.kind==ResourceFoodKind)return ResourceGroup.Food;if(d.kind==ResourceLuxuryKind)return ResourceGroup.Luxury;
  if(Array.IndexOf(ResourceTuning.EarlyStrategic,r)>=0)return ResourceGroup.EarlyStrategic;if(Array.IndexOf(ResourceTuning.Basic,r)>=0)return ResourceGroup.Basic;
  return ResourceEra(r)==0?ResourceGroup.OtherStrategic:ResourceGroup.LateStrategic;}
 // Strategic resources and luxuries are spaced so one city cannot reach two copies; foods and materials only avoid touching.
 public static bool Guarded(int r){var g=GroupOf(r);return g==ResourceGroup.EarlyStrategic||g==ResourceGroup.OtherStrategic||g==ResourceGroup.Luxury||g==ResourceGroup.LateStrategic;}
 static readonly Dictionary<int,int[]> LegacyLand=new Dictionary<int,int[]>{{1,new[]{7,0,20}},{2,new[]{2,17,10}},{3,new[]{2,17,3}},{4,new[]{20,0,16}},{5,new[]{11,19,16}},{16,new[]{2,20,0}},{17,new[]{0,16,7}},{18,new[]{1,0}},{19,new[]{3,20}}};
 bool Placeable(int r){
  if(r<=0||r>=ResourceRegistry.Count||!ResourceRegistry.HasArt[r])return false;
  if(r<20)return true;var d=ResourceRegistry.Of(r);return d.weight>0&&d.place!=ResourceRegistry.Place.Realm;}
 // Workable coast: water beside land, where a coastal city can work a sea resource.
 bool WorkableCoast(Tile t){return t.realm==0&&IsWater(t.terrain)&&BesideLand(t);}
 bool EligibleLand(Tile t){return t.realm==0&&t.blight==0&&t.gateLink<=0&&!IsWater(t.terrain)&&!Barren(t.terrain)&&!IsImpassable(t.terrain);}
 // Whether resource r belongs on tile t: its terrain, latitude band and the water it needs, as on Earth.
 public bool ResourceFits(int r,Tile t){
  if(t==null||t.realm!=0||t.gateLink>0)return false;bool water=IsWater(t.terrain);double lat=Latitude(t);
  if(r<20){
   if(IsSeaResource(r)){if(!water||!WorkableCoast(t))return false;int zone=lat<.35?0:lat<.68?1:2;
    switch(r){case 6:return true;case 7:return t.terrain==4&&zone>=1;case 8:case 14:return zone==0&&(t.terrain==4||t.terrain==12);case 9:return zone==1&&t.terrain==4;case 10:return zone>=1&&t.terrain==4;
     case 11:return zone<=1&&t.terrain==4;case 12:return zone==2&&t.terrain==4;case 13:return zone<=1&&t.terrain==4;case 15:return t.terrain==4;}return false;}
   int[] land;return !water&&EligibleLand(t)&&LegacyLand.TryGetValue(r,out land)&&Array.IndexOf(land,t.terrain)>=0;}
  var d=ResourceRegistry.Of(r);if(d==null||d.place==ResourceRegistry.Place.Realm||Array.IndexOf(d.terrains,t.terrain)<0&&d.place!=ResourceRegistry.Place.Sea)return false;
  if(d.place==ResourceRegistry.Place.Sea){if(!WorkableCoast(t)||Array.IndexOf(d.terrains,t.terrain)<0)return false;}else if(!EligibleLand(t))return false;
  if(lat<d.latMin||lat>d.latMax)return false;
  if((d.place==ResourceRegistry.Place.Coast||d.need==ResourceRegistry.Need.Coast)&&!BesideSea(t))return false;
  if(d.need==ResourceRegistry.Need.FreshWater&&!BesideFreshWater(t))return false;
  return true;}
 static int FillWeight(int r){int w;if(r<20)return ResourceTuning.LegacyWeight.TryGetValue(r,out w)?w:0;var d=ResourceRegistry.Of(r);return d==null?0:d.weight;}
 // ---- What a deposit is worth to a settler (same rule for the player's adviser and rivals) ----
 // A first source of a strategic resource the civilisation can use now or soon is worth far more than a third copy of one it
 // already holds; a luxury it lacks more than one it has. Judged only from what that civilisation can see and has revealed
 // (AssessSettlement reads visible or remembered tiles and ResourceSeen), so hidden deposits stay uncertain for everyone.
 public const int FirstSourceBonus=30,FirstLuxuryBonus=8;
 static bool Strategic(ResourceGroup g){return g==ResourceGroup.EarlyStrategic||g==ResourceGroup.OtherStrategic||g==ResourceGroup.LateStrategic;}
 [NonSerialized] Dictionary<int,int>[] heldCache;[NonSerialized] int heldTurn=-1,heldCities=-1;
 public int ResourceHeld(int owner,int r){
  if(heldCache==null||heldCache.Length!=civCount||heldTurn!=turn||heldCities!=cities.Count){heldCache=new Dictionary<int,int>[civCount];heldTurn=turn;heldCities=cities.Count;}
  if(owner<0||owner>=civCount)return 0;if(heldCache[owner]==null){var d=new Dictionary<int,int>();foreach(var t in tiles)if(t.owner==owner&&t.resource>0){int n;d.TryGetValue(t.resource,out n);d[t.resource]=n+1;}heldCache[owner]=d;}
  int k;heldCache[owner].TryGetValue(r,out k);return k+(ImportedResource(owner,r)?1:0);}
 // A unit that needs r is buildable now or one technology away.
 bool NeededSoon(int owner,int r){for(int u=0;u<UnitResource.Length;u++){if(UnitResource[u]!=r)continue;int tech=UnitTech[u];if(tech<0||nations[owner].tech[tech])return true;if(Requirements[tech].All(q=>nations[owner].tech[q]))return true;}return false;}
 public int ResourceNeedValue(int owner,int r){
  int v=ResourceSiteValue(r);if(!modernRules||owner<0||owner>=civCount)return v;var g=GroupOf(r);
  // Seen but not yet usable (copper, iron and stone show before their technology): half its worth, and a first-source bonus
  // only if a unit that needs it is one technology away.
  if(!ResourceKnown(owner,r))return v/2+(Strategic(g)&&ResourceHeld(owner,r)==0&&NeededSoon(owner,r)?FirstSourceBonus/2:0);
  if(Strategic(g)){int held=ResourceHeld(owner,r);
   if(held==0)return v+(NeededSoon(owner,r)||g==ResourceGroup.EarlyStrategic?FirstSourceBonus:FirstSourceBonus/3);return held==1?v:v/3;}
  if(g==ResourceGroup.Luxury){int held=ResourceHeld(owner,r);return held==0?v+FirstLuxuryBonus:held==1?v:v/3;}
  return v;}
 // ---- Helpers shared with the audit ----
 public IEnumerable<Tile> Disk(int x,int y,int r){var seen=new HashSet<Tile>();foreach(var t in TilesAround(x,y,r))if(Distance(x,y,t.x,t.y)<=r&&seen.Add(t))yield return t;}
 IEnumerable<Tile> Neighbours(Tile t){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){if(dx==0&&dy==0)continue;var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t)yield return n;}}
 // Settler move points to reach each home-world tile over land (2 open, 3 rough, 4 ice; mountains and water block); -1 if not.
 public int[] LandTravel(int x,int y){
  var cost=new int[tiles.Length];for(int i=0;i<cost.Length;i++)cost[i]=-1;var start=At(x,y);if(start==null)return cost;
  var open=new SortedSet<long>();int s=start.y*Width+start.x;cost[s]=0;open.Add(s);
  while(open.Count>0){long k=open.Min;open.Remove(k);int i=(int)(k%10000000),c=(int)(k/10000000);if(c>cost[i])continue;var t=tiles[i];
   foreach(var n in Neighbours(t)){if(n.realm!=0||IsWater(n.terrain)||IsImpassable(n.terrain))continue;int step=n.terrain==14||n.terrain==15?4:RoughTerrain(n.terrain)?3:2;int j=n.y*Width+n.x,nc=c+step;if(cost[j]>=0&&cost[j]<=nc)continue;cost[j]=nc;open.Add((long)nc*10000000+j);}}
  return cost;}
 public static int TravelTurns(int cost){return cost<0?-1:(cost+3)/4;}
 // How good a city site is from its terrain alone (the generator scores sites before any resource is placed).
 public int SiteValue(Tile c,bool withResources){
  if(c==null||!EligibleLand(c))return int.MinValue;int v=FreshWater(c.x,c.y)?8:0;
  foreach(var t in Disk(c.x,c.y,ResourceTuning.Catchment)){if(t==c)continue;var y=TileYield(t);v+=y[0]*3+y[1]*2+y[2];if(withResources&&t.resource>0)v+=ResourceSiteValue(t.resource);}return v;}
 public List<Tile> SecondSites(int x,int y,bool withResources){
  return Disk(x,y,ResourceTuning.SecondSiteMax).Where(t=>Distance(x,y,t.x,t.y)>=ResourceTuning.SecondSiteMin&&EligibleLand(t)).OrderByDescending(t=>SiteValue(t,withResources)).ThenBy(t=>t.y*Width+t.x).Take(ResourceTuning.SecondSites).ToList();}
 // The land a civilisation will very likely hold early: its capital's land and that of its likely second cities.
 public HashSet<int> HomeZone(int x,int y,List<Tile> seconds){var z=new HashSet<int>();foreach(var t in Disk(x,y,ResourceTuning.Catchment))z.Add(t.y*Width+t.x);foreach(var s in seconds)foreach(var t in Disk(s.x,s.y,ResourceTuning.Catchment))z.Add(t.y*Width+t.x);return z;}
 // The capitals (or first Settlers) of the civilisations, not native peoples, in owner order.
 public List<Tile> StartTiles(){var list=new List<Tile>();for(int o=0;o<civCount;o++){if(IsNativeNation(o))continue;var c=cities.Where(a=>a.owner==o).OrderBy(a=>a.id).FirstOrDefault();Tile t=c!=null?At(c.x,c.y):null;if(t==null){var u=units.FirstOrDefault(a=>a.owner==o&&a.type==0);if(u!=null)t=At(u.x,u.y);}if(t!=null)list.Add(t);}return list;}
 // ---- The generator ----
 sealed class Placer{
  public World w;public Random r;public int civs;public List<Tile> caps=new List<Tile>();public List<HashSet<int>> zones=new List<HashSet<int>>();public List<List<Tile>> seconds=new List<List<Tile>>();
  public Dictionary<int,List<Tile>> copies=new Dictionary<int,List<Tile>>();public HashSet<int> starts=new HashSet<int>();public int placed;
  public List<Tile> Of(int res){List<Tile> l;if(!copies.TryGetValue(res,out l)){l=new List<Tile>();copies[res]=l;}return l;}
  public int Index(Tile t){return t.y*w.Width+t.x;}
  // Free and within the spacing rules for res; home zones may hold at most one copy of a guarded type.
  public bool Legal(int res,Tile t){
   if(t.resource!=0||t.gateLink>0||starts.Contains(Index(t))||!w.ResourceFits(res,t))return false;bool guarded=Guarded(res);int gap=guarded?ResourceTuning.GuardedSpacing:ResourceTuning.PlainSpacing;
   foreach(var c in Of(res))if(w.Distance(c.x,c.y,t.x,t.y)<gap)return false;
   if(guarded)foreach(var z in zones)if(z.Contains(Index(t))&&Of(res).Any(c=>z.Contains(Index(c))))return false;
   return true;}
  public int Spread(int res,Tile t){int least=99;foreach(var c in Of(res))least=Math.Min(least,w.Distance(c.x,c.y,t.x,t.y));return least>=ResourceTuning.PreferredSpacing?6:0;}
  public void Put(int res,Tile t){t.resource=res;Of(res).Add(t);placed++;}
  public int Jitter(){return r.Next(3);}
  public bool InAnyZone(Tile t){int i=Index(t);return zones.Any(z=>z.Contains(i));}
  public int NearestCapital(Tile t){int d=999;foreach(var c in caps)d=Math.Min(d,w.Distance(c.x,c.y,t.x,t.y));return d;}
 }
 public void PlaceBalancedResources(int[] sx,int[] sy,int civs){
  resourceNotes=new List<string>();var p=new Placer{w=this,r=new Random(unchecked(seed*7919+0xBA1A)),civs=civs};
  foreach(var t in tiles)if(t.realm==0)t.resource=0;
  for(int i=0;i<civs;i++){var c=At(sx[i],sy[i]);if(c==null)continue;p.caps.Add(c);p.starts.Add(p.Index(c));}
  foreach(var c in p.caps){var s=SecondSites(c.x,c.y,false);p.seconds.Add(s);p.zones.Add(HomeZone(c.x,c.y,s));}
  var land=tiles.Where(EligibleLand).ToList();var coast=tiles.Where(WorkableCoast).ToList();
  int budget=(int)Math.Round(ResourceTuning.DensityShare*(land.Count+coast.Count));
  PlaceStartBasics(p);var lacking=PlaceHomeStrategic(p);PlaceFrontiers(p,lacking);PlaceRemainingEarly(p);
  PlaceLuxuries(p);PlaceOtherStrategic(p);PlaceLateStrategic(p);FillPlain(p,budget,land,coast);
  if(p.placed<budget)resourceNotes.Add("density: "+p.placed+" of "+budget+" deposits ("+(100.0*p.placed/Math.Max(1,land.Count+coast.Count)).ToString("0.0")+"%); spacing left no more legal tiles");
 }
 static bool EarlyUsable(int r){return ResourceEra(r)==0;}
 // Each capital: one usable food in its own land, chosen by its setting (river valley, coast or open grazing), and one more
 // opportunity: stone where the capital has no hills to quarry, otherwise a second food.
 void PlaceStartBasics(Placer p){
  var foods=Enumerable.Range(1,ResourceRegistry.Count-1).Where(r=>p.w.Placeable(r)&&GroupOf(r)==ResourceGroup.Food&&EarlyUsable(r)).ToList();
  for(int i=0;i<p.caps.Count;i++){var c=p.caps[i];var near=Disk(c.x,c.y,ResourceTuning.Catchment).Where(t=>t!=c).OrderBy(t=>t.y*Width+t.x).ToList();
   int first=PlaceBest(p,near,foods,t=>Distance(c.x,c.y,t.x,t.y)==1?2:0,"capital "+i+" food");
   bool hills=near.Any(t=>t.terrain==2&&!Wooded(t));
   if(!hills){if(PlaceBest(p,near,new List<int>{MaterialRules.StoneResource,77,78,73},t=>0,"")<0)PlaceBest(p,near,foods.Where(f=>f!=first).ToList(),t=>0,"capital "+i+" second food");}
   else PlaceBest(p,near,foods.Where(f=>f!=first).ToList(),t=>0,"capital "+i+" second food");}
 }
 // Best legal (tile, type) pair: the type that suits the tile best (its weight), the tile by bonus, then deterministic order.
 int PlaceBest(Placer p,List<Tile> tiles,List<int> types,Func<Tile,int> bonus,string note){
  int bestR=-1;Tile bestT=null;int bestS=int.MinValue;
  foreach(var t in tiles)foreach(int res in types){if(!p.Legal(res,t))continue;int s=bonus(t)*10+Math.Max(1,FillWeight(res))+(IsWater(t.terrain)?0:1);if(s>bestS){bestS=s;bestR=res;bestT=t;}}
  if(bestT==null){if(note!="")resourceNotes.Add(note+": no suitable tile in reach");return -1;}p.Put(bestR,bestT);return bestR;}
 // Home strategic resources: the pattern's near type in the capital's land, the outer type beside a likely second city; the third
 // type is left out of the home land. If the land suits neither, another early type takes the slot, so every civilisation has
 // an early path. Returns what each civilisation lacks at home.
 List<List<int>> PlaceHomeStrategic(Placer p){
  var lacking=new List<List<int>>();int off=p.r.Next(3);
  for(int i=0;i<p.caps.Count;i++){var c=p.caps[i];var pat=ResourceTuning.HomePatterns[(i+off)%3];var have=new List<int>();
   var near=Disk(c.x,c.y,ResourceTuning.Catchment).Where(t=>t!=c).OrderBy(t=>t.y*Width+t.x).ToList();
   var outer=new List<Tile>();foreach(var s in p.seconds[i])foreach(var t in Disk(s.x,s.y,ResourceTuning.Catchment))if(Distance(c.x,c.y,t.x,t.y)>ResourceTuning.Catchment&&!outer.Contains(t))outer.Add(t);
   outer=outer.OrderBy(t=>t.y*Width+t.x).ToList();
   int a=FillSlot(p,new[]{pat[0],pat[1],pat[2]},near,t=>Distance(c.x,c.y,t.x,t.y)==2?1:0,"capital "+i+"'s own land");if(a>0)have.Add(a);else resourceNotes.Add("capital "+i+": no early strategic resource fits its own land");
   int b=FillSlot(p,new[]{pat[1],pat[0],pat[2]}.Where(r=>!have.Contains(r)).ToArray(),outer,t=>Distance(c.x,c.y,t.x,t.y)>=5?1:0,"beside capital "+i+"'s likely second city");if(b>0)have.Add(b);else resourceNotes.Add("capital "+i+": no early strategic resource fits beside a second city");
   if(a!=pat[0]&&a>0||b!=pat[1]&&b>0)resourceNotes.Add("capital "+i+": its land did not suit the planned types, so it has "+string.Join(" and ",have.Select(r=>ResourceNames[r]).ToArray()));
   lacking.Add(ResourceTuning.EarlyStrategic.Where(r=>!have.Contains(r)).OrderBy(r=>r==pat[2]?0:1).ToList());}
  return lacking;}
 // The first type in order that the tiles suit as they are; failing that, the first that fits once a tile is changed.
 int FillSlot(Placer p,int[] order,List<Tile> tiles,Func<Tile,int> bonus,string where){
  foreach(int res in order)if(PlaceOrConvert(p,res,tiles,bonus,false,where))return res;
  foreach(int res in order)if(PlaceOrConvert(p,res,tiles,bonus,true,where))return res;return -1;}
 // Place res on the best legal tile; if allowed and the ground suits nowhere, turn one free tile into hills (copper, iron) or
 // grassland (horses), one beside hills or mountains first, and note it.
 bool PlaceOrConvert(Placer p,int res,List<Tile> tiles,Func<Tile,int> bonus,bool convert,string where){
  Tile best=null;int bs=int.MinValue;foreach(var t in tiles){if(!p.Legal(res,t))continue;int s=bonus(t)*10+p.Jitter();if(s>bs){bs=s;best=t;}}
  if(best!=null){p.Put(res,best);return true;}if(!convert)return false;
  int ground=res==4?0:2;foreach(bool rough in new[]{true,false})foreach(var t in tiles){if(t.resource!=0||!EligibleLand(t)||p.starts.Contains(p.Index(t))||t.terrain==7)continue;if(rough&&!Neighbours(t).Any(n=>n.terrain==2||n.terrain==5||n.terrain==17))continue;
   int was=t.terrain;t.terrain=ground;if(p.Legal(res,t)){p.Put(res,t);resourceNotes.Add(ResourceNames[res]+" "+where+": no suitable ground, so "+TerrainNames[was]+" at ("+t.x+","+t.y+") became "+TerrainNames[ground]);return true;}t.terrain=was;}
  return false;}
 // One prize between each pair of neighbouring civilisations, of a type at least one of them lacks.
 void PlaceFrontiers(Placer p,List<List<int>> lacking){
  int n=p.caps.Count;if(n<2)return;var travel=p.caps.Select(c=>LandTravel(c.x,c.y)).ToList();
  foreach(var pair in NeighbourPairs(p.caps,travel)){int a=pair[0],b=pair[1];
   // The type both lack, else the scarcer of what each lacks, then any early type: the first with a legal frontier tile wins.
   var order=lacking[a].Intersect(lacking[b]).Concat(lacking[a].Concat(lacking[b]).OrderBy(r=>p.Of(r).Count)).Concat(ResourceTuning.EarlyStrategic).Distinct().ToList();
   foreach(int type in order){if(PlaceFrontier(p,travel,lacking,a,b,type))break;if(type==order[order.Count-1])resourceNotes.Add("frontier "+a+"-"+b+": no legal tile for any early strategic resource");}}
 }
 bool PlaceFrontier(Placer p,List<int[]> travel,List<List<int>> lacking,int a,int b,int type){
  {int needy=lacking[a].Contains(type)||!lacking[b].Contains(type)?a:b,other=needy==a?b:a;
   Tile best=null;double bs=double.MinValue;bool overland=travel[a][p.Index(p.caps[b])]>=0;
   foreach(var t in tiles){if(!EligibleLand(t)||p.InAnyZone(t)||!p.Legal(type,t))continue;int i=p.Index(t);
    double ca,cb;if(overland){if(travel[a][i]<0||travel[b][i]<0)continue;ca=travel[needy][i];cb=travel[other][i];}else{ca=Distance(p.caps[needy].x,p.caps[needy].y,t.x,t.y);cb=Distance(p.caps[other].x,p.caps[other].y,t.x,t.y);if(!BesideSea(t))continue;}
    if(Distance(p.caps[a].x,p.caps[a].y,t.x,t.y)<ResourceTuning.FrontierMinFromCapital||Distance(p.caps[b].x,p.caps[b].y,t.x,t.y)<ResourceTuning.FrontierMinFromCapital)continue;
    double share=ca/Math.Max(1,ca+cb);double s=-Math.Abs(share-ResourceTuning.FrontierNearShare)*100-Math.Max(ca,cb)*(overland?.5:2)+p.Spread(type,t)+SiteValue(t,false)/20.0+p.Jitter()*.1;if(s>bs){bs=s;best=t;}}
   if(best==null)return false;
   p.Put(type,best);if(!overland)resourceNotes.Add("frontier "+a+"-"+b+": no land route between the capitals, so the "+ResourceNames[type]+" prize is on a coast, reached by sea");
   else{int ta=TravelTurns(travel[a][p.Index(best)]),tb=TravelTurns(travel[b][p.Index(best)]);if(Math.Max(ta,tb)>ResourceTuning.FrontierMaxTurns)resourceNotes.Add("frontier "+a+"-"+b+": capitals far apart, "+ResourceNames[type]+" prize "+ta+" and "+tb+" turns away");}
   return true;}
 }
 // Each civilisation's nearest neighbour (overland if a route exists, otherwise straight distance), as unordered pairs.
 public List<int[]> NeighbourPairs(List<Tile> caps,List<int[]> travel){
  var pairs=new List<int[]>();int n=caps.Count;
  for(int a=0;a<n;a++){int best=-1;double bd=double.MaxValue;for(int b=0;b<n;b++){if(a==b)continue;int c=travel[a][caps[b].y*Width+caps[b].x];double d=c>=0?c/2.0:Distance(caps[a].x,caps[a].y,caps[b].x,caps[b].y)*3;if(d<bd){bd=d;best=b;}}
   if(best>=0&&!pairs.Any(q=>q[0]==Math.Min(a,best)&&q[1]==Math.Max(a,best)))pairs.Add(new[]{Math.Min(a,best),Math.Max(a,best)});}
  // With three or more, the ring is closed so no civilisation is left without a rival to race.
  if(n==3&&pairs.Count<3)for(int a=0;a<n;a++)for(int b=a+1;b<n;b++)if(!pairs.Any(q=>q[0]==a&&q[1]==b)){var ca=caps[a];var cb=caps[b];if(travel[a][cb.y*Width+cb.x]>=0)pairs.Add(new[]{a,b});}
  return pairs;}
 // Copies still due of each early strategic type go to quiet frontiers and islands, away from every capital.
 void PlaceRemainingEarly(Placer p){
  int want=ResourceTuning.EarlyCopies(p.caps.Count);
  foreach(int res in ResourceTuning.EarlyStrategic)while(p.Of(res).Count<want){if(!PlaceDistant(p,res,ResourceTuning.DistantFromCapital)&&!PlaceDistant(p,res,ResourceTuning.FrontierMinFromCapital)){resourceNotes.Add(ResourceNames[res]+": "+p.Of(res).Count+" of "+want+" copies placed");break;}}
 }
 bool PlaceDistant(Placer p,int res,int minFromCapital){
  Tile best=null;int bs=int.MinValue;var mainland=p.caps.Count>0?LandTravel(p.caps[0].x,p.caps[0].y):null;
  foreach(var t in tiles){if(p.InAnyZone(t)||p.NearestCapital(t)<minFromCapital||!p.Legal(res,t))continue;int s=Math.Min(12,p.NearestCapital(t))+p.Spread(res,t)+p.Jitter()*2;if(s>bs||s==bs&&best!=null&&p.Index(t)<p.Index(best)){bs=s;best=t;}}
  if(best==null)return false;p.Put(res,best);return true;}
 // Luxuries: a handful of types that suit this world's land, each with a home region near one civilisation (but beyond its
 // capital), spread over separate city sites; with four or more copies one lies far from the region.
 void PlaceLuxuries(Placer p){
  int types=ResourceTuning.LuxuryTypes(p.caps.Count),copies=ResourceTuning.LuxuryCopies(p.caps.Count);
  var pool=Enumerable.Range(1,ResourceRegistry.Count-1).Where(r=>Placeable(r)&&GroupOf(r)==ResourceGroup.Luxury&&ResourceEra(r)<=ResourceTuning.LuxuryMaxEra).ToList();
  var fit=pool.ToDictionary(r=>r,r=>tiles.Where(t=>ResourceFits(r,t)).ToList());
  var ranked=pool.Where(r=>fit[r].Count>=copies*3).OrderByDescending(r=>Math.Min(60,fit[r].Count)*Math.Max(1,FillWeight(r))+p.r.Next(40)).ToList();
  var chosen=new List<int>();var biomes=new Dictionary<int,int>();int sea=0;
  foreach(int r in ranked){if(chosen.Count>=types)break;int main=fit[r].GroupBy(t=>t.terrain).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key).First().Key;int used;biomes.TryGetValue(main,out used);bool water=IsSeaResource(r)||ResourceRegistry.Of(r).place==ResourceRegistry.Place.Sea;
   if(used>=1||water&&sea>=1)continue;biomes[main]=used+1;if(water)sea++;chosen.Add(r);}
  if(chosen.Count<types)resourceNotes.Add("luxuries: only "+chosen.Count+" of "+types+" types suit this world's land");
  for(int j=0;j<chosen.Count;j++){int res=chosen[j];var owner=p.caps.Count>0?p.caps[j%p.caps.Count]:null;
   Tile anchor=fit[res].Where(t=>owner==null||Distance(owner.x,owner.y,t.x,t.y)>=6&&Distance(owner.x,owner.y,t.x,t.y)<=14).OrderBy(t=>p.r.Next()).FirstOrDefault()??fit[res].OrderBy(t=>p.r.Next()).First();
   for(int k=0;k<copies;k++){bool far=k==copies-1&&copies>=4;Tile best=null;int bs=int.MinValue;
    foreach(var t in fit[res]){if(!p.Legal(res,t))continue;int d=Distance(anchor.x,anchor.y,t.x,t.y);if(far?d<ResourceTuning.LuxuryRegion:d>ResourceTuning.LuxuryRegion*2)continue;int s=(far?Math.Min(30,d):-d)+p.Spread(res,t)*2+p.r.Next(4);if(s>bs){bs=s;best=t;}}
    if(best==null)foreach(var t in fit[res]){if(!p.Legal(res,t))continue;int s=p.Spread(res,t)+p.r.Next(4);if(s>bs){bs=s;best=t;}}
    if(best==null){resourceNotes.Add(ResourceNames[res]+": "+k+" of "+copies+" copies placed");break;}p.Put(res,best);}}
 }
 // Dawn-age strategic goods without units of their own (tin, lead, zinc, camels): a couple of each, beyond the capitals.
 void PlaceOtherStrategic(Placer p){
  foreach(int res in Enumerable.Range(1,ResourceRegistry.Count-1).Where(r=>Placeable(r)&&GroupOf(r)==ResourceGroup.OtherStrategic))
   for(int k=0;k<ResourceTuning.OtherCopies(p.caps.Count);k++)if(!PlaceDistant(p,res,ResourceTuning.Catchment+1)){if(k==0)resourceNotes.Add(ResourceNames[res]+": no suitable ground");break;}
 }
 // Later strategic resources, hidden until their technology: away from the capitals, the first of every third type on land no
 // capital stands on (an overlooked island) where there is one.
 void PlaceLateStrategic(Placer p){
  var reach=new bool[tiles.Length];foreach(var c in p.caps){var tr=LandTravel(c.x,c.y);for(int i=0;i<tr.Length;i++)if(tr[i]>=0)reach[i]=true;}
  int n=0;foreach(int res in Enumerable.Range(1,ResourceRegistry.Count-1).Where(r=>Placeable(r)&&GroupOf(r)==ResourceGroup.LateStrategic)){
   for(int k=0;k<ResourceTuning.LateCopies(p.caps.Count);k++){bool island=k==0&&n%3==0;Tile best=null;int bs=int.MinValue;
    foreach(var t in tiles){if(!p.Legal(res,t))continue;bool off=!IsWater(t.terrain)&&!reach[p.Index(t)];int s=Math.Min(10,p.NearestCapital(t))+(island&&off?20:0)+p.Spread(res,t)+p.r.Next(4);if(p.InAnyZone(t))s-=6;if(s>bs){bs=s;best=t;}}
    if(best==null){if(k==0)resourceNotes.Add(ResourceNames[res]+": no suitable ground");break;}p.Put(res,best);}n++;}
 }
 // Foods and building materials fill the rest of the budget in a seeded order, weighted by how common each is.
 void FillPlain(Placer p,int budget,List<Tile> land,List<Tile> coast){
  var types=Enumerable.Range(1,ResourceRegistry.Count-1).Where(r=>Placeable(r)&&(GroupOf(r)==ResourceGroup.Food||GroupOf(r)==ResourceGroup.Basic)&&FillWeight(r)>0).ToList();
  var order=land.Concat(coast).OrderBy(t=>t.y*Width+t.x).ToList();for(int i=order.Count-1;i>0;i--){int j=p.r.Next(i+1);var s=order[i];order[i]=order[j];order[j]=s;}
  foreach(var t in order){if(p.placed>=budget)break;if(t.resource!=0||Neighbours(t).Count(n=>n.resource>0)>=2)continue;
   var ok=types.Where(res=>p.Legal(res,t)).ToList();if(ok.Count==0)continue;int total=ok.Sum(FillWeight),roll=p.r.Next(total);foreach(int res in ok){roll-=FillWeight(res);if(roll<0){p.Put(res,t);break;}}}
 }
 // A parallel world's own materials (balanced placement): its theme only, spaced so copies do not touch.
 void PlaceThemedRealmResources(int realm){
  var theme=realm<ResourceTuning.RealmThemes.Length?ResourceTuning.RealmThemes[realm].Where(r=>r<ResourceRegistry.Count&&ResourceRegistry.HasArt[r]&&ResourceRegistry.Of(r).weight>0).ToArray():new int[0];if(theme.Length==0)return;
  var r=new Random(unchecked(seed*131+realm*7919+0xD2));var placed=new Dictionary<int,List<Tile>>();foreach(int k in theme)placed[k]=new List<Tile>();
  foreach(var t in tiles){if(t.realm!=realm||t.resource!=0||t.gateLink>0||IsWater(t.terrain)||Barren(t.terrain)||IsImpassable(t.terrain))continue;if(r.NextDouble()>=ResourceTuning.RealmShare)continue;
   int pick=theme[r.Next(theme.Length)];if(placed[pick].Any(c=>Distance(c.x,c.y,t.x,t.y)<ResourceTuning.PlainSpacing+1))continue;t.resource=pick;placed[pick].Add(t);}
 }
}
}
