using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The twelve terrain-specific gateway designs (owner's archive, 1 Dec 2026; art in Resources/Gates, cut by the gate_cut script
// kept in Design/Gateways-2026-12-01). Every gateway end has a site: its design (1-12) and, for the four designs that lean onto a
// neighbour (mountain face, shore, river), the hex edge they face. The site is chosen once, from the map, and kept for the life of
// the gate; it is saved (World.gateSites, save version 47). The gameplay "style" (GateStyle: seals, activation, names in the rules)
// is untouched: designs are presentation and placement only.
//
// Terrain IDs (World.TerrainNames) behind each rule; "land" means a tile a land unit can stand on (not water 4/6/12, not mountain 5,
// not ice 14/15) and not a river tile (7), as gateways have never stood on rivers:
//  1 Broken Arch, 7 Old Shaft   temperate woodland: the tile is Forest (1) with at least two Forest neighbours. Jungle (11), arctic
//                               forest (13) and mangrove (19) are not temperate.
//  2 Sunken Steps               a grassy hill with a visible slope: Hills (2) without hill woods, at least one flat grassy neighbour
//                               (Grassland 0, Savanna 16, Dry steppe 20) lower than it, no desert/tundra/waste/ice neighbour.
//  9 Unsealed Barrow            grassy upland: Hills (2) without hill woods, at least three neighbours that are grassland, savanna,
//                               steppe or hills, no desert/tundra/waste/ice neighbour.
//  3 Mountain Shutter           an exposed mountain face: an open (not wooded) land tile with a Mountain (5) on its north-west or
//                               north-east edge; the art leans onto that face.
// 12 Weightless Seal            a sheer face: Mountains on both the north-west and the north-east edge.
//  4 Broken Ring                dry, stony ground: Desolate wasteland (10) or Dry steppe (20).
// 11 Deep Lift                  firm rocky ground: wasteland (10) or dry steppe (20) with a rocky neighbour (Hills 2, Mountains 5,
//                               wasteland 10, Volcanic 17).
//  8 Buried Frames              sandy desert: Desert (3) with at least two Desert neighbours (wasteland 10 is stony, not sand).
//  5 Jungle Blades              dense jungle: Jungle (11) with three or more Jungle/Mangrove (11/19) neighbours, or a Grassland (0)
//                               clearing ringed by four or more of them.
//  6 Shoreline Iris             stands in the water (owner request, 2 Dec 2026): an Ocean (4) or Lake (6) tile is made into land a
//                               unit can stand on, drawn as the water it was (GateSite.sea, ShownTerrain). Either out at sea (all six
//                               neighbours water) or a spit from the shore (five water neighbours and one of land a unit can stand
//                               on). It faces no edge. Until 2 Dec it stood on a shore tile leaning over the water; such sites in a
//                               save are chosen again (ResolveGateSites).
// 10 Drowned Passage            a rock face against a river: Hills (2) or Rocky coastline (18) with a River (7) tile on its east,
//                               south-east, south-west or west edge (a river behind the hill would hide the entrance). A lake is
//                               not a river.
// Hex edges: 0 E, 1 SE, 2 SW, 3 W, 4 NW, 5 NE (World.HexDi/HexDj).
// sea: for the Shoreline Iris, the water terrain (4 or 6) its tile was made from and is drawn as; 0 otherwise.
[Serializable] public class GateSite {public int cell,design,facing=-1,sea;}
public static class GateDesigns {
 public const int Count=12;
 public static readonly string[] Names={"","Broken Arch","Sunken Steps","Mountain Shutter","Broken Ring","Jungle Blades","Shoreline Iris","Old Shaft","Buried Frames","Unsealed Barrow","Drowned Passage","Deep Lift","Weightless Seal"};
 // Which designs lean onto a neighbour, and the edges each may face.
 public static bool Directional(int d){return d==3||d==10||d==12;}
 public static readonly int[][] Facings={null,null,null,new[]{4,5},null,null,null,null,null,null,new[]{0,1,2,3},null,new[]{4,5}};
 // The art is drawn mirrored when the river lies on the other side from the archive's picture.
 public static bool Mirrored(int d,int facing){return d==10&&(facing==2||facing==3);}
 // How far towards the faced edge the art leans (share of the step to that neighbour's centre).
 public static float Lean(int d){return d==10?.5f:d==3||d==12?.45f:0f;}
}
public partial class World {
 public List<GateSite> gateSites=new List<GateSite>();
 // Gate ends whose design could not be resolved on loading an older save and could not safely be moved (kept for recovery; drawn
 // with the plain fallback gateway, never a mismatched design). A cell index each.
 public List<int> unresolvedGates=new List<int>();
 // Worlds a new map could not give a home gateway (no eligible site at the required spacing): recorded, not forced.
 public int gateShortfall;
 [NonSerialized] Dictionary<int,GateSite> siteIndex;
 void SiteGuard(){if(gateSites==null)gateSites=new List<GateSite>();if(unresolvedGates==null)unresolvedGates=new List<int>();
  if(siteIndex==null){siteIndex=new Dictionary<int,GateSite>();foreach(var s in gateSites)siteIndex[s.cell]=s;}}
 public GateSite SiteOf(Tile t){if(t==null||t.gateLink<=0)return null;SiteGuard();GateSite s;return siteIndex.TryGetValue(t.y*Width+t.x,out s)&&s.design>0?s:null;}
 void SetSite(Tile t,int design,int facing){SiteGuard();int cell=t.y*Width+t.x;GateSite s;if(!siteIndex.TryGetValue(cell,out s)){s=new GateSite{cell=cell};gateSites.Add(s);siteIndex[cell]=s;}
  if(design!=6&&s.sea>0&&GateLand(t.terrain)){t.terrain=s.sea;t.rememberedTerrain=s.sea;}// a water gate given another design returns to the water
  if(design!=6)s.sea=0;s.design=design;s.facing=facing;
  // The Iris's water becomes land a unit can stand on, still drawn as that water; nothing lies on it.
  if(design==6&&In(t.terrain,4,6)){s.sea=t.terrain;t.terrain=0;t.rememberedTerrain=0;t.resource=0;t.rememberedResource=0;t.woods=0;t.farm=false;t.road=false;}}
 // ---- The Iris in the water: a land tile drawn as the water it was made from ----
 public int SeaOf(Tile t){if(t==null||t.gateLink<=0)return 0;SiteGuard();GateSite s;return siteIndex.TryGetValue(t.y*Width+t.x,out s)&&s.design==6?s.sea:0;}
 // The terrain the map shows for a tile: the water a sea gateway stands in, otherwise the terrain given.
 public int ShownTerrain(Tile t,int terrain){int sea=SeaOf(t);return sea>0?sea:terrain;}
 bool LooksWater(Tile q){return In(q.terrain,4,6,12)||SeaOf(q)>0;}
 // Out at sea (six water neighbours) or a spit from the shore (five, and one of land a unit can stand on), on water or on a made one.
 public bool SeaGateGround(Tile t){
  if(t==null||!(In(t.terrain,4,6)||SeaOf(t)>0&&GateLand(t.terrain)))return false;
  int land=0;Tile shore=null;
  for(int k=0;k<6;k++){var q=Nb(t,k);if(q==null||q.realm!=t.realm)return false;if(LooksWater(q))continue;land++;shore=q;}
  return land==0||land==1&&GateLand(shore.terrain);}
 // New maps: a water tile offered for the Iris. Out at sea only within 3 tiles of land, and only one water tile in four, so the sea
 // does not crowd out every land design by sheer number of tiles.
 bool SeaGateCandidate(Tile t){if(!In(t.terrain,4,6)||t.resource!=0||!SeaGateGround(t))return false;
  bool spit=false;for(int k=0;k<6;k++){var q=Nb(t,k);if(!LooksWater(q))spit=true;}if(spit)return true;
  if(t.realm!=0)return false;/* beyond a gate, out at sea would strand whoever came through: no ship crosses a gateway */
  if(SiteHash(seed+77,t.x,t.y,t.realm)%4!=0)return false;
  for(int dy=-3;dy<=3;dy++)for(int dx=-3;dx<=3;dx++){var q=StepIn(t.x,t.y,dx,dy,3);if(q!=null&&q.realm==t.realm&&Distance(q.x,q.y,t.x,t.y)<=3&&GateLand(q.terrain))return true;}
  return false;}
 Tile Nb(Tile t,int k){return Step(t.x,t.y,HexDi[k],HexDj[k]);}
 int CountNb(Tile t,Func<Tile,bool> ok){int n=0;for(int k=0;k<6;k++){var q=Nb(t,k);if(q!=null&&q.realm==t.realm&&ok(q))n++;}return n;}
 static bool In(int terrain,params int[] set){return Array.IndexOf(set,terrain)>=0;}
 public static bool GateLand(int terrain){return !PixelArt.IsWater(terrain)&&!IsImpassable(terrain)&&!Barren(terrain)&&terrain!=7;}
 // ---- The one authoritative rule: may this design stand here, facing this edge? ----
 public bool DesignFits(int d,Tile t,int facing=-1){
  if(d==6)return facing<0&&SeaGateGround(t);
  if(t==null||d<1||d>GateDesigns.Count||!GateLand(t.terrain)||SeaOf(t)>0)return false;
  if(GateDesigns.Directional(d)!=(facing>=0))return false;
  if(facing>=0&&Array.IndexOf(GateDesigns.Facings[d],facing)<0)return false;
  var face=facing>=0?Nb(t,facing):null;if(facing>=0&&(face==null||face.realm!=t.realm))return false;
  Func<Tile,bool> harsh=q=>In(q.terrain,3,8,10,14,15);
  switch(d){
   case 1:case 7:return t.terrain==1&&CountNb(t,q=>q.terrain==1)>=2;
   case 2:return t.terrain==2&&t.woods==0&&CountNb(t,q=>In(q.terrain,0,16,20))>=1&&CountNb(t,harsh)==0;
   case 9:return t.terrain==2&&t.woods==0&&CountNb(t,q=>In(q.terrain,0,2,16,20))>=3&&CountNb(t,harsh)==0;
   case 3:return !Wooded(t.terrain)&&t.woods==0&&face.terrain==5;
   case 12:{if(Wooded(t.terrain)||t.woods>0)return false;var nw=Nb(t,4);var ne=Nb(t,5);return nw!=null&&ne!=null&&nw.terrain==5&&ne.terrain==5;}
   case 4:return In(t.terrain,10,20);
   case 11:return In(t.terrain,10,20)&&CountNb(t,q=>In(q.terrain,2,5,10,17))>=1;
   case 8:return t.terrain==3&&CountNb(t,q=>q.terrain==3)>=2;
   case 5:return t.terrain==11&&CountNb(t,q=>In(q.terrain,11,19))>=3||t.terrain==0&&CountNb(t,q=>In(q.terrain,11,19))>=4;
   case 10:return In(t.terrain,2,18)&&face.terrain==7;
  }
  return false;}
 // Every design and facing this tile could take, in a fixed order.
 public List<GateSite> GateOptions(Tile t){var list=new List<GateSite>();if(t==null)return list;
  if(SeaGateGround(t)){list.Add(new GateSite{cell=t.y*Width+t.x,design=6});return list;}if(!GateLand(t.terrain))return list;
  for(int d=1;d<=GateDesigns.Count;d++){if(!GateDesigns.Directional(d)){if(DesignFits(d,t))list.Add(new GateSite{cell=t.y*Width+t.x,design=d});continue;}
   foreach(int f in GateDesigns.Facings[d])if(DesignFits(d,t,f))list.Add(new GateSite{cell=t.y*Width+t.x,design=d,facing=f});}
  return list;}
 // The gateway's name in notes and on screens: its design once it has one (the gameplay style names stay for the seals).
 public string GateDisplayName(Tile t){var s=ShownSite(t)??SiteOf(t);return s!=null?GateDesigns.Names[s.design]:GateStyleNames[GateStyle(t)];}
 public bool GateSiteFits(Tile t){return GateOptions(t).Count>0;}
 // One of the options, from the world seed and the tile alone, so the same map always gets the same designs.
 static int SiteHash(int seed,int x,int y,int realm){unchecked{uint h=(uint)seed*2654435761u^(uint)x*2246822519u^(uint)y*3266489917u^(uint)realm*668265263u;h^=h>>15;h*=2246822519u;h^=h>>13;return (int)(h&0x7fffffff);}}
 public GateSite ChooseSite(Tile t){var options=GateOptions(t);if(options.Count==0)return null;return options[SiteHash(seed,t.x,t.y,t.realm)%options.Count];}
 bool SiteNow(Tile t){var s=ChooseSite(t);if(s==null)return false;SetSite(t,s.design,s.facing);return true;}
 // A recorded site still standing true (used by checks and before any terrain edit near a gate).
 public bool SiteValid(Tile t){var s=SiteOf(t);return s!=null&&DesignFits(s.design,t,s.facing);}
 // ---- Terrain edits near a gate (worker clearing, the rift's landing) must keep every site true ----
 public bool TerrainEditAllowed(Tile t,int terrain){if(t==null||t.terrain==terrain)return true;
  var near=new List<Tile>{t};for(int k=0;k<6;k++){var q=Nb(t,k);if(q!=null)near.Add(q);}
  if(SeaOf(t)>0)return false;// the Iris's own tile keeps its made ground
  var sites=near.Where(q=>q.gateLink>0&&SiteOf(q)!=null).ToList();if(sites.Count==0)return true;
  int was=t.terrain;t.terrain=terrain;bool ok=sites.All(SiteValid);t.terrain=was;return ok;}
 // ---- Moving one end of a gateway: every reference that names its cell or its pair follows it ----
 public bool MoveGateEnd(Tile from,Tile to){
  if(from==null||to==null||from.gateLink<=0||to.gateLink>0||from==to)return false;var twin=GateTwin(from);if(twin==null)return false;
  int fromCell=from.y*Width+from.x,toCell=to.y*Width+to.x,twinCell=twin.y*Width+twin.x,oldPair=Math.Min(fromCell,twinCell),newPair=Math.Min(toCell,twinCell);
  to.gateLink=from.gateLink;from.gateLink=0;twin.gateLink=toCell+1;
  Func<int,int> pair=p=>p==oldPair?newPair:p;Func<int,int> cell=c=>c==fromCell?toCell:c;
  if(openedGates!=null)for(int i=0;i<openedGates.Count;i++)openedGates[i]=pair(openedGates[i]);
  if(gateStates!=null)foreach(var s in gateStates)s.pair=pair(s.pair);
  if(gateStudies!=null)foreach(var s in gateStudies)s.pair=pair(s.pair);
  if(colonies!=null)foreach(var c in colonies)if(c.gate>=0)c.gate=pair(c.gate);
  if(gatesFound!=null)for(int i=0;i<gatesFound.Count;i++)gatesFound[i]=cell(gatesFound[i]);
  if(gateHints!=null)foreach(var h in gateHints)h.cell=cell(h.cell);
  if(agreements!=null)foreach(var g in agreements)if(g.gate>0)g.gate=cell(g.gate-1)+1;
  if(requests!=null)foreach(var r in requests)if(r.gate>=0)r.gate=cell(r.gate);
  // Units keeping watch on the gate go with it.
  foreach(var u in units)if(u.x==from.x&&u.y==from.y&&!IsNaval(u.type)){u.x=to.x;u.y=to.y;}
  SiteGuard();GateSite moved;if(siteIndex.TryGetValue(fromCell,out moved)){if(moved.sea>0&&GateLand(from.terrain)){from.terrain=moved.sea;from.rememberedTerrain=moved.sea;}siteIndex.Remove(fromCell);gateSites.Remove(moved);}
  unresolvedGates.Remove(fromCell);gateCells=null;passageKeys=null;return true;}
 // ---- Making sure every gate end has a site: new maps, scripted placements and older saves ----
 // At its own coordinate first. With relocate, an end with no fitting design moves to the nearest free tile of its own world that
 // fits one (within 6 tiles, nearest first, ties by the seed hash); failing that it is recorded as unresolved, not guessed.
 public void ResolveGateSites(bool relocate){
  SiteGuard();
  // Sites whose gate has gone (or moved without MoveGateEnd) are dropped, and so is an Iris from before 2 Dec 2026 (on a shore tile,
  // leaning over the water): its end is given a design again here, at its place or on the nearest fitting tile, water included.
  gateSites.RemoveAll(s=>s.cell<0||s.cell>=tiles.Length||tiles[s.cell].gateLink<=0||s.design==6&&s.sea==0);siteIndex=null;SiteGuard();
  unresolvedGates.RemoveAll(c=>c<0||c>=tiles.Length||tiles[c].gateLink<=0);
  foreach(var t in tiles.Where(x=>x.gateLink>0).ToList()){
   if(t.gateLink<=0||SiteOf(t)!=null)continue;if(SiteNow(t)){unresolvedGates.Remove(t.y*Width+t.x);continue;}
   if(relocate){var to=tiles.Where(q=>q.realm==t.realm&&q.gateLink==0&&Distance(q.x,q.y,t.x,t.y)<=6&&FreeGateGround(q)&&GateSiteFits(q))
     .OrderBy(q=>Distance(q.x,q.y,t.x,t.y)).ThenBy(q=>SiteHash(seed,q.x,q.y,q.realm)).FirstOrDefault();
    if(to!=null&&MoveGateEnd(t,to)&&SiteNow(to))continue;}
   int cellNo=t.y*Width+t.x;if(!unresolvedGates.Contains(cellNo))unresolvedGates.Add(cellNo);}
 }
 // Ground a gate may be put on or moved to: nothing standing or built there.
 bool FreeGateGround(Tile q){return !q.village&&!q.ruin&&q.oldSite==0&&q.resource==0&&!cities.Any(c=>c.x==q.x&&c.y==q.y)&&!units.Any(u=>u.x==q.x&&u.y==q.y)&&!(raiders!=null&&raiders.Any(r=>r.x==q.x&&r.y==q.y))&&!(camps!=null&&camps.Any(c=>c.x==q.x&&c.y==q.y))&&!(animals!=null&&animals.Any(a=>a.x==q.x&&a.y==q.y));}
 // A required far end with no eligible ground: the world's own recovery, a jungle clearing like its emergency island (a grass tile
 // ringed by jungle), so the far end always has a fitting design.
 void ClearingForGate(Tile t){bool depths=t.realm==Infernal.Realm;t.terrain=depths?Infernal.Plains:0;for(int k=0;k<6;k++){var q=Nb(t,k);if(q!=null&&q.realm==t.realm&&!PixelArt.IsWater(q.terrain)&&!IsImpassable(q.terrain)&&q.gateLink==0)q.terrain=depths?Infernal.Forest:11;}}
 // Checks and screenshots: put an end on a chosen tile with a chosen site, through the same rule.
 internal bool PlaceGateForChecks(Tile from,Tile to,int design,int facing){if(!DesignFits(design,to,facing))return false;if(from!=to&&!MoveGateEnd(from,to))return false;SetSite(to,design,facing);return true;}
 internal void ForgetSiteForChecks(Tile t){SiteGuard();GateSite s;if(siteIndex.TryGetValue(t.y*Width+t.x,out s)){gateSites.Remove(s);siteIndex.Remove(t.y*Width+t.x);}}
 internal void ResetSiteIndex(){siteIndex=null;}
}
}
namespace ParadigmRealm { public partial class World {
 // One gateway, one picture (owner order, 20 Dec 2026: "what ever gate sprite a unit passes through the same gate sprite should
 // be on the other world"). Each end keeps its own recorded site, which still decides where it may stand, its facing and the
 // Iris's water; what is SHOWN and NAMED at both ends is the pair's one design: the home world's end decides, except that an Iris
 // standing in water decides for its pair wherever it is (nothing else can be drawn on water). Nothing is saved or moved, so
 // older saves show it at once. An end showing a borrowed design stands upright on the tile's middle, with no lean or mirror;
 // the Iris on land keeps its own ring of water as a pool, the mountain designs their own rock.
 [NonSerialized] GateSite shownSite;
 GateSite RawSite(Tile t){if(t==null||t.gateLink<=0)return null;SiteGuard();GateSite s;return siteIndex.TryGetValue(t.y*Width+t.x,out s)&&s.design>0&&s.design<=GateDesigns.Count?s:null;}
 public GateSite ShownSite(Tile t){
  var own=RawSite(t);var twin=GateTwin(t);var other=twin!=null&&twin.gateLink>0?RawSite(twin):null;
  if(own!=null&&!DesignFits(own.design,t,own.facing))own=null;if(other!=null&&!DesignFits(other.design,twin,other.facing))other=null;
  if(other==null)return own;if(own==null)return Borrowed(t,other);
  if(own.design==other.design)return own;
  bool lead=own.design==6&&own.sea>0?true:other.design==6&&other.sea>0?false:t.realm==0?true:twin.realm==0?false:t.y*Width+t.x<twin.y*Width+twin.x;
  return lead?own:Borrowed(t,other);}
 GateSite Borrowed(Tile t,GateSite from){if(shownSite==null)shownSite=new GateSite();shownSite.cell=t.y*Width+t.x;shownSite.design=from.design;shownSite.facing=-1;shownSite.sea=0;return shownSite;}
 public int ShownDesign(Tile t){var s=ShownSite(t);return s==null?0:s.design;}
} }
