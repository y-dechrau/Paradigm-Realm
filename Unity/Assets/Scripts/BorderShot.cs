using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (18 Dec 2026): "-hudShot <folder> -borderOnly" founds a town, lays a neighbour's land against it and photographs the
// borders and the rings under units at three zooms.
public partial class RealmGame {
 System.Collections.IEnumerator BorderShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);
  // A neighbour's land against yours on the east, and one tile of theirs cut into your side, to show both lines and every kind of corner.
  foreach(var t in world.tiles)if(t.realm==0&&t.terrain!=7&&t.owner<0){int dx=t.x-town.x,dy=t.y-town.y;if(dx>=1&&dx<=5&&Mathf.Abs(dy)<=3)t.owner=1;}
  Probe("borders: the whole border of a tile is one picture four times the tile's size",PixelArt.HexBorder(5).w==PixelArt.HW*PixelArt.BorderFine&&PixelArt.Misc(7).w==32*PixelArt.BorderFine);
  {var cv=PixelArt.HexBorder(1);int f=PixelArt.BorderFine;System.Func<int,int,uint> alpha=(x,y)=>cv.Get(x*f+f/2,y*f+f/2)>>24;
   Probe("borders: the line lies on the frontier edge only and fades inwards ("+alpha(62,20)+", "+alpha(58,20)+", "+alpha(50,20)+", "+alpha(2,20)+")",alpha(62,20)>200&&alpha(58,20)<alpha(62,20)&&alpha(58,20)>0&&alpha(50,20)==0&&alpha(2,20)==0);}
  foreach(int zoom in new[]{128,64,32}){isoWidth=zoom;FocusTile(town.x+1,town.y);yield return Frames(30);yield return Shot(folder,"border-"+zoom+".bmp",20);}
  var unit=world.units.FirstOrDefault(u=>u.owner==0);if(unit!=null){isoWidth=128;selected=unit.id;FocusTile(unit.x,unit.y);yield return Frames(30);yield return Shot(folder,"border-unit-selected.bmp",20);}
  Application.Quit();
 }
}
}
