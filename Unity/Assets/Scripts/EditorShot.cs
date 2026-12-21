using System.Collections;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (21 Dec 2026): "-hudShot <folder> -editorOnly" opens the world editor in a real game, uses each tab the way
// a click does, photographs them and checks that closing puts the player's own knowledge of the map back.
public partial class RealmGame {
 IEnumerator EditorShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);int seenBefore=world.tiles.Count(t=>t.seen),unitsBefore=world.units.Count;bool metBefore=world.met.Skip(1).Any(m=>m);
  isoWidth=64;FocusTile(town.x,town.y);yield return Frames(20);yield return Shot(folder,"editor-before.bmp",10);
  OpenEditor();yield return Frames(20);
  Probe("editor: opening uncovers every tile and shows every people's units",editorOn&&world.seeAll&&world.tiles.All(t=>t.seen)&&world.units.All(u=>world.Visible(u.x,u.y)));
  int turnWas=world.turn;RequestEndTurn();yield return Frames(5);Probe("editor: the turn cannot be ended while it is open",world.turn==turnWas&&!turnRunning);
  var rival=world.cities.FirstOrDefault(c=>c.owner>0&&world.At(c.x,c.y).realm==0);var spot=rival!=null?world.At(rival.x,rival.y):world.At(town.x,town.y);
  edTab=0;EditorClick(spot,spot.y*world.Width+spot.x);FocusTile(spot.x,spot.y);yield return Frames(20);
  Probe("editor: Look reads a rival's town that the player has never seen",rival==null||world.EditorTileLines(edTile).Any(l=>l.Contains(rival.name)));
  yield return Shot(folder,"editor-look.bmp",10);
  // Land: lay hills, a resource and a road beside the player's town.
  var land=world.Workable(town).First(t=>!World.WetForChecks(t.terrain)&&(t.x!=town.x||t.y!=town.y)&&t.terrain!=7);int lc=land.y*world.Width+land.x;
  FocusTile(town.x,town.y);edTab=1;edLand=0;edTerrain=2;EditorClick(land,lc);edLand=1;edErase=false;edResource=World.IronResource;EditorClick(land,lc);edLand=2;EditorClick(land,lc);
  Probe("editor: Land lays terrain, a resource and a road",land.terrain==2&&land.resource==World.IronResource&&land.road);
  edLand=0;yield return Frames(20);yield return Shot(folder,"editor-land.bmp",10);edLand=1;yield return Frames(10);yield return Shot(folder,"editor-land-resource.bmp",10);
  // Units: set a rival Swordsman down beside the town, refuse a ship on land, then remove.
  edTab=2;edErase=false;edOwner=1;edUnit=World.SwordsmanUnit;EditorClick(land,lc);bool placed=world.units.Any(u=>u.owner==1&&u.type==World.SwordsmanUnit&&u.x==land.x&&u.y==land.y);
  edUnit=World.BattleshipUnit;int was=world.units.Count;EditorClick(land,lc);Probe("editor: Units sets a unit down for any people and refuses a ship on land",placed&&world.units.Count==was&&edSay.Contains("water"));
  edUnit=World.SwordsmanUnit;yield return Frames(20);yield return Shot(folder,"editor-units.bmp",10);
  edErase=true;EditorClick(land,lc);Probe("editor: Units removes what stands on a tile",!world.units.Any(u=>u.x==land.x&&u.y==land.y)&&world.units.Count==unitsBefore);edErase=false;
  // Towns: the player's town, one size larger.
  edTab=3;var tt=world.At(town.x,town.y);int size=town.pop;EditorClick(tt,tt.y*world.Width+tt.x);yield return Frames(20);town.pop++;yield return Shot(folder,"editor-towns.bmp",10);town.pop=size;
  // Peoples: a rival's treasury and technologies.
  edTab=4;edOwner=1;int g=world.nations[1].gold;EdGold(100);Probe("editor: Peoples changes a treasury",world.nations[1].gold==g+100);EdGold(-100);yield return Frames(20);yield return Shot(folder,"editor-peoples.bmp",10);
  CloseEditor();yield return Frames(20);
  Probe("editor: closing gives back the player's own knowledge of the map ("+seenBefore+" tiles, now "+world.tiles.Count(t=>t.seen)+")",!editorOn&&!world.seeAll&&world.tiles.Count(t=>t.seen)==seenBefore);
  Probe("editor: looking met nobody and found no gateway",world.met.Skip(1).Any(m=>m)==metBefore&&gateScene==null&&detailsScreen=="");
  Probe("editor: the changed world is still one that can be saved",world.Valid());
  FocusTile(town.x,town.y);yield return Frames(20);yield return Shot(folder,"editor-after.bmp",10);
  Application.Quit();
 }
}
}
