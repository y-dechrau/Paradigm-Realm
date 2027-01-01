using System;
using System.Collections.Generic;
using System.Linq;

namespace ParadigmRealm
{
    [Serializable] public class Tile { public int x,y,terrain,resource,owner=-1; public int woods; public bool seen,road,farm,mine,fort,village,ruin,cleared; public int villageOwner=-1; public int realm,gateLink; [NonSerialized] public int woodsKnown;/* the trees on a hill as the player last saw them, not saved: 0 not noted, 1 none, 2 forest, 3 jungle */ [NonSerialized] public int oldSite,oldWay,blight,highway;/* blight: HushedLand.cs, saved as World.blightCells; highway: Highways.cs, saved as World.highways */ [NonSerialized] public bool rememberedHighway; [NonSerialized] public bool oldDepths;/* a work of the old world: OldWorld.cs, saved as World.oldSites */ public int swayCiv=-1,sway; public int rememberedTerrain,rememberedResource,rememberedOwner=-1; public bool rememberedRoad,rememberedFarm,rememberedMine,rememberedFort; public string rememberedCity=""; }
    [Serializable] public class Unit { public int gear=1,wear; public int flee,fleeX,fleeY,fleeJob,fleeJobTurns,fleeDX,fleeDY,fleeNext;public bool fleeOrder,fleeRoad,fleeAuto,fleeEnemy; public int stack,autoJob; public int sentJob,sentCell; public List<int> roadPath=new List<int>(); public bool unfed,refitting; [NonSerialized] public int blockedTurns; public int nextJob; public int homeCity; public bool exploring,sentry,recover; public int struck,extraMove,needled;/* 1: a needle pine has hit it since its movement was last restored */ public int id,owner,x,y,type,hp=10,moves=4,experience,promotion,job,jobTurns,workerGroup; public int victories; public int faith=-1,charges,plague; public bool hasOrder,fortified; public int destinationX,destinationY;
        // Save version 21: workers that develop land on their own, and road routes (build a road on every tile to roadX, roadY).
        public bool autoWork,roadOrder,roadHigh; public int roadX,roadY;
        // 20 Dec 2026: a passenger told to go ashore (Naval.cs, Offload); a worker joining towns to the capital (ConnectTowns.cs).
        public bool landing,connectOrder; public int connectCity=-1,connectGoal=-1;
        // 21 Dec 2026: a dwarf Sapper counts its turns beside one walled enemy town (sapCity is that town id + 1; RaceSoldiers.cs).
        public int sap,sapCity;
        // 21 Dec 2026, stage three (SoldierTies.cs): arms issued (kit 0 = never set), the home town's word, under-supply.
        public int kit,kitA,kitD,homeWord; public bool shortSupply; }
    [Serializable] public class City {
        public int id,owner,x,y,pop=1,food,production,build=2,focus,occupation,age;
        // The city runs itself (owner request, 8 Nov 2026; CityCare.cs). Older saves load with it off.
        public bool autoManage;
        // The unit auto-manage itself put in training, as its build number + 1 (0: none, or the player chose it). Only that one
        // may it take off the line again (owner report, 19 Dec 2026: it cancelled a Settler the player had chosen). Loads as 0.
        public int autoPick;
        // Shields complete but the building's gold not yet paid (not saved; only stops the message repeating).
        [NonSerialized] public bool waitingGold;
        // The turn the city's main faith took hold (save version 36); what each faith gained here last turn (not saved: SimpleFaith.cs).
        public int religionSince; [NonSerialized] public int[] faithGain;
        public int corruption,strike,unrestTurns; public List<int> scars=new List<int>(); public int ration; public string name; public bool granary,library,walls; public int portX=-1,portY=-1; public bool portLinked;
        public List<int> buildings=new List<int>(),queue=new List<int>(),buildingQueue=new List<int>();
        public int scientists,merchants,entertainers; public int buildingProject=-1,buildingProduction;
        // Building costs paid at the start (BuildingMaterials.cs, 21 Nov 2026): which building they paid for and what, refunded if it changes.
        public int paidFor=-1,paidGold,paidTimber,paidStone;
        // Since 26 Nov 2026 paidTimber/paidStone are what is installed so far (MaterialEconomy.cs); the unit line keeps its own:
        // unitMatFor is the unit project + 1 (0 none), with the timber and stone installed in it.
        public int unitMatFor,unitTimber,unitStone;
        // Tiles (y * width + x) the player has locked a citizen onto (save version 15).
        public List<int> locked=new List<int>();
        public int plague;
        // Religion (save version 22): pressure of each faith in ReligionCatalog, and the majority faith (-1 none).
        public int[] faithPressure=new int[ReligionCatalog.Count]; public int religion=-1;
    }
    [Serializable] public partial class Nation {
        // homeBorn (19 Dec 2026): this civilisation lives on the home world, whatever its number in the catalogue. Set for the player and
        // every home rival of a new game, so an elf, orc or dwarf people set on the home map is a full rival and not a people of
        // another world (World.IsNativeNation). False in older saves, where the catalogue number alone still decides.
        public bool homeBorn;
        // scienceRate (0-60, steps of 10) splits each city's Trade into science and gold (save version 11). tax is the legacy
        // Low/Normal/High setting, kept in step with the rate; it sets the low/high tax content slot.
        public int scienceRate=50;
        // militaryRate (save version 28): the share of Trade spent on the army. Science, military and finance always total 100.
        public int militaryRate;
        // National forces (20 Nov 2026, save version 44): mobilisation policy and when it was last changed, the programme of
        // raise/refit/replacement orders, and the default cities new land formations and warships go to.
        public int timber,stone;// building materials stockpiled nationally (BuildingMaterials.cs)
        public bool mobilised;public int policySince=-99;
        // Statecraft.cs (24 Nov 2026): the choice made (0 Balanced, 1 Centralised, 2 Expansive), the turn it was made, and whether the
        // player has been told it can be made.
        public int statecraft,statecraftSince=-99;public bool statecraftTold;
       public List<ForceOrder> forceOrders=new List<ForceOrder>();public int landDeploy=-1,seaDeploy=-1;
        // intel (save version 29): how much agents have learned of this people of another world (0-3).
        public int intel;
        // Save version 30: 1 thriving, 0 fed, -1 hungry, and how much food the last turn fell short.
        public int foodState,rationShort;
        // Every civilisation starts knowing Stone Tools (save version 13: 36 keystone technologies). edicts[e] is the edict chosen
        // for era e (0-2), or -1 while still to choose or not yet reached.
        public int gold=20,tax=1,research=TechnologyCatalog.Index("agriculture"),arrears; public int[] progress=new int[TechnologyCatalog.Count];
        public bool[] tech=TechnologyCatalog.Starting(); public int[] edicts=World.NoEdicts();
        // known: which tiles this civilisation has seen. Saved packed as bits in knownBits (save version 46, owner report 29 Nov
        // 2026: written as true/false words it was over half of every save, 46 of 86 MB, and the autosave held up End Turn).
        // Older saves carry the plain list; World.FromSave reads it back. See SaveCompaction.cs.
        [NonSerialized] public bool[] known=new bool[1440]; public string knownBits="";
        // capital: id of the first city this civilisation founded (-1 before that). Transcendence project: the city building it,
        // stages completed (0-3) and turns left before the latest stage activates (save version 14).
        public int capital=-1,projectCity=-1,projectStage,projectActivation;
        // Religion (save version 53; SimpleFaith.cs): faith in the bar, the faith this people founded (-1 none) or joined (its number + 1),
        // the choices made (0 to 4), the three teachings (option + 1), whether it keeps to its own faith, and turns the victory has been held.
        public int faith,founded=-1,joinedFaith,faithChoices,teachA,teachB,teachC,faithHold;public bool keepOwn;
        // Era score and ages (Ages.cs): score this era, current age (0 normal, 1 golden, 2 dark, 3 heroic), its turns left, battle points this era.
        public int eraScore,age,ageTurns,battleScore;
        // Civilisation (save version 16): premade index 0-11 or -1 for custom/stock, leader name, portrait 0-14 or -1, two traits
        // (CivilisationCatalog; -1 = none). The single "trait" above is the pre-16 setting, kept only to convert old saves.
        public int civ=-1,portrait=-1; public string leader=""; public int[] traits={-1,-1};
        public int government,revolution,luxury,relations; public string name; public int trait;
        // The ruler's single standing priority for the cities (save version 34); see LivingWorld.cs.
        public int priority;
        // Deeper diplomacy (save version 35): influence to spend on envoys and incitement, and a rival's posture (DiplomacyDepth.cs).
        public int influence,posture;

        // Flag (save version 20): layout, field colours, emblem and emblem colour (FlagArt); flagPattern -1 means not yet set.
        public int flagPattern=-1,flagA,flagB,flagEmblem,flagInk;
        // Save version 39 (fuller flag designer): third field colour, emblem size (0 medium, 1 small, 2 large), position (0 centre,
        // 1 hoist, 2 canton, 3 fly), painted charge (0 none, 1-32) and outline (0 or 1).
        public int flagC,flagSize,flagPos,flagCharge,flagOutline;
        // Layered heraldry (12 Dec 2026, Heraldry.cs; no save version change, both load empty): up to eight emblem layers when the
        // ten numbers above cannot hold the design; flagStamp counts changes so pictures are redrawn only then.
        public int flagVersion;public List<FlagLayer> flagLayers=new List<FlagLayer>();[NonSerialized] public int flagStamp;
    }
    [Serializable] public partial class World
    {
        public const int DefaultWidth=48,DefaultHeight=30;
        // Colossal (owner request, 8 Nov 2026): about 1.6 times Massive; hex columns stay within the 400-tile save limit.
        public static readonly string[] MapSizeNames={"Tiny","Small","Medium","Large","Huge","Massive","Colossal"};
        public static readonly int[] MapWidths={32,48,80,120,180,320,400},MapHeights={20,30,50,75,110,200,250};
        // Sphere maps are 2:1 (width = 2 x height) so one tile covers roughly equal angles of longitude and latitude.
        public static readonly int[] SphereWidths={48,72,96,144,192,320,400},SphereHeights={24,36,48,72,96,160,200};
        public int mapWidth=DefaultWidth,mapHeight=DefaultHeight,mapSizeIndex=1;
        // 0 = flat map with hard edges (all saves before version 9), 1 = sphere: east-west wrap and crossing over the poles.
        // 2 = globe in staggered rows (version 19, owner request; every new globe game): rows run east-west and wrap, the poles
        // are the top and bottom rows, odd rows sit half a tile to the east. Shapes 0 and 1 keep the diagonal layout.
        public int mapShape;
        public bool Sphere{get{return mapShape==1||mapShape==2;}}
        public bool Staggered{get{return mapShape==2;}}
        // Hex grid (owner request, 5 Nov 2026): every new game. Tiles have six neighbours, in rows with odd rows half a tile
        // east. Saves made before it keep the layout they were made with (false when the field is missing).
        public bool hexGrid;
        public bool Hex{get{return hexGrid;}}
        // Laid out in straight rows on screen rather than the turned diagonal view.
        public bool Rows{get{return hexGrid||mapShape==2;}}
        public int Width{get{return mapWidth;}}
        public int Height{get{return mapHeight+realmRows;}}
        public static readonly string[] TerrainNames={"Grassland","Forest","Hills","Desert","Ocean","Mountains","Lake","River","Arctic tundra","Bog","Desolate wasteland","Jungle","Coral reef","Arctic forest","Ice sheet","Glacier","Savanna","Volcanic terrain","Rocky coastline","Mangrove","Dry steppe"};
        // 0-5 land resources; 6-15 sea resources (owner request), placed by water type and latitude in SeedSeaResources.
        // 16-19 livestock on land (owner request, 14 Nov 2026): Sheep, Cattle, Pigs, Camels.
        // All resources now come from ResourceRegistry (owner's resource pack, 16 Nov 2026); 1-19 keep their numbers and rules.
        public static readonly string[] ResourceNames=ResourceRegistry.Names;
        public static readonly int[] ResourceFood=ResourceRegistry.FoodYield,ResourceShields=ResourceRegistry.ShieldYield,ResourceTrade=ResourceRegistry.TradeYield;
        public static bool IsSeaResource(int r){return r>0&&r<ResourceRegistry.Count&&ResourceRegistry.Sea[r];}
        // Resources stay hidden, and give nothing, until the civilisation knows the technology that uses them (owner request):
        // wheat with Agriculture, iron with Iron Working, gold with Bronze Working (mining), horses with Horseback Riding,
        // spices with Currency, whales, pearls, seals, tuna and sponges with Sailing, offshore oil with Refining.
        // Fish, crabs, kelp and oysters are known from the start (gathered from the shore).
        // Sheep, cattle and pigs with Agriculture (animal husbandry), camels with The Wheel (riding).
        public static readonly string[] ResourceTech=ResourceRegistry.Techs;
        public bool ResourceKnown(int owner,int r){return r<=0||r>=ResourceTech.Length||ResourceTech[r]==""||owner<0||HasTech(owner,ResourceTech[r]);}
        // Copper, iron and stone are shown on the map from the first turn (owner request, 5 Dec 2026), so a nation can settle
        // around them; their yields and use still wait for their technology (ResourceKnown).
        public const int IronResource=2,CopperResource=79;
        public static bool SeenFromStart(int r){return r==IronResource||r==CopperResource||r==MaterialRules.StoneResource;}
        public bool ResourceSeen(int owner,int r){return SeenFromStart(r)||ResourceKnown(owner,r);}
        public static readonly string[] UnitNames={"Settler","Worker","Warrior","Scout","Archer","Knight","Rifleman","Spearman","Horseman","Catapult","Medic","Caravan","Boat","Galley","War Galley","Priest","Swordsman","Pikeman","Crossbowman","Trebuchet","Musketeer","Bombard","Cavalry","Frigate","Greenwood Bow","Stag Rider","Wild Hunt","Mist-Singer","Warband","Wolf Rider","Berserker","Arena Champion","War Drummer","Hearthguard","Sapper","War Wagon","Forge Bombard","Runesmith","Infantry","Field Artillery","Tank","Ironclad","Battleship"};
        // Stage 4 combat (CORE-DESIGN-16BIT.md): Attack and Defence per unit, health 10. Power is the attack value and doubles as
        // the "can fight" flag used across the code. Spearman, Horseman and Archer follow the design table; the rest are scaled to it.
        public static readonly int[] Attack={0,0,1,1,2,4,5,1,3,4,0,0,0,0,3,0, 3,2,3,5,4,6,6,5, 2,3,5,0, 2,3,4,5,0, 3,2,3,5,0, 7,7,9,7,10},Defence={1,1,1,1,1,2,4,2,1,1,1,1,1,2,2,1, 2,4,2,1,4,1,3,4, 1,2,2,1, 1,1,1,3,1, 4,2,4,2,1, 6,2,7,7,9};
        public static readonly int[] Power=Attack;
        public static int MilitaryValue(int type){return Attack[type]>0?Attack[type]+Defence[type]:0;}
        public static bool IsRanged(int type){return type==4||type==9||type==CrossbowmanUnit||type==TrebuchetUnit||type==BombardUnit||type==GreenwoodBowUnit||type==WarWagonUnit||type==ForgeBombardUnit||type==FieldArtilleryUnit||type==BattleshipUnit;}
        public static bool Mounted(int type){return type==5||type==8||type==CavalryUnit||type==StagRiderUnit||type==WildHuntUnit||type==WolfRiderUnit;}
        // Damage one side deals in an exchange: max(1, 3 + own strength - enemy strength). Deterministic, no random swing.
        public static int Damage(int own,int enemy){return Math.Max(1,3+own-enemy);}
        // Added defence points: mountains and volcanic +3, hills +2, forest, jungle, arctic forest, mangrove and river +1.
        public static int TerrainDefence(int t){return t==5||t==17?3:t==2?2:Wooded(t)||t==7?1:0;}
        public static readonly int[] Moves={4,4,4,6,4,6,4,4,6,4,4,4,6,8,8,4, 4,4,4,4,4,4,6,10, 4,6,6,4, 4,6,4,4,4, 3,3,3,3,3, 4,4,6,8,10};
        // Stage 3 costs from CORE-DESIGN-16BIT.md; Scout, Knight, Rifleman, Medic and Caravan are not in the design table and keep their old costs.
        // Soldiers take far longer to train than they did (owner request, 6 Nov 2026; was Warrior 10, Scout 14, Archer 20, Knight 48,
        // Rifleman 65, Spearman 20, Horseman 25, Catapult 40, War Galley 45).
        public static readonly int[] UnitCosts={90,20,30,20,50,110,150,50,65,100,30,40,20,40,110,40, 70,85,90,125,125,150,150,150, 55,80,130,35, 25,60,60,110,35, 85,70,110,130,40, 190,180,240,200,260};
        // Settlers come with Stone Tools, so a new city can queue Warriors then Settlers on turn 1 (design).
        public static readonly int[] UnitTech={TechnologyCatalog.Index("toolmaking"),-1,TechnologyCatalog.Index("toolmaking"),TechnologyCatalog.Index("toolmaking"),TechnologyCatalog.Index("archery"),TechnologyCatalog.Index("chivalry"),TechnologyCatalog.Index("rifling"),TechnologyCatalog.Index("bronze"),TechnologyCatalog.Index("horseback"),TechnologyCatalog.Index("maths"),TechnologyCatalog.Index("medicine"),TechnologyCatalog.Index("currency"),TechnologyCatalog.Index("sailing"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("mysticism"),TechnologyCatalog.Index("maths"),TechnologyCatalog.Index("feudalism"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("military_science"),TechnologyCatalog.Index("military_science"),TechnologyCatalog.Index("rifling"),TechnologyCatalog.Index("printing"), TechnologyCatalog.Index("archery"),TechnologyCatalog.Index("horseback"),TechnologyCatalog.Index("chivalry"),TechnologyCatalog.Index("medicine"), TechnologyCatalog.Index("toolmaking"),TechnologyCatalog.Index("horseback"),TechnologyCatalog.Index("bronze"),TechnologyCatalog.Index("feudalism"),TechnologyCatalog.Index("mysticism"), TechnologyCatalog.Index("maths"),TechnologyCatalog.Index("maths"),TechnologyCatalog.Index("maths"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("medicine"), TechnologyCatalog.Index("industrialisation"),TechnologyCatalog.Index("rifling"),TechnologyCatalog.Index("chemistry"),TechnologyCatalog.Index("industrialisation"),TechnologyCatalog.Index("chemistry")};
        // Spearmen need copper (owner request, 5 Dec 2026: bronze-age soldiers need copper, iron-age ones iron).
        public static readonly int[] UnitResource={0,0,0,0,0,4,2,CopperResource,4,2,0,0,0,0,0,0, IronResource,IronResource,IronResource,0,SaltpetreResource,SaltpetreResource,4,0, 0,0,0,0, 0,0,0,IronResource,0, IronResource,0,IronResource,IronResource,0, IronResource,IronResource,OilResource,IronResource,OilResource};
        // Every unit beyond the free support (3 per city plus government) costs 1 gold.
        public static readonly int[] Upkeep={1,1,2,1,2,4,4,2,3,3,1,1,1,1,3,1, 2,3,3,3,3,4,4,4, 2,3,4,1, 1,2,2,4,1, 3,2,3,3,1, 5,4,6,5,6};
        // Units standing in their own territory cost half (owner request, 7 Nov 2026).
        public bool AtHome(Unit u){var t=At(u.x,u.y);return t!=null&&t.owner==u.owner;}
        public const int FreeUnitsPerCity=3;
        public static readonly string[] TechNames=TechnologyCatalog.Names;
        public static readonly int[] TechCosts=TechnologyCatalog.Costs;
        public static readonly int[][] Requirements=TechnologyCatalog.Requirements;
        // Legacy ids 0..6 = units, 7..9 = buildings. New units use 100+type.
        public static readonly int[] Costs={36,20,18,14,28,48,65,32,40,35};
        public static readonly int[] BuildingIds={7,8,9,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,60,61,62,63,64,70,71,72,65,66,StableBuilding,KennelBuilding,ShrineBuilding};// 65 and 66: gateway projects (DimensionGates.cs), never kept as buildings
        public static readonly string[] BuildingNames={"Granary","Library","Walls","Workshop","Market","Barracks","Gardens","Courthouse","Hospital","Temple","Aqueduct","University","Bank","Factory","Sewer system","Colosseum","Harbour","Port","Grand Archive","Sun Gardens","Merchant Exchange","War Academy","Gatekeeper's Key","Transcendence: stage 1","Transcendence: stage 2","Transcendence: stage 3","Study a Strange Place","Repair Gateway","Stable","Kennel","Shrine"};
        // Buildings come in tiers of 40, 60 and 80 shields; 60 and 80 tier buildings cost 1 gold upkeep. Wonders (0 here) cost WonderCost().
        public static readonly int[] BuildingCosts={40,40,40,60,60,40,40,60,60,40,60,80,80,80,80,60,40,60,0,0,0,0,0,300,400,500,DimensionSettings.InvestigateCost,DimensionSettings.RepairCost,40,40,40};
        public static readonly int[] BuildingTech={TechnologyCatalog.Index("pottery"),TechnologyCatalog.Index("writing"),TechnologyCatalog.Index("masonry"),TechnologyCatalog.Index("bronze"),TechnologyCatalog.Index("currency"),TechnologyCatalog.Index("bronze"),TechnologyCatalog.Index("agriculture"),TechnologyCatalog.Index("laws"),TechnologyCatalog.Index("medicine"),TechnologyCatalog.Index("mysticism"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("education"),TechnologyCatalog.Index("banking"),TechnologyCatalog.Index("industrialisation"),TechnologyCatalog.Index("medicine"),TechnologyCatalog.Index("construction"),TechnologyCatalog.Index("sailing"),TechnologyCatalog.Index("engineering"),TechnologyCatalog.Index("writing"),TechnologyCatalog.Index("calendar"),TechnologyCatalog.Index("economics"),TechnologyCatalog.Index("military_science"),TechnologyCatalog.Index("mysticism"),TechnologyCatalog.Index("computers"),TechnologyCatalog.Index("computers"),TechnologyCatalog.Index("computers"),TechnologyCatalog.Index("toolmaking"),TechnologyCatalog.Index("toolmaking"),TechnologyCatalog.Index("horseback"),TechnologyCatalog.Index("horseback"),TechnologyCatalog.Index("toolmaking")};
        // realWorld: the game was set up with the Real World Civilisations (rivals drawn from them first), not the Fantasy Kingdoms.
        public bool realWorld;
        // fantasyRivals (19 Dec 2026): the home rivals were drawn from the elf, orc and dwarf civilisations (Civilisations.cs).
        public bool fantasyRivals;
        // The river valley demonstration (Valley.cs, 26 Nov 2026): the tile its decorative mill stands on, or -1. Nothing in the rules reads it.
        public int valleyMill=-1;
        public int version=SaveVersion,civCount=3,seed,turn=1,nextId=1,gold=20,science,research=TechnologyCatalog.Index("agriculture"),mapType,speed=1,difficulty=1,trait;
        public Tile[] tiles; public List<Unit> units=new List<Unit>(); public List<City> cities=new List<City>();
        public List<string> log=new List<string>(); public bool[] tech=TechnologyCatalog.Starting(),war=new bool[3],met=new[]{true,false,false},openBorders=new bool[3];
        public Nation[] nations=new[]{new Nation(),new Nation(),new Nation()};
        public string civilisationName="Verdant Union",result=""; public int flag;
        [NonSerialized] bool processing;
        [NonSerialized] HashSet<int>[] networksNow;
        // Whatever ends the networks (land changing hands, a road lost, a war) may also change who pays for a highway (Highways.cs).
        HashSet<int>[] networks{get{return networksNow;}set{networksNow=value;if(value==null)highwayCountTurn=-1;}}
        public Tile At(int x,int y){
            if(mapShape==1){
                // Going past a pole lands on the same row, half way round the world, travelling the other way.
                if(y<0){y=-y-1;x+=Width/2;}else if(y>=Height){y=2*Height-1-y;x+=Width/2;}
                if(y<0||y>=Height)return null;
                x%=Width;if(x<0)x+=Width;return tiles[y*Width+x];
            }
            if(mapShape==2){if(y<0||y>=Height)return null;x%=Width;if(x<0)x+=Width;return tiles[y*Width+x];}
            return x<0||y<0||x>=Width||y>=Height?null:tiles[y*Width+x];
        }
        // Game rules move on a square grid of 8 neighbours, the axes of the diagonal view (i runs down-right, j down-left).
        // On staggered maps a tile's grid position is i = x + (y + y%2)/2, j = (y - y%2)/2 - x, so the same rules apply there.
        static int Parity(int y){return y&1;}
        public static void GridOf(int x,int y,out int i,out int j){int p=Parity(y);i=x+(y+p)/2;j=(y-p)/2-x;}
        public static void TileOf(int i,int j,out int x,out int y){y=i+j;x=(i-j-Parity(y))/2;}
        // The tile reached from (x,y) by di, dj grid steps (the 3 x 3 neighbours are di, dj in -1..1). Wraps like At.
        // Hex maps: di, dj are axial steps and the 3 x 3 block holds the six neighbours, its two corners (1,1) and (-1,-1), which
        // are two steps away, giving null. Loops wider than that use StepIn so that they cover a whole hexagon.
        public static readonly int[] HexDi={1,0,-1,-1,0,1},HexDj={0,1,1,0,-1,-1}; // E, SE, SW, W, NW, NE
        Tile HexStep(int x,int y,int di,int dj){int ny=y+dj;return At(x-(y-(y&1))/2+di+(ny-(ny&1))/2,ny);}
        public Tile StepIn(int x,int y,int di,int dj,int radius){if(!hexGrid)return Step(x,y,di,dj);return Math.Abs(di+dj)>radius?null:HexStep(x,y,di,dj);}
        // The neighbour of (x,y) closest to (a,b).
        public Tile StepToward(int x,int y,int a,int b){Tile best=null;int least=int.MaxValue;for(int k=0;k<6;k++){var n=HexStep(x,y,HexDi[k],HexDj[k]);if(n==null)continue;int d=Distance(n.x,n.y,a,b);if(d<least){least=d;best=n;}}return best;}
        public Tile Step(int x,int y,int di,int dj){if(hexGrid)return di==dj&&(di==1||di==-1)?null:HexStep(x,y,di,dj);if(mapShape!=2)return At(x+di,y+dj);int i,j;GridOf(x,y,out i,out j);int nx,ny;TileOf(i+di,j+dj,out nx,out ny);return At(nx,ny);}
        // Signed shortest horizontal step from x to a (wraps on spheres).
        public int DeltaX(int x,int a){int d=a-x;if(mapShape==1||mapShape==2){int w=Width;d%=w;if(d>w/2)d-=w;else if(d<-w/2)d+=w;}return d;}
        // Number of 8-direction moves between two tiles. On a sphere the route over either pole is also considered.
        public int Distance(int x,int y,int a,int b){
            if(hexGrid){
                // Axial distance; shifting a by a whole width moves q by W, so on a wrapping map try the nearest copies.
                int dr=b-y,dq=a-(b-(b&1))/2-(x-(y-(y&1))/2);
                if(!Sphere)return (Math.Abs(dq)+Math.Abs(dr)+Math.Abs(dq+dr))/2;
                int w=Width,k0=(int)Math.Round(-(dq+dr/2.0)/w),least=int.MaxValue;
                for(int k=k0-1;k<=k0+1;k++){int q=dq+k*w;least=Math.Min(least,(Math.Abs(q)+Math.Abs(dr)+Math.Abs(q+dr))/2);}
                return least;
            }
            if(mapShape==2){
                // Grid distance; shifting a by a whole width moves its grid position by (+W, -W), so try the nearest copies.
                int i0,j0,i1,j1;GridOf(x,y,out i0,out j0);GridOf(a,b,out i1,out j1);int di=i1-i0,dj=j1-j0,w=Width;
                int k0=(int)Math.Round((dj-di)/(2.0*w)),best2=int.MaxValue;
                for(int k=k0-1;k<=k0+1;k++)best2=Math.Min(best2,Math.Max(Math.Abs(di+k*w),Math.Abs(dj-k*w)));
                return best2;
            }
            int best=Math.Max(Math.Abs(DeltaX(x,a)),Math.Abs(y-b));
            if(mapShape==1){
                int px=Math.Abs(DeltaX(x,a+Width/2));
                best=Math.Min(best,Math.Max(px,y+b+1));
                best=Math.Min(best,Math.Max(px,2*Height-1-y-b));
            }
            return best;
        }
        public static readonly string[] RivalNames={"Amber League","Azure Dominion","Crimson Throne","Jade Concord","Ivory Republic","Obsidian Pact","Golden Horde","Silver Compact","Emerald Court","Violet Syndicate","Saffron Empire","Cobalt Union","Ashen Realm","Verdigris Hold","Scarlet Marches"};
        // Every map size has a fifth more tiles than the older square tables (owner request, 6 Nov 2026).
        public static int HexTiles(int squareTiles){return squareTiles*6/5;}
        public static int HexColumns(int count){return (int)Math.Round(Math.Sqrt(count*15.0/16));}
        public const int MaxNations=90; // up to 16 home civilisations and the ten peoples of each of the five sealed worlds
        public static readonly int[] MaxCivsBySize={4,6,8,12,14,16,16};
        public string NationName(int owner){if(owner==0)return civilisationName;if(owner>0&&owner<civCount&&nations!=null&&owner<nations.Length&&nations[owner]!=null&&!string.IsNullOrEmpty(nations[owner].name))return nations[owner].name;return owner>0&&owner<=RivalNames.Length?RivalNames[owner-1]:"Rival "+owner;}
        // Resize every per-civilisation array. Existing entries are kept; new ones start unmet and at peace.
        public void SetCivCount(int n)
        {
            n=Math.Max(2,Math.Min(MaxNations,n));civCount=n;
            var oldNations=nations;nations=new Nation[n];for(int i=0;i<n;i++)nations[i]=oldNations!=null&&i<oldNations.Length&&oldNations[i]!=null?oldNations[i]:new Nation();
            Array.Resize(ref war,n);Array.Resize(ref openBorders,n);Array.Resize(ref warWeariness,n);
            var oldMet=met;met=new bool[n];met[0]=true;if(oldMet!=null)for(int i=1;i<n&&i<oldMet.Length;i++)met[i]=oldMet[i];
            diplomacy=NewDiplomacy(n);networks=null;
        }
        // Well-spread start positions for flat maps (farthest-point sampling over a coarse grid, deterministic).
        static int flatStartSeed;
        static void FlatStarts(int n,int mw,int mh,int[] sx,int[] sy)
        {
            var cand=new List<int[]>();
            for(int y=4;y<=mh-5;y+=3)for(int x=4;x<=mw-5;x+=3)cand.Add(new[]{x,y});
            int first=0,bestD=int.MaxValue;
            for(int i=0;i<cand.Count;i++){int d=Math.Abs(cand[i][0]-mw/5)+Math.Abs(cand[i][1]-(variedStarts?StartRowFor(flatStartSeed,mh):mh/2));if(d<bestD){bestD=d;first=i;}}
            var chosen=new List<int[]>{cand[first]};
            while(chosen.Count<n)
            {
                int best=-1,bestMin=-1;
                for(int i=0;i<cand.Count;i++)
                {
                    int m=int.MaxValue;foreach(var c in chosen)m=Math.Min(m,Math.Max(Math.Abs(cand[i][0]-c[0]),Math.Abs(cand[i][1]-c[1])));
                    if(m>bestMin){bestMin=m;best=i;}
                }
                chosen.Add(cand[best]);
            }
            for(int i=0;i<n;i++){sx[i]=chosen[i][0];sy[i]=chosen[i][1];}
        }
        public static string CleanName(string value){var s=new string((value??"").Where(c=>!char.IsControl(c)&&c!='<'&&c!='>').ToArray()).Trim();return s.Length==0?"Verdant Union":s.Substring(0,Math.Min(32,s.Length));}
        // Note, NoteAt and where a notice happened: NoticePlaces.cs.
        public Unit Add(int owner,int type,int x,int y){var u=new Unit{id=nextId++,owner=owner,type=type,x=x,y=y};u.moves=MaxMoves(u);IssueArms(u);units.Add(u);return u;}
        // civChoice: -2 keeps the old single-trait setup (trait), 0-11 picks a premade civilisation, -1 a custom one (name, leader,
        // portrait and traitA/traitB). Rivals then take premade civilisations the player did not choose.
        public static World New(int seed,string civilisationName="Verdant Union",int mapType=0,int speed=1,int difficulty=1,int trait=0,int mapSize=1,int mapShape=0,int civs=3,int civChoice=-2,string leader="",int portrait=0,int traitA=-1,int traitB=-1,bool realWorld=false,bool natives=true,bool hex=false,int peoplesPerWorld=2,int level=DifficultyTable.Steward,bool wild=false,bool rations=false,int animalShare=100,int climate=0,int worlds=AllWorlds,bool fantasyRivals=false,int hushed=Hushed.Never)
        {
            // New globe games use staggered rows (shape 2): the same tile count as the diagonal globe, W columns by 2W rows,
            // which shows as a 2:1 picture because rows are half a tile tall.
            if(mapType==EarthLand)mapShape=2;/* the Earth is round */mapSize=Math.Max(0,Math.Min(MapWidths.Length-1,mapSize));mapShape=mapShape==1||mapShape==2?2:0;int mw=mapShape==2?SphereHeights[mapSize]:MapWidths[mapSize],mh=mapShape==2?SphereWidths[mapSize]:MapHeights[mapSize];
            // Hex maps keep the tile count; rows are 30 of 64 pixels apart, so nearly square numbers make a 2:1 picture.
            if(hex){int count=HexTiles(mw*mh);mw=HexColumns(count);mh=count/mw;}
            civs=Math.Max(2,Math.Min(MaxCivsBySize[mapSize],civs));
            var w=new World{foodRations=rations,modernRules=rations,animalShare=animalShare,climate=climate,wildlife=wild,difficultyLevel=level,hexGrid=hex,seed=seed,civilisationName=CleanName(civilisationName),mapType=mapType,speed=speed,difficulty=difficulty,trait=trait,mapSizeIndex=mapSize,mapShape=mapShape,mapWidth=mw,mapHeight=mh,tiles=new Tile[mw*mh]};
            w.SetCivCount(civs);
            foreach(var nation in w.nations)nation.known=new bool[mw*mh];
            w.nations[0].trait=trait;w.nations[0].traits=TraitsFromLegacy(trait);w.fantasyRivals=fantasyRivals;w.realWorld=realWorld||CivilisationCatalog.IsReal(civChoice);/* IsReal, not ">= FirstReal": the elf, orc, dwarf and demon peoples have higher numbers and are not the real world (review, 22 Dec 2026) */if(civChoice>=-1)w.SetPlayerCivilisation(civChoice,civilisationName,leader,portrait,traitA,traitB);else w.AssignRivalCivilisations();w.tech=w.nations[0].tech;var r=new Random(seed);
            int[] sx=new int[civs],sy=new int[civs];
            if(civs==3){sx=new[]{9,34,31};sy=new[]{12,9,23};}
            if(mapShape==2){
                for(int y=0;y<mh;y++)for(int x=0;x<mw;x++)w.tiles[y*mw+x]=new Tile{x=x,y=y,terrain=4,owner=-1};
                w.GenerateSphere(sx,sy);
            }else{
            for(int y=0;y<mh;y++)for(int x=0;x<mw;x++){
                int n=r.Next(100),t=n<45?0:n<68?1:n<85?2:n<94?3:5;
                if(x==0||y==0||x==mw-1||y==mh-1||(mapType==0&&Math.Sin(x*.2)+Math.Cos(y*.29)*.7< -1.2))t=4;
                // Flat-map land types: archipelago, small continents and lakes use smooth noise for their seas.
                if(mapType==2&&FlatNoise(seed,x/4.5,y/4.5)<.56)t=4;
                if(mapType==3&&FlatNoise(seed,x/9.0,y/9.0)<.47)t=4;
                if(mapType==4&&FlatNoise(seed+5,x/5.0,y/5.0)<.33)t=6;
                w.tiles[y*mw+x]=new Tile{x=x,y=y,terrain=t,owner=-1};
            }
            w.GenerateBiomes();
            // Start positions keep the same proportions on every map size; Small is unchanged.
            flatStartSeed=seed;if(civs!=3||variedStarts)FlatStarts(civs,mw,mh,sx,sy);
            else if(mw!=DefaultWidth||mh!=DefaultHeight)for(int i=0;i<3;i++){sx[i]=(int)Math.Round(sx[i]*mw/(double)DefaultWidth);sy[i]=(int)Math.Round(sy[i]*mh/(double)DefaultHeight);}
            // Land connections ensure conquest is possible before naval implementation.
            for(int i=0;i<civs-1;i++){int x=sx[i],y=sy[i];while(x!=sx[i+1]||y!=sy[i+1]){w.At(x,y).terrain=0;if(hex){var next=w.StepToward(x,y,sx[i+1],sy[i+1]);x=next.x;y=next.y;continue;}x+=Math.Sign(sx[i+1]-x);y+=Math.Sign(sy[i+1]-y);}}
            }
            for(int i=0;i<civs;i++){
                // Sphere starts: a round clearing that only softens harsh ground, so the capital does not sit in a square of plain grass.
            for(int ddy=-3;ddy<=3;ddy++)for(int ddx=-3;ddx<=3;ddx++){var clear=w.StepIn(sx[i],sy[i],ddx,ddy,3);if(clear==null)continue;
                if(mapShape==0)clear.terrain=0;else if(!Barren(clear.terrain)&&ddx*ddx+ddy*ddy<=6&&(ddx*ddx+ddy*ddy<=1||Array.IndexOf(new[]{3,8,9,10,11,18,19},clear.terrain)>=0))clear.terrain=0;}
                if(mapShape==2)foreach(var dx in new[]{-1,0,1,2}){var open=w.Step(sx[i],sy[i],dx,0);if(Barren(open.terrain))open.terrain=0;}
                if(mapShape==2){var below=w.Step(sx[i],sy[i],0,1);if(Barren(below.terrain))below.terrain=0;}
                w.Add(i,0,sx[i],sy[i]);{var east=w.Step(sx[i],sy[i],1,0);var south=w.Step(sx[i],sy[i],0,1);w.Add(i,2,east.x,east.y);w.Add(i,1,south.x,south.y);}
                if(i>0)w.Found(w.units.First(u=>u.owner==i&&u.type==0));
            }
            w.PlaceLandResources(r);
            for(int i=0;i<civs;i++){w.Step(sx[i],sy[i],-1,0).resource=1;w.Step(sx[i],sy[i],2,0).resource=new[]{17,16,18,4}[(sx[i]*7+sy[i]*3)&3];/* a herd beside each start: cattle, sheep, pigs, now and then horses (owner request, 14 Nov 2026) */var hill=w.Step(sx[i],sy[i],0,-2);if(w.IsEarth&&Barren(hill.terrain)){hill=w.TilesAround(sx[i],sy[i],2).FirstOrDefault(t=>w.Distance(t.x,t.y,sx[i],sy[i])==2&&!Barren(t.terrain));if(hill==null)continue;}/* the Earth keeps its coasts */hill.terrain=2;hill.resource=2;}
            if(!w.IsEarth)w.HarmoniseBiomes();if(Hushed.Comes(hushed,seed))w.ChooseHushedLand();w.SeedSeaResources();
            if(w.mapShape==0&&w.climate>0)w.RemapFlatClimate();w.RockyCoastsNeedOcean();/* owner, 14 Dec 2026: checked last, on every map shape, after starts and land bridges have changed the shore */w.PlaceHillWoods();w.DressHushedLand();w.PlaceCatalogueResources();/* after the climate is final, so each resource sits on its own terrain */if(w.IsEarth)w.PlaceEarthResources(sx,sy,civs);w.PlaceStartMetals(sx,sy,civs);if(!LegacyResources&&!w.IsEarth)w.PlaceBalancedResources(sx,sy,civs);w.PlaceFantasyResources();/* the elves', orcs' and dwarves' world has its own as well (FantasyWorldLife.cs) *//* balanced placement (5 Dec 2026) replaces the home world's resources; the older passes still run first so the seeded terrain is unchanged */if(rations)w.StartLivingWorld();w.EnsureFlags();w.SeedVillages();w.SeedRuins();w.SeedHushedLand();w.AddRealms(worlds);if(natives)w.AddNatives(peoplesPerWorld);w.ApplyDifficultyStart();w.RebuildTerritory();w.Reveal();w.Note("Found a city, choose production and research. F1 opens the guide.");return w;
        }
        [NonSerialized] bool[] visibleMask; [NonSerialized] bool visibleMaskOn;
        // The screen asks "is this tile visible to the player?" thousands of times per frame. For the length of one
        // draw the answer is read from a mask built once from the player's units and cities. Call End before changing the world.
        public void BeginVisibilityCache()
        {
            int n=tiles.Length;
            if(visibleMask==null||visibleMask.Length!=n)visibleMask=new bool[n];else Array.Clear(visibleMask,0,n);
            if(seeAll){for(int i=0;i<n;i++)visibleMask[i]=true;}
            // Satellites watch the home world; the worlds beyond the gateways are seen by those who stand there (review, 22 Dec 2026:
            // they showed every tile of the Depths in view while RevealOne learned none of it).
            else if(HasTech(0,"satellites")){for(int i=0;i<n;i++)visibleMask[i]=tiles[i].realm==0;if(HasRealms){foreach(var u in units)if(u.owner==0&&tiles[u.y*Width+u.x].realm!=0)SeeAround(u,t=>visibleMask[t.y*Width+t.x]=true);foreach(var c in cities)if(c.owner==0&&tiles[c.y*Width+c.x].realm!=0)MarkVisible(c.x,c.y,3);for(int i=0;i<n;i++)if(tiles[i].realm!=0&&Developed(0,tiles[i]))visibleMask[i]=true;}}
            else{
                foreach(var u in units)if(u.owner==0)SeeAround(u,t=>visibleMask[t.y*Width+t.x]=true);
                foreach(var c in cities)if(c.owner==0)MarkVisible(c.x,c.y,3);
                for(int i=0;i<n;i++)if(Developed(0,tiles[i]))visibleMask[i]=true;
            }
            if(colonies!=null&&!seeAll)foreach(var c in colonies)if(c.owner==0)foreach(var t in ColonyLand(c))visibleMask[t.y*Width+t.x]=true;/* ColonySight.cs */
            visibleMaskOn=true;
        }
        public void EndVisibilityCache(){visibleMaskOn=false;}
        void MarkVisible(int cx,int cy,int radius){for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++){var t=StepIn(cx,cy,dx,dy,radius);if(t!=null)visibleMask[t.y*Width+t.x]=true;}}
        public bool VisibleTo(int owner,int x,int y){
            if(seeAll&&owner==0)return true;
            if(visibleMaskOn&&owner==0){var cell=At(x,y);if(cell!=null)return visibleMask[cell.y*Width+cell.x];}
            return SeenByAny(owner,x,y);
        }
        // Apart from VisibleTo: what these searches carry with them is made anew at every call, and the map asks for thousands of tiles a frame.
        bool SeenByAny(int owner,int x,int y){
            return SkySees(owner,x,y)||units.Any(u=>u.owner==owner&&Distance(x,y,u.x,u.y)<=SightRange(u)&&CanSee(u,At(x,y)))||cities.Any(c=>c.owner==owner&&Distance(x,y,c.x,c.y)<=3)||ColonySees(owner,x,y)||Developed(owner,At(x,y));
        }
        // Roads and improvements inside a civilisation's own territory are always in view, never under the clouds (owner request).
        public bool SkySees(int owner,int x,int y){if(!HasTech(owner,"satellites"))return false;if(!HasRealms)return true;var t=At(x,y);return t!=null&&t.realm==0;}
        public bool Developed(int owner,Tile t){return t!=null&&t.owner==owner&&(t.road||t.farm||t.mine||t.fort);}
        public bool Visible(int x,int y){return VisibleTo(0,x,y);}
        void LearnAround(int owner,int cx,int cy,int radius,HashSet<int> done){for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++){var t=StepIn(cx,cy,dx,dy,radius);if(t==null)continue;if(done.Add(t.y*Width+t.x))LearnTile(owner,t);}}
        void LearnTile(int owner,Tile t){nations[owner].known[t.y*Width+t.x]=true;if(owner==0){if(t.blight>0)HushSighted(t);t.seen=true;t.rememberedTerrain=t.terrain;t.rememberedResource=t.resource;t.rememberedOwner=t.owner;t.rememberedRoad=t.road;t.rememberedHighway=HighwayHere(t);t.rememberedFarm=t.farm;t.rememberedMine=t.mine;t.rememberedFort=t.fort;t.woodsKnown=1+HillWoodsOf(t);var city=cities.Find(c=>c.x==t.x&&c.y==t.y);t.rememberedCity=city==null?"":city.name;}}
        // Fog is updated only around units and cities, so cost does not grow with map size.
        void RevealOne(int owner,bool developed){
                bool sky=HasTech(owner,"satellites");if(sky){foreach(var t in tiles)if(t.realm==0)LearnTile(owner,t);if(!HasRealms)return;}
                var done=new HashSet<int>();
                foreach(var u in units)if(u.owner==owner)SeeAround(u,t=>{if(done.Add(t.y*Width+t.x))LearnTile(owner,t);});
                foreach(var c in cities)if(c.owner==owner)LearnAround(owner,c.x,c.y,3,done);
                if(colonies!=null)foreach(var c in colonies)if(c.owner==owner)foreach(var t in ColonyLand(c))if(done.Add(t.y*Width+t.x))LearnTile(owner,t);
                if(developed)foreach(var t in tiles)if(t.owner==owner&&Developed(owner,t)&&done.Add(t.y*Width+t.x))LearnTile(owner,t);
        }
        // After one unit moves only its owner can see more; the player also learns of any civilisation that just came into view.
        void RevealAfterMove(int owner,int x=-1,int y=-1){RevealOne(owner,false);if(owner!=0)RevealOne(0,false);FirstContacts(owner,x,y);}
        internal System.Collections.Generic.IEnumerable<Tile> TilesAround(int x,int y,int r){for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){var t=StepIn(x,y,dx,dy,r);if(t!=null)yield return t;}}
        // The land of civilisations you have not met: only there can a border you have not seen yet be (21 Nov 2026: scanning all
        // 100,000 tiles for it at the end of every turn cost about 115 ms).
        System.Collections.Generic.IEnumerable<Tile> UnmetTerritory(){foreach(var c in cities){if(c.owner<=0||c.owner>=civCount||met[c.owner]||ShutAway(c.owner))continue;int r=TerritoryRadius(c)+1;for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){var t=StepIn(c.x,c.y,dx,dy,r);if(t!=null&&t.owner==c.owner)yield return t;}}}
        // Peoples behind sealed gates refresh their whole view every third turn; their own moves update it in between (21 Nov 2026).
        public void Reveal(){for(int owner=0;owner<civCount;owner++){if(DormantSkips(owner))continue;if(processing&&gatesLocked&&IsNativeNation(owner)&&(turn+owner)%3!=0)continue;if(processing&&!gatesLocked&&!QuietPlans(owner)&&Quiet(owner))continue;int o=owner;P(o==0?"sight: you":IsNativeNation(o)?"sight: parallel peoples":"sight: home rivals",()=>RevealOne(o,true));}P("sight: first contacts",()=>FirstContacts());}
        // The player's move can reveal anyone; a rival's move can reveal only that rival. -1 checks everyone.
        // Seeing a civilisation's borders is a meeting too (owner request, 14 Nov 2026): a unit that brings any of its territory into
        // view makes first contact, and the talks open, as when one of its units or cities comes into view.
        // After one of your units steps, only borders near it can have come into view: the scan covers ContactReach tiles around it
        // (owner report, 21 Nov 2026: a scan of the whole map after every step of every explorer cost 130 ms a turn).
        const int ContactReach=8;
        void FirstContacts(int mover=-1,int nearX=-1,int nearY=-1){
            if(mover>0&&mover<civCount&&met[mover])return;/* a known people taking a step */bool[] bordersSeen=null;
            // A unit or town in plain sight is met wherever it comes from, also a visitor through a gateway that has closed again. One pass over
            // them all, for some games have eighty peoples.
            var inSight=new bool[civCount];foreach(var u in units){int o=u.owner;if(o>0&&o<civCount&&!met[o]&&!inSight[o]&&(mover<=0||mover==o)&&Visible(u.x,u.y))inSight[o]=true;}foreach(var c in cities){int o=c.owner;if(o>0&&o<civCount&&!met[o]&&!inSight[o]&&(mover<=0||mover==o)&&Visible(c.x,c.y))inSight[o]=true;}
            // A rival moving its own unit cannot change which of its borders you see, so only your moves and the turn's full sight
            // update look for borders (owner report, 20 Nov 2026: this scan of every tile on every rival step made End Turn take seconds).
            if(mover<=0)for(int i=1;i<civCount;i++)if(!met[i]&&!ShutAway(i)){bordersSeen=new bool[civCount];foreach(var t in nearX>=0?TilesAround(nearX,nearY,ContactReach):UnmetTerritory())if(t.owner>0&&t.owner<civCount&&!met[t.owner]&&!bordersSeen[t.owner]&&Visible(t.x,t.y))bordersSeen[t.owner]=true;break;}
            for(int i=1;i<civCount;i++)if((mover<=0||mover==i)&&!met[i]&&(inSight[i]||bordersSeen!=null&&bordersSeen[i])){met[i]=true;Note("First contact: "+NationName(i)+".");Record(RecordKinds.FirstContact,0,i,"First contact between "+NationName(0)+" and "+NationName(i)+".");AddEraScore(0,1,"first contact with "+NationName(i));AddEraScore(i,1,"first contact");if(newContacts==null)newContacts=new List<int>();newContacts.Add(i);}}
        public bool AtWar(int a,int b){return a>=0&&b>=0&&a<civCount&&b<civCount&&a!=b&&(a!=0&&b!=0?RivalWar(a,b):war[a==0?b:a]);}
        bool RivalWar(int a,int b){var p=Relation(a,b);return p!=null&&p.atWar;}
        public bool CanEnter(int owner,Tile t){return t.owner<0||t.owner==owner||AtWar(owner,t.owner)||HasAccess(owner,t.owner)||GateAccessTile(owner,t)||PassageTile(owner,t);}
        public void RebuildTerritory()
        {
            // A city is joined to the roads that reach it; workers cannot build on its tile.
            foreach(var c in cities){var centre=At(c.x,c.y);if(centre!=null)centre.road=true;}
            // Each city claims the tiles inside its own radius; the nearest city wins, then the lower id. A tile already held by a
            // civilisation that still has a city in reach stays with it (border influence, SpreadInfluence, moves it slowly);
            // tiles next to a city always belong to that city's owner.
            int n=tiles.Length;var best=new int[n];var bestId=new int[n];var bestOwner=new int[n];var previous=new int[n];var kept=new bool[n];
            for(int k=0;k<n;k++){previous[k]=tiles[k].owner;tiles[k].owner=-1;best[k]=int.MaxValue;bestOwner[k]=-1;}
            foreach(var c in cities)
            {
                int radius=TerritoryRadius(c);
                for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++)
                {
                    var t=StepIn(c.x,c.y,dx,dy,radius);if(t==null)continue;
                    int d=Distance(t.x,t.y,c.x,c.y);if(d>radius)continue;
                    int index=t.y*Width+t.x;if(c.owner==previous[index])kept[index]=true;
                    if(d<best[index]||(d==best[index]&&c.id<bestId[index])){best[index]=d;bestId[index]=c.id;bestOwner[index]=c.owner;}
                }
            }
            for(int k=0;k<n;k++)if(bestOwner[k]>=0)tiles[k].owner=best[k]>1&&kept[k]?previous[k]:bestOwner[k];
            networks=null;
            ClearWildPlacesInBorders();
        }
        [NonSerialized] bool[] networkSailing;
        HashSet<int> Network(int owner){
            if(networks==null)networks=new HashSet<int>[civCount];
            // Learning Sailing opens rivers and sea lanes, however the technology was come by (ChatGPT review, 18 Dec 2026).
            {if(networkSailing==null||networkSailing.Length!=civCount)networkSailing=new bool[civCount];bool sails=HasTech(owner,"sailing");if(networkSailing[owner]!=sails){networkSailing[owner]=sails;networks[owner]=null;}}
            if(networks[owner]!=null)return networks[owner];
            // Roads, and with Sailing the owner's rivers and sea lanes (TradeNetwork.cs, 18 Dec 2026; roads only before).
            var capital=CapitalCity(owner);if(capital==null){networks[owner]=new HashSet<int>();return networks[owner];}
            var set=Joined(PlanJoins(owner),capital);networks[owner]=set;return set;
        }
        // An improved source (mined if it is a mineral, otherwise farmed) joined to the capital by road. Copper (5 Dec 2026) is mined.
        bool Improved(Tile t,int resource){return t.resource==resource&&(resource>0&&resource<ResourceRegistry.Count&&ResourceRegistry.Mined[resource]?t.mine:t.farm);}
        public bool HasDomesticResource(int owner,int resource){if(resource==0)return true;foreach(int index in Network(owner)){var t=tiles[index];if(t.owner==owner&&Improved(t,resource))return true;}return false;}
        // Checks only: a mined, road-joined deposit of resource beside the owner's capital.
        public void MineBesideCapitalForChecks(int owner,int resource){var cap=cities.Where(c=>c.owner==owner).OrderBy(c=>c.id).First();var t=TilesAround(cap.x,cap.y,1).Where(n=>!IsWater(n.terrain)&&!cities.Any(c=>c.x==n.x&&c.y==n.y)).OrderBy(n=>n.mine&&n.road&&n.resource>0&&n.resource!=resource?1:0).First();t.resource=resource;t.mine=true;t.road=true;t.owner=owner;networks=null;}
        public bool HasResource(int owner,int resource){return HasDomesticResource(owner,resource)||ImportedResource(owner,resource);}
        public bool Connected(City c){return Network(c.owner).Contains(c.y*Width+c.x);}
        public Tile KnownTile(Tile t){if(t==null||!t.seen||Visible(t.x,t.y))return t;return new Tile{x=t.x,y=t.y,oldSite=t.oldSite,oldWay=t.oldWay,blight=t.blight,highway=t.rememberedHighway?1:0,seen=true,terrain=t.rememberedTerrain,resource=t.rememberedResource,owner=t.rememberedOwner,road=t.rememberedRoad,farm=t.rememberedFarm,mine=t.rememberedMine,fort=t.rememberedFort,rememberedCity=t.rememberedCity};}
        // Allocation-free variants for the draw loop and pathfinding.
        public void CopyKnown(Tile t,Tile dest){dest.x=t.x;dest.y=t.y;dest.seen=true;dest.terrain=t.rememberedTerrain;dest.resource=t.rememberedResource;dest.owner=t.rememberedOwner;dest.road=t.rememberedRoad;dest.farm=t.rememberedFarm;dest.mine=t.rememberedMine;dest.fort=t.rememberedFort;dest.cleared=t.cleared;dest.village=false;dest.oldSite=t.oldSite;dest.oldWay=t.oldWay;dest.blight=t.blight;dest.highway=t.rememberedHighway?1:0;/* it stands for good; whether it has been searched is not told */dest.rememberedCity=t.rememberedCity;}
        public Tile KnownTileInto(Tile t,Tile dest){if(t==null||!t.seen||Visible(t.x,t.y))return t;CopyKnown(t,dest);return dest;}
        public int KnownTerrain(Tile t){return !t.seen||Visible(t.x,t.y)?t.terrain:t.rememberedTerrain;}
        public int KnownOwner(Tile t){return t.seen&&!Visible(t.x,t.y)?t.rememberedOwner:t.owner;}
        public bool RoadConnects(Tile t,int dx,int dy){var n=KnownTile(Step(t.x,t.y,dx,dy));return t.road&&n!=null&&n.seen&&Paved(n);}
        // Third yield is Trade: water 2, rivers 1, rocky coast and mangrove 1; highways add 1 on open flat land (grassland, desert, savanna, steppe); gold deposits add 2.
        public static readonly int[] TerrainTrade={0,0,0,0,2,0,2,1,0,0,0,0,2,0,0,0,0,0,1,1,0};
        public static bool RoadTrade(int terrain){return terrain==0||terrain==3||terrain==16||terrain==20;}
        public int[] TileYield(Tile t){int[] f={3,2,1,1,1,0,2,3,1,2,0,3,2,1,0,0,2,0,1,2,2},p={1,2,3,1,0,2,0,1,1,1,1,2,0,2,0,1,1,3,1,2,1};int res=t.resource>=0&&t.resource<ResourceFood.Length?t.resource:0;var ground=new[]{f[t.terrain],p[t.terrain],TerrainTrade[t.terrain]};NativeGround(t,ground);InfernalGround(t,ground);OldWorld.AddYield(t.oldSite,ground);return new[]{ground[0]+(t.farm?t.blight>0?1:2:0)+ResourceFood[res],ground[1]+(t.mine?2:0)+ResourceShields[res]+(HillWoods(t)?HillWoodsShields:0),ground[2]+(RoadTrade(t.terrain)&&(HighwayGround(t)||t.road&&CityCentres().Contains(t.y*Width+t.x))?1:0)+ResourceTrade[res]};}
        // 60% science at most, or 80% once a civilisation adopts the Academies edict (design). MaxScienceRate is the absolute ceiling.
        public const int MaxScienceRate=80;
        public int ScienceCap(int owner){return HasEdict(owner,1,2)?80:60;}
        public static int TaxLevel(int scienceRate){return scienceRate>=60?0:scienceRate<=30?2:1;}
        public bool SetScienceRate(int owner,int rate){if(owner<0||owner>=civCount)return false;rate=Math.Max(0,Math.Min(Math.Min(ScienceCap(owner),100-nations[owner].militaryRate),rate/10*10));var n=nations[owner];n.scienceRate=rate;n.tax=TaxLevel(rate+n.militaryRate);return true;}
        // City Trade: centre plus worked tiles. (The +2 Trade per citizen bridging rule from Stage 3 was retired with the keystone
        // tree in Stage 5; with it, rivals finished the tree by turn 95.)
        public int Trade(City c){int trade=CityCentreYield(c)[2];foreach(var t in Worked(c))trade+=EffectiveTileYield(c,t)[2]+MinorTileBonus(c.owner,t,2);trade+=LinkTrade(c);trade+=HighwayTrade(c,trade);return trade-IsolationLoss(c,trade);}
        // AI moves between 30% science in deficit and the 60% maximum once comfortably in surplus, so research never stops entirely.
        void AdjustScienceRate(int owner){var n=nations[owner];int net=Budget(owner)[2];if(Wits(owner)&&modernRules){int spare=n.gold-60-10*cities.Count(c=>c.owner==owner);/* a full treasury pays for learning before the rate is cut */if(net>=-3&&spare>120&&n.scienceRate<ScienceCap(owner)){SetScienceRate(owner,n.scienceRate+10);return;}if(net<0&&spare>-8*net)return;}if(net<0&&n.scienceRate>30)SetScienceRate(owner,n.scienceRate-10);else if(net>=cities.Count(c=>c.owner==owner)+2&&n.scienceRate<ScienceCap(owner))SetScienceRate(owner,n.scienceRate+10);}
        public bool HasBuilding(City c,int b){return b==7?c.granary:b==8?c.library:b==9?c.walls:c.buildings.Contains(b);}
        // Happiness model (CORE-DESIGN-16BIT.md): working citizens are content up to the city's content slots; the rest are unhappy.
        // Slots: 4 base, plus happiness buildings and the other existing bonuses and penalties, plus 2 per entertainer (in ExtraHappiness);
        // low tax (60% science) adds 1 slot and high tax (30% or less) removes 1.
        public const int BaseContent=4;
        public int ContentSlots(City c){int had;if(lentMoods==null)return ContentSlotsOf(c);if(!lentMoods.TryGetValue(c.id,out had))lentMoods[c.id]=had=ContentSlotsOf(c);return had;}
        int ContentSlotsOf(City c){var n=nations[c.owner];return GarrisonContent(c)+ConscriptionContent(c)+LivingContent(c)+StatecraftContent(c.owner)+(modernRules&&CutOff(c)?-1:0)+(n.foodState>0?1:n.foodState<0?-1:0)+BaseContent+EdictContent(c.owner)+MinorContent(c.owner)+ReligionContent(c)+CivContent(c)+PriestContent(c)+AgeContent(c)+(HasTrait(c.owner,TraitSpiritual)?1:0)+ExtraHappiness(c)-WarUnhappiness(c.owner)+(1-n.tax)+(HasBuilding(c,33)?2:0)+(HasTech(c.owner,"longevity")?2:0)+(HasResource(c.owner,5)?2:0)+ResourceContent(c)-(c.occupation>0?3:0)-(n.arrears>0?1:0);}
        public int Workers(City c){return Math.Max(0,c.pop-c.scientists-c.merchants-c.entertainers);}
        public int ContentCitizens(City c){return Math.Max(0,Math.Min(Workers(c),ContentSlots(c)));}
        public int UnhappyCitizens(City c){return Workers(c)-ContentCitizens(c);}
        // Net mood: content minus unhappy citizens. Below zero, unhappy outnumber content and the city is in disorder.
        public int Happiness(City c){return ContentCitizens(c)-UnhappyCitizens(c);}
        public bool Disorder(City c){return Happiness(c)<0;}
        // While the top bar's totals are worked out (RealmGame.RefreshHudNumbers) nothing changes, and each total asks for the same towns'
        // yields and moods over again: they are lent from one to the next, and forgotten at the end (30 Dec 2026).
        [NonSerialized] Dictionary<int,int[]> lentYields;[NonSerialized] Dictionary<int,int> lentMoods;
        internal void Lend(bool on){lentYields=on?new Dictionary<int,int[]>():null;lentMoods=on?new Dictionary<int,int>():null;}
        public int[] Yield(City c){int[] had;if(lentYields==null)return YieldOf(c);if(!lentYields.TryGetValue(c.id,out had))lentYields[c.id]=had=YieldOf(c);return (int[])had.Clone();}
        int[] YieldOf(City c){var centre=CityCentreYield(c);int f=centre[0],p=centre[1],trade=centre[2];foreach(var t in Worked(c)){var v=EffectiveTileYield(c,t);f+=v[0]+MinorTileBonus(c.owner,t,0);p+=v[1]+MinorTileBonus(c.owner,t,1);trade+=v[2]+MinorTileBonus(c.owner,t,2);}trade+=LinkTrade(c);trade+=HighwayTrade(c,trade);trade-=IsolationLoss(c,trade);if(HasBuilding(c,30))p+=3;
            // Trade x science rate / 100 (rounded down) becomes science; the rest becomes gold, so nothing is lost.
            // Shares round to the nearest point (owner report, 8 Nov 2026: rounding down made most slider steps do nothing in a
            // city with 3-4 Trade). The military share leaves the treasury only while the city trains a combat unit.
            int s=c.focus==3?trade:c.focus==4?0:ShareOf(trade,nations[c.owner].scienceRate),g=trade-s-(MilitaryShareOn(c)?Math.Min(trade-s,ShareOf(trade,nations[c.owner].militaryRate)):0);s+=(c.library?2:0)+(HasTech(c.owner,"electricity")?3:0);f+=EdictFood(c.owner);p+=EdictProduction(c.owner);s+=EdictScience(c.owner);g+=EdictGold(c.owner);p+=CallingYield(c,1);s+=CallingYield(c,2);ApplyResearchYields(c,ref f,ref p,ref s);ApplyEmpireYields(c,ref f,ref p,ref s,ref g);ApplyReligionYields(c,ref f,ref p,ref s,ref g);ApplyCivYields(c,ref f,ref p,ref s,ref g);ApplyAgeYields(c,ref p,ref s,ref g);ApplyColonyYields(c,ref p,ref s,ref g);ApplyResourceYields(c,ref p,ref g);if(c.plague>0)f-=2;if(HasTrait(c.owner,TraitIndustrious))p++;if(HasTrait(c.owner,TraitScholarly))s++;if(HasTrait(c.owner,TraitAgrarian))f++;if(HasTrait(c.owner,TraitMercantile))g+=2;{int ms,mg,mp;MinorPercent(c.owner,out ms,out mg,out mp);s+=s*ms/100;g+=g*mg/100;p+=p*mp/100;}if(statecraft&&nations[c.owner].statecraft==StatecraftRules.Centralised){int sc=StatecraftPercent(c.owner);if(sc>0){s+=ShareOf(Math.Max(0,s),sc);g+=ShareOf(Math.Max(0,g),sc);p+=ShareOf(Math.Max(0,p),sc);}}if(nationalForces&&nations[c.owner].mobilised)p-=p*ForcesRules.MobiliseShieldPercent/100;if(Disorder(c)){p=0;g=0;}if(c.occupation>0){p=Math.Max(1,p/2);s=Math.Max(1,s/2);}if(livingWorld){if(c.strike>0)p=0;if(c.corruption>0){p-=p*c.corruption/400;g-=g*c.corruption/200;}}return new[]{f-(HasTech(c.owner,"uploading")?0:c.pop*2),p,s,g};}
        // While a turn is running the budget is asked for many times by the rivals' planning; it is kept until units, cities or gold change.
        [NonSerialized] Dictionary<int,KeyValuePair<long,int[]>> budgetMemo;
        public int[] Budget(int owner){if(!processing){var d=BudgetDetail(owner);return new[]{d.Income,d.Expense,d.Net};}if(budgetMemo==null)budgetMemo=new Dictionary<int,KeyValuePair<long,int[]>>();long key;unchecked{key=turn;key=key*1000003+units.Count;key=key*7919+cities.Count;key=key*131+nations[owner].gold;key=key*31+nations[owner].scienceRate;key=key*31+nations[owner].militaryRate;key=key*7+(nations[owner].mobilised?1:0);key=key*31+(nations[owner].forceOrders!=null?nations[owner].forceOrders.Count:0);}KeyValuePair<long,int[]> hit;if(budgetMemo.TryGetValue(owner,out hit)&&hit.Key==key)return (int[])hit.Value.Clone();var b=BudgetDetail(owner);var v=new[]{b.Income,b.Expense,b.Net};budgetMemo[owner]=new KeyValuePair<long,int[]>(key,v);return (int[])v.Clone();}
        // Smooth value noise for flat-map land types (0..1).
        public static double FlatNoise(int s,double x,double y){return Fbm(s,x,y,.5,3);}
        // Sea resources by zone (marine biology sources: kelp, shellfish and seals on cool coasts; reefs, pearls and sponges in
        // warm shallows; tuna and whales in open water; fish everywhere, including lakes; oil on the shelf).
        public void SeedSeaResources()
        {
            var r=new Random(seed^0x5ea);
            foreach(var t in tiles)
            {
                if(!PixelArt.IsWater(t.terrain)||t.resource!=0)continue;
                double lat=Math.Abs(t.y-(Height-1)/2.0)/(Height/2.0);int zone=lat<.35?0:lat<.68?1:2;
                bool coast=false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&!PixelArt.IsWater(n.terrain))coast=true;}
                int[] pick;
                if(t.terrain==6){if(r.Next(5)==0)t.resource=6;continue;}
                if(t.terrain==12){if(r.Next(3)==0)t.resource=r.Next(2)==0?8:14;continue;}
                if(coast){if(r.Next(7)!=0)continue;pick=zone==0?new[]{6,8,11,14}:zone==1?new[]{6,9,10,11}:new[]{6,10,12};}
                else{if(r.Next(16)!=0)continue;pick=zone==0?new[]{13,15}:zone==1?new[]{7,13,15}:new[]{7,15};}
                t.resource=pick[r.Next(pick.Length)];
            }
        }
        public City Found(Unit u,string name=null){if(ColonyGround(u)){FoundColony(u,name);return null;}if(FoundReason(u)!="")return null;if(name==null||CityNameProblem(name)!="")name=NewCityName(u.owner);else name=CleanName(name);var cnew=new City{id=nextId++,owner=u.owner,x=u.x,y=u.y,name=name};if(modernRules)cnew.build=-1;cities.Add(cnew);if(nations[u.owner].capital<0)nations[u.owner].capital=cnew.id;if(foundedForChecks!=null)foundedForChecks[u.owner]++;BringFaith(cnew);units.Remove(u);At(u.x,u.y).road=true;RebuildTerritory();if(u.owner==0)Note(cnew.name+" founded.");/* A rival's new city changes only what it sees and whether you have met it (owner report, 21 Nov 2026: a full sight update for every nation, about 100 ms, ran for each city founded during a turn). */if(processing&&u.owner!=0){RevealOne(u.owner,true);FirstContacts(u.owner);}else Reveal();DiplomacyOnFound(cnew);AddEraScore(cnew.owner,2,cnew.name+" founded");if(livingWorld)EnsurePeople();return cnew;}
        public static int UnitBuild(int type){return type<7?type:100+type;}
        public static int BuildUnit(int build){return build>=0&&build<7?build:build>=107&&build<100+UnitNames.Length?build-100:-1;}
        public static string BuildName(int b){if(b<0)return "Stockpile";int u=BuildUnit(b);if(u>=0)return UnitNames[u];int i=Array.IndexOf(BuildingIds,b),old=Array.IndexOf(OldHolyBuildings,b);if(old>=0)return OldHolyNames[old];return i<0?"Unknown":BuildingNames[i];}
        // Wonders cost 100 + 50 x era, with the 14 catalogue eras folded onto the design's 6 until the technology compression in Stage 5.
        public static int WonderEra(int b){int i=Array.IndexOf(BuildingIds,b);return i<0?1:1+TechnologyCatalog.Eras[BuildingTech[i]]*6/14;}
        public static int BaseCost(int b){int u=BuildUnit(b);int i=Array.IndexOf(BuildingIds,b);return u>=0?UnitCosts[u]:i<0?0:IsWonder(b)?100+50*WonderEra(b):BuildingCosts[i];}
        public static int BuildingUpkeep(int b){return IsWonder(b)||IsProject(b)?0:BaseCost(b)>40?1:0;}
        public int Cost(int b){return BaseCost(b)*(speed==0?1:speed==2?3:2)/2;}
        public string BuildReason(City c,int b){if(b==-1)return "";int u=BuildUnit(b);if(u>=0){if(nationalForces&&ForcesRules.Formation(u))return "Raised by the nation: Military > Forces";{string race=RaceReason(c.owner,u);if(race!="")return race;}if(UnitRace[u]!=0||u==TankUnit){string need=TownNeed(c,u);if(need!="")return need;}if(u==0&&c.pop<2)return "Requires city size 2 (a Settler costs 1 population)";if(u==PriestUnit){string why=PriestReason(c);if(why!="")return why;}if(UnitTech[u]>=0&&!nations[c.owner].tech[UnitTech[u]])return "Requires "+TechNames[UnitTech[u]];if(!HasResource(c.owner,UnitResource[u]))return "Requires a "+(ResourceRegistry.Mined[UnitResource[u]]?"mine":"pasture")+" on "+ResourceNames[UnitResource[u]]+" joined to your capital by road";if(u==CaravanUnit){string road=CaravanReason(c);if(road!="")return road;}{string lim=UnitLimitReason(c,u);if(lim!="")return lim;}return IsNaval(u)?NavalReason(c,u):"";}int i=Array.IndexOf(BuildingIds,b);if(i<0)return "Unknown project";if(b==KennelBuilding&&RaceOf(c.owner)!=SpeciesPeoples.Orcs&&!Learned(c.owner,WolfRiderUnit))return "Only the orc peoples keep war wolves";if(IsWonder(b)&&cities.Any(a=>HasBuilding(a,b)))return "Wonder already completed";if(HasBuilding(c,b))return "Already built";if(IsWonder(b)){string other=WonderElsewhere(c,b);if(other!="")return other;}if(b==43&&!AdjacentWater(c))return "Requires a coastal city";if(b==PortBuilding&&PortSite(c)==null)return "Requires a body of water of at least "+BigWater+" tiles within the city's borders";if(IsGateProject(b)){string whyGate=GateProjectReason(c,b);if(whyGate!="")return whyGate;}if(IsProject(b)){string why=ProjectReason(c,b);if(why!="")return why;}return !nations[c.owner].tech[BuildingTech[i]]?"Requires "+TechNames[BuildingTech[i]]:"";}
        // True when the city's owner knows the technology for this unit or building, it is not already built here, and (for a
        // wonder) nobody has finished it. Other limits such as size or resources still show as reasons in the list.
        public bool TechAllows(City c,int b){int u=BuildUnit(b);if(u>=0)return (UnitTech[u]<0||nations[c.owner].tech[UnitTech[u]])&&!Barred(c.owner,u)&&!PromotedOnly(u)&&!IsObsolete(c.owner,u)&&PlaceAllows(c,b);int i=Array.IndexOf(BuildingIds,b);if(i<0||HasBuilding(c,b)||!PlaceAllows(c,b)||b==KennelBuilding&&RaceOf(c.owner)!=SpeciesPeoples.Orcs&&!Learned(c.owner,WolfRiderUnit))return false;if(IsWonder(b)&&cities.Any(a=>HasBuilding(a,b)))return false;if(IsProject(b)&&ProjectStageOf(b)<=nations[c.owner].projectStage)return false;return nations[c.owner].tech[BuildingTech[i]];}
        public List<int> Choices(City c){return Enumerable.Range(0,UnitNames.Length).Select(UnitBuild).Concat(BuildingIds).Where(b=>BuildReason(c,b)=="").ToList();}
        // Training and construction each receive the city's production output every turn.
        public bool QueueBuild(City c,int b){return ChooseProject(c,b,true);}
        public bool ChooseProject(City c,int b,bool append){
            if(c==null||b<0||BuildReason(c,b)!="")return false;
            bool building=BuildUnit(b)<0;var queue=building?c.buildingQueue:c.queue;int current=building?c.buildingProject:c.build;
            if(building&&append&&(current==b||queue.Contains(b)))return false;
            if(append&&current>=0&&queue.Count>=8)return false;
            if(!append){queue.Clear();if(building){if(c.buildingProject!=b)c.buildingProduction=0;c.buildingProject=b;}else{if(c.build!=b)c.production=0;c.build=b;c.autoPick=0;}return true;}
            if(current<0){if(building)c.buildingProject=b;else{c.build=b;c.autoPick=0;}}else queue.Add(b);return true;
        }
        public bool RemoveLastProject(City c,bool building){if(c==null)return false;var queue=building?c.buildingQueue:c.queue;
            if(queue.Count>0){queue.RemoveAt(queue.Count-1);return true;}
            if(building){if(c.buildingProject<0)return false;c.buildingProject=-1;c.buildingProduction=0;}else{if(c.build<0)return false;c.build=-1;c.production=0;c.autoPick=0;}return true;}
        public void SkipTurn(Unit u){if(u==null||!units.Contains(u)||u.owner!=0||result!="")return;CancelOrder(u);u.fortified=false;u.moves=0;}
        public static string StackLabel(IEnumerable<Unit> source){var stack=source.ToList();if(stack.Count==0)return "";if(stack.GroupBy(u=>u.owner).Any(g=>g.Select(u=>u.type).Distinct().Count()>1))return "";return stack.Count>1?"Stack":UnitNames[stack[0].type];}
        public List<int> AvailableTech(int owner=0){return Enumerable.Range(0,TechnologyCatalog.Count).Where(i=>TechnologyCatalog.Active[i]&&!nations[owner].tech[i]&&Requirements[i].All(j=>nations[owner].tech[j])).ToList();}
        // Base cost scaled by game speed; a fifth cheaper (rounded down) once two civilisations this one has met know it (design).
        // Stage 8 pacing: the design's cost (20 x e^2 + 5 x e x i) scaled per era, in percent, so a standard game meets the
        // design's targets (eras complete around turns 40, 80, 125, 170 and 210; Transcendence around 230). Measured with
        // headless rival games; see IMPLEMENTATION-STATUS.md.
        // Doubled at the owner's request, 6 Nov 2026 (was 150, 190, 280, 400, 420, 420).
        // Raised again with the shorter tree (owner request, 6 Nov 2026): every age's six technologies now hold the whole age's research.
        public static readonly int[] ResearchPace={500,800,1300,1900,2200,2400};
        // A fifth off when two civilisations you know have it; dearer with size (SizeTechPercent, Statecraft.cs).
        public bool WidelyKnown(int t,int owner){return owner>=0&&owner<civCount&&Enumerable.Range(0,civCount).Count(o=>o!=owner&&HasContact(owner,o)&&nations[o].tech[t])>=2;}
        public int ResearchCost(int t,int owner=0){int cost=TechCosts[t]*ResearchPace[TechnologyCatalog.Eras[t]]/100*(speed==0?1:speed==2?3:2)/(modernRules?3:2);if(WidelyKnown(t,owner))cost-=cost/5;if(statecraft)cost+=cost*SizeTechPercent(owner)/100;return DifficultyResearch(owner,cost);}
        public void SelectResearch(int t){if(!AvailableTech().Contains(t))return;nations[0].progress[research<0?0:research]=science;research=t;nations[0].research=t;science=nations[0].progress[t];}
        public void CancelOrder(Unit u){if(u==null)return;u.exploring=false;u.recover=false;u.sentry=false;u.hasOrder=false;u.job=0;u.jobTurns=0;u.nextJob=0;}
        public int[] PeaceOwners(Unit u,int x,int y){if(u==null||!VisibleTo(u.owner,x,y))return new int[0];var owners=units.Where(a=>a.x==x&&a.y==y).Select(a=>a.owner).Concat(cities.Where(a=>a.x==x&&a.y==y).Select(a=>a.owner));var t=At(x,y);if(t!=null&&t.owner>=0&&!CanEnter(u.owner,t))owners=owners.Concat(new[]{t.owner});return owners.Where(a=>a!=u.owner&&!AtWar(u.owner,a)).Distinct().ToArray();}
        // Horsemen ignore the forest slowdown (design); Scouts already move freely.
        // Ice sheets and glaciers can be crossed, but each step takes a unit's whole move.
        public int StepCost(Unit u,int x,int y,Tile t){if(IsNaval(u.type))return 2;if(t.terrain==14||t.terrain==15)return Math.Max(4,Moves[u.type]);var from=At(x,y);
            // A road through woodland is only a trail: combat units get no road speed on it (owner request).
            bool roadStep=Paved(from)&&Paved(t)&&!(Power[u.type]>0&&(Forested(from.terrain)||Forested(t.terrain)))&&!FordsRiver(u.owner,from,t);
            return roadStep?1:t.blight>0&&TroddenDown(t)&&(u.owner!=0||Visible(t.x,t.y))||u.type==3||KingdomEasyStep(u,t)?2:(u.type==8||u.type==StagRiderUnit||u.type==WildHuntUnit||u.type==WolfRiderUnit)&&Wooded(t.terrain)?2:u.type==WolfRiderUnit&&t.terrain==2?2:(RoughGround(t)?Math.Min(3,MaxMoves(u)):2);}// a slow people can still manage one step a turn on rough land
        // How many soldiers of one people a tile holds (owner, 1 Jan 2027, on Claude's and ChatGPT's advice; six everywhere before):
        // three on open ground, four in a fort, five in a town or colony of their own; three warships at sea. Two civilians beside them
        // and any number of workers. A city's own people can always shelter inside it. Soldiers aboard ships are not counted (Cargo).
        // Nobody is turned out of a tile that held more when an older game was saved: it only takes no more in until there is room.
        public const int OpenStack=3,FortStack=4,TownStack=5,ShipStack=3,CivilianStack=2;
        public int SoldierRoom(int owner,int x,int y){var t=At(x,y);if(t==null)return OpenStack;foreach(var c in cities)if(c.owner==owner&&c.x==t.x&&c.y==t.y)return TownStack;if(colonies!=null)foreach(var c in colonies)if(c.owner==owner&&c.x==t.x&&c.y==t.y)return TownStack;return t.fort?FortStack:OpenStack;}
        // Soldiers that travel with this one: a route keeps clear of a tile with room for only some of them, where it can.
        int StackSoldiers(Unit u){if(u.stack==0)return 0;int n=0;foreach(var a in units)if(a.stack==u.stack&&a.owner==u.owner&&a.x==u.x&&a.y==u.y&&Power[a.type]>0&&!IsNaval(a.type))n++;return Power[u.type]>0&&n<2?0:n;}
        bool WholeStackFits(Unit u,int soldiers,Tile t){if(soldiers<1||IsWater(t.terrain))return true;int n=0;foreach(var a in units)if(a.owner==u.owner&&a.x==t.x&&a.y==t.y&&Power[a.type]>0&&!IsNaval(a.type))n++;return n+soldiers<=SoldierRoom(u.owner,t.x,t.y);}
        const int SplitDetour=12;
        bool Capacity(Unit u,int x,int y){if(IsNaval(u.type))return units.Count(a=>a.id!=u.id&&a.owner==u.owner&&IsNaval(a.type)&&a.x==x&&a.y==y)<ShipStack;var at=At(x,y);if(at!=null&&IsWater(at.terrain))return true;if(u.type==1)return true;if(Power[u.type]==0&&cities.Any(c=>c.owner==u.owner&&c.x==x&&c.y==y))return true;return units.Count(a=>a.type!=1&&!IsNaval(a.type)&&a.id!=u.id&&a.owner==u.owner&&a.x==x&&a.y==y&&(Power[a.type]>0)==(Power[u.type]>0))<(Power[u.type]>0?SoldierRoom(u.owner,x,y):CivilianStack);}
        [NonSerialized] int[] routeDist,routePrev,routeSeq; [NonSerialized] Tile routeScratch;
        // Regions a land unit can walk between (water, reefs, lakes and peaks separate them; polar ice joins them, as it is
        // passable). Rebuilt only when the terrain fingerprint changes, which in play means once per map.
        [NonSerialized] int[] walkRegion;[NonSerialized] long walkPrint;
        int WalkRegion(int cell)
        {
            long print=tiles.Length;for(int i=0;i<tiles.Length;i++)print=print*31+(IsImpassable(tiles[i].terrain)?1:2);
            if(walkRegion==null||walkRegion.Length!=tiles.Length||print!=walkPrint)
            {
                walkPrint=print;
                walkRegion=new int[tiles.Length];int next=1;var queue=new Queue<int>();
                for(int i=0;i<tiles.Length;i++)
                {
                    if(walkRegion[i]!=0||IsImpassable(tiles[i].terrain))continue;walkRegion[i]=next;queue.Enqueue(i);
                    while(queue.Count>0){int k=queue.Dequeue();var t=tiles[k];for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var nb=Step(t.x,t.y,dx,dy);if(nb==null)continue;int j=nb.y*Width+nb.x;if(walkRegion[j]==0&&!IsImpassable(nb.terrain)){walkRegion[j]=next;queue.Enqueue(j);}}}
                    next++;
                }
            }
            return walkRegion[cell];
        }
        static void HeapPush(List<long> h,long v){h.Add(v);int i=h.Count-1;while(i>0){int p=(i-1)/2;if(h[p]<=h[i])break;long tmp=h[p];h[p]=h[i];h[i]=tmp;i=p;}}
        static long HeapPop(List<long> h){long top=h[0];int last=h.Count-1;h[0]=h[last];h.RemoveAt(last);int i=0,n=h.Count;while(true){int l=2*i+1,r=l+1,m=i;if(l<n&&h[l]<h[m])m=l;if(r<n&&h[r]<h[m])m=r;if(m==i)break;long tmp=h[m];h[m]=h[i];h[i]=tmp;i=m;}return top;}
        // Cheapest route by movement cost: A* with the tile distance times the cheapest possible step as its estimate (never
        // more than the real remaining cost, so the route found is still the cheapest), a heap and reusable arrays.
        // ignoreUnits: plan as if no units stood in the way (used to tell a jam that will clear from a route that does not exist).
        // Stage 8 speed: rival land units give up at once when the goal lies on land they cannot reach over land.
        // However big the world, one search stops here; this keeps a hopeless route to a fraction of a second.
        const int MaxRouteSearch=50000;
        public List<Tile> Route(Unit u,int x,int y,bool ignoreUnits=false)
        {
            var path=new List<Tile>();var goal=At(x,y);if(u==null||goal==null)return path;
            x=goal.x;y=goal.y;
            if(nations[u.owner].known[y*Width+x]&&!Passable(u,goal,u.owner==0?KnownTerrain(goal):goal.terrain))return path;
            int n=tiles.Length,start=u.y*Width+u.x,end=y*Width+x,expanded=0;
            if(u.owner!=0&&!IsNaval(u.type)&&!IsWater(goal.terrain)&&WalkRegion(start)!=WalkRegion(end))return path;
            if(routeDist==null||routeDist.Length!=n){routeDist=new int[n];routePrev=new int[n];routeSeq=new int[n];for(int k=0;k<n;k++){routeDist[k]=int.MaxValue;routePrev[k]=-1;routeSeq[k]=-1;}}
            if(routeScratch==null)routeScratch=new Tile();
            var dist=routeDist;var prev=routePrev;var seqOf=routeSeq;var touched=new List<int>();var seqNode=new List<int>();var heap=new List<long>();
            int minStep=IsNaval(u.type)?2:1,together=IsNaval(u.type)?0:StackSoldiers(u);
            // Rivals search straight towards the goal (an ordinary step costs 2), which looks at far fewer tiles than the exact search
            // the player's units use, at the price of a path that may not be quite the shortest.
            // The player's short journeys get the exact best path; long ones search straight too, or a big map takes seconds.
            int greed=!IsNaval(u.type)&&(u.owner!=0||Distance(u.x,u.y,x,y)>30)?2:1;Func<int,int> estimate=i=>Distance(tiles[i].x,tiles[i].y,x,y)*minStep*greed;
            // Rivals do not chase detours longer than three times the direct cost (plus a margin); their fallbacks take over.
            int limit=u.owner==0?int.MaxValue:estimate(start)/greed*3*2+40;
            var foreign=new HashSet<int>();var mine=new HashSet<int>();foreach(var a in units){int cell=a.y*Width+a.x;if(a.owner!=u.owner)foreign.Add(cell);else if(a.id!=u.id)mine.Add(cell);}if(wildlife&&animals!=null)foreach(var beast in animals)foreign.Add(beast.y*Width+beast.x);if(barbarians){if(raiders!=null)foreach(var rd in raiders)foreign.Add(rd.y*Width+rd.x);if(camps!=null)foreach(var cp in camps)foreign.Add(cp.y*Width+cp.x);}
            // A tile the unit cannot fit on can never be reached: asking the whole map first froze the game for seconds at a time.
            if(!ignoreUnits&&start!=end&&mine.Contains(end)&&!Capacity(u,x,y))return path;
            // A goal walled in by units (a besieged city, a full tile behind a blocked pass) can never be reached, and finding that out
            // by searching outwards from the unit meant looking at the whole map: over a second a unit, every turn (hundred-game
            // run, 12 Dec 2026). A short look outwards from the goal by the same rules settles it first.
            if(!ignoreUnits&&start!=end&&GoalWalledIn(u,start,end,foreign,mine))return path;
            try
            {
                dist[start]=0;seqOf[start]=0;seqNode.Add(start);touched.Add(start);HeapPush(heap,(long)estimate(start)<<32);
                while(heap.Count>0)
                {
                    long key=HeapPop(heap);int current=seqNode[(int)(key&0xFFFFFFFFL)];
                    if((int)(key>>32)!=dist[current]+estimate(current))continue;
                    if(current==end)break;if(++expanded>MaxRouteSearch)break;
                    var from=tiles[current];
                    for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                    {
                        var t=Step(from.x,from.y,dx,dy);if(t==null||(dx==0&&dy==0))continue;
                        int next=t.y*Width+t.x;bool known=nations[u.owner].known[next];
                        Tile seenTile=t;if(known&&u.owner==0)seenTile=KnownTileInto(t,routeScratch);
                        // The player's unexplored tiles are assumed passable land (their real terrain is not known yet); the route is
                        // planned again before every step, so it bends or stops once the unit sees the water.
                        if(known&&!Passable(u,t,seenTile.terrain))continue;if(!known&&IsNaval(u.type))continue;if((known||u.owner!=0)&&!IsNaval(u.type)&&IsWater(seenTile.terrain)&&next!=end)continue;if(roadPlanning&&known&&t.blight>0&&!seenTile.road&&HushSiteReason(u.owner,t)!="")continue;if(roadPlanning&&known&&t.oldSite>0&&!seenTile.road)continue;/* a road goes round the ruins of the old world */
                        bool visible=VisibleTo(u.owner,t.x,t.y);
                        // Your own units plan round other units only where those stand close by (12 Dec 2026): far ones will have moved
                        // before you arrive, and treating them as walls made a blocked order search the whole map every turn.
                        bool unitsCount=!ignoreUnits&&(u.owner!=0||Distance(u.x,u.y,t.x,t.y)<=RouteUnitSight);
                        if(visible&&next!=end&&(!CanEnter(u.owner,t)||unitsCount&&foreign.Contains(next)))continue;
                        if(unitsCount&&mine.Contains(next)&&!Capacity(u,t.x,t.y))continue;
                        if(known&&t.blight>0&&HushTooWeak(u,from,t))continue;
                        int cost=dist[current]+(known?StepCost(u,from.x,from.y,seenTile)+(seenTile.terrain==17&&!IsNaval(u.type)&&MagmaBurn(u,seenTile,true)>0?VolcanoDetour:0)+(t.blight>0?HushDetour(u,t):0):2)+(together>0&&unitsCount&&next!=end&&mine.Contains(next)&&!WholeStackFits(u,together,t)?SplitDetour:0);
                        if(cost>=dist[next]||cost+estimate(next)>limit)continue;
                        dist[next]=cost;prev[next]=current;
                        if(seqOf[next]<0){seqOf[next]=seqNode.Count;seqNode.Add(next);touched.Add(next);}
                        HeapPush(heap,((long)(cost+estimate(next))<<32)|(long)seqOf[next]);
                    }
                }
                if(start!=end&&prev[end]>=0){for(int i=end;i!=start;i=prev[i])path.Add(tiles[i]);path.Reverse();}
            }
            finally{foreach(int index in touched){dist[index]=int.MaxValue;prev[index]=-1;seqOf[index]=-1;}}
            return path;
        }
        // Orders find their own way: a destination that cannot be entered (a peaceful border, another civilisation's unit, a full
        // stack) is replaced by the nearest reachable tile beside it; a path jammed only by units waits for the next turn; an
        // order ends only when there is no way there at all (owner request).
        [NonSerialized] List<Tile> orderPlan;[NonSerialized] int orderPlanX,orderPlanY;
        public bool Order(Unit u,int x,int y){if(u==null||result!="")return false;orderPlan=null;CancelOrder(u);if(u.stack!=0)foreach(var m in StackOf(u))if(m!=u)CancelOrder(m);u.fortified=false;if(u.x==x&&u.y==y)return true;var goal=At(x,y);if(goal==null)return false;
            var firstPlan=Route(u,x,y);if(firstPlan.Count>0&&u.owner!=0){orderPlan=firstPlan;orderPlanX=x;orderPlanY=y;}
            if(firstPlan.Count==0&&Route(u,x,y,true).Count==0){var near=NearestReachableBeside(u,goal)??(IsNaval(u.type)||u.owner!=0?null:NearestLandToward(u,goal));if(near==null)return false;x=near.x;y=near.y;if(u.x==x&&u.y==y)return true;}
            u.destinationX=x;u.destinationY=y;u.hasOrder=true;ContinueOrder(u);return true;}
        // A land unit sent out over water (owner request): head for the reachable land tile closest to the goal, usually the
        // coast facing it. Only the unit's own map knowledge is used; unexplored tiles count as land until seen.
        Tile NearestLandToward(Unit u,Tile goal)
        {
            var known=nations[u.owner].known;int tries=0;
            foreach(var t in tiles.Where(t=>Distance(t.x,t.y,goal.x,goal.y)<=16&&(!known[t.y*Width+t.x]||!IsWater(u.owner==0&&!Visible(t.x,t.y)?KnownTerrain(t):t.terrain)))
                .OrderBy(t=>Distance(t.x,t.y,goal.x,goal.y)).ThenBy(t=>Distance(t.x,t.y,u.x,u.y)))
            {
                if(t.x==u.x&&t.y==u.y)return t;
                if(++tries>6)break;
                if(Route(u,t.x,t.y).Count>0)return t;
            }
            return null;
        }
        Tile NearestReachableBeside(Unit u,Tile goal)
        {
            // Tiles touching the destination first; a ring further out only when none of those can be reached.
            for(int ring=1;ring<=2;ring++)
            {
                var options=new List<Tile>();
                for(int dy=-ring;dy<=ring;dy++)for(int dx=-ring;dx<=ring;dx++)
                {
                    if(Math.Max(Math.Abs(dx),Math.Abs(dy))!=ring)continue;var t=StepIn(goal.x,goal.y,dx,dy,ring);if(t==null)continue;
                    int terrain=u.owner==0&&!Visible(t.x,t.y)?KnownTerrain(t):t.terrain;
                    if(!Passable(u,t,terrain)||!CanEnter(u.owner,t)||units.Any(a=>a.owner!=u.owner&&a.x==t.x&&a.y==t.y)||!Capacity(u,t.x,t.y))continue;
                    if(t.x==u.x&&t.y==u.y)return t;
                    options.Add(t);
                }
                // The nearest that can be walked to; there is no need to work out a route to every one.
                foreach(var t in options.OrderBy(a=>Distance(u.x,u.y,a.x,a.y)).Take(4))if(Route(u,t.x,t.y).Count>0)return t;
            }
            return null;
        }
        // A standing order whose way is blocked by other units waits this many turns, then stops with a note (12 Dec 2026: the
        // hundred-game run found six such units searching the whole map twice each every turn, 4.4 s of a 4.6 s End Turn).
        public const int OrderWaitTurns=4,RouteUnitSight=6;
        // The largest city a save may hold. Nothing stops a city growing, and a rival's reached 42 in the hundred-game run, which the old
        // limit of 40 would have refused to load.
        public const int MaxCitySize=400;
        const int PocketLimit=160;
        // True when the tiles from which the goal can be entered form a small closed pocket that does not hold the unit.
        bool GoalWalledIn(Unit u,int start,int end,HashSet<int> foreign,HashSet<int> mine){
            var seen=new HashSet<int>{end};var queue=new Queue<int>();queue.Enqueue(end);bool naval=IsNaval(u.type);
            while(queue.Count>0){
                if(seen.Count>PocketLimit)return false;var from=tiles[queue.Dequeue()];
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
                    var t=Step(from.x,from.y,dx,dy);if(t==null||(dx==0&&dy==0))continue;int next=t.y*Width+t.x;if(next==start)return false;if(seen.Contains(next))continue;
                    bool known=nations[u.owner].known[next];int terrain=known&&u.owner==0?KnownTerrain(t):t.terrain;
                    if(known&&!Passable(u,t,terrain))continue;if(!known&&naval)continue;if((known||u.owner!=0)&&!naval&&IsWater(terrain))continue;
                    bool unitsCount=u.owner!=0||Distance(u.x,u.y,t.x,t.y)<=RouteUnitSight;
                    if(VisibleTo(u.owner,t.x,t.y)&&(!CanEnter(u.owner,t)||unitsCount&&foreign.Contains(next)))continue;
                    if(unitsCount&&mine.Contains(next)&&!Capacity(u,t.x,t.y))continue;
                    seen.Add(next);queue.Enqueue(next);}
            }
            return true;
        }
        // A captured city keeps nothing of what its last owner paid towards work under way (review, 12 Dec 2026): the new owner
        // neither inherits a paid building nor is refunded another people's gold, timber and stone.
        void DiscardPayments(City c){c.paidFor=-1;c.paidGold=0;c.paidTimber=0;c.paidStone=0;c.unitMatFor=0;c.unitTimber=0;c.unitStone=0;}
        public void ContinueOrder(Unit u){
            int retargets=0;
            // A rival follows the path it worked out, and only searches again when it runs out; this was most of a late turn.
            List<Tile> plan=orderPlan;int planX=orderPlanX,planY=orderPlanY,planAt=0;orderPlan=null;
            for(int guard=0;guard<40&&u.hasOrder&&units.Contains(u)&&result=="";guard++){
                if(u.x==u.destinationX&&u.y==u.destinationY){u.hasOrder=false;break;}
                if(u.moves==0)break;
                var dest=At(u.destinationX,u.destinationY);
                if(dest!=null&&VisibleTo(u.owner,dest.x,dest.y)&&(PeaceOwners(u,dest.x,dest.y).Length>0||!CanEnter(u.owner,dest)||!Capacity(u,dest.x,dest.y)))
                {
                    var near=NearestReachableBeside(u,dest);
                    if(near==null){u.hasOrder=false;if(u.owner==0)Note("Order stopped: nowhere reachable near the destination.");break;}
                    u.destinationX=near.x;u.destinationY=near.y;if(++retargets>1)break;continue;
                }
                Tile t=null;
                if(plan!=null&&u.owner!=0&&planX==u.destinationX&&planY==u.destinationY&&planAt<plan.Count&&Distance(u.x,u.y,plan[planAt].x,plan[planAt].y)==1)t=plan[planAt++];
                else{
                var p=Route(u,u.destinationX,u.destinationY);
                if(p.Count==0){if(Route(u,u.destinationX,u.destinationY,true).Count>0){if(u.owner==0&&++u.blockedTurns>=OrderWaitTurns){u.hasOrder=false;u.blockedTurns=0;Note(UnitNames[u.type]+" stopped: other units have blocked the way for "+OrderWaitTurns+" turns.");}break;}
                    // Land units heading into unexplored water keep going to the shore facing their goal, then stop there.
                    if(u.owner==0&&!IsNaval(u.type)&&dest!=null&&retargets==0){var shore=NearestLandToward(u,dest);if(shore!=null&&!(shore.x==u.destinationX&&shore.y==u.destinationY)&&!(shore.x==u.x&&shore.y==u.y)){u.destinationX=shore.x;u.destinationY=shore.y;retargets++;continue;}
                        if(shore!=null&&shore.x==u.x&&shore.y==u.y){u.hasOrder=false;if(u.owner==0)Note(UnitNames[u.type]+" reached the coast; the way on is water.");break;}}
                    u.hasOrder=false;if(u.owner==0)Note("Order stopped: no route to the destination.");break;}
                t=p[0];if(u.owner!=0){plan=p;planX=u.destinationX;planY=u.destinationY;planAt=1;}
                }
                if(u.moves<StepCost(u,u.x,u.y,t))break;
                if(!Move(u,t.x,t.y))break;u.blockedTurns=0;
            }
        }
        // Attack or Defence plus rank; a defender adds terrain, fortified +1, fort +1, walls +2, and a Spearman +2 against mounted
        // units. Unpaid upkeep costs 1 point.
        public int Strength(Unit u,Unit enemy,bool defending){int s=(defending?Defence[u.type]:Attack[u.type])+u.promotion+ArmsStrength(u,defending)+HomeStrength(u,enemy,defending)+(u.shortSupply&&!defending&&nationalForces?-1:0)+GearBonus(u)+DimensionStrength(u,defending)+ColonyStrength(u,defending)+RaceStrength(u,enemy,defending);if(defending){if(AgainstMounted(u.type)&&enemy!=null&&Mounted(enemy.type))s+=2;var t=At(u.x,u.y);s+=TerrainDefence(t.terrain);if(t.fort)s+=1;if(u.fortified&&!KingdomNoFortify(u))s+=1;if(cities.Any(c=>c.x==u.x&&c.y==u.y&&c.walls))s+=2;if(HasEdict(u.owner,2,0))s+=1;if(HasTrait(u.owner,TraitStalwart)&&At(u.x,u.y).owner==u.owner)s+=1;}else if(enemy!=null&&Mounted(u.type)&&HasTrait(u.owner,TraitHorseLords))s+=1;s+=CivStrength(u,enemy,defending);if(nations[u.owner].arrears>0)s--;return Math.Max(0,s);}
        // The defender that fights: highest defence, then most health. Only it takes damage and only it can die.
        public Unit BestDefender(Unit attacker,int x,int y){var on=At(x,y);bool atSea=on!=null&&IsWater(on.terrain);return units.Where(e=>e.owner!=attacker.owner&&e.x==x&&e.y==y).OrderByDescending(e=>!atSea&&Power[e.type]>0).ThenByDescending(e=>Strength(e,attacker,true)).ThenByDescending(e=>e.hp).ThenBy(e=>e.id).FirstOrDefault();}
        // Exact result of one exchange: damage to the defender and to the attacker (ranged attackers take none).
        // Exact result of one exchange: damage to the defender and to the attacker (ranged attackers take none). The attacker is its whole
        // attack group (a stack fights at its combined strength and shares the damage; a lone unit keeps half its movement, Skirmish); a defender in its
        // city counts three times over, or twice when the attacker stands on a hill, but always three times when the city is on a hill.
        public void Exchange(Unit attacker,Unit defender,out int dealt,out int taken){var group=IsRanged(attacker.type)?new List<Unit>{attacker}:AttackGroup(attacker,defender.x,defender.y);int a=GroupAttack(group,defender),d=Strength(defender,attacker,true)*CityRatio(attacker,defender);dealt=Damage(a,d);taken=IsRanged(attacker.type)?0:Damage(d,a);}
        bool MoveStep(Unit u,int x,int y){garrisonEpoch++;if(result!=""||u==null||!units.Contains(u)||u.refitting)return false;var t=At(x,y);if(t==null)return false;x=t.x;y=t.y;if(Distance(u.x,u.y,x,y)!=1)return false;if(t==null||!Passable(u,t,t.terrain)||!CanEnter(u.owner,t)||!Capacity(u,x,y))return false;if(t.blight>0&&HushTooWeak(u,At(u.x,u.y),t)){if(u.owner==0)NoteAt(u,"Your "+UnitName(u)+" is too weak to go further into the sick land; it can only turn back.");u.hasOrder=false;return false;}var cargo=IsNaval(u.type)?Cargo(u):null;int cost=StepCost(u,u.x,u.y,t);if(u.moves<cost)return false;List<Unit> mates=null;if(u.stack!=0){mates=StackOf(u).Where(a=>a!=u&&!a.unfed&&!a.refitting).ToList();foreach(var m in mates)if(m.moves<StepCost(m,u.x,u.y,t))return false;if(t.blight>0)foreach(var m in mates)if(HushTooWeak(m,At(u.x,u.y),t)){if(u.owner==0)NoteAt(u,"One of the group, your "+UnitName(m)+", is too weak to go further into the sick land.");u.hasOrder=false;return false;}
                }{var beast=wildlife?AnimalAt(x,y):null;if(beast!=null)return FightAnimal(u,beast);}if(barbarians){var raider=RaiderAt(x,y);if(raider!=null)return FightRaider(u,raider);var camp=CampAt(x,y);if(camp!=null)return AttackCamp(u,camp);}var enemies=units.Where(a=>a.owner!=u.owner&&a.x==x&&a.y==y).ToList();var c=cities.Find(a=>a.owner!=u.owner&&a.x==x&&a.y==y);
            if(enemies.Count>0||c!=null){if(Power[u.type]==0||enemies.Any(a=>!AtWar(u.owner,a.owner))||(c!=null&&!AtWar(u.owner,c.owner)))return false;if(enemies.Count>0){var e=BestDefender(u,x,y);var group=AttackGroup(u,x,y);int movesBefore=u.moves;int dealt,taken;Exchange(u,e,out dealt,out taken);LogStrike(u,e.x,e.y);StudyFight(u,e);e.hp-=dealt;ShareDamage(group,taken);foreach(var m in group)m.struck=turn+1;KingdomStruck(u,e);foreach(var m in group){m.moves=0;m.fortified=false;}if(group.Count==1&&u.hp>0)u.moves=KingdomAfterStrike(u,movesBefore,SkirmishMoves(movesBefore));RecordBattle(x,y,(e.hp<=0?1:0)+group.Count(m=>m.hp<=0),u.owner,e.owner);WarLosses(u.owner,e.owner,group.Count(m=>m.hp<=0),e.hp<=0?1:0);foreach(var m in group)Wear(m);Wear(e);if(e.hp<=0&&u.hp>0)Victory(u);if(u.hp<=0&&e.hp>0){Victory(e);KingdomSank(e,u);}if(u.owner==0||e.owner==0)Note(UnitNames[u.type]+" battles "+UnitNames[e.type]+".");units.RemoveAll(a=>a.hp<=0);DrownStranded();if(u.hp<=0||enemies.Any(a=>a.hp>0)){UpdatePortLinks();CheckVictory();return true;}}
                if(c!=null){if(IsRanged(u.type)){u.moves=0;CheckVictory();return true;}DiplomacyOnCapture(u.owner,c.owner,c);LoseProjectCity(c);StudyCapture(c,c.owner,u.owner,nations[c.owner].capital==c.id);CityCaptured(c,c.owner,u.owner);c.owner=u.owner;c.occupation=4;c.pop=Math.Max(1,c.pop-1);NormaliseSpecialists(c);c.queue.Clear();c.build=-1;c.production=0;c.buildingQueue.Clear();c.buildingProject=-1;c.buildingProduction=0;DiscardPayments(c);c.walls=false;RebuildTerritory();if(u.owner==0||Visible(x,y)||Known(u.owner))Note(u.owner==0?c.name+" occupied for 4 turns.":c.name+" has been taken by "+NationName(u.owner)+".");}}
            // Those the tile has no room for stay behind and leave the stack (a city shelters more civilians than open land). Told apart only
            // now, when any fight is over: a stack of four in a fort strikes as four, and a town just taken has a town's room.
            if(mates!=null){mates.RemoveAll(m=>!units.Contains(m));var left=mates.Except(FitMates(u,mates,x,y)).ToList();if(left.Count>0){foreach(var m in left){m.stack=0;mates.Remove(m);}if(u.owner==0)Note(left.Count+(left.Count==1?" unit stayed":" units stayed")+" behind: there is no room for the whole stack on that tile.");}}
            if(mates!=null)foreach(var m in mates){int mateCost=StepCost(m,u.x,u.y,t);LogStep(m,x,y);m.x=x;m.y=y;m.moves=Math.Max(0,m.moves-mateCost);m.fortified=false;if(m.job>0)CancelOrder(m);VolcanoBurn(m,true);if(t.blight>0)HushEnter(m);}
            LogStep(u,x,y);u.x=x;u.y=y;ClearDenUnder(u,x,y);if(mates!=null)foreach(var mate in mates)ClearDenUnder(mate,x,y);u.moves=Math.Max(0,u.moves-cost);u.fortified=false;if(cargo!=null)CarryCargo(cargo,x,y);VolcanoBurn(u,true);if(t.blight>0)HushEnter(u);if(u.hp<=0){networks=null;if(u.owner==0)RevealAfterMove(u.owner,x,y);CheckVictory();return true;}VisitVillage(u);ExploreRuin(u);GatewayTravel(u);
            // A people behind the locked gates touches nothing the player can see, and only its own roads and ports.
            if(ShutAway(u.owner)){if(networks!=null&&u.owner<networks.Length)networks[u.owner]=null;RevealOne(u.owner,false);return true;}
            // A rival's plain march changes only what that unit sees and its own roads; the rest is refreshed each turn, or when a fight or capture changes it.
            // A unit of a people at war may have stepped onto, or off, an enemy's road or beside its coastal town: every network is asked again.
            if(u.owner!=0&&enemies.Count==0&&c==null){if(AtWarWithAnyone(u.owner))networks=null;else if(networks!=null&&u.owner<networks.Length)networks[u.owner]=null;SeeAround(u,t2=>LearnTile(u.owner,t2));FirstContacts(u.owner);return true;}
            networks=null;UpdatePortLinks();RevealAfterMove(u.owner,x,y);CheckVictory();return true;}
        public List<Unit> RangedTargets(Unit u){return units.Where(e=>e.owner!=u.owner&&AtWar(u.owner,e.owner)&&Distance(u.x,u.y,e.x,e.y)<=2&&VisibleTo(u.owner,e.x,e.y)).ToList();}
        public bool Ranged(Unit u,int targetId){if(u==null||result!=""||u.moves<=0||u.refitting||!IsRanged(u.type))return false;var picked=RangedTargets(u).Find(a=>a.id==targetId);if(picked==null)return false;var e=BestDefender(u,picked.x,picked.y);int dx=Math.Sign(DeltaX(u.x,e.x)),dy=Math.Sign(e.y-u.y);var mid=hexGrid?StepToward(u.x,u.y,e.x,e.y):Step(u.x,u.y,dx,dy);if(Distance(u.x,u.y,e.x,e.y)>1&&mid!=null&&(Wooded(mid.terrain)||mid.terrain==5))return false;var city=cities.Find(c=>c.x==e.x&&c.y==e.y&&c.owner==e.owner);if(IsSiege(u.type)&&city!=null&&city.walls){city.walls=false;if(u.owner==0||e.owner==0||Visible(e.x,e.y))Note("City walls breached.");}else{int dealt,taken;Exchange(u,e,out dealt,out taken);LogStrike(u,e.x,e.y);StudyFight(u,e);e.hp-=dealt;KingdomStruck(u,e);}u.moves=KingdomAfterShot(u,u.moves);if(e.hp<=0){Victory(u);WarLosses(u.owner,e.owner,0,1);}units.RemoveAll(a=>a.hp<=0);DrownStranded();CheckVictory();return true;}
        // Healing (CORE-DESIGN-16BIT.md): 1 a turn in the open, 2 fortified, 3 in your own city, full with a Barracks there.
        // Hospital (+2 in its city) and an adjacent Medic (+2) are existing extras kept on top. Units heal only if they did not move.
        public int HealAmount(Unit u){var city=cities.Find(c=>c.owner==u.owner&&c.x==u.x&&c.y==u.y);if(city!=null&&HasBuilding(city,32))return 10;int heal=city!=null?3:u.fortified?2:1;if(city!=null&&HasBuilding(city,35))heal+=2;if(units.Any(a=>a.owner==u.owner&&a.type==MistSingerUnit&&a.id!=u.id&&Distance(a.x,a.y,u.x,u.y)<=1)&&At(u.x,u.y).owner==u.owner)heal+=1;if(units.Any(a=>a.owner==u.owner&&IsHealer(a.type)&&a.id!=u.id&&Distance(a.x,a.y,u.x,u.y)<=1))heal+=2;return heal+KingdomHeal(u);}
        // Ranks come from victories: 2 make a Veteran (+1 strength), 5 an Elite (+2). promotion holds the rank and is added to strength.
        public static readonly string[] RankNames={"Regular","Veteran","Elite"};
        public static int RankFor(int victories){return victories>=5?2:victories>=2?1:0;}
        public void Victory(Unit u){u.victories++;BattleEraScore(u.owner);int rank=RankFor(u.victories);if(rank<=u.promotion)return;u.promotion=rank;if(u.owner==0)Note(UnitNames[u.type]+" is now "+RankNames[rank]+" (+"+rank+" strength).");}
        public static string RankText(Unit u){return RankNames[Math.Max(0,Math.Min(2,u.promotion))]+" | Victories "+u.victories+(u.promotion<2?" (next rank at "+(u.promotion==0?2:5)+")":"");}
        public static int UpgradeOf(int type){switch(type){case 2:return SwordsmanUnit;case SwordsmanUnit:return MusketeerUnit;case 7:return PikemanUnit;case PikemanUnit:return MusketeerUnit;case 4:return CrossbowmanUnit;case CrossbowmanUnit:return MusketeerUnit;case MusketeerUnit:return 6;case 6:return InfantryUnit;case BombardUnit:case ForgeBombardUnit:return FieldArtilleryUnit;case CavalryUnit:case WarWagonUnit:return TankUnit;case FrigateUnit:return IroncladUnit;case IroncladUnit:return BattleshipUnit;case 8:return 5;case 5:return CavalryUnit;case 9:return TrebuchetUnit;case TrebuchetUnit:return BombardUnit;case WarGalleyUnit:return FrigateUnit;case GreenwoodBowUnit:case WarbandUnit:case BerserkerUnit:case HearthguardUnit:return MusketeerUnit;case WolfRiderUnit:return 5;default:return -1;}}
        public int UpgradeTarget(Unit u){if(u==null)return -1;int elite=EliteTarget(u);return elite>=0?elite:RefitTargetFor(u.owner,u.type);}
        // A soldier is off the training list once its replacement can really be trained (technology known, resource connected).
        public bool IsObsolete(int owner,int type){for(int c=UpgradeOf(type),guard=0;c>=0&&guard<10;c=UpgradeOf(c),guard++){int t=Fielded(owner,c);if(t<0||t==type)continue;if(IsRanged(type)&&!IsRanged(t))break;if(CanField(owner,t))return true;}return false;}
        public bool Upgrade(Unit u){if(nationalForces)return u!=null&&Refit(u.owner,u)=="";if(u==null||u.moves<=0)return false;int t=UpgradeTarget(u);if(t<0||!cities.Any(c=>c.owner==u.owner&&c.x==u.x&&c.y==u.y)||!nations[u.owner].tech[UnitTech[t]]||!HasResource(u.owner,UnitResource[t]))return false;int price=(UnitCosts[t]-UnitCosts[u.type])*2;if(u.owner==0)nations[0].gold=gold;if(nations[u.owner].gold<price)return false;nations[u.owner].gold-=price;if(u.owner==0)gold=nations[0].gold;u.type=t;u.moves=0;CancelOrder(u);return true;}
        public bool Improve(Unit u,bool farm){return StartJob(u,farm?2:1);}
        public string JobReason(Unit u,int job){if(u!=null&&At(u.x,u.y)!=null){string sick=HushSiteReason(u.owner,At(u.x,u.y));if(sick!="")return sick;}if(job==CampJob)return CampReason(u);if(u==null||u.type!=1||u.moves<=0)return "Worker needs movement.";var t=At(u.x,u.y);if(SeaOf(t)>0)return "The gateway stands in the water; nothing can be built here.";if((job==2||job==3)&&HillWoods(t))return "Clear the "+(t.woods==2?"jungle":"woods")+" from these hills first.";if(CityCentres().Contains(t.y*Width+t.x))return "Workers cannot develop the tile a city stands on.";if(t.oldSite>0)return OldSiteBlocks;if(job==HighwayRules.Job)return HighwayReason(u,t);if(job==1&&OldRoadHere(t))return OldRoadTaken(u.owner);if(Barren(t.terrain))return "Requires passable land free of polar ice.";if(job==1&&!HasTech(u.owner,"wheel"))return "Requires "+TechnologyCatalog.Called("wheel")+".";if(job==1)return !CanEnter(u.owner,t)?"Requires access to this territory.":t.road?"Road already built.":"";if(t.owner!=u.owner)return "Requires your territory.";if(job==5){if(!Wooded(t))return "No trees to clear.";if(Forested(t.terrain)&&!TerrainEditAllowed(t,ClearedAt(t)))return "Clearing these trees would spoil the setting of the gateway beside them.";return !HasTech(u.owner,"toolmaking")?"Requires "+TechnologyCatalog.Called("toolmaking")+".":"";}if((job==2||job==3)&&Wooded(t))return "Clear the trees first.";if(job==2){if(!HasTech(u.owner,"agriculture"))return "Requires "+TechnologyCatalog.Called("agriculture")+".";if(Desert(t)&&!t.farm&&!t.mine)return DesertFarmMissing(u.owner);return t.farm||t.mine||!Farmable(t.terrain)?"Tile cannot support a farm/pasture.":"";}if(job==3){if(!HasTech(u.owner,"mining"))return "Requires "+TechnologyCatalog.Called("mining")+".";return t.mine||t.farm||!(t.terrain==2||t.resource>0&&t.resource<ResourceRegistry.Count&&ResourceRegistry.Mined[t.resource]&&ResourceKnown(u.owner,t.resource))?"Requires hills or a mineral deposit.":"";}if(job==4)return !HasTech(u.owner,"engineering")?"Requires "+TechnologyCatalog.Called("engineering")+".":t.fort?"Fort already built.":"";return "Unknown job.";}
        // The technology a worker job needs, or "" when the civilisation has it: activity buttons stay listed but are greyed out
        // until then (owner request).
        public static readonly string[] JobNames={"","Road","Farm","Mine","Fort","Clear woodland","Timber or stone camp","Highway"};
        public string JobTechMissing(int owner,int job){if(job==HighwayRules.Job)return HighwayTechMissing(owner);string id=job==1?"wheel":job==2?"agriculture":job==3?"mining":job==4?"engineering":job==5||job==CampJob?"toolmaking":null;return id==null||HasTech(owner,id)?"":"Requires "+TechNames[TechnologyCatalog.Index(id)]+".";}
        // The same for a tile: desert waits for water to be brought to it.
        public string JobTechMissing(int owner,int job,Tile t){string why=JobTechMissing(owner,job);return why==""&&job==2&&Desert(t)?DesertFarmMissing(owner):why;}
        public int JobWork(Unit u,int job){var t=At(u.x,u.y);if(job==HighwayRules.Job)return HighwayRules.Work+(t.road?0:JobWork(u,1));return job==1?RoadWork(u.owner,t.owner,t.terrain):job==5?ClearingWork(u.owner):3;}
        static int RoadWork(int owner,int land,int terrain){return 2+(land==owner?0:terrain==2?2:1);}
        // Clearing woodland (owner request, 31 Oct): 6 worker-turns with Stone Tools, 4 with Bronze Working, 3 with Iron Working.
        public int ClearingWork(int owner){return HasTech(owner,"iron")?3:HasTech(owner,"bronze")?4:6;}
        // Woodland must be cleared (job 5, from Stone Tools; faster with Bronze and Iron Working) before a farm or mine: Forest and Jungle become
        // Grassland, Arctic forest becomes Arctic tundra, Mangrove becomes Bog. Roads can still be built through woodland.
        public static bool Forested(int terrain){return terrain==1||terrain==11||terrain==13||terrain==19;}
        public static int Cleared(int terrain){return terrain==13?8:terrain==19?9:0;}
        // In the Depths a cleared Bloodroot forest is Cinder plains proper (20), not the home world's grassland number under the same name,
        // which Cinder Husbandry would not know (review, 22 Dec 2026).
        public static int ClearedAt(Tile t){return t.realm==Infernal.Realm&&t.terrain==Infernal.Forest?Infernal.Plains:t.blight>0?Hushed.WhiteSea:Cleared(t.terrain);}
        public List<Unit> WorkerTeam(Unit u){return u==null?new List<Unit>():u.type!=1||u.workerGroup==0?new List<Unit>{u}:units.Where(a=>a.type==1&&a.owner==u.owner&&a.workerGroup==u.workerGroup&&a.x==u.x&&a.y==u.y).ToList();}
        public bool GroupWorkers(Unit u){if(u==null||u.type!=1)return false;var team=units.Where(a=>a.type==1&&a.owner==u.owner&&a.x==u.x&&a.y==u.y).ToList();if(team.Count<2)return false;foreach(var a in team){CancelOrder(a);a.fortified=false;a.workerGroup=u.id;}return true;}
        public void UngroupWorkers(Unit u){if(u==null||u.workerGroup==0)return;int group=u.workerGroup;foreach(var a in units.Where(a=>a.owner==u.owner&&a.workerGroup==group)){CancelOrder(a);a.workerGroup=0;}}
        public void CancelActivity(Unit u){foreach(var a in WorkerTeam(u)){CancelOrder(a);a.fortified=false;a.autoWork=false;a.roadOrder=false;a.connectOrder=false;a.connectCity=-1;a.connectGoal=-1;a.flee=0;}}
        // A farm or mine ordered where trees stand first clears them, then builds what was asked (owner request, 21 Nov 2026).
        public bool ClearsFirst(Unit u,int job){if(job==5||job==1||job==HighwayRules.Job||u==null)return false;var team=WorkerTeam(u);return team.Count>0&&team.All(a=>JobReason(a,job).StartsWith("Clear the"))&&team.All(a=>JobReason(a,5)=="");}
        public bool StartJob(Unit u,int job){var team=WorkerTeam(u);if(ClearsFirst(u,job)){if(!StartJob(u,5))return false;foreach(var a in team)a.nextJob=job;return true;}if(team.Count==0||team.Any(a=>JobReason(a,job)!=""))return false;int work=JobWork(u,job);foreach(var a in team){CancelOrder(a);a.fortified=false;a.job=job;a.jobTurns=work;a.moves=0;}return true;}
        public int JobTurnsRemaining(Unit u){if(u==null||u.job==0)return 0;int count=WorkerTeam(u).Count(a=>a.job==u.job);return (u.jobTurns+Math.Max(1,count)-1)/Math.Max(1,count);}
        static readonly string[] AutoJobs={"look for work","build a road","build a farm","build a mine","build a fort","clear the trees","set up a camp","build a highway"};
        public string Activity(Unit u){if(u.unfed)return "No food: cannot act";{var under=ShipUnder(u);if(under!=null)return u.landing?"Awake aboard the "+UnitNames[under.type]+": send it ashore":"Asleep aboard the "+UnitNames[under.type]+" until it offloads";}if(u.flee==1)return u.fleeEnemy?"Fleeing from enemy soldiers":"Fleeing from wild animals";if(u.flee==2)return "Going back to work";{var joinTown=u.connectOrder?cities.Find(c=>c.id==u.connectCity):null;if(joinTown!=null&&u.job==0)return u.connectGoal>=0?"Laying the road into "+joinTown.name:"Joining "+joinTown.name+" to the capital";}if(u.roadOrder&&u.job==0)return (u.roadHigh?"Highway":"Road")+" to "+u.roadX+", "+u.roadY;if(u.autoWork&&u.job>0)return "Auto-developing: "+new[]{"","building a road","building a farm","building a mine","building a fort","clearing the trees","setting up a camp","building a highway"}[u.job];if(u.autoWork)return u.hasOrder?"Auto-developing: on the way to "+AutoJobs[u.autoJob]:"Auto-developing: looking for work";if(u.exploring)return ExploreActivity(u);if(u.sentry)return "Sentry: watching for enemies";if(u.job>0)return new[]{"","Building road","Building farm / pasture","Building mine","Building fort","Clearing forest","Setting up a timber or stone camp","Building highway"}[u.job];if(u.hasOrder)return "Travelling to "+u.destinationX+", "+u.destinationY;if(u.fortified)return "Fortifying / healing";return u.moves==0?"Waiting for next turn":"Idle";}
        // The unit card asks this on every pass of every frame, so the answer is kept until something it depends on changes.
        long remainingKey=-1;string remainingText="";
        public string Remaining(Unit u){if(u.job>0){int left=JobTurnsRemaining(u);return left+(left==1?" turn":" turns")+" remaining";}if(!u.hasOrder)return "Turns remaining: —";long key;unchecked{key=turn;key=key*31+u.id;key=key*31+u.x;key=key*31+u.y;key=key*31+u.destinationX;key=key*31+u.destinationY;key=key*31+u.moves;key=key*31+units.Count;}if(key==remainingKey)return remainingText;remainingKey=key;remainingText=WorkOutRemaining(u);return remainingText;}
        string WorkOutRemaining(Unit u){var route=Route(u,u.destinationX,u.destinationY);if(route.Count==0)return "Route blocked";int turns=0,budget=u.moves,x=u.x,y=u.y;foreach(var t in route){int cost=StepCost(u,x,y,u.owner==0?KnownTile(t):t);if(cost>budget){turns++;budget=MaxMoves(u);}budget-=cost;x=t.x;y=t.y;}return "Approx. "+turns+(turns==1?" turn":" turns")+" remaining";}
        void ProcessJobs(int owner){
            var processed=new HashSet<int>();
            foreach(var u in units.Where(a=>a.owner==owner&&a.job>0&&!a.unfed).ToList()){
                if(!processed.Add(u.id))continue;
                var team=WorkerTeam(u).Where(a=>a.job==u.job).ToList();foreach(var a in team){processed.Add(a.id);a.moves=0;}
                var t=At(u.x,u.y);if(IsImpassable(t.terrain)||(u.job==1||u.job==CampJob?!CanEnter(owner,t):u.job==HighwayRules.Job&&t.owner<0?false:t.owner!=owner)){foreach(var a in team)CancelOrder(a);continue;}
                int job=u.job,remaining=Math.Max(0,team.Min(a=>a.jobTurns)-team.Count);
                // A bridge or fort goes only as far as its timber and stone reach, and is finished only with all of them installed.
                {int cell=t.y*Width+t.x,reach=JobReach(cell,job);if(reach>=0){int work=Math.Max(1,JobWork(u,job)),left=team.Min(a=>a.jobTurns),done=Math.Max(0,work-left);remaining=Math.Max(0,left-Math.Max(0,Math.Min(team.Count,reach-done)));}
                 if(remaining==0&&!JobMaterialsIn(owner,cell,job))remaining=1;if(remaining==0)JobFinished(owner,cell,job);}
                foreach(var a in team)a.jobTurns=remaining;
                if(remaining==0){if(job==CampJob)BuildCamp(owner,t);if(job==1||job==HighwayRules.Job){t.road=true;t.highway=job==1?0:owner+1;ResetRoadCount();}if(job==2)t.farm=true;if(job==3)t.mine=true;if(job==4)t.fort=true;if(job==5&&Wooded(t)){if(Forested(t.terrain)&&TerrainEditAllowed(t,ClearedAt(t)))t.terrain=ClearedAt(t);else t.cleared=true;t.farm=false;}foreach(var a in team)a.job=0;networks=null;
                    // A clearing ordered on the way to a farm or mine goes straight on to it.
                    int then=job==5?team.Max(a=>a.nextJob):0;if(then>0){foreach(var a in team){a.nextJob=0;a.moves=1;}bool ok=team.All(a=>JobReason(a,then)=="");foreach(var a in team)a.moves=0;if(ok){int work=JobWork(u,then);foreach(var a in team){a.job=then;a.jobTurns=work;}}}
                    if(owner==0)Note(job==5?(then>0&&u.job==then?"Workers cleared the trees and are starting the "+JobNames[then].ToLower()+".":"Workers cleared the trees."):job==1&&t.terrain==7&&!HasBridges(owner)?"Workers finished a road to both banks of the river. "+FordText:"Workers completed an improvement.",t.y*Width+t.x);}
            }
        }
        public bool Pillage(Unit u){if(u==null||Power[u.type]==0||u.moves<=0)return false;var t=At(u.x,u.y);if(t.owner<0||!AtWar(u.owner,t.owner)||!(t.road||t.farm||t.mine||t.fort))return false;Grieve(t.owner,u.owner,6);t.road=t.farm=t.mine=t.fort=false;t.highway=0;u.moves=0;networks=null;return true;}
        void Complete(City c){int b=c.build,u=BuildUnit(b);if(u<0)return;var probe=new Unit{owner=c.owner,type=u,id=-1};var launch=IsNaval(u)?LaunchTile(c,u):At(c.x,c.y);if(launch==null||!Capacity(probe,launch.x,launch.y))return;var made=Add(c.owner,u,launch.x,launch.y);made.moves=0;made.homeCity=c.id;made.gear=GearFor(c,u);if(u==0){c.pop--;NormaliseSpecialists(c);c.food=0;}/* the settlers take the stores with them, as sickness and starvation do (owner report, 27 Nov 2026: a full granary grew the citizen straight back the next turn) */if(u==PriestUnit)made.faith=c.religion;if(KingdomVeteran(c.owner,u)||HasBuilding(c,32)||OwnWonder(c.owner,63)||HasEdict(c.owner,3,2)||(HasTrait(c.owner,TraitMilitaristic)&&Power[u]>0)){made.victories=2;made.promotion=1;}c.production-=CostFor(c,b);c.unitMatFor=0;c.unitTimber=c.unitStone=0;if(c.owner==0)Note(c.name+" trained "+BuildName(b)+".");AddBuildNotice(c,b,false,"trained");c.build=NextUnitLine(c);if(c.build<0)c.production=0;}
        void CompleteBuilding(City c){int b=c.buildingProject;ConsumeBuildingPayment(c);if(IsGateProject(b)){CompleteGateProject(c,b);c.buildingProduction=Math.Max(0,c.buildingProduction-CostFor(c,b));c.buildingProject=c.buildingQueue.Count>0?c.buildingQueue[0]:-1;if(c.buildingQueue.Count>0)c.buildingQueue.RemoveAt(0);if(c.buildingProject<0)c.buildingProduction=0;return;}if(IsProject(b)){CompleteProjectStage(c,b);c.buildingProduction-=CostFor(c,b);c.buildingProject=c.buildingQueue.Count>0?c.buildingQueue[0]:-1;if(c.buildingQueue.Count>0)c.buildingQueue.RemoveAt(0);if(c.buildingProject<0)c.buildingProduction=0;return;}if(HasBuilding(c,b))return;if(b==7)c.granary=true;else if(b==8)c.library=true;else if(b==9)c.walls=true;else c.buildings.Add(b);c.buildingProduction-=CostFor(c,b);if(IsWonder(b)){CancelWonderRivals(c,b);if(b==GateKeyWonder){var gate=NearestSealedGate(c.x,c.y,GateKeyRange);if(gate!=null)OpenGate(gate,"The Gatekeeper's Key turns in "+c.name+".",c.owner);}AddEraScore(c.owner,4,BuildName(b)+" completed");}if(c.owner==0)Note(c.name+" constructed "+BuildName(b)+".");AddBuildNotice(c,b,true,"built");c.buildingProject=c.buildingQueue.Count>0?c.buildingQueue[0]:-1;if(c.buildingQueue.Count>0)c.buildingQueue.RemoveAt(0);if(c.buildingProject<0)c.buildingProduction=0;}
        // Owner request, 8 Nov 2026 (modern rules): a city's shields are one pool. With a unit and a building both under way each gets
        // half (the unit line the odd shield); a building is finished only when the shields put into it reach its cost.
        public void Produce(City c,int output){
            bool unitLine=c.build>=0&&BuildReason(c,c.build)=="",buildingLine=c.buildingProject>=0&&BuildReason(c,c.buildingProject)=="";
            // With building costs the building is paid for before any work starts; unpaid, it waits and its share goes to the unit line.
            if(buildingLine&&buildingMaterials&&!TryPayBuilding(c)){buildingLine=false;if(c.owner==0&&!c.waitingGold)Note(c.name+": "+BuildName(c.buildingProject)+" cannot start: "+PayReason(c,c.buildingProject).Replace("Needs ","needs ").Replace(" to start","")+".");c.waitingGold=true;}else if(buildingMaterials)c.waitingGold=false;
            int toBuilding=output;if(modernRules&&unitLine&&buildingLine){toBuilding=output/2;output-=toBuilding;}
            // Timber and stone (MaterialEconomy.cs): a line goes only as far as its materials reach this turn; shields the building
            // cannot use go to the unit line, and nothing completes until all its materials are installed.
            {int reach=buildingLine?BuildingReach(c):-1;if(reach>=0){int allowed=Math.Max(0,Math.Min(toBuilding,reach-c.buildingProduction));if(unitLine)output+=toBuilding-allowed;toBuilding=allowed;}}
            if(unitLine){int reach=UnitReach(c);int add=output+ArmyShields(c,c.build);if(reach>=0)add=Math.Max(0,Math.Min(add,reach-c.production));c.production+=add;if(c.production>=CostFor(c,c.build)&&UnitMaterialsIn(c))Complete(c);}
            // Buildings also cost gold (owner request, 9 Nov 2026), paid when the shields are complete; without the gold the work waits.
            if(buildingLine){c.buildingProduction+=toBuilding;if(c.buildingProduction>=CostFor(c,c.buildingProject)&&BuildingMaterialsIn(c)){int price=buildingMaterials?0:BuildingGold(c.buildingProject);if(nations[c.owner].gold>=price){nations[c.owner].gold-=price;if(c.owner==0)gold=nations[0].gold;CompleteBuilding(c);}else{c.buildingProduction=CostFor(c,c.buildingProject);if(c.owner==0&&!c.waitingGold)Note(c.name+" has finished the work on "+BuildName(c.buildingProject)+" but needs "+price+" gold to complete it.");c.waitingGold=true;}}else c.waitingGold=false;}
        }
        void ProcessNation(int owner){foreach(int part in ProcessNationSteps(owner)){}}
        // In pieces (owner report, 15 Nov 2026: the end of a turn stuttered): port links, a few cities at a time, then units and the rest.
        System.Collections.Generic.IEnumerable<int> ProcessNationSteps(int owner){UpdatePortLinks();OneTownPerWonder(owner);yield return 1;RaceSoldiersTurn(owner);SoldierTiesTurn(owner);ForeignArmsTurn(owner);MapExchangeAI(owner);if(owner==0)AutoManageCities();var n=nations[owner];var budget=Budget(owner);int catchup=Catchup(owner);int balance=n.gold+(budget[2]-DiplomaticNet(owner))*catchup;n.gold=Math.Max(0,balance);n.arrears=balance<0?n.arrears+1:0;DebtConsequences(owner);if(owner==0&&balance<0)Note("Treasury empty: unpaid upkeep reduces combat strength. Reduce expenses or raise taxes.");int sciencePool=0;var feeding=cities.Where(a=>a.owner==owner).ToList();var fed=new int[feeding.Count][];for(int k=0;k<feeding.Count;k++){NormaliseSpecialists(feeding[k]);AutoEntertainers(feeding[k]);fed[k]=Yield(feeding[k]);if(k%3==2)yield return 2;}FeedUnits(owner,feeding,fed);MaterialsBegin(owner,feeding,fed,catchup);for(int k=0;k<feeding.Count;k++){var c=feeding[k];var v=fed[k];c.age+=catchup;ProcessCityFood(c,(v[0]-c.ration)*catchup);if(c.occupation>0)c.occupation--;Produce(c,v[1]*catchup);sciencePool+=v[2]*catchup;if(k%3==2)yield return 3;}ForcesTurn(owner);if(n.research>=0&&sciencePool>0&&ResearchOpen(owner,n.research))n.progress[n.research]+=Math.Min(sciencePool,ResearchCap(n.research,owner));KeepPace(owner);
            if(n.research>=0&&AvailableTech(owner).Contains(n.research)&&n.progress[n.research]>=ResearchCost(n.research,owner)){int eraBefore=Era(owner),found=n.research;if(owner==0)BeginDiscovery();int spare=n.progress[n.research]-ResearchCost(n.research,owner);n.progress[n.research]=0;n.tech[n.research]=true;MakeArtifact(owner,n.research);if(owner==0)Note(TechNames[n.research]+" discovered.");OldWorldLearned(owner,n.research);AnnounceEra(owner,eraBefore);TechEraScore(owner,n.research,eraBefore);n.research=owner==0?NextPlayerResearch():PreferredResearch(owner);if(n.research>=0)n.progress[n.research]+=spare;if(owner==0)EndDiscovery(found,spare);}
            foreach(var u in units.Where(a=>a.owner==owner).ToList()){var on=At(u.x,u.y);u.needled=0;if(u.fortified&&KingdomNoFortify(u))u.fortified=false;if(on.terrain==14||on.terrain==15)u.hp=Math.Max(1,u.hp-1);else if(on.terrain==17&&!IsNaval(u.type)&&!cities.Any(c=>c.x==u.x&&c.y==u.y))VolcanoBurn(u,false);else if(on.blight>0&&HushTurn(u,on)){if(u.hp<=0)continue;}else if(!u.unfed&&(u.moves==MaxMoves(u)||u.fortified))u.hp=Math.Min(10,u.hp+HealAmount(u));u.extraMove=KingdomStartMoves(u)+HighwayMoves(u);u.moves=u.unfed?0:MaxMoves(u);}
            yield return 4;P("living world",()=>LivingTurn(owner));StatecraftTurn(owner);RivalHighwayUpkeep(owner);yield return 5;P("worker jobs",()=>{StartPendingCamps(owner);BeginSentJobs(owner);ProcessJobs(owner);});yield return 6;P("end: empire orders",()=>ProcessEmpireOrders(owner));P("end: priests",()=>PriestHealing(owner));P("end: ages",()=>AgeTurn(owner));P("end: worlds",()=>RealmTurn(owner));P("end: dimensions",()=>DimensionsTurn(owner));P("end: trespassers",()=>ExpelTrespassers(owner));if(owner==0)WarnMaterialWaits();if(n.revolution>0)n.revolution--;
        }
        // The turn in steps, one after each civilisation, so the game can keep drawing between them; EndTurn runs them all at once.
        public void EndTurn(){foreach(int step in TurnSteps()){}}
        public System.Collections.Generic.IEnumerable<int> TurnSteps(){if(processing||result!="")yield break;processing=true;try{var newsBefore=TakeNewsSnapshot();if(workedMemo!=null)workedMemo.Clear();if(buildNotices!=null)buildNotices.Clear();nations[0].gold=gold;nations[0].tech=tech;nations[0].research=research;if(research>=0)nations[0].progress[research]=science;
            ProcessDiplomacyPayments();
            // Each rival's turn comes in small steps (its economy, then a few cities or units at a time) so the screen keeps drawing
            // between them (owner report, 15 Nov 2026: the end of a turn stuttered). The world-wide steps are numbered after the
            // nations (civCount+1 onwards) so their timing can be told apart.
            for(int owner=1;owner<civCount;owner++){if(DormantSkips(owner))continue;foreach(int part in ProcessNationSteps(owner))yield return owner+(10+part)*10000;yield return owner;planningQuiet=Quiet(owner);if(!SealedRest(owner)&&!(planningQuiet&&!QuietPlans(owner)))foreach(int part in AISteps(owner))yield return owner+part*10000;if(workedMemo!=null)workedMemo.Clear();yield return owner;}
            RebuildTerritory();yield return civCount+1;foreach(int part in ProcessNationSteps(0))yield return civCount+2+(10+part)*10000;yield return civCount+2;foreach(int part in UpdateReligionSteps())yield return civCount+3+part*10000;foreach(int part in SpreadInfluenceSteps())yield return civCount+4+part*10000;gold=nations[0].gold;tech=nations[0].tech;research=nations[0].research;science=research<0?0:nations[0].progress[research];turn++;AdvanceDiplomacy();ValleyTurn();yield return civCount+5;UpdateReligiousVictory();yield return civCount+6;OpenGatesByKnowledge();UpdateProjects();yield return civCount+7;AnimalsTurn();BarbariansTurn();NoteJoinChanges();yield return civCount+8;GraveSickness();yield return civCount+9;Reveal();yield return civCount+10;foreach(int part in DiplomacyAISteps())yield return civCount+11+part*10000;foreach(var u in units.Where(a=>a.owner==0&&a.hasOrder).ToList()){var mine=u;P("end: your standing orders",()=>ContinueOrder(mine));}P("end: world news",()=>NewsTurn(newsBefore));P("end: demands",()=>DemandCalls());P("end: victory check",()=>CheckVictory());P("end: history",()=>RecordHistory());}finally{processing=false;}}
        // Sealed peoples at peace plan one turn in three: nobody can see them, and sixty of them were half of a late turn on a big map.
        bool SealedPace(int owner){return gatesLocked&&turn>=40&&IsNativeNation(owner)&&!AtWarWithAnyone(owner);}
        internal bool SealedRest(int owner){return (turn+owner)%3!=0&&SealedPace(owner);}
        [NonSerialized] int aiBalance,aiBalanceFor=-1;
        void AI(int owner){foreach(int part in AISteps(owner)){}}
        // A rival's plan, handed back a piece at a time: its empire, then each city, then a handful of units at a time.
        System.Collections.Generic.IEnumerable<int> AISteps(int owner){EmpireAI(owner);AdjustScienceRate(owner);ForcesAI(owner);P("war plans",()=>CampaignAI(owner));yield return 1;aiBalance=Budget(owner)[2];aiBalanceFor=owner;var r=new Random(seed+turn*997+owner);foreach(var c in cities.Where(a=>a.owner==owner).ToList()){if(!cities.Contains(c)||c.owner!=owner)continue;aiBalanceFor=owner;ManageCityAI(c);var own=units.Where(a=>a.owner==owner).ToList();if(c.build>=0&&IsCombatBuild(c.build)&&cities.Count(a=>a.owner==owner)<2&&ShouldTrainSettler(c))c.build=UnitBuild(0);if(c.build<0){var choices=Choices(c);int naval=AINavalBuild(c);int desired=ShouldTrainSettler(c)?0:naval==UnitBuild(GalleyUnit)&&FerryWanted.Contains(owner)?naval:own.Count(u=>u.type==1)<cities.Count(a=>a.owner==owner)?1:choices.Contains(UnitBuild(3))&&ScoutWanted(owner)?UnitBuild(3):naval>=0&&!(Budget(owner)[2]<0&&nations[owner].gold<15)?naval:Budget(owner)[2]<0&&nations[owner].gold<15?-1:(nationalForces?-1:AIMilitaryBuild(c,choices.ToList(),own));c.build=nations[owner].rationShort>0&&desired>=0&&BuildUnit(desired)>=0?-1:desired;if(nationalForces&&c.build>=0&&ForcesRules.Formation(BuildUnit(c.build)))c.build=-1;}if(c.buildingProject<0){int building=PreferredBuilding(c);if(BuildingIds.Contains(building))ChooseProject(c,building,false);}AIRush(c);aiBalanceFor=-1;yield return 2;}
            aiBalanceFor=-1;yield return 3;int lastType=-1;foreach(var u in units.Where(a=>a.owner==owner).ToList()){yield return lastType<0?4:100+lastType;lastType=u.type;if(!units.Contains(u)||result!=""||u.job>0||u.refitting)continue;if(u.type==11){AICaravan(u);continue;}if(u.type==PriestUnit){PriestAI(u);continue;}if(IsNaval(u.type)){P("ships",()=>NavalUnitAI(u));continue;}if(u.type==0){P("settlers",()=>PlanAISettlement(u));continue;}if(AtSea(u)){if(!units.Any(g=>g.owner==owner&&g.type==GalleyUnit&&g.x==u.x&&g.y==u.y))GoAshore(u);continue;}
                if(u.type==1){if(u.flee!=0){if(u.hasOrder)ContinueOrder(u);}else P("workers",()=>ImproveAI(u));continue;}
                if(P("upgrades",()=>AIUpgrade(u)))continue;
                if(P("duty errands",()=>DutyErrand(u)))continue;
                if(P("gateway errands",()=>GateErrand(u)))continue;
                if(P("errands beyond gates",()=>BeyondErrand(u)))continue;
                if(u.type==3&&P("scouts",()=>ScoutAI(u)))continue;
                if(Power[u.type]>0&&cities.Any(c=>c.owner==owner&&c.x==u.x&&c.y==u.y)&&!units.Any(a=>a.id!=u.id&&a.owner==owner&&Power[a.type]>0&&a.x==u.x&&a.y==u.y)){u.fortified=true;continue;}
                if(IsRanged(u.type)&&RangedTargets(u).Count>0&&Ranged(u,RangedTargets(u)[0].id))continue;
                // Sealed peoples at peace rouse their idle troops only now and then: nobody can see them, and it saves most of a crowded turn.
                if((gatesLocked||planningQuiet)&&IsNativeNation(owner)&&(turn+u.id)%4!=0&&!AtWarWithAnyone(owner))continue;
                if(P("invasions",()=>JoinInvasion(u)))continue;
                if(P("war moves",()=>WarUnitAI(u)))continue;
                if(P("hunting animals",()=>HuntAnimalAI(u)))continue;
                if(P("hunting barbarians",()=>HuntBarbarianAI(u)))continue;
                for(int attempt=0;attempt<8;attempt++){int x=u.x+r.Next(-1,2),y=u.y+r.Next(-1,2);var step=At(x,y);if(step==null||IsWater(step.terrain))continue;if(Move(u,x,y))break;}
            }
        }
        /* Years are counted from the first settling, a thousand years after the fall (owner, 25 Dec 2026): 20 years a turn for 50 turns, 10 for 100, 5 for 50, then one. */public string Calendar(){int e=turn-1;return "Year "+(1+Math.Min(e,50)*20+Math.Min(Math.Max(0,e-50),100)*10+Math.Min(Math.Max(0,e-150),50)*5+Math.Max(0,e-200));}
        // Transcendence is won in UpdateProjects; conquest is holding every rival capital or eliminating every rival (Victory.cs).
        public void CheckVictory(){MasteryCheck();if(result!="")return;if(!units.Any(u=>u.owner==0)&&!cities.Any(c=>c.owner==0)){result="Your civilisation has fallen.";return;}if(PlayedOn)return;if(ConquestAchieved(0)){result="Conquest victory! Every rival capital is yours.";return;}for(int o=1;o<civCount;o++)if(ConquestAchieved(o)){result=NationName(o)+" has taken every capital. Conquest defeat.";return;}}
        public void UpgradeSave(){if(version<8){mapWidth=DefaultWidth;mapHeight=DefaultHeight;mapSizeIndex=1;}if(version==1){civilisationName="Verdant Union";met=new[]{true,false,false};version=2;}if(version==2){var oldTech=tech;tech=new bool[LegacyTechnologyCatalog.Count];if(oldTech!=null)Array.Copy(oldTech,tech,Math.Min(6,oldTech.Length));nations=new[]{new Nation(),new Nation(),new Nation()};foreach(var fresh in nations){fresh.tech=new bool[LegacyTechnologyCatalog.Count];fresh.progress=new int[LegacyTechnologyCatalog.Count];fresh.research=-1;}nations[0].tech=tech;nations[0].gold=gold;nations[0].research=research;if(research>=0&&research<12)nations[0].progress[research]=science;openBorders=new bool[3];foreach(var c in cities){c.buildings=new List<int>();c.queue=new List<int>();}foreach(var t in tiles){t.rememberedTerrain=t.terrain;t.rememberedResource=t.resource;t.rememberedOwner=-1;t.rememberedRoad=t.road;t.rememberedHighway=HighwayHere(t);t.rememberedFarm=t.farm;}version=3;RebuildTerritory();Reveal();Note("Save upgraded to foundation alpha 0.2.");}if(version==3){foreach(var c in cities){int oldBuild=c.build,oldProduction=c.production;var oldQueue=c.queue??new List<int>();c.build=-1;c.production=0;c.queue=new List<int>();c.buildingProject=-1;c.buildingProduction=0;c.buildingQueue=new List<int>();foreach(int project in (oldBuild>=0?new[]{oldBuild}:new int[0]).Concat(oldQueue)){bool building=BuildUnit(project)<0;if(building){if(HasBuilding(c,project)||c.buildingProject==project||c.buildingQueue.Contains(project))continue;if(c.buildingProject<0)c.buildingProject=project;else c.buildingQueue.Add(project);}else{if(c.build<0)c.build=project;else c.queue.Add(project);}}if(oldBuild>=0){if(BuildUnit(oldBuild)>=0)c.production=oldProduction;else c.buildingProduction=oldProduction;}}version=4;}
            if(version==4)MigrateTechnologySave();
            if(version==5){UpgradeEmpireSave();version=6;}
            if(version>=6&&nations!=null&&nations.Length>=2&&nations[0]!=null)nations[0].tech=tech;UpgradeEmpireSave();if(version==6){MigrateDiplomacy();version=7;}if(version==7)version=8;if(version==8){mapShape=0;version=9;}if(version==9){civCount=3;if(diplomacy!=null)foreach(var p in diplomacy)if(p!=null&&p.a!=0)p.atWar=rivalWar;version=10;}
            // Version 11: the Low/Normal/High tax setting becomes a science rate (Low tax = 60%, Normal = 50%, High = 30%).
            if(version==10){if(nations!=null)foreach(var n in nations)if(n!=null){n.scienceRate=n.tax==0?60:n.tax==2?30:50;n.tax=TaxLevel(n.scienceRate);}version=11;}
            // Version 12: ranks come from victories. Old manual promotions (up to 3) cap at Elite; unspent experience of 5 or more
            // (for example from a Barracks) counts as Veteran; victories are set to match the rank.
            if(version==11){if(units!=null)foreach(var u in units)if(u!=null){u.promotion=Math.Max(0,Math.Min(2,Math.Max(u.promotion,u.experience>=5?1:0)));u.victories=u.promotion==2?5:u.promotion==1?2:0;}version=12;}
            if(version==12){MigrateKeystones();version=13;}
            // Version 14: capitals are recorded (each civilisation's lowest-numbered city it still holds) and every civilisation
            // gets an empty Transcendence project. Knowing the Transcendence technology no longer wins by itself.
            if(version==13){for(int o=0;o<civCount&&nations!=null&&o<nations.Length;o++){var n=nations[o];if(n==null)continue;var own=cities.Where(c=>c.owner==o).OrderBy(c=>c.id).FirstOrDefault();n.capital=own==null?-1:own.id;n.projectCity=-1;n.projectStage=0;n.projectActivation=0;}version=14;}
            // Version 15: cities gain an empty list of locked tiles.
            if(version==14){if(cities!=null)foreach(var c in cities)if(c!=null&&c.locked==null)c.locked=new List<int>();version=15;}
            // Version 16: civilisations with two traits. The player's old trait (Builders, Scholars, Traders) becomes Industrious,
            // Scholarly or Mercantile; existing rivals keep their names and get no traits, so a game in progress does not change.
            if(version==15){for(int o=0;nations!=null&&o<nations.Length;o++){var n=nations[o];if(n==null)continue;n.traits=o==0?TraitsFromLegacy(n.trait):new[]{-1,-1};n.civ=-1;n.portrait=-1;if(n.leader==null)n.leader="";}version=16;}
            // 17: resources 6-15 (sea resources), land types 2-4, and passable poles. Old worlds keep their tiles; only the rules changed.
            if(version==16)version=17;
            // 18: boats, ships and ports (City.portX/portY/portLinked) and tribal villages that join a civilisation (Tile.villageOwner).
            if(version==17){foreach(var c in cities){c.portX=-1;c.portY=-1;c.portLinked=false;}foreach(var t in tiles)t.villageOwner=-1;version=18;}
            // 19: new globe maps use staggered rows (mapShape 2). Older maps keep their diagonal layout (shape 0 or 1); worker job 5 clears woodland.
            if(version==18)version=19;
            // 20: every civilisation gets a flag (the player's keeps its old Leaf, Star or Sun as the emblem).
            if(version==19){EnsureFlags();version=20;}
            // 21: 144 minor technologies follow the 36 keystones (tech and progress arrays grow; nothing known changes); workers gain
            // auto develop and road routes; tiles gain ancient ruins (none on old maps).
            if(version==20){if(nations!=null)foreach(var n in nations)if(n!=null){n.tech=Grow(n.tech,TechnologyCatalog.Count);n.progress=Grow(n.progress,TechnologyCatalog.Count);}if(nations!=null&&nations.Length>0&&nations[0]!=null)tech=nations[0].tech;version=21;}if(version==21){UpgradeReligion();version=22;}if(version==22){foreach(var u in units){u.faith=-1;u.charges=0;}version=23;}if(version==23){gatesLocked=true;RecallTravellers();version=24;}if(version==24)version=25;// hexGrid defaults false: older maps keep their layout
            if(version==25){difficultyLevel=DifficultyTable.Steward;version=26;}
            if(version==26){if(animals==null)animals=new List<Animal>();version=27;}if(version==27)version=28;if(version==28)version=29;if(version==29){foodRations=true;version=30;}if(version==30){MarkKnownGates();version=31;}if(version==31){modernRules=true;RetireMinorResearch();version=32;}if(version==32){TrimStacks();version=33;}if(version==33){if(characters==null)characters=new List<Character>();if(grudges==null)grudges=new List<Grudge>();if(stories==null)stories=new List<TileStory>();if(artifacts==null)artifacts=new List<Artifact>();foreach(var c in cities)if(c.scars==null)c.scars=new List<int>();if(modernRules){livingWorld=true;EnsurePeople();}version=34;}
            // Save version 35 (owner requests 8 Nov 2026): influence, expansion alarm and coalitions start at zero.
            if(version==36){if(openedGates==null)openedGates=new List<int>();version=37;}if(version==35){UpgradeFaith();version=36;if(openedGates==null)openedGates=new List<int>();version=37;}if(version==34){version=35;UpgradeFaith();version=36;if(openedGates==null)openedGates=new List<int>();version=37;}// older games have no wild animals
            // Save version 38: governors gain settling-in time and a policy; governors already in office are settled, on Steady.
            if(version==37){if(characters!=null)foreach(var p in characters){p.settle=0;if(p.policy<0||p.policy>5)p.policy=0;}version=38;}
            // Save version 39: the fuller flag designer; an older flag keeps its look (its third field is its first colour).
            if(version==38){if(nations!=null)foreach(var n in nations)if(n!=null){n.flagC=n.flagA;n.flagSize=0;n.flagPos=0;n.flagCharge=0;n.flagOutline=0;}version=39;}
            // Save version 40: diplomacy rebuilt after Stellaris (Diplomacy.cs); what an older game had agreed is carried across.
            if(version==39){UpgradeDiplomacy40();version=40;}
            // Save version 41: gateway expeditions (GateExpedition.cs); an older game has read no seals yet.
            if(version==40){if(gateStudies==null)gateStudies=new List<GateStudy>();version=41;}
            // Save version 42: gateway conditions, colonies and local adaptation (Dimensions.cs). An older game's gateways are all sealed,
            // as they were, and it has no colonies.
            if(version==41){EnsureDimensionData();version=42;}
            // Save version 43: diplomatic memory, gate access, peace terms and requests (DiplomacyMemory.cs, DiplomacyRequests.cs).
            if(version==42){UpgradeDiplomacy43();version=43;}if(version==43){MigrateToForces();version=44;}
            // Save version 45: Bridge Building (Bridges.cs) and the "turned us down" mark on opinion (OpinionMods.Declined).
            if(version==44){UpgradeBridges45();if(diplomacy!=null)foreach(var p in diplomacy){if(p==null)continue;p.modsA=Grow(p.modsA??new int[0],OpinionMods.Count);p.modsB=Grow(p.modsB??new int[0],OpinionMods.Count);}version=45;}if(version==45){version=46;}
            // 47: each gateway end has a saved design and facing (GateSites.cs, owner request 1 Dec 2026); older saves are given theirs below.
            if(version==46){version=47;}
            // 48: the Shoreline Iris stands in the water on a made tile (GateSite.sea, owner request 2 Dec 2026); an older Iris is sited again below.
            if(version==47){version=48;}
            // 49: towns supply the soldiers (Muster.cs, owner order 20 Dec 2026); a town carrying more than it can supply shares them out once.
            if(version==48){SpreadHomesForUpgrade();version=49;}if(version==49){NameOldSites();version=50;}if(version==50){LayOldRoads();version=51;}if(version==51){NoteOlderFaiths();version=52;}if(version==52){UpgradeSimpleFaith();version=53;}LiftDoubledRoads();/* OldRoadRules.cs */ClearOldRoadResources(true);/* OldRoadClear.cs *//* 29 Dec 2026: the faiths have new names; those already founded keep theirs *//* 25 Dec 2026: ancient ruins become works of the old world */
            if(researchQueue==null)researchQueue=new List<int>();
            // Governors were removed on 12 Nov 2026: any in an older save are dismissed, whatever its version.
            DismissGovernors();
            // Every civilisation remembers the whole map, parallel worlds included.
            if(nations!=null&&tiles!=null)foreach(var n in nations)if(n!=null&&n.known!=null&&n.known.Length<tiles.Length)n.known=Grow(n.known,tiles.Length);
            // Gateway designs: any end without a saved site gets one at its place, or moves to the nearest fitting free ground, or is
            // recorded as unresolved. Saved sites are never chosen again, so loading twice changes nothing.
            if(tiles!=null&&tiles.Any(t=>t.gateLink>0))ResolveGateSites(true);
            // Soldiers raised before towns supplied them (20 Dec 2026) are given a home town; doing it twice changes nothing.
            if(nationalForces&&nations!=null)for(int o=0;o<civCount&&o<nations.Length;o++)if(nations[o]!=null){RehomeForces(o);foreach(var su in units)if(su.owner==o&&ForcesRules.Formation(su.type)){if(su.kit==0)IssueArms(su);GiveHomeWord(su);}}
            networks=null;}
        static T[] Grow<T>(T[] a,int n){if(a==null||a.Length>=n)return a;var b=new T[n];Array.Copy(a,b,a.Length);return b;}
        public bool Valid(){if(!GoalsValid()||!LeaderMindValid()||!MaterialsValid()||!ForcesValid()||!EmpireValid()||!DiplomacyValid()||!FlagsValid())return false;if(version!=SaveVersion||!OlderFaithsValid()||!OldSitesValid()||!BlightValid()||!HighwaysValid()||!GateStudiesValid()||!DimensionDataValid()||characters==null||grudges==null||stories==null||artifacts==null||nations.Any(n=>n.militaryRate<0||n.scienceRate<0||n.militaryRate+n.scienceRate>100)||animals==null||difficultyLevel<0||difficultyLevel>=DifficultyTable.Names.Length||!ReligionValid()||!RealmsValid()||!PortValid()||tiles.Any(t=>t.villageOwner< -1||t.villageOwner>=civCount)||mapType<0||mapType>=LandTypeNames.Length||!CivilisationsValid()||!EdictsValid()||!ProjectsValid()||civCount<2||civCount>MaxNations||(mapShape<0||mapShape>2)||mapWidth<16||mapWidth>400||mapHeight<10||mapHeight>400||turn<1||nextId<1||tiles==null||tiles.Length!=Width*Height||units==null||cities==null||log==null||result==null||tech==null||tech.Length!=TechnologyCatalog.Count||met==null||met.Length!=civCount||war==null||war.Length!=civCount||openBorders==null||openBorders.Length!=civCount||nations==null||nations.Length!=civCount||string.IsNullOrWhiteSpace(civilisationName)||civilisationName.Length>32||gold<0||science<0||research< -1||research>=TechnologyCatalog.Count||speed<0||speed>2||flag<0||flag>2)return false;
            if(nations.Any(n=>n==null||n.tech==null||n.tech.Length!=TechnologyCatalog.Count||n.progress==null||n.progress.Length!=TechnologyCatalog.Count||n.known==null||n.known.Length!=tiles.Length||n.research< -1||n.research>=TechnologyCatalog.Count||n.progress.Any(v=>v<0)||n.tax<0||n.tax>2||n.scienceRate<0||n.scienceRate>MaxScienceRate||n.scienceRate%10!=0||n.gold<0))return false;
            for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t==null||t.x!=i%Width||t.y!=i/Width||t.terrain<0||t.terrain>=TerrainNames.Length||t.rememberedTerrain<0||t.rememberedTerrain>=TerrainNames.Length||t.resource<0||t.resource>=ResourceRegistry.Count||t.rememberedResource<0||t.rememberedResource>=ResourceRegistry.Count||t.owner< -1||t.owner>=civCount)return false;}
            if(units.Any(u=>u==null||u.type<0||u.type>=UnitNames.Length||u.promotion<0||u.promotion>2||u.victories<0||u.owner<0||u.owner>=civCount||At(u.x,u.y)==null||u.hp<1||u.hp>10||u.moves<0||u.moves>MaxMoves(u)||u.id<1||u.id>=nextId||u.job<0||u.job>HighwayRules.Job||u.jobTurns<0||u.workerGroup<0||(u.workerGroup>0&&u.type!=1)||(u.hasOrder&&At(u.destinationX,u.destinationY)==null)))return false;
            if(cities.Any(c=>c==null||c.owner<0||c.owner>=civCount||At(c.x,c.y)==null||c.pop<1||c.pop>MaxCitySize||c.name==null||c.buildings==null||c.queue==null||c.buildingQueue==null||c.queue.Count>8||c.buildingQueue.Count>8||c.id<1||c.id>=nextId||c.food<0||c.production<0||(c.build!=-1&&BuildUnit(c.build)<0)||c.queue.Any(b=>BuildUnit(b)<0)||c.buildingProduction<0||(c.buildingProject!=-1&&(!BuildingIds.Contains(c.buildingProject)||HasBuilding(c,c.buildingProject)))||c.buildingQueue.Any(b=>!BuildingIds.Contains(b)||HasBuilding(c,b)||b==c.buildingProject)||c.buildingQueue.Distinct().Count()!=c.buildingQueue.Count||c.locked==null||c.locked.Any(k=>k<0||k>=tiles.Length)||c.locked.Distinct().Count()!=c.locked.Count||c.buildings.Distinct().Count()!=c.buildings.Count))return false;
            var ids=units.Select(u=>u.id).Concat(cities.Select(c=>c.id)).ToList();return ids.Distinct().Count()==ids.Count;}
    }
}
