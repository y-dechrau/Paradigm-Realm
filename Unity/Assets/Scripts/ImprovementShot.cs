using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid (2 Dec 2026): "-hudShot <folder> -improveOnly" builds farms, mines, forts, roads and timber and stone camps
 // round a city and photographs them at two zooms, so the improvement art can be judged against the map's angle and scale.
 IEnumerator ImprovementShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"improve-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();world.rivalCalls.Clear();var home=world.cities.First(c=>c.owner==0);
  int k=0;
  foreach(var t in world.KeepTiles(home.y*world.Width+home.x,3).OrderBy(t=>t.y*world.Width+t.x)){
   if(PixelArt.IsWater(t.terrain)||World.IsImpassable(t.terrain)||(t.x==home.x&&t.y==home.y))continue;
   t.seen=true;int d=world.Distance(t.x,t.y,home.x,home.y);
   if(t.terrain==2){t.mine=true;continue;}
   int pick=k++%6;
   if(pick<=2){t.farm=true;t.road=pick==0;}
   else if(pick==3)t.fort=true;
   else if(pick==4)world.outposts.Add(new Outpost{owner=0,cell=t.y*world.Width+t.x,kind=(k/6)%2});
   else if(d>1){t.mine=true;}
  }
  world.Reveal();selected=-1;cityId=-1;
  foreach(int zoom in new[]{256,192,96}){isoWidth=zoom;FocusTile(home.x,home.y);yield return Frames(60);yield return Shot(folder,"improve-"+zoom+".bmp",30);}
  // Hills keep their shape under an improvement (20 Dec 2026): a row of hills south-east of the town with a mine, a fort, both camps and a bare hill.
  {var hills=world.KeepTiles(home.y*world.Width+home.x,2).Where(t=>!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.terrain!=7&&!(t.x==home.x&&t.y==home.y)).OrderBy(t=>t.y*world.Width+t.x).ToList();int n=0;
   foreach(var t in hills){world.outposts.RemoveAll(o=>o.cell==t.y*world.Width+t.x);t.terrain=2;t.rememberedTerrain=2;t.woods=0;t.farm=t.road=t.mine=t.fort=false;t.resource=0;int pick=n++%5;/* roads over the hills too (20 Dec, night): a road must keep its width on a slope */t.road=pick==0||pick==4||pick==2;if(pick==0)t.mine=true;else if(pick==1)t.fort=true;else if(pick==2||pick==3)world.outposts.Add(new Outpost{owner=0,cell=t.y*world.Width+t.x,kind=pick-2});}
   world.Reveal();foreach(int zoom in new[]{256,128,64}){isoWidth=zoom;FocusTile(home.x,home.y);yield return Frames(90);yield return Shot(folder,"improve-hills-"+zoom+".bmp",30);}}
  // Every age's farms at the middle zoom.
  isoWidth=192;FocusTile(home.x,home.y);for(int age=0;age<FarmDesigns.Length;age++){farmAgeForShots=age;yield return Frames(20);yield return Shot(folder,"improve-farms-age-"+age+".bmp",20);}farmAgeForShots=-1;
  Application.Quit();
 }
}}
