using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (25 Dec 2026): "-hudShot <folder> -oldWorldOnly" photographs the opening page and the six works of the old world
// (OldWorld.cs) on their land at three zooms, with one under mist, one on a hill, one on a river and one among woods.
public partial class RealmGame {
 // The four of 26 Dec 2026 on their land, the drowned city off a coast, and highways in all three directions over grass, desert and tundra.
 IEnumerator OldWorldNewShots(string folder,int mx,int my,List<Tile> area){
  foreach(var a in area){a.terrain=0;a.woods=0;a.resource=0;a.road=a.farm=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;}
  System.Func<int,int,Tile> at=(di,dj)=>world.StepIn(mx,my,di,dj,7);
  foreach(var a in area){int dy=a.y-my;if(dy>=3)a.terrain=dy>=5?4:12;int right=world.DeltaX(mx,a.x);if(dy<3&&right>=3)a.terrain=3;if(dy<=-4&&right<3)a.terrain=8;}
  var garden=at(4,-2);var pit=at(-3,1);var glass=at(5,1);var sunk=world.At(mx-1,my+4);pit.terrain=2;sunk.terrain=4;foreach(var a in area)if(a.y-my>=3)a.terrain=4;garden.oldSite=OldWorld.Garden;pit.oldSite=OldWorld.Pit;glass.oldSite=OldWorld.Glass;sunk.oldSite=OldWorld.Sunken;garden.ruin=pit.ruin=glass.ruin=sunk.ruin=true;
  var city=world.At(mx-5,my-1);city.oldSite=OldWorld.City;city.ruin=true;
  System.Action<Tile,int,int,int> lay=(from,k,n,skip)=>{var t=from;for(int i=0;i<n&&t!=null;i++){if(i!=skip&&t.oldSite==0&&OldRoads.Ground(t.terrain)&&area.Contains(t)&&t.oldWay==0)t.oldWay=1<<(k%3);t=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);}};
  lay(world.Step(city.x,city.y,1,0),0,12,6);lay(world.At(mx-1,my-6),1,5,-1);lay(world.At(mx+3,my+1),2,2,-1);lay(world.At(mx+6,my-6),2,5,-1);
  var road=world.At(mx-1,my-1);road.road=true;var next=world.Step(road.x,road.y,World.HexDi[1],World.HexDj[1]);if(next!=null)next.road=true;next=world.Step(road.x,road.y,World.HexDi[4],World.HexDj[4]);if(next!=null)next.road=true;
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));world.Add(0,World.BoatUnit,sunk.x+1,sunk.y);world.Add(0,3,garden.x-1,garden.y);world.Add(0,1,pit.x+1,pit.y);world.Add(0,3,mx+1,my-3);world.Reveal();
  foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;a.rememberedOwner=-1;a.rememberedRoad=a.road;a.rememberedFarm=false;}foreach(var u in world.units)u.exploring=false;while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;LookRangesForget();ClearIso();selected=-1;
  foreach(var a in new[]{road,pit})Probe("old world: the card of "+a.x+","+a.y+" names what is there",a.oldWay==0||world.OldRoadShown(a,world.KnownTile(a))&&world.OldRoadText(0)==OldRoads.Folk);
  oldRoadsDrawn=0;foreach(int z in new[]{128,96,64,48}){while(world.NextNewGate()!=null){}gateScene=null;isoWidth=z;FocusTile(mx,my-1);yield return Frames(35);yield return Shot(folder,"newsites-"+z+".bmp",12);}
  Probe("old world: the highways are painted ("+oldRoadsDrawn+")",oldRoadsDrawn>20);
  isoWidth=128;FocusTile(sunk.x,sunk.y);yield return Frames(35);yield return Shot(folder,"sunken-128.bmp",12);isoWidth=128;FocusTile(mx+4,my-1);yield return Frames(35);yield return Shot(folder,"desert-128.bmp",12);
 }
 IEnumerator OldWorldShots(string folder){
  System.IO.Directory.CreateDirectory(folder);for(int k=1;k<=OldWorld.Kinds;k++)Probe("old world: picture "+k+" loads",LookArtOf("oldworld-"+k)!=null);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=true;StartGame();hasSession=true;yield return Frames(20);
  Probe("old world: the opening page does not hold up a test run",!StoryOpen());
  // As a player begins: a fantasy game has no such page, a game of the kingdoms has, and Begin closes it.
  {bool dev=devRun;try{devRun=false;setupFantasyRivals=true;StartGame();}finally{devRun=dev;}Probe("old world: a game on the fantasy world has no opening page",world.FantasyLand&&!StoryOpen());
   try{devRun=false;setupFantasyRivals=false;StartGame();}finally{devRun=dev;}Probe("old world: a new game of the kingdoms opens with it",!world.FantasyLand&&StoryOpen());yield return Frames(6);
   float bx=storyButton.x,by=storyButton.y;yield return Send(Mouse(EventType.MouseDown,bx,by));yield return Send(Mouse(EventType.MouseUp,bx,by));yield return Frames(3);Probe("old world: Begin closes it and the game goes on",!StoryOpen());}
  openingStory=true;yield return Frames(4);Probe("old world: the opening page is open and nothing else can be pressed",StoryOpen()&&PromptOpen());yield return Shot(folder,"opening.bmp",20);
  openingStory=false;yield return Frames(4);yield return Shot(folder,"after-opening.bmp",20);Probe("old world: the lessons follow it",tutorialStep==0);
  guide=false;tutorialOn=false;tutorialStep=-1;
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);int mx=town.x+9,my=town.y;var area=new List<Tile>();for(int dy=-6;dy<=6;dy++)for(int dx=-7;dx<=7;dx++){var a=world.StepIn(mx,my,dx,dy,7);if(a!=null&&a.realm==0&&!area.Contains(a))area.Add(a);}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();
  foreach(var a in area){a.terrain=0;a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=a.mine=a.fort=false;a.owner=-1;}
  foreach(var a in area)a.oldWay=0;
  // Two rows of three: city, station and buried city; power station, elevator and vault. Desert under the third, woods round the first, a hill under the vault.
  int[] px={-3,0,3,-3,0,3},py={-2,-2,-2,2,2,2};var at=new Tile[7];for(int k=1;k<=6;k++){at[k]=world.StepIn(mx,my,px[k-1],py[k-1],7);at[k].oldSite=k;at[k].ruin=true;}
  for(int k=0;k<6;k++){System.Action<Tile,int> put=(m,land)=>{var n=world.Step(m.x,m.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.oldSite==0)n.terrain=land;};put(at[1],1);put(at[3],3);if(k<3)put(at[6],2);if(k==4)put(at[4],6);}
  at[1].terrain=1;at[3].terrain=3;at[6].terrain=2;at[5].terrain=16;at[2].terrain=8;at[4].ruin=false;/* searched to the bottom: it still stands */at[2].oldDepths=true;at[1].road=true;{var n=world.Step(at[1].x,at[1].y,World.HexDi[0],World.HexDj[0]);if(n!=null)n.road=true;}
  world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;a.rememberedOwner=-1;a.rememberedRoad=a.road;}foreach(int k in new[]{1,3,4,6}){world.Add(0,k==4?1:3,at[k].x,at[k].y+(at[k].y+1<world.MainHeight?1:0));}world.Reveal();foreach(var u in world.units)u.exploring=false;while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;LookRangesForget();ClearIso();selected=-1;
  for(int k=1;k<=OldWorld.Kinds;k++){var art=LookArtOf("oldworld-"+k);if(art==null)continue;var r=OldSiteRect(k,art,0,0,1,Vector2.zero,1);Probe("old world: "+OldWorld.Names[k]+" stays in its tile's width with its foot on it ("+r.width.ToString("0")+" x "+r.height.ToString("0")+", foot "+r.yMax.ToString("0")+")",r.width<=62&&r.yMax<=20&&r.yMax>4);}
  Probe("old world: the tile card says what is known",world.OldSiteText(at[2],true).Contains("feared")&&world.OldSiteText(at[1],true).Contains("not yet searched")&&world.OldSiteText(at[4],true).Contains("bottom")&&world.OldSiteText(at[4],false)=="The "+OldWorld.Folk[4]);
  foreach(int z in new[]{128,96,64,40}){while(world.NextNewGate()!=null){}gateScene=null;isoWidth=z;FocusTile(mx,my);yield return Frames(25);yield return Shot(folder,"oldworld-"+z+".bmp",10);}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));world.Reveal();foreach(var a in area)a.seen=true;ClearIso();isoWidth=96;FocusTile(mx,my);yield return Frames(40);Probe("old world: under mist it still stands",!world.Visible(at[2].x,at[2].y));yield return Shot(folder,"oldworld-mist.bmp",20);
  yield return OldWorldNewShots(folder,mx,my,area);
  Application.Quit();
 }
}
}
