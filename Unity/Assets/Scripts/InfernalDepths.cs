using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The Infernal Depths made a world of its own (owner order, 22 Dec 2026: "start constructing a hellish world, fleshing out unique
// biome tiles. a unique technology tree. unique demonic wild animals"). Stage one. Read Unity/Design/Infernal-Depths-2026-12-22.
//  1. Seven biomes. Each is a kind of land the rules already know (movement, defence, farming, burning are unchanged), laid in
//     its own regions (Realms.RealmTerrain), with its own name there (World.LandName) and its own look (PixelArt.Skin 2).
//  2. Infernal lore: twelve discoveries in four tiers, a fifth family of the local knowledge of Adaptation.cs, learned only by a
//     people with a town or a full colony in the Depths, the demon peoples included (they are not born knowing it).
//  3. Seven wild creatures (AnimalCatalog 13-19) that live only there. No reward for hunting them (owner ruling).
// One turn can be many years: everything here is a standing property of the land; nothing is weather or lasts a turn.
public static class Infernal {
 public const int Realm=3,Family=4,FirstCreature=13,Creatures=7;
 public const int CinderHusbandry=0,Ashwalking=1,SulphurGathering=2,BloodrootCultivation=3,GlassQuarrying=4,BasaltMasonry=5,SoulfenTending=6,ObsidianEdges=7,CooledPaths=8,BeastWardens=9,LivingGlass=10,MantleEngineering=11;
 public static readonly string[] TierNames={"I · Survival","II · Exploitation","III · Mastery","IV · Dominion"};
 public static int Tier(int index){return index/3;}
 // Land of the Depths by the number the rules know it by: plains 20, forest 1, flats 10, ridges 2, fen 9, magma 17, peaks 5.
 public const int Plains=20,Forest=1,Flats=10,Ridges=2,Fen=9,Magma=17,Peaks=5;
 public static readonly int[] Biomes={Plains,Forest,Flats,Ridges,Fen,Magma,Peaks};
 static readonly string[] names=Names();
 static string[] Names(){var n=(string[])World.TerrainNames.Clone();n[0]=n[20]="Cinder plains";n[1]=n[11]=n[13]="Bloodroot forest";n[3]=n[10]="Brimstone flats";n[2]="Obsidian ridges";n[9]=n[19]="Soulfen";n[17]="Magma fields";n[5]="Hellspire peaks";n[16]="Cinder plains";return n;}
 public static string LandName(int terrain){return terrain<0||terrain>=names.Length?"":names[terrain];}
 public static readonly string[] BiomeTexts={
  "Charred crust with fire in its cracks, and black ash grass. The Depths' settling ground: it farms.",
  "Twisted red trunks under crimson crowns. Cover, timber, and slow going.",
  "Scorched plates under a crust of sulphur, round smoking fissures. Nothing grows for a stranger.",
  "Blades of black glass. High ground, rich to mine, hard to cross.",
  "A field of skulls round pools of blood, under pale reeds. Wet, slow and dependable.",
  "Basalt islands between seams of lava. It burns whoever crosses, and whoever stays.",
  "Jagged basalt crowned with glowing vents. No way over."};
}
public partial class World {
 public bool InDepths(Tile t){return t!=null&&t.realm==Infernal.Realm;}
 public bool Lore(int owner,int index){return owner>=0&&owner<civCount&&Knows(owner,Infernal.Family,index);}
 // Points a turn toward Infernal lore: 2 with a town or a full colony there, 1 more with three towns or a colony of study, 4 at most.
 public int InfernalLoreRate(int owner)
 {
  if(!WorldMade(Infernal.Realm)||owner<0||owner>=civCount)return 0;int towns=0,full=0;bool study=false;
  foreach(var c in cities)if(c.owner==owner&&RealmOf(c.x,c.y)==Infernal.Realm)towns++;
  if(colonies!=null)foreach(var c in colonies){if(c.owner!=owner||RealmOf(c.x,c.y)!=Infernal.Realm||c.level<1)continue;full++;if(c.specialisation==ColonyCatalog.Research||c.second==ColonyCatalog.Research||c.buildings.Contains(ColonyCatalog.StudyHall))study=true;}
  if(towns+full==0)return 0;return Math.Min(4,2+(towns>=3||study?1:0)+(towns>=6?1:0));
 }
 // Each turn, for natives and visitors alike. A rival, or a player who has chosen nothing yet, takes the cheapest open to it.
 void InfernalLoreTurn(int owner)
 {
  int rate=InfernalLoreRate(owner);if(rate<=0)return;var a=AdaptationOf(owner,Infernal.Family,true);a.points+=rate;int family=Infernal.Family;
  if((a.current<0||Knows(owner,family,a.current))&&(owner!=0||a.current<0&&a.known.Count==0)){a.current=-1;int best=int.MaxValue;for(int i=0;i<AdaptationCatalog.ByFamily[family].Length;i++)if(DiscoveryReason(owner,family,i)==""&&DiscoveryCost(owner,family,i)<best){best=DiscoveryCost(owner,family,i);a.current=i;}}
  if(a.current>=0&&DiscoveryReason(owner,family,a.current)==""&&a.points>=DiscoveryCost(owner,family,a.current)){a.points-=DiscoveryCost(owner,family,a.current);Learn(owner,family,a.current);a.current=-1;}
 }
 public void InfernalLoreTurnForChecks(int owner){InfernalLoreTurn(owner);}
 // What the lore adds to land of the Depths, for the people that owns the tile.
 void InfernalGround(Tile t,int[] ground)
 {
  if(t.realm!=Infernal.Realm||t.owner<0||t.owner>=civCount||adaptations==null)return;int o=t.owner;
  if(t.terrain==Infernal.Plains&&Lore(o,Infernal.CinderHusbandry))ground[0]++;
  if(t.terrain==Infernal.Flats&&Lore(o,Infernal.SulphurGathering))ground[2]++;
  if(t.terrain==Infernal.Forest&&Lore(o,Infernal.BloodrootCultivation))ground[0]++;
  if(t.terrain==Infernal.Ridges&&Lore(o,Infernal.GlassQuarrying))ground[1]++;
  if(t.terrain==Infernal.Fen&&Lore(o,Infernal.SoulfenTending))ground[0]++;
  if(t.terrain==Infernal.Magma&&Lore(o,Infernal.LivingGlass))ground[1]++;
 }
 // Strength in the Depths: Obsidian Edges in attack, Basalt Masonry behind a town's or colony's walls.
 int InfernalStrength(Unit u,Tile t,bool defending)
 {
  if(t==null||t.realm!=Infernal.Realm)return 0;
  if(!defending)return Attack[u.type]>0&&Lore(u.owner,Infernal.ObsidianEdges)?1:0;
  return Lore(u.owner,Infernal.BasaltMasonry)&&(cities.Any(c=>c.x==u.x&&c.y==u.y)||ColonyShelter(u))?1:0;
 }
 // Magma: Cooled Paths lets a people cross without burning; Mantle Engineering halves what standing there costs.
 int MagmaBurn(Unit u,Tile t,bool entering)
 {
  if(t.realm!=Infernal.Realm)return VolcanoDamage;if(entering&&Lore(u.owner,Infernal.CooledPaths))return 0;
  return Lore(u.owner,Infernal.MantleEngineering)?Math.Max(1,VolcanoDamage/2):VolcanoDamage;
 }
 // ---------- the creatures ----------
 public static bool InfernalCreature(int kind){return kind>=Infernal.FirstCreature&&kind<Infernal.FirstCreature+Infernal.Creatures;}
 static readonly int[] InfernalHunters={16,16,18,19},InfernalGrazers={13,13,14,14,15,17};
 [NonSerialized] int depthsLandCount=-1;
 // One to every sixty tiles of open land in the Depths; they do not teem as the young home world does.
 public int InfernalAnimalLimit(){if(!wildlife||!WorldMade(Infernal.Realm))return 0;if(depthsLandCount<0)depthsLandCount=tiles.Count(t=>t.realm==Infernal.Realm&&!IsWater(t.terrain)&&!IsImpassable(t.terrain)&&t.gateLink==0);return Math.Max(4,depthsLandCount/60*DifficultyTable.Animals[Level]/100*animalShare/100);}
 public int InfernalAnimalCount(){return animals==null?0:animals.Count(a=>InfernalCreature(a.kind));}
 void SpawnInfernalAnimals(Random r)
 {
  if(keepAnimalsFromSpawning||!WorldMade(Infernal.Realm))return;int limit=InfernalAnimalLimit();
  for(int n=Math.Max(1,limit/12);n>0;n--)if(InfernalAnimalCount()<limit)SpawnInfernalAnimal(r);steppingKind=-1;
 }
 void SpawnInfernalAnimal(Random r)
 {
  int hunters=animals.Count(a=>InfernalCreature(a.kind)&&AnimalCatalog.Carnivore[a.kind]),grazers=InfernalAnimalCount()-hunters;
  var pool=grazers<hunters*GrazersPerHunter+GrazersPerHunter?InfernalGrazers:InfernalHunters;int kind=pool[r.Next(pool.Length)];var homes=AnimalCatalog.Homes[kind];
  steppingKind=kind;int top=RealmTop(Infernal.Realm),rows=RealmBottom(Infernal.Realm)-top,tries=AnimalCatalog.Waterside[kind]?400:60;
  for(int attempt=0;attempt<tries;attempt++){
   var t=tiles[(top+r.Next(rows))*Width+r.Next(Width)];if(!DepthsSpawnGround(t))continue;if(attempt<tries*5/8&&!homes.Contains(t.terrain))continue;
   animals.Add(new Animal{id=nextId++,kind=kind,x=t.x,y=t.y});
   // Cinder hounds come in pairs, the second on ground as fit as the first and only while the Depths have room for it.
   if(kind==16&&InfernalAnimalCount()<InfernalAnimalLimit())for(int k=0;k<6;k++){var n=Step(t.x,t.y,HexOr(k,true),HexOr(k,false));if(DepthsSpawnGround(n)){animals.Add(new Animal{id=nextId++,kind=kind,x=n.x,y=n.y});break;}}
   return;
  }
 }
 // Where a creature of the Depths may appear: open, unclaimed, more than 5 tiles from the gateway and from anybody.
 bool DepthsSpawnGround(Tile t){return OpenToAnimal(t)&&t.owner<0&&!GateNear(t,6)&&!units.Any(u=>Distance(u.x,u.y,t.x,t.y)<6)&&!cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<6);}
 bool GateNear(Tile t,int reach){foreach(var g in tiles)if(g.gateLink>0&&g.realm==t.realm&&Distance(g.x,g.y,t.x,t.y)<reach)return true;return false;}
 public void SpawnInfernalAnimalsForChecks(int times){if(animals==null)animals=new List<Animal>();var r=new Random(seed*31+7);IndexPrey();for(int k=0;k<times;k++)SpawnInfernalAnimals(r);preyGrid=null;preyCells=null;steppingKind=-1;}
 // Beast Wardens: the creatures of the Depths leave that people's units alone.
 bool WardedFrom(Animal a,Unit prey){return prey!=null&&InfernalCreature(a.kind)&&Lore(prey.owner,Infernal.BeastWardens);}
}
}
