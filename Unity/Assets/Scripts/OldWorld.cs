using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// What is left of the old world (owner order, 25 Dec 2026: "get rid of all the ancient ruins, and replace with old world ruined
// cities, crashed space station etc"). The game begins a thousand years after humanity's machines fell silent. On the home world a
// ruin is one of ten works of that age (Tile.oldSite, 0 none). It stays on the map for good; nothing is built on it, not even a road (owner, 29 Dec 2026).
// Four were added on 26 Dec 2026 (owner: "add the best four"): the last garden (one to a world), a drowned city, which stands in the
// sea and is searched by ships alone, the great excavation and the glasslands. The number of sites in a world stayed the same.
// It is searched twice: the first unit to enter takes what lies on the surface, as with the old ruins; the depths stay closed
// (Tile.oldDepths), because people fear them, until whoever enters knows the technology in DepthTech. Then they are gone through once.
//   untouched: ruin, no oldDepths; surface searched: ruin and oldDepths; searched to the bottom: neither, and the site still stands.
// The fantasy world and the worlds beyond the gateways never knew that age: they keep their own relic sites (oldSite 0).
public static class OldWorld {
 public const int City=1,Station=2,SandCity=3,Power=4,Elevator=5,Vault=6,Garden=7,Sunken=8,Pit=9,Glass=10,Kinds=10;
 public static readonly string[] Names={"","Ruined city of the old world","Crashed space station","Old-world city under the sand","Old-world power station","Fallen sky elevator","Sealed vault of the old world","The Last Garden","Drowned city of the old world","Great excavation of the old world","Glasslands"};
 // In a sentence, after "the".
 public static readonly string[] Short={"","ruined city","crashed space station","city under the sand","old power station","fallen sky elevator","sealed vault","last garden of the old world","drowned city","great excavation","glasslands"};
 // How it is told for the first time: the article that goes before Short, and what follows it.
 public static string Told(int kind){return (kind==Power?"an ":kind==Garden||kind==Glass?"the ":"a ")+Short[kind]+(kind==Glass?", where a heat beyond any fire melted the ground itself":kind==Pit?", where the old world dug for metal":"");}
 // What people call each while nobody knows what it was (owner, 26 Dec 2026: "the civilisations dont know what it is at this time in
 // history"): a name for the look of it, after "the". The true names above are for a people that has DepthTech (World.OldSiteCalled).
 public static readonly string[] Folk={"","Hollow Towers","Fallen Star","Buried Towers","Giants' Kettles","Great Stump","Door in the Stone","Sacred Garden","Drowned Towers","Great Hollow","Shattered Earth"};
 static readonly string[] FolkSeen={"",
  "Stone towers taller than any tree, empty as shells, with trees growing out of them.",
  "It fell burning from the sky, so the oldest stories say, and the ground around it is still scarred.",
  "The tops of towers stand out of the sand. Nobody knows how far down they go.",
  "Round vessels of stone as big as hills, cold and empty. The stories say giants cooked in them.",
  "It is wider than any tree that ever grew, and black cords as thick as a man lie all around it.",
  "A door taller than ten men is set in the rock, with no handle and no gap.",
  "Under a broken shell as clear as water, trees grow that nobody has seen anywhere else.",
  "Stone towers lean out of the waves, and more can be seen far down where the water is clear.",
  "Rings of stone go down into the ground, one below another, to dark water at the bottom.",
  "The ground is hard, smooth and sharp, and shines like ice that never melts. Nothing grows on it."};
 static readonly string[] Seen={"",
  "Its towers stand hollow, with trees growing through the floors.",
  "It fell burning from the sky long ago, and the ground around it is still scarred.",
  "Only the tops of its towers show; the streets are far below the sand.",
  "Its great chimneys are cold, and nobody living can say what it burned.",
  "The stories say it once reached all the way to the stars.",
  "Its door was made to keep something in, or everyone out.",
  "Someone built a roof of glass to keep a whole forest safe, and part of it still lives.",
  "Its streets are on the sea bed, and fish go in and out of the windows.",
  "Machines dug it, ring below ring, until there was nothing left worth digging for.",
  "Sand and rock ran like water here once, and set as glass."};
 // The technology with which a people stops fearing each kind's depths, from the earliest to the latest.
 static readonly string[] Tech={"","engineering","flight","writing","electricity","industrialisation","education","medicine","maths","bronze","chemistry"};
 // What a site adds to its tile (food, production, trade), always the same, so that a tile never tells what a rival has found there.
 static readonly int[][] Gift={null,null,null,null,null,null,null,new[]{2,0,0},new[]{0,0,1},new[]{0,2,0},new[]{-1,1,0}};
 public static void AddYield(int kind,int[] ground){var g=Is(kind)?Gift[kind]:null;if(g==null)return;for(int k=0;k<3;k++)ground[k]=Math.Max(0,ground[k]+g[k]);}
 public static bool Is(int kind){return kind>=1&&kind<=Kinds;}
 public static string DepthTech(int kind){return Is(kind)?Tech[kind]:"";}
 public static string SeenText(int kind,bool known){return Is(kind)?(known?Seen:FolkSeen)[kind]:"";}
}
public partial class World : ISerializationCallbackReceiver {
 // The sites are kept in a save as one short list instead of two more fields on every tile: tile * 64 + kind * 2 + depths closed.
 // oldSites is the list of 25 Dec 2026 (tile * 16 ..., room for seven kinds only): read from older saves, never written. oldWays: tile * 8 + axes (OldRoads.cs).
 [SerializeField] List<int> oldSites=new List<int>(),oldWorks=new List<int>(),oldWays=new List<int>();
 public void OnBeforeSerialize(){
  oldSites=new List<int>();oldWorks=new List<int>();oldWays=new List<int>();if(tiles==null)return;
  for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t==null)continue;if(t.oldSite>0)oldWorks.Add(i*64+t.oldSite*2+(t.oldDepths?1:0));if(t.oldWay>0)oldWays.Add(i*8+t.oldWay);}PackHighways();PackBlight();}
 public void OnAfterDeserialize(){
  if(tiles==null)return;UnpackHighways();UnpackBlight();Func<int,Tile> at=cell=>cell>=0&&cell<tiles.Length?tiles[cell]:null;
  if(oldSites!=null)foreach(int s in oldSites){var t=at(s>>4);if(t!=null){t.oldSite=(s>>1)&7;t.oldDepths=(s&1)!=0;}}
  if(oldWorks!=null)foreach(int s in oldWorks){var t=at(s>>6);if(t!=null){t.oldSite=(s>>1)&31;t.oldDepths=(s&1)!=0;}}
  if(oldWays!=null)foreach(int s in oldWays){var t=at(s>>3);if(t!=null)t.oldWay=s&7;}}
 bool OldSitesValid(){foreach(var t in tiles)if(t!=null&&t.oldWay!=0&&(t.oldWay<0||t.oldWay>7||t.realm!=0))return false;foreach(var t in tiles)if(t!=null&&(t.oldSite!=0||t.oldDepths)&&(!OldWorld.Is(t.oldSite)||t.realm!=0||t.oldDepths&&!t.ruin))return false;return true;}
 public const string OldSiteBlocks="The ruins of the old world stand here; nothing can be built on them.";
 // Land an old-world site may be placed on in a new game: open ground whose own picture it can take the place of.
 static bool OldSiteGround(Tile t){return t.blight==0&&t.resource==0&&t.woods==0&&t.terrain!=7&&t.terrain!=9&&t.terrain!=17&&t.terrain!=18&&t.terrain!=19;}
 // Gives every home-world ruin that has none its kind: by its land and place, never drawing on the world's own random numbers, and
 // no kind twice before each that suits the land has been used, but the excavation and the glasslands half as often as the others.
 // One site, on the barest land there is, is the last garden. Also for saves from before 25 Dec 2026. Twice changes nothing.
 public void NameOldSites(){
  if(tiles==null||FantasyLand)return;var used=new int[OldWorld.Kinds+1];foreach(var t in tiles)if(t!=null&&OldWorld.Is(t.oldSite))used[t.oldSite]++;
  var bare=tiles.Where(t=>t!=null&&t.realm==0&&t.ruin&&t.oldSite==0).OrderBy(t=>Lattice(seed+911,t.x,t.y,7)).ThenBy(t=>t.y*Width+t.x).ToList();
  if(used[OldWorld.Garden]==0&&bare.Count+used.Sum()>=OldWorldFew&&bare.Count>0){var g=bare.OrderByDescending(t=>GardenGround(t.terrain)).First();/* OrderBy keeps the order of equals */if(GardenGround(g.terrain)>0){g.oldSite=OldWorld.Garden;used[OldWorld.Garden]++;bare.Remove(g);}}
  foreach(var t in bare){
   var open=new List<int>();int least=int.MaxValue;for(int k=1;k<=OldWorld.Kinds;k++){if(!OldSiteSuits(k,t.terrain))continue;int turn=used[k]*(k==OldWorld.Pit||k==OldWorld.Glass?2:1);if(turn<least){least=turn;open.Clear();}if(turn==least)open.Add(k);}
   int kind;bool water=false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&(IsWater(n.terrain)||n.terrain==7))water=true;}
   if(water&&open.Contains(OldWorld.Power))kind=OldWorld.Power;else if(t.terrain==2&&open.Contains(OldWorld.Pit))kind=OldWorld.Pit;else if(open.Contains(OldWorld.Glass))kind=OldWorld.Glass;/* few sites lie on land that suits these two, so they have the first of them */else if(t.terrain==2&&open.Contains(OldWorld.Vault))kind=OldWorld.Vault;else kind=open[(int)((uint)(seed*31+t.x*7919+t.y*104729)%(uint)open.Count)];
   t.oldSite=kind;used[kind]++;}}
 // A world with fewer sites than this has neither the garden nor a drowned city.
 public const int OldWorldFew=5;
 static int GardenGround(int terrain){return terrain==10?5:terrain==3||terrain==8?4:terrain==20?3:terrain==16?2:terrain==0?1:0;}
 // Which land each kind stands on. The buried city's picture lies in sand of its own.
 static bool OldSiteSuits(int kind,int terrain){switch(kind){case OldWorld.SandCity:return terrain==3;case OldWorld.Pit:return terrain==3||terrain==2;case OldWorld.Glass:return terrain==3||terrain==10||terrain==20;case OldWorld.Garden:case OldWorld.Sunken:return false;/* placed by themselves */default:return terrain!=3;}}
 // The four that are placed by themselves in a new game, the rest of the sites being strewn at random: the garden on the barest land
 // there is, one excavation and one field of glass where the land suits them, and the drowned cities. Returns how many were placed;
 // they are part of the world's number of sites, not added to it.
 int SeedChosen(int wanted){
  if(FantasyLand||wanted<OldWorldFew)return 0;int made=SeedSunken(wanted);
  foreach(int kind in new[]{OldWorld.Garden,OldWorld.Glass,OldWorld.Pit}){
   if(kind!=OldWorld.Garden&&wanted<OldWorldFew+3)continue;
   foreach(var t in tiles.Where(t=>t.realm==0&&!t.village&&!t.ruin&&!IsWater(t.terrain)&&!Barren(t.terrain)&&OldSiteGround(t)&&(kind==OldWorld.Garden?GardenGround(t.terrain)>0:OldSiteSuits(kind,t.terrain))).OrderByDescending(t=>kind==OldWorld.Garden?GardenGround(t.terrain):0).ThenBy(t=>Lattice(seed+83+kind,t.x,t.y,9)).ThenBy(t=>t.y*Width+t.x)){
    if(!OldSiteRoom(t))continue;t.ruin=true;t.oldSite=kind;made++;break;}}
  return made;}
 bool OldSiteRoom(Tile t){return !cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<5)&&!units.Any(u=>Distance(u.x,u.y,t.x,t.y)<4)&&!tiles.Any(o=>o.ruin&&Distance(o.x,o.y,t.x,t.y)<8);}
 // About one site in twelve, in the ocean beside open land: the first boats keep to the coast. Never on a reef, where no ship can go.
 int SeedSunken(int wanted){
  int want=Math.Max(1,wanted/12),made=0;
  foreach(var t in tiles.Where(t=>t.realm==0&&t.terrain==4&&t.resource==0).OrderBy(t=>Lattice(seed+83,t.x,t.y,9)).ThenBy(t=>t.y*Width+t.x)){
   if(made>=want)break;bool shore=false,ice=false;for(int dj=-2;dj<=2;dj++)for(int di=-2;di<=2;di++){var n=StepIn(t.x,t.y,di,dj,2);if(n==null)continue;if(n.terrain==14||n.terrain==15)ice=true;else if(!IsWater(n.terrain)&&!Barren(n.terrain)&&Distance(n.x,n.y,t.x,t.y)==1)shore=true;}
   if(!shore||ice||!OldSiteRoom(t)||!OpenSea(t,40))continue;
   t.ruin=true;t.oldSite=OldWorld.Sunken;made++;}
  return made;}
 // Whether at least so much ocean joins this tile: a pool shut in by reefs would never see a ship.
 bool OpenSea(Tile t,int least){var been=new HashSet<Tile>{t};var next=new Queue<Tile>();next.Enqueue(t);while(next.Count>0&&been.Count<least){var a=next.Dequeue();for(int k=0;k<8;k++){var n=hexGrid?(k<6?Step(a.x,a.y,HexDi[k],HexDj[k]):null):Step(a.x,a.y,new[]{1,1,0,-1,-1,-1,0,1}[k],new[]{0,1,1,1,0,-1,-1,-1}[k]);if(n!=null&&n.terrain==4&&been.Add(n))next.Enqueue(n);}}return been.Count>=least;}
 // Glass and splinters: as slow to cross as broken country.
 public static bool RoughGround(Tile t){return RoughTerrain(t.terrain)||t.oldSite==OldWorld.Glass;}
 // Whether a people knows what a kind of site was, and what it is called in a sentence, after "the".
 public bool OldSiteKnown(int owner,int kind){return OldWorld.Is(kind)&&HasTech(owner,OldWorld.DepthTech(kind));}
 public string OldSiteCalled(int owner,int kind){return !OldWorld.Is(kind)?"":OldSiteKnown(owner,kind)?OldWorld.Short[kind]:OldWorld.Folk[kind];}
 // "Turn on what lies below": what the player's tile card says. Under mist it gives only what is always there.
 public string OldSiteText(Tile t,bool inSight){
  if(t==null||!OldWorld.Is(t.oldSite))return "";string name=OldSiteKnown(0,t.oldSite)?OldWorld.Names[t.oldSite]:"The "+OldWorld.Folk[t.oldSite];if(OldSiteKnown(0,t.oldSite)&&OldName(t)!="")name+=" ("+OldName(t)+")";if(t.oldSite==OldWorld.Glass)name+=", hard to cross";if(!inSight)return name;
  return name+(t.ruin&&!t.oldDepths?", not yet searched"+(t.oldSite==OldWorld.Sunken?" (only a ship can)":""):t.oldDepths?(HasTech(0,OldWorld.DepthTech(t.oldSite))?", depths not yet searched":", depths feared until "+TechnologyCatalog.Called(OldWorld.DepthTech(t.oldSite))+" is known"):", searched to the bottom");}
 // Research from a find goes to what the people are studying. The player's figure is World.science; nations[0].progress is set from
 // it as a turn begins, so a gain written only there was lost (the scrolls of the old ruins were).
 void FindResearch(int owner,int gain){var n=nations[owner];n.progress[n.research]+=gain;if(owner==0&&research==n.research)science+=gain;}
 void SearchOldSite(Unit u,Tile t){
  bool mine=u.owner==0,surface=!t.oldDepths;string tech=OldWorld.DepthTech(t.oldSite),place=OldSiteCalled(u.owner,t.oldSite),who=UnitNameFor(u.owner,u.type);var n=nations[u.owner];bool brave=HasTech(u.owner,tech);
  if(surface){
   if(mine)goalSearched++;t.oldDepths=true;GateRuinFound(u.owner,t);int roll=Math.Abs(seed*31+t.x*17+t.y*13+turn)%4;string what;
   if(roll==0){int g=HushGain(t,25+Math.Abs(t.x*7+t.y)%4*10,false);n.gold+=g;if(mine)gold=n.gold;what="glass and metal that traders prize: "+g+" gold";}
   else if(roll==1&&n.research>=0){int gain=HushGain(t,Math.Max(10,ResearchCost(n.research,u.owner)/2),false);FindResearch(u.owner,gain);what="signs and drawings your scholars can half read: +"+gain+" towards "+TechNames[n.research];}
   else if(roll==2){for(int dj=-6;dj<=6;dj++)for(int di=-6;di<=6;di++){var s=StepIn(u.x,u.y,di,dj,6);if(s!=null)LearnTile(u.owner,s);}what="a great map under glass, showing the land around";}
   else if(Power[u.type]>0){u.victories=Math.Max(u.victories,2);u.promotion=Math.Max(u.promotion,1);what="that its own courage held: after a night in there the "+who+" is a Veteran";}
   else{n.gold+=30;if(mine)gold=n.gold;what="strange trinkets worth 30 gold";}
   if(mine)NoteAt(u,"The "+place+": "+OldWorld.SeenText(t.oldSite,brave)+" Your "+who+" searched the place and found "+what+"."+(brave?"":" The depths stay closed: your people fear them, and will until they know "+TechnologyCatalog.Called(tech)+"."));
  }
  if(!brave)return;if(mine&&(n.research>=0||!AvailableTech(u.owner).Any()))goalDepths++;
  // Every technology known: there is nothing left to learn there, only things to carry away.
  if(n.research<0&&!AvailableTech(u.owner).Any()){t.oldDepths=false;t.ruin=false;int worth=HushGain(t,60,true);n.gold+=worth;if(mine){gold=n.gold;NoteAt(u,"Your people went down into the depths of the "+place+". They already know all it could teach, but they brought up things worth "+worth+" gold. Nothing more is hidden there.");}return;}
  if(n.research<0){if(mine)NoteAt(u,"Your people would go down into the "+place+", but nobody is studying anything that its secrets could help. Choose something to research, then send a unit in again.");return;}
  {int gain=HushGain(t,Math.Max(10,ResearchCost(n.research,u.owner)/2),true);t.oldDepths=false;t.ruin=false;FindResearch(u.owner,gain);
   if(mine)NoteAt(u,"Your people went down into the depths of the "+place+", no longer afraid, and learned from what the old world left there: +"+gain+" towards "+TechNames[n.research]+". Nothing more is hidden there.");}}
 // The player's people learn what a kind of site was: they are told once, with the nearest one they know. It says nothing of
 // whether others have been there first.
 internal void OldWorldLearned(int owner,int tech){
  if(owner!=0||tech<0||FantasyLand)return;
  for(int k=1;k<=OldWorld.Kinds;k++){if(TechnologyCatalog.Index(OldWorld.DepthTech(k))!=tech)continue;
   var home=CapitalCity(0)??cities.Find(c=>c.owner==0);Tile near=null;int best=int.MaxValue;foreach(var t in tiles)if(t.oldSite==k&&t.seen){int d=home==null?0:Distance(home.x,home.y,t.x,t.y);if(d<best){best=d;near=t;}}
   if(near!=null)Note("Now that they know "+TechnologyCatalog.Called(OldWorld.DepthTech(k))+", your people see at last what they had called the "+OldWorld.Folk[k]+": "+OldWorld.Told(k)+". They no longer fear the depths. A unit that goes in can search them, if nobody has before.",near.y*Width+near.x);}}
}
// ---------- the opening page and the pictures ----------
public partial class RealmGame {
 // Told once at the start of a new game on the home world, before the lessons or the help page (owner order, 25 Dec 2026). It
 // must not speak of the gateways: they are only strange places until a people reads one.
 bool openingStory;Vector2 storyButton;
 const string StoryTitle="A thousand years after";
 static readonly string[] StoryLines={
  "Humanity once joined its whole world into one great machine, and let it remember everything for them. Then the machine fell silent, and nobody alive knew how to live without it. The cities emptied, and the long winter came.",
  "That was a thousand years ago. Now the ice has drawn back, the rivers run clean and the herds have returned. Your people have wandered all that time with stone tools, fire and stories.",
  "At last the land can feed a town again. Others feel the same warmth, and they too are looking for a place to stay.",
  "Here and there the works of the old world still stand. Your people keep away from them. They are afraid, and no longer remember why."};
 const string StoryEnd="This is the first year.";
 bool StoryOpen(){return openingStory&&world!=null&&!mainMenu&&!turnRunning&&world.result=="";}
 void BeginStory(){openingStory=!devRun&&world!=null&&!world.FantasyLand&&world.turn==1;}
 void DrawStory(){
  GUI.enabled=true;Fill(FullCanvas,new Color(0,0,0,.72f));
  var text=new GUIStyle(body){wordWrap=true,fontSize=17,clipping=TextClipping.Overflow};const float w=640,gap=14;float h=0;foreach(var line in StoryLines)h+=text.CalcHeight(new GUIContent(line),w-88)+gap;
  float full=88+h+34+70;var card=new Rect(640-w/2,Mathf.Max(20,400-full/2),w,full);DrawGuideFrame(card);
  var head=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=28,wordWrap=false,clipping=TextClipping.Overflow};head.normal.textColor=GlowGold;GUI.Label(new Rect(card.x+30,card.y+26,w-60,42),StoryTitle,head);
  float y=card.y+84;foreach(var line in StoryLines){float lh=text.CalcHeight(new GUIContent(line),w-88);GUI.Label(new Rect(card.x+44,y,w-88,lh),line,text);y+=lh+gap;}
  var last=new GUIStyle(text){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};last.normal.textColor=GlowGold;GUI.Label(new Rect(card.x+44,y,w-88,30),StoryEnd,last);
  var begin=new Rect(card.center.x-110,card.yMax-58,220,38);storyButton=GUI.matrix.MultiplyPoint3x4(begin.center);/* in window pixels, for the test press */if(FitButton(begin,"Begin")){openingStory=false;GUIUtility.ExitGUI();}
 }
 // Each picture's size in the tile's own pixels: kept inside the tile's 64, with its foot a little above the tile's front edge.
 static readonly float[] OldSiteWide={0,56,60,60,56,56,54,58,60,60,61};
 internal Rect OldSiteRect(int kind,Texture2D art,float sx,float gy,float s,Vector2 dry,float fit){
  float w=OldSiteWide[kind]*s*fit,h=w*art.height/Mathf.Max(1,art.width);return new Rect(sx+dry.x-w/2,gy+dry.y+(fit<1?6:13)*s-h,w,h);}
 bool DrawOldSite(Tile t,float sx,float gy,float s,Vector2 dry,float dryScale,bool river){
  var art=LookArtOf(OldSitePicture(t))??LookArtOf("oldworld-"+t.oldSite);if(art==null)return false;DrawSharp(OldSiteRect(t.oldSite,art,sx,gy,s,dry,river?Mathf.Clamp(dryScale,.55f,.85f):1),art);return true;}
}
}
