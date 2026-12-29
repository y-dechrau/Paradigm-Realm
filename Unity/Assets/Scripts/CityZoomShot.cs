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
  cityLandZoom=1.5f;cityMapScroll=new Vector2(-9999,-9999);yield return Frames(25);yield return Shot(folder,"cityzoom-corner.bmp",15);cityMapScroll=new Vector2(9999,9999);yield return Frames(25);yield return Shot(folder,"cityzoom-corner2.bmp",15);yield return Frames(5);int laid=cityShadesPainted;for(int k=0;k<8;k++){cityMapScroll-=new Vector2(k%2==0?20:-20,0);yield return Frames(3);}Probe("scrolling a little to and fro lays no new shade",cityShadesPainted==laid);cityMapScroll=Vector2.zero;Debug.Log("PROBEINFO city shades painted "+cityShadesPainted+", the slowest in "+cityShadeMs.ToString("0.0")+" ms");
  cityLandZoom=1f;int painted=0;foreach(int b in World.BuildingIds.Concat(World.FaithBuildingIds).Distinct())if(BuildingArt(b)!=null)painted++;Probe("every building has a painted icon ("+painted+")",painted==World.BuildingIds.Concat(World.FaithBuildingIds).Distinct().Count());
  for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.tech=world.nations[0].tech;cityBuildingTab=true;yield return Frames(25);yield return Shot(folder,"cityicons-list.bmp",15);cityBuildingTab=false;
  town.granary=town.library=town.walls=true;foreach(int b in new[]{30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,60,61,62,63,64})if(!town.buildings.Contains(b))town.buildings.Add(b);
  yield return Frames(25);yield return Shot(folder,"cityicons-owned.bmp",15);
  // The mill of the demonstration valley stands on its road.
  OpenValley(false);mainMenu=false;guide=false;yield return Frames(20);var by=world.cities.Where(c=>c.owner==0).OrderBy(c=>world.Distance(c.x,c.y,world.valleyMill%world.Width,world.valleyMill/world.Width)).FirstOrDefault();
  if(by!=null){cityId=by.id;cityScreen=true;detailsScreen="";cityMapScroll=Vector2.zero;foreach(float zoom in new[]{1f,2f}){cityLandZoom=zoom;yield return Frames(40);yield return Shot(folder,"cityvalley-"+Mathf.RoundToInt(zoom*100)+".bmp",15);}}
  cityLandZoom=keep;Application.Quit();
 }
}
}
