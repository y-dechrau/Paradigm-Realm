using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-hudShot <folder> -volcanoOnly" stands two volcanoes among hills, grassland and a mountain, as in
// the owner's picture, and photographs them at three zooms; "-oldVolcano" shows the cone painted in the ground as it was.
public partial class RealmGame {
 IEnumerator VolcanoShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  if(System.Environment.GetCommandLineArgs().Contains("-oldVolcano")){lookVolcanoArt=0;PixelArt.VolcanoPainted=false;}
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);var area=new List<Tile>();for(int dy=-5;dy<=5;dy++)for(int dx=-5;dx<=5;dx++){var a=world.StepIn(town.x+8,town.y,dx,dy,5);if(a!=null&&a.realm==0&&!area.Contains(a))area.Add(a);}
  foreach(var a in area){a.terrain=0;a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=false;}
  var mid=world.At(town.x+8,town.y);mid.terrain=17;
  // Hills on every side of the first volcano; a second volcano two tiles east with a mountain behind and grass in front.
  for(int k=0;k<6;k++){var a=world.Step(mid.x,mid.y,World.HexDi[k],World.HexDj[k]);if(a!=null)a.terrain=2;}
  var east=world.StepIn(mid.x,mid.y,3,0,5);if(east!=null){east.terrain=17;var back=world.Step(east.x,east.y,World.HexDi[1],World.HexDj[1]);if(back!=null)back.terrain=5;var front=world.Step(east.x,east.y,World.HexDi[4],World.HexDj[4]);if(front!=null)front.terrain=1;}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();foreach(int dx in new[]{-2,1,4}){var at=world.StepIn(mid.x,mid.y,dx,2,5);if(at!=null)world.Add(0,3,at.x,at.y);}
  world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}LookRangesForget();ClearIso();
  Probe("volcano: its pictures load",LookArt("volcano-0")!=null&&LookArt("volcano-1")!=null);
  Probe("volcano: a volcano at home has its picture, and so have the Magma fields in the Depths",LookVolcanoHere(mid,mid)==(lookVolcanoArt==1)&&LookVolcanoHere(new Tile{terrain=17,realm=3},new Tile{terrain=17,realm=3})==(lookVolcanoArt==1));
  {var r=LookVolcanoRect(mid,0,0,1);Probe("volcano: it is about as wide as a lone mountain and stands on its tile ("+r.width.ToString("0")+" x "+r.height.ToString("0")+", foot "+r.yMax.ToString("0")+")",r.width>64&&r.width<90&&r.yMax>10&&r.yMax<24);}
  foreach(int z in new[]{128,96,48}){isoWidth=z;FocusTile(mid.x+1,mid.y);yield return Frames(40);yield return Shot(folder,"volcano-"+z+".bmp",20);}
  Application.Quit();
 }
}
}
