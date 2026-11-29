using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// "-hudShot <folder> -newsOnly": the World news panel, its map rings and a leader's remark, made through NewsTurn as a real turn
// would (WorldNews.cs).
public partial class RealmGame {
 System.Collections.IEnumerator NewsShots(string folder){
  System.IO.Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=System.IO.Path.Combine(Application.temporaryCachePath,"news-shot.json");System.IO.File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();for(int o=1;o<world.civCount;o++)world.met[o]=true;world.Reveal();
  void Quiet(){world.rivalCalls.Clear();if(world.researchPrompts!=null)world.researchPrompts.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();if(world.wayChoices!=null)world.wayChoices.Clear();if(world.newContacts!=null)world.newContacts.Clear();}
  Quiet();world.news.Clear();var home=world.cities.First(c=>c.owner==0);var rival=world.cities.FirstOrDefault(c=>c.owner==1);
  var before=world.TakeNewsSnapshot();
  var spot=world.tiles.Where(t=>t.realm==0&&t.seen&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.owner<0&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<3)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();
  if(spot!=null)world.cities.Add(new City{id=world.nextId++,owner=1,x=spot.x,y=spot.y,name="Lanternford"});
  if(rival!=null)rival.buildingProject=60;
  if(world.civCount>2)world.DeclareWar(1,2);
  world.NewsTurn(before);world.rivalCalls.Clear();
  Probe("news: rival deeds became news",world.news.Count>=2);
  isoWidth=128;if(spot!=null)FocusTile(spot.x,spot.y);selected=-1;cityId=-1;yield return Frames(20);
  LayOutNews();Probe("news: the panel shows and stays above the mini-map",newsMemo!=null&&newsMemo.Count>=2&&newsRects.All(r=>r.yMax<=NewsBottom));
  yield return Shot(folder,"hud-news.bmp");
  // A leader remarks on your new city beside their land.
  Quiet();world.voiceAny=-99;if(world.voiceLast!=null)world.voiceLast.Clear();
  if(rival!=null){foreach(var t in world.tiles.Where(t=>t.realm==0&&world.Distance(t.x,t.y,rival.x,rival.y)<=2))t.owner=1;
   var near=world.tiles.Where(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.owner<0&&world.Distance(t.x,t.y,rival.x,rival.y)>=3&&world.Distance(t.x,t.y,rival.x,rival.y)<=5&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<2)).FirstOrDefault();
   if(near!=null){before=world.TakeNewsSnapshot();world.cities.Add(new City{id=world.nextId++,owner=0,x=near.x,y=near.y,name="Brashwick"});world.NewsTurn(before);}}
  Probe("news: a neighbour speaks up",world.rivalCalls.Count>0);yield return Frames(15);yield return Shot(folder,"hud-news-remark.bmp");
  Application.Quit();
 }
}
}
