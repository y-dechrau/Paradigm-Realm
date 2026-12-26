using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The fantasy world's own resources and its photographs (owner, 19 Dec 2026: "input the resources that have already been
// designed"). The eighteen "dimensional" resources of the catalogue (ResourceRegistry, numbers 110-127) were designed for
// the lands beyond the gateways and are placed nowhere while those worlds are locked out. Ten of them, the ones that suit
// the elves', orcs' and dwarves' world, are now also found on the home map of a new fantasy game, each on the land it
// belongs to. They are added to the ordinary resources, never in place of one, so every start keeps what the balanced
// placement gave it. As everywhere, they are shown and give their yield once a people knows Mysticism.
public partial class World {
 // Resource number, then the terrains it lies on. Not the Gateheart Crystals (127): those belong to the gateways.
 public static readonly int[][] FantasyResources={
  new[]{110,2,10},      // Aether Crystals: Heather downs, Shardfields
  new[]{111,10,2},      // Voidstone: Shardfields, Heather downs
  new[]{112,3,2},       // Resonance Quartz: Opal sands, Heather downs
  new[]{115,3,20},      // Chronite: Opal sands, Lavender heath
  new[]{117,2,8},       // Stariron: Heather downs, Frost heath
  new[]{119,0,20,16},   // Etherbloom: Glimmer meadow, Lavender heath, Amber fanveld
  new[]{120,3,20,8},    // Celestial Salt: Opal sands, Lavender heath, Frost heath
  new[]{122,1,11},      // Luminous Fungi: the mushroom woods, Glasscap hollow (not the mire: nothing can be built there to work them)
  new[]{123,10,3,16},   // Titanbone Fossils: Shardfields, Opal sands, Amber fanveld
  new[]{125,2,10,8}};   // Gravity Shards: Heather downs, Shardfields, Frost heath
 public const double FantasyResourceShare=.05;public const int FantasyResourceSpacing=4;
 public static bool IsFantasyResource(int r){foreach(var f in FantasyResources)if(f[0]==r)return true;return false;}
 // New fantasy games only (called from World.New after the balanced placement); seeded, so a seed gives the same map again.
 public void PlaceFantasyResources(){
  if(!FantasyLand||Environment.GetCommandLineArgs().Contains("-noCatalogue"))return;
  var kinds=FantasyResources.Where(f=>f[0]<ResourceRegistry.Count&&ResourceRegistry.HasArt[f[0]]&&ResourceRegistry.Of(f[0])!=null&&ResourceRegistry.Of(f[0]).weight>0).ToList();if(kinds.Count==0)return;
  var r=new System.Random(unchecked(seed*131+0xFA17));var placed=new Dictionary<int,List<Tile>>();foreach(var k in kinds)placed[k[0]]=new List<Tile>();
  foreach(var t in tiles){if(t.realm!=0||t.resource!=0||t.gateLink>0||IsWater(t.terrain)||Barren(t.terrain)||IsImpassable(t.terrain))continue;if(r.NextDouble()>=FantasyResourceShare)continue;
   if(cities.Any(c=>c.x==t.x&&c.y==t.y))continue;var fit=kinds.Where(k=>Array.IndexOf(k,t.terrain,1)>=0).ToList();if(fit.Count==0)continue;int pick=fit[r.Next(fit.Count)][0];
   if(placed[pick].Any(c=>Distance(c.x,c.y,t.x,t.y)<FantasyResourceSpacing))continue;bool crowded=false;for(int dy=-1;dy<=1&&!crowded;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&n!=t&&n.resource>0){crowded=true;break;}}if(crowded)continue;
   t.resource=pick;placed[pick].Add(t);}
 }
}
public partial class RealmGame {
 // Part of "-hudShot <folder> -setupOnly", after the orc game's other pictures: the fantasy world is what the player sees
 // (skin, names, pictures, resources), each kind of land moves, and photographs of the land for the owner.
 System.Collections.IEnumerator FantasyShots(string folder){
  Probe("an orc game is a fantasy world and wears its look",world.FantasyLand&&PixelArt.Skin==1);
  Probe("its land has its own names",world.LandName(0)=="Glimmer meadow"&&world.LandName(5)=="Crystal peaks"&&world.LandName(3)=="Opal sands"&&World.FantasyTerrainNames.Length==World.TerrainNames.Length);
  {var names=new HashSet<string>();bool woods=true;foreach(var t in world.tiles)if(t.realm==0&&t.terrain==1){string n=world.LandName(1,t.x,t.y);names.Add(n);woods&=Array.IndexOf(World.FantasyWoodNames,n)>=0;}Probe("woodland is one of the three fantasy woods by region ("+names.Count+" kinds on this map)",woods&&names.Count>=1);}
  {int missing=0,same=0;string[] six={"wood","snow","jungle","marsh","mangrove","savanna","steppe","dune","mesa","waste"},four={"peak","peakdry","peakpine","massif","ridge","mount","mountdry","mountpine"};
   foreach(string p in six)for(int k=0;k<6;k++){var f=LookArt(p+"-"+k);var e=LookArtOf(p+"-"+k);if(f==null)missing++;else if(f==e)same++;}foreach(string p in four)for(int k=0;k<4;k++){var f=LookArt(p+"-"+k);var e=LookArtOf(p+"-"+k);if(f==null)missing++;else if(f==e)same++;}
   for(int k=0;k<6;k++){var f=LookArt("tree-"+k);if(f==null)missing++;else if(f==LookArtOf("tree-"+k))same++;var g=LookArt("foot-"+k);if(g==null)missing++;else if(g==LookArtOf("foot-"+k))same++;}
   foreach(var set in new[]{LookBell,LookParasol,LookLace})foreach(string n in set)if(LookArtOf(n)==null)missing++;
   Probe("every scenery picture has its fantasy picture ("+missing+" missing, "+same+" still Earth's)",missing==0&&same==0);
   Probe("a town keeps its own picture",LookArt("dawn-0")==LookArtOf("dawn-0"));}
  {int n=0,wrong=0;var kinds=new HashSet<int>();foreach(var t in world.tiles){if(t.realm!=0||!World.IsFantasyResource(t.resource))continue;/* the Depths have their own, by the older placement */n++;kinds.Add(t.resource);var f=World.FantasyResources.First(a=>a[0]==t.resource);if(t.realm!=0||Array.IndexOf(f,t.terrain,1)<0)wrong++;}
   Probe("the fantasy world holds its designed resources, each on its own land ("+n+" of "+kinds.Count+" kinds, "+wrong+" misplaced)",n>0&&kinds.Count>=5&&wrong==0);
   var plain=World.New(4242,"Verdant Union",0,1,1,0,1,1,3,0,worlds:World.WorldsInPlay);Probe("a game of the kingdoms has none of them and keeps Earth's look",!plain.FantasyLand&&!plain.tiles.Any(t=>t.realm==0&&World.IsFantasyResource(t.resource)));}
  // The land laid out kind by kind, as -lifeShot does, to see each and to count what moves on it.
  Action quiet=()=>{world.newContacts.Clear();world.researchPrompts.Clear();world.buildPrompts.Clear();world.buildNotices.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();if(world.wayChoices!=null)world.wayChoices.Clear();detailsScreen="";cityScreen=false;cityId=-1;selected=-1;};
  quiet();foreach(var t in world.tiles)if(t.realm==0)t.seen=true;world.Reveal();int keepWidth=isoWidth;var home=world.CapitalCity(0);
  {int lack=0;for(int ti=0;ti<TechnologyCatalog.Count;ti++)if(TechnologyCatalog.IsActive(ti)&&FantasyTechArt(TechnologyCatalog.Ids[ti])==null)lack++;Probe("the fantasy research tree is in use and every technology has its own picture ("+lack+" missing)",TechnologyCatalog.Skin==1&&lack==0);
   for(int e=0;e<6;e++){researchScreen=true;researchEra=e;techLayoutEra=-2;inspectedTech=-1;researchScroll=Vector2.zero;yield return Frames(14);yield return Shot(folder,"fantasy-research-"+e+".bmp");}researchEra=3;techLayoutEra=-2;inspectedTech=TechnologyCatalog.Index("industrialisation");techUnlocksView=true;techDetailScroll=Vector2.zero;yield return Frames(14);yield return Shot(folder,"fantasy-research-info.bmp");techUnlocksView=false;researchScreen=false;yield return Frames(3);}
  isoWidth=64;FocusTile(home.x,home.y);yield return Frames(40);quiet();yield return Frames(3);yield return Shot(folder,"fantasy-land-wide.bmp");
  int[] kinds2={0,1,2,3,4,5,6,8,9,10,11,12,13,14,15,16,18,19,20};int ox=(home.x+12)%(world.Width-26)+2,oy=Mathf.Clamp(home.y-10,3,world.MainHeight-26);var centres=new List<Vector2Int>();
  for(int n=0;n<kinds2.Length;n++){int cx=ox+(n%5)*4+2,cy=oy+(n/5)*5+2;centres.Add(new Vector2Int(cx,cy));for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){var t=world.At(cx+dx,cy+dy);if(t==null)continue;t.farm=t.road=t.mine=t.fort=t.village=t.ruin=t.oldDepths=false;t.oldSite=0;t.oldWay=0;t.resource=0;t.owner=-1;t.gateLink=0;t.woods=0;t.cleared=false;t.terrain=kinds2[n];}}
  world.units.RemoveAll(u=>centres.Any(c=>Mathf.Abs(u.x-c.x)<=3&&Mathf.Abs(u.y-c.y)<=3));foreach(var c in centres)world.Add(0,3,c.x,c.y);world.Reveal();ClearIso();ClearSands();quiet();yield return Frames(10);quiet();
  var mid=new Vector2Int(ox+9,oy+9);isoWidth=64;FocusTile(mid.x,mid.y);AmbientOn=true;yield return Frames(40);quiet();yield return Frames(3);yield return Shot(folder,"fantasy-land-kinds.bmp");
  var most=new Dictionary<string,int>();float until=Time.realtimeSinceStartup+30;while(Time.realtimeSinceStartup<until){yield return null;foreach(var kv in ambientCounts){int had;most.TryGetValue(kv.Key,out had);most[kv.Key]=Mathf.Max(had,kv.Value);}}
  foreach(int k in kinds2){if(k==2)continue;int had;most.TryGetValue("life"+k,out had);Probe(World.FantasyTerrainNames[k]+" moves ("+had+")",had>0);}
  foreach(int n in new[]{1,3,5,8,10,12,15,17}){isoWidth=128;FocusTile(centres[n].x,centres[n].y);yield return Frames(50);quiet();yield return Frames(3);yield return Shot(folder,"fantasy-land-"+kinds2[n].ToString("00")+".bmp");}
  // The fantasy world's own creatures (22 Dec 2026, FantasyCreatures.cs), set down round the capital to be looked at.
  {world.wildlife=true;if(world.animals==null)world.animals=new List<Animal>();world.animals.Clear();int kind=Fauna.FirstFantasy,last=Fauna.FirstFantasy+Fauna.FantasyKinds;
   for(int ring=2;ring<=5&&kind<last;ring++)for(int dy=-ring;dy<=ring&&kind<last;dy+=2)for(int dx=-ring;dx<=ring&&kind<last;dx+=2){var n=world.At(home.x+dx,home.y+dy);if(n==null||n.realm!=0||PixelArt.IsWater(n.terrain)||World.IsImpassable(n.terrain)||n.terrain==5||world.AnimalAt(n.x,n.y)!=null||world.cities.Any(c=>c.x==n.x&&c.y==n.y)||world.units.Any(u=>u.x==n.x&&u.y==n.y)||Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy))<ring)continue;world.animals.Add(new Animal{id=world.nextId++,kind=kind,x=n.x,y=n.y,hp=10});kind++;}
   Probe("fantasy: all eight creatures are set down ("+world.animals.Count+")",world.animals.Count==Fauna.FantasyKinds);for(int k=Fauna.FirstFantasy;k<last;k++)Probe("fantasy: "+AnimalCatalog.Names[k]+" has its picture",SpriteSlot("animal-"+k)!=null);
   foreach(var t in world.tiles)if(t.realm==0)t.seen=true;world.Reveal();quiet();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;isoWidth=128;FocusTile(home.x,home.y);yield return Frames(40);quiet();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;yield return Frames(3);yield return Shot(folder,"fantasy-creatures.bmp");isoWidth=96;FocusTile(home.x,home.y);yield return Frames(30);yield return Shot(folder,"fantasy-creatures-far.bmp");
   var beast=world.animals[0];Probe("the tile card names it ("+world.AnimalLabel(beast)+")",world.AnimalLabel(beast).StartsWith("Glimmer hart"));}
  isoWidth=keepWidth;}
}
}
