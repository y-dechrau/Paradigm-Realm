using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Placing the catalogue's resources (owner's resource pack, 16 Nov 2026; ResourceRegistry, Design/RESOURCES-2026-11-16.md).
// New worlds only: it runs after the original placement, fills only tiles that still have no resource, and uses its own
// random stream from the world seed, so everything else about world generation (and every older save) is unchanged.
// Each resource goes only on the terrains listed for it, weighted by rarity; coastal ones need water beside them; sea ones go
// on water beside land; dimensional ones only in the parallel worlds. A tile never holds more than one resource.
public partial class World {
 public const double CatalogueLandShare=.055,CatalogueSeaShare=.02,CatalogueRealmShare=.05;
 // Candidates by terrain, built once from the registry.
 static Dictionary<int,List<ResourceRegistry.Def>> landPicks,seaPicks;static List<ResourceRegistry.Def> realmPicks;
 static void BuildPicks(){
  if(landPicks!=null)return;landPicks=new Dictionary<int,List<ResourceRegistry.Def>>();seaPicks=new Dictionary<int,List<ResourceRegistry.Def>>();realmPicks=new List<ResourceRegistry.Def>();
  foreach(var d in ResourceRegistry.All){if(!d.Spawns)continue;
   if(d.number==Hushed.HeavySand)continue;/* the Hushed Land's alone (HushedLand.cs) */
   if(d.place==ResourceRegistry.Place.Realm){realmPicks.Add(d);continue;}
   var table=d.place==ResourceRegistry.Place.Sea?seaPicks:landPicks;
   foreach(int t in d.terrains){List<ResourceRegistry.Def> list;if(!table.TryGetValue(t,out list)){list=new List<ResourceRegistry.Def>();table[t]=list;}list.Add(d);}}
 }
 static ResourceRegistry.Def Weighted(List<ResourceRegistry.Def> options,Random r){
  int total=0;foreach(var d in options)total+=d.weight;if(total<=0)return null;int roll=r.Next(total);
  foreach(var d in options){roll-=d.weight;if(roll<0)return d;}return options[options.Count-1];
 }
 bool BesideWater(Tile t){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&IsWater(n.terrain))return true;}return false;}
 // Absolute latitude on the home world, 0 at the equator to 1 at the poles.
 double Latitude(Tile t){double h=Math.Max(2,MainHeight);return Math.Min(1,Math.Abs(t.y-(h-1)/2.0)/(h/2.0));}
 internal bool BesideSea(Tile t){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&(n.terrain==4||n.terrain==12))return true;}return false;}
 bool BesideFreshWater(Tile t){if(t.terrain==7||t.terrain==6)return true;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&(n.terrain==7||n.terrain==6))return true;}return false;}
 bool BesideLand(Tile t){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&!IsWater(n.terrain))return true;}return false;}
 // The home world's land and seas.
 public void PlaceCatalogueResources(){if(Environment.GetCommandLineArgs().Contains("-noCatalogue"))return;
  BuildPicks();var r=new Random(unchecked(seed*31+0x5EED));
  foreach(var t in tiles){
   if(t.realm!=0||t.resource!=0||t.gateLink>0||t.blight>0)continue;
   if(IsWater(t.terrain)){
    if(r.NextDouble()>=CatalogueSeaShare||!BesideLand(t))continue;List<ResourceRegistry.Def> sea;if(!seaPicks.TryGetValue(t.terrain,out sea))continue;
    double sl=Latitude(t);var seaFit=sea.Where(d=>sl>=d.latMin&&sl<=d.latMax).ToList();if(seaFit.Count==0)continue;
    var pick=Weighted(seaFit,r);if(pick!=null)t.resource=pick.number;continue;}
   if(Barren(t.terrain)||IsImpassable(t.terrain))continue;
   if(r.NextDouble()>=CatalogueLandShare)continue;List<ResourceRegistry.Def> land;if(!landPicks.TryGetValue(t.terrain,out land))continue;
   // Only what grows, lives or lies there on Earth: its terrain, its latitude band, and fresh water or the sea beside it if it needs them.
   bool coast=BesideSea(t),fresh=BesideFreshWater(t);double lat=Latitude(t);
   var fit=land.Where(d=>(d.place!=ResourceRegistry.Place.Coast||coast)&&lat>=d.latMin&&lat<=d.latMax&&(d.need!=ResourceRegistry.Need.Coast||coast)&&(d.need!=ResourceRegistry.Need.FreshWater||fresh)).ToList();if(fit.Count==0)continue;
   var chosen=Weighted(fit,r);if(chosen!=null)t.resource=chosen.number;
  }
 }
 // Copper, stone and iron near every start (owner request, 5 Dec 2026: "copper, iron, stone to be a critical resource at the
 // start of the game"). Each start gets copper and stone within StartNearRange tiles and iron within StartIronRange, on ground
 // that suits it where there is any (iron on hills or volcanic ground, the others on their registry terrains), otherwise on a
 // free tile turned to hills. Distance 2 or more, so the capital's own neighbours keep their food. Seeded from the world seed.
 public const int StartNearRange=3,StartIronRange=6;
 public void PlaceStartMetals(int[] sx,int[] sy,int civs){var r=new Random(unchecked(seed*17+0x3E7A1));
  for(int i=0;i<civs;i++){EnsureNear(sx[i],sy[i],CopperResource,StartNearRange,r);EnsureNear(sx[i],sy[i],MaterialRules.StoneResource,StartNearRange,r);EnsureNear(sx[i],sy[i],IronResource,StartIronRange,r);}}
 // True when resource res lies within range of (x,y) on the home world.
 public bool ResourceNear(int x,int y,int res,int range){foreach(var t in TilesAround(x,y,range))if(t.realm==0&&t.resource==res)return true;return false;}
 void EnsureNear(int x,int y,int res,int range,Random r){
  if(ResourceNear(x,y,res,range))return;var def=ResourceRegistry.Of(res);
  var open=TilesAround(x,y,range).Where(t=>t.realm==0&&t.resource==0&&t.gateLink<=0&&!IsWater(t.terrain)&&!Barren(t.terrain)&&Distance(t.x,t.y,x,y)>=2).ToList();
  var fit=open.Where(t=>res==IronResource?t.terrain==2||t.terrain==17:def!=null&&Array.IndexOf(def.terrains,t.terrain)>=0).ToList();
  Tile pick;if(fit.Count>0)pick=fit[r.Next(fit.Count)];else{if(open.Count==0)return;pick=open[r.Next(open.Count)];pick.terrain=2;}
  pick.resource=res;}
 // A parallel world's land: dimensional resources, a late-game prize behind the gateways.
 void PlaceRealmResources(int realm){if(Environment.GetCommandLineArgs().Contains("-noCatalogue"))return;
  if(!LegacyResources){PlaceThemedRealmResources(realm);return;}
  BuildPicks();if(realmPicks.Count==0)return;var r=new Random(unchecked(seed*131+realm*7919+0xD1));
  foreach(var t in tiles){if(t.realm!=realm||t.resource!=0||t.gateLink>0||IsWater(t.terrain)||Barren(t.terrain)||IsImpassable(t.terrain))continue;
   if(r.NextDouble()>=CatalogueRealmShare)continue;var pick=Weighted(realmPicks,r);if(pick!=null)t.resource=pick.number;}
 }
}
}
