using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// What is left of the old world (owner order, 25 Dec 2026: "get rid of all the ancient ruins, and replace with old world ruined
// cities, crashed space station etc"). The game begins a thousand years after humanity's machines fell silent. On the home world a
// ruin is one of six works of that age (Tile.oldSite, 0 none). It stays on the map for good; nothing but a road is built on it.
// It is searched twice: the first unit to enter takes what lies on the surface, as with the old ruins; the depths stay closed
// (Tile.oldDepths), because people fear them, until whoever enters knows the technology in DepthTech. Then they are gone through once.
//   untouched: ruin, no oldDepths; surface searched: ruin and oldDepths; searched to the bottom: neither, and the site still stands.
// The fantasy world and the worlds beyond the gateways never knew that age: they keep their own relic sites (oldSite 0).
public static class OldWorld {
 public const int City=1,Station=2,SandCity=3,Power=4,Elevator=5,Vault=6,Kinds=6;
 public static readonly string[] Names={"","Ruined city of the old world","Crashed space station","Old-world city under the sand","Old-world power station","Fallen sky elevator","Sealed vault of the old world"};
 // In a sentence, after "the".
 public static readonly string[] Short={"","ruined city","crashed space station","city under the sand","old power station","fallen sky elevator","sealed vault"};
 // What people call each while nobody knows what it was (owner, 26 Dec 2026: "the civilisations dont know what it is at this time in
 // history"): a name for the look of it, after "the". The true names above are for a people that has DepthTech (World.OldSiteCalled).
 public static readonly string[] Folk={"","Hollow Towers","Fallen Star","Buried Towers","Giants' Kettles","Great Stump","Door in the Stone"};
 static readonly string[] FolkSeen={"",
  "Stone towers taller than any tree, empty as shells, with trees growing out of them.",
  "It fell burning from the sky, so the oldest stories say, and the ground around it is still scarred.",
  "The tops of towers stand out of the sand. Nobody knows how far down they go.",
  "Round vessels of stone as big as hills, cold and empty. The stories say giants cooked in them.",
  "It is wider than any tree that ever grew, and black cords as thick as a man lie all around it.",
  "A door taller than ten men is set in the rock, with no handle and no gap."};
 static readonly string[] Seen={"",
  "Its towers stand hollow, with trees growing through the floors.",
  "It fell burning from the sky long ago, and the ground around it is still scarred.",
  "Only the tops of its towers show; the streets are far below the sand.",
  "Its great chimneys are cold, and nobody living can say what it burned.",
  "The stories say it once reached all the way to the stars.",
  "Its door was made to keep something in, or everyone out."};
 // The technology with which a people stops fearing each kind's depths, from the earliest to the latest.
 static readonly string[] Tech={"","engineering","flight","writing","electricity","industrialisation","education"};
 public static bool Is(int kind){return kind>=1&&kind<=Kinds;}
 public static string DepthTech(int kind){return Is(kind)?Tech[kind]:"";}
 public static string SeenText(int kind,bool known){return Is(kind)?(known?Seen:FolkSeen)[kind]:"";}
}
public partial class World : ISerializationCallbackReceiver {
 // The sites are kept in a save as one short list instead of two more fields on every tile: tile * 16 + kind * 2 + depths closed.
 [SerializeField] List<int> oldSites=new List<int>();
 public void OnBeforeSerialize(){
  if(oldSites==null)oldSites=new List<int>();oldSites.Clear();if(tiles==null)return;
  for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t!=null&&t.oldSite>0)oldSites.Add(i*16+t.oldSite*2+(t.oldDepths?1:0));}}
 public void OnAfterDeserialize(){
  if(oldSites==null||tiles==null)return;foreach(int s in oldSites){int cell=s>>4;if(s<0||cell>=tiles.Length||tiles[cell]==null)continue;tiles[cell].oldSite=(s>>1)&7;tiles[cell].oldDepths=(s&1)!=0;}}
 bool OldSitesValid(){foreach(var t in tiles)if(t!=null&&(t.oldSite!=0||t.oldDepths)&&(!OldWorld.Is(t.oldSite)||t.realm!=0||t.oldDepths&&!t.ruin))return false;return true;}
 public const string OldSiteBlocks="The ruins of the old world stand here; only a road can be laid through them.";
 // Land an old-world site may be placed on in a new game: open ground whose own picture it can take the place of.
 static bool OldSiteGround(Tile t){return t.resource==0&&t.woods==0&&t.terrain!=7&&t.terrain!=9&&t.terrain!=17&&t.terrain!=18&&t.terrain!=19;}
 // Gives every home-world ruin that has none its kind: by its land and place, never drawing on the world's own random numbers, and
 // no kind twice before each that suits the land has been used. Also for saves from before 25 Dec 2026. Twice changes nothing.
 public void NameOldSites(){
  if(tiles==null||FantasyLand)return;var used=new int[OldWorld.Kinds+1];foreach(var t in tiles)if(t!=null&&OldWorld.Is(t.oldSite))used[t.oldSite]++;
  foreach(var t in tiles.Where(t=>t!=null&&t.realm==0&&t.ruin&&t.oldSite==0).OrderBy(t=>Lattice(seed+911,t.x,t.y,7)).ThenBy(t=>t.y*Width+t.x).ToList()){
   int kind;if(t.terrain==3)kind=OldWorld.SandCity;// its picture lies in sand of its own
   else{
    int least=int.MaxValue;for(int k=1;k<=OldWorld.Kinds;k++)if(k!=OldWorld.SandCity)least=Math.Min(least,used[k]);
    var open=new List<int>();for(int k=1;k<=OldWorld.Kinds;k++)if(k!=OldWorld.SandCity&&used[k]==least)open.Add(k);
    bool water=false;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var n=Step(t.x,t.y,dx,dy);if(n!=null&&(IsWater(n.terrain)||n.terrain==7))water=true;}
    if(water&&open.Contains(OldWorld.Power))kind=OldWorld.Power;else if(t.terrain==2&&open.Contains(OldWorld.Vault))kind=OldWorld.Vault;
    else kind=open[(int)((uint)(seed*31+t.x*7919+t.y*104729)%(uint)open.Count)];}
   t.oldSite=kind;used[kind]++;}}
 // Whether a people knows what a kind of site was, and what it is called in a sentence, after "the".
 public bool OldSiteKnown(int owner,int kind){return OldWorld.Is(kind)&&HasTech(owner,OldWorld.DepthTech(kind));}
 public string OldSiteCalled(int owner,int kind){return !OldWorld.Is(kind)?"":OldSiteKnown(owner,kind)?OldWorld.Short[kind]:OldWorld.Folk[kind];}
 // "Turn on what lies below": what the player's tile card says. Under mist it gives only what is always there.
 public string OldSiteText(Tile t,bool inSight){
  if(t==null||!OldWorld.Is(t.oldSite))return "";string name=OldSiteKnown(0,t.oldSite)?OldWorld.Names[t.oldSite]:"The "+OldWorld.Folk[t.oldSite];if(!inSight)return name;
  return name+(t.ruin&&!t.oldDepths?", not yet searched":t.oldDepths?(HasTech(0,OldWorld.DepthTech(t.oldSite))?", depths not yet searched":", depths feared until "+TechnologyCatalog.Called(OldWorld.DepthTech(t.oldSite))+" is known"):", searched to the bottom");}
 // Research from a find goes to what the people are studying. The player's figure is World.science; nations[0].progress is set from
 // it as a turn begins, so a gain written only there was lost (the scrolls of the old ruins were).
 void FindResearch(int owner,int gain){var n=nations[owner];n.progress[n.research]+=gain;if(owner==0&&research==n.research)science+=gain;}
 void SearchOldSite(Unit u,Tile t){
  bool mine=u.owner==0,surface=!t.oldDepths;string tech=OldWorld.DepthTech(t.oldSite),place=OldSiteCalled(u.owner,t.oldSite),who=UnitNameFor(u.owner,u.type);var n=nations[u.owner];bool brave=HasTech(u.owner,tech);
  if(surface){
   t.oldDepths=true;GateRuinFound(u.owner,t);int roll=Math.Abs(seed*31+t.x*17+t.y*13+turn)%4;string what;
   if(roll==0){int g=25+Math.Abs(t.x*7+t.y)%4*10;n.gold+=g;if(mine)gold=n.gold;what="glass and metal that traders prize: "+g+" gold";}
   else if(roll==1&&n.research>=0){int gain=Math.Max(10,ResearchCost(n.research,u.owner)/2);FindResearch(u.owner,gain);what="signs and drawings your scholars can half read: +"+gain+" towards "+TechNames[n.research];}
   else if(roll==2){for(int dj=-6;dj<=6;dj++)for(int di=-6;di<=6;di++){var s=StepIn(u.x,u.y,di,dj,6);if(s!=null)LearnTile(u.owner,s);}what="a great map under glass, showing the land around";}
   else if(Power[u.type]>0){u.victories=Math.Max(u.victories,2);u.promotion=Math.Max(u.promotion,1);what="that its own courage held: after a night in there the "+who+" is a Veteran";}
   else{n.gold+=30;if(mine)gold=n.gold;what="strange trinkets worth 30 gold";}
   if(mine)NoteAt(u,"The "+place+": "+OldWorld.SeenText(t.oldSite,brave)+" Your "+who+" searched the place and found "+what+"."+(brave?"":" The depths stay closed: your people fear them, and will until they know "+TechnologyCatalog.Called(tech)+"."));
  }
  if(!brave)return;
  // Every technology known: there is nothing left to learn there, only things to carry away.
  if(n.research<0&&!AvailableTech(u.owner).Any()){t.oldDepths=false;t.ruin=false;n.gold+=60;if(mine){gold=n.gold;NoteAt(u,"Your people went down into the depths of the "+place+". They already know all it could teach, but they brought up things worth 60 gold. Nothing more is hidden there.");}return;}
  if(n.research<0){if(mine)NoteAt(u,"Your people would go down into the "+place+", but nobody is studying anything that its secrets could help. Choose something to research, then send a unit in again.");return;}
  {int gain=Math.Max(10,ResearchCost(n.research,u.owner)/2);t.oldDepths=false;t.ruin=false;FindResearch(u.owner,gain);
   if(mine)NoteAt(u,"Your people went down into the depths of the "+place+", no longer afraid, and learned from what the old world left there: +"+gain+" towards "+TechNames[n.research]+". Nothing more is hidden there.");}}
 // The player's people learn what a kind of site was: they are told once, with the nearest one they know. It says nothing of
 // whether others have been there first.
 internal void OldWorldLearned(int owner,int tech){
  if(owner!=0||tech<0||FantasyLand)return;
  for(int k=1;k<=OldWorld.Kinds;k++){if(TechnologyCatalog.Index(OldWorld.DepthTech(k))!=tech)continue;
   var home=CapitalCity(0)??cities.Find(c=>c.owner==0);Tile near=null;int best=int.MaxValue;foreach(var t in tiles)if(t.oldSite==k&&t.seen){int d=home==null?0:Distance(home.x,home.y,t.x,t.y);if(d<best){best=d;near=t;}}
   if(near!=null)Note("Now that they know "+TechnologyCatalog.Called(OldWorld.DepthTech(k))+", your people see at last what they had called the "+OldWorld.Folk[k]+": "+(k==OldWorld.Power?"an ":"a ")+OldWorld.Short[k]+". They no longer fear the depths. A unit that goes in can search them, if nobody has before.",near.y*Width+near.x);}}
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
 static readonly float[] OldSiteWide={0,56,60,60,56,56,54};
 internal Rect OldSiteRect(int kind,Texture2D art,float sx,float gy,float s,Vector2 dry,float fit){
  float w=OldSiteWide[kind]*s*fit,h=w*art.height/Mathf.Max(1,art.width);return new Rect(sx+dry.x-w/2,gy+dry.y+(fit<1?6:13)*s-h,w,h);}
 bool DrawOldSite(Tile t,float sx,float gy,float s,Vector2 dry,float dryScale,bool river){
  var art=LookArtOf("oldworld-"+t.oldSite);if(art==null)return false;DrawSharp(OldSiteRect(t.oldSite,art,sx,gy,s,dry,river?Mathf.Clamp(dryScale,.55f,.85f):1),art);return true;}
}
}
