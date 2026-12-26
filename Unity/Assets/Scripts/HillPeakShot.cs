using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (26 Dec 2026): "-hudShot <folder> -hillPeakOnly" lays a green range, a red one and a lone mountain among hills on
// every side and photographs where they meet.
public partial class RealmGame {
 IEnumerator HillPeakShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);var mid=world.tiles.Where(a=>a.realm==0&&a.y>9&&a.y<world.Height-9&&world.Distance(a.x,a.y,town.x,town.y)>9&&LookMood(a,63.9f,27.5f)>.6f).OrderBy(a=>world.Distance(a.x,a.y,town.x,town.y)).ThenBy(a=>a.y*world.Width+a.x).First();/* where mountains carry pines */var area=world.TilesAround(mid.x,mid.y,6).Where(a=>a.realm==0&&!world.cities.Any(c=>c.x==a.x&&c.y==a.y)).ToList();if(!area.Contains(mid))area.Add(mid);
  var near=world.TilesAround(mid.x,mid.y,3).ToList();var peaks=new List<Tile>{mid};foreach(int k in new[]{0,3,5}){var a=world.Step(mid.x,mid.y,World.HexDi[k],World.HexDj[k]);if(a!=null)peaks.Add(a);}
  var lone=world.At(mid.x-3,mid.y+2);peaks.Add(lone);
  foreach(int land in new[]{0,3}){
   foreach(var a in area){a.terrain=peaks.Contains(a)?5:near.Contains(a)&&(land==0||a.y>mid.y&&world.Distance(a.x,a.y,mid.x,mid.y)<=2)||land==0&&world.Distance(a.x,a.y,lone.x,lone.y)<=1?2:land;a.woods=0;a.farm=a.mine=a.road=false;a.resource=0;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;}
   if(land==0){int n=0;foreach(var a in area)if(a.terrain==2){n++;if(n%5==0)a.woods=1;else if(n%7==0)a.farm=true;}}
   world.seeAll=true;/* a picture only, no turn is played */world.Reveal();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}
   for(int turn=0;turn<1;turn++){LookRangesForget();ClearIso();ClearReliefs();
    foreach(int zoom in new[]{256,128,64}){isoWidth=zoom;FocusTile(mid.x,mid.y);yield return Frames(70);yield return Shot(folder,"hillpeak-"+(land==0?"green-":"dry-")+zoom+".bmp",10);}}
   // How far up the page a hill's land comes over the mountain behind it, in design pixels below the middle of the mountain's tile.
   float highest=99;int asked=0;foreach(var p in peaks)foreach(int k in new[]{1,2}){var hill=world.Step(p.x,p.y,World.HexDi[k],World.HexDj[k]);if(hill==null||hill.terrain!=2)continue;asked++;var land2=ReliefOf(hill,hill).ground;float side=k==1?32:-32;
    for(float y=-34;y<8;y+=.5f)for(float x=-side-26;x<=-side+26;x+=2){float h=land2.At(x,y);if(h>1.5f)highest=Mathf.Min(highest,30+y-h);}}
   Probe("hills: no hill in front of a mountain is drawn up over its foot ("+asked+" meetings, highest "+highest.ToString("0.0")+" below the middle)",asked>1&&highest>=13);
   Probe("hills: a hill beside a mountain is still a hill",peaks.SelectMany(p=>Enumerable.Range(0,6).Select(k=>world.Step(p.x,p.y,World.HexDi[k],World.HexDj[k]))).Where(a=>a!=null&&a.terrain==2).Average(a=>ReliefOf(a,a).stand)>5);
   isoWidth=256;FocusTile(lone.x,lone.y);yield return Frames(70);yield return Shot(folder,"hillpeak-"+(land==0?"green":"dry")+"-lone.bmp",10);
  }
  Application.Quit();
 }
}
}
