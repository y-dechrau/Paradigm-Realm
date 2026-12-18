using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (18 Dec 2026): "-hudShot <folder> -cityZoomOnly" opens a city's screen and photographs its land at 50%, 100% and 200%.
public partial class RealmGame {
 System.Collections.IEnumerator CityZoomShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.LearnHomeWorldForShots();world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);cityId=town.id;cityScreen=true;cityBuildingTab=false;cityMapScroll=Vector2.zero;float keep=cityLandZoom;
  foreach(float zoom in new[]{.5f,1f,2f}){cityLandZoom=zoom;cityMapScroll=Vector2.zero;yield return Frames(25);yield return Shot(folder,"cityzoom-"+Mathf.RoundToInt(zoom*100)+".bmp",15);}
  cityLandZoom=keep;Application.Quit();
 }
}
}
