using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (23 Dec 2026): "-hudShot <folder> -seaOnly" lays out a coast with bays, an island, coral, a lake, a rocky and an icy
// shore beside open ocean, and photographs the painted sea (SeaGround.cs) at three zooms.
public partial class RealmGame {
 IEnumerator SeaShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);var mid=world.At(town.x+12,town.y);var area=new List<Tile>();
  for(int dy=-8;dy<=8;dy++)for(int dx=-11;dx<=11;dx++){var a=world.StepIn(mid.x,mid.y,dx,dy,12);if(a==null||a.realm!=0||area.Contains(a))continue;area.Add(a);
   bool land=dx<-3+2.2f*Mathf.Sin(dy*.9f)+(dy>3?1:0);int t=land?(dy<-5?18:dy>6?14:dx<-7&&dy>-2&&dy<2?3:0):4;
   if(!land&&((dx==5||dx==6)&&(dy==0||dy==-1)||dx==5&&dy==1))t=0;/* an island */if(!land&&(dx>=1&&dx<=2&&dy>=2&&dy<=3||dx==2&&dy==-3||dx==7&&dy==2))t=12;/* coral */if(land&&dx==-7&&(dy==3||dy==4))t=6;/* a lake */
   a.terrain=t;a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=false;a.owner=-1;}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();var stand=world.StepIn(mid.x,mid.y,-6,0,12);if(stand!=null)world.Add(0,3,stand.x,stand.y);
  for(int k=0;k<world.met.Length;k++)world.met[k]=true;world.seeAll=true;/* a photograph, no turn is played */world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}LookRangesForget();ClearIso();yield return Frames(5);while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  foreach(int z in new[]{128,64,32}){isoWidth=z;FocusTile(mid.x-(z==128?2:0),mid.y);yield return Frames(120);yield return Shot(folder,"sea-"+z+".bmp",20);}
  {isoWidth=128;FocusTile(mid.x-2,mid.y);yield return Frames(120);int two=0;foreach(var e in seas.Values)if(e.more!=null)two++;if(SeaIsPainted)Probe("sea: the sea has its three frames ("+two+")",two>40);else Probe("sea: the first sea is shown: no painted picture lies over it",seas.Count>40&&seas.Values.All(e=>e.tex==null||e.mouths!=0));float t0=Time.realtimeSinceStartup;yield return Shot(folder,"sea-move-a.bmp",2);float t1=Time.realtimeSinceStartup;while(Time.realtimeSinceStartup-t1<1.2f/SeaRate)yield return null;yield return Shot(folder,"sea-move-b.bmp",2);}
  // The painter of 23 Dec is kept and checked, though the owner put the first sea back on 27 Dec 2026 (SeaIsPainted).
  {var a=new SeaGround.Site{col=10,row=6,scale=2,land=new int[SeaGround.Count]};var b=new SeaGround.Site{col=10,row=6,scale=2,land=new int[SeaGround.Count],phase=1};for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3;a.land[k]=b.land[k]=di>=1?0:4;}var pa=SeaGround.Paint(a);var pb=SeaGround.Paint(b);int diff=0;for(int k=0;k<pa.Length;k++)if(pa[k]!=pb[k])diff++;Probe("sea: the second picture differs a little from the first ("+diff+" of "+pa.Length+")",diff>pa.Length/50&&diff<pa.Length*3/4);}
  if(SeaIsPainted)Probe("sea: tiles were painted ("+seasPainted+")",seasPainted>60);
  bool same=true;{var s=new SeaGround.Site{col=10,row=6,scale=2,land=new int[SeaGround.Count]};for(int k=0;k<SeaGround.Count;k++)s.land[k]=4;var one=SeaGround.Paint(s);var two=SeaGround.Paint(s);for(int k=0;k<one.Length;k++)if(one[k]!=two[k])same=false;Probe("sea: open ocean is painted, and the same each time",same&&one.Count(c=>(c>>24)==255)>one.Length/2);}
  {/* two tiles side by side, land three steps east of the first: where their pictures overlap the pixels agree */var a=new SeaGround.Site{col=10,row=6,scale=1,land=new int[SeaGround.Count]};var b=new SeaGround.Site{col=11,row=6,scale=1,land=new int[SeaGround.Count]};for(int k=0;k<SeaGround.Count;k++){int di=k%SeaGround.Cols-3;a.land[k]=di>=3?0:4;b.land[k]=di>=2?0:4;}var pa=SeaGround.Paint(a);var pb=SeaGround.Paint(b);int w=SeaGround.Wide(a),h=SeaGround.Tallness(a),off=0,both=0;for(int y=0;y<h;y++)for(int x=64;x<w;x++){uint ca=pa[y*w+x],cb=pb[y*w+x-64];if((ca>>24)!=255||(cb>>24)!=255)continue;both++;int dr=Mathf.Abs((int)(ca>>16&255)-(int)(cb>>16&255)),dg=Mathf.Abs((int)(ca>>8&255)-(int)(cb>>8&255)),db=Mathf.Abs((int)(ca&255)-(int)(cb&255));if(dr+dg+db>6)off++;}Probe("sea: neighbouring tiles agree where they meet ("+off+" of "+both+")",both>0&&off==0);}
  {var s=new SeaGround.Site{col=10,row=6,scale=2,land=new int[SeaGround.Count]};var all=SeaGround.Paint(s);Probe("sea: land with no water near has no sea on it",all.All(c=>c==0));}
  Application.Quit();
 }
}
}
