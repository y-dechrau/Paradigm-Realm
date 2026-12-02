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
  // Every age's farms at the middle zoom.
  isoWidth=192;FocusTile(home.x,home.y);for(int age=0;age<FarmDesigns.Length;age++){farmAgeForShots=age;yield return Frames(20);yield return Shot(folder,"improve-farms-age-"+age+".bmp",20);}farmAgeForShots=-1;
  Application.Quit();
 }
}}
