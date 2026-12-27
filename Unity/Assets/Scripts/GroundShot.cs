using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-hudShot <folder> -groundOnly" lays out stripes of every open land with its painted ground
// (LandGround.cs), a river, glaciers and tribal villages, and photographs them at three zooms.
public partial class RealmGame {
 IEnumerator GroundShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);var mid=world.At(town.x+9,town.y);var area=new List<Tile>();int[] lands={0,16,9,8,20,10,14};
  for(int dy=-6;dy<=6;dy++)for(int dx=-7;dx<=7;dx++){var a=world.StepIn(mid.x,mid.y,dx,dy,7);if(a==null||a.realm!=0||area.Contains(a))continue;area.Add(a);a.terrain=lands[(dx+7)/2%lands.Length];a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=false;}
  // A village on each land, a glacier or two on the ice and the tundra.
  for(int k=0;k<7;k++){var v=world.StepIn(mid.x,mid.y,-7+k*2,(k&1)==0?-1:1,7);if(v!=null&&area.Contains(v)){v.village=true;}}
  foreach(int dy in new[]{-3,2}){var g=world.StepIn(mid.x,mid.y,5,dy,7);if(g!=null)g.terrain=15;g=world.StepIn(mid.x,mid.y,-1,dy+1,7);if(g!=null)g.terrain=15;}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();foreach(int dx in new[]{-6,-3,0,3,6})foreach(int dy in new[]{-3,3}){var at=world.StepIn(mid.x,mid.y,dx,dy,7);if(at!=null&&at.terrain!=15)world.Add(0,3,at.x,at.y);}
  world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}LookRangesForget();ClearIso();
  Probe("ground: the glacier pictures load",LookArt("glacier-0")!=null&&LookArt("glacier-1")!=null);
  Probe("ground: every open land has a painted ground and woodland, hills and mountains have none",lands.All(l=>PixelArt.PaintedKind(l)>0)&&PixelArt.PaintedKind(3)==0&&PixelArt.PaintedKind(1)<0&&PixelArt.PaintedKind(2)<0&&PixelArt.PaintedKind(5)<0&&PixelArt.PaintedKind(4)<0);
  Probe("ground: the village picture is set into its land",VillagePicture()!=null&&VillagePicture().name=="village-camp-set");
  if(System.Environment.GetCommandLineArgs().Contains("-joinsOnly")){yield return JoinShots(folder,mid);Application.Quit();yield break;}
  if(Application.isBatchMode){SheetKnow(mid,9);Sheet(folder,"ground.bmp",mid,8,6,2,0,0);yield return JoinShots(folder,mid);Application.Quit();yield break;}
  foreach(int z in new[]{128,64,32}){isoWidth=z;FocusTile(mid.x,mid.y);yield return Frames(90);yield return Shot(folder,"ground-"+z+".bmp",20);}
  Probe("ground: tiles were painted ("+sandsPainted+")",sandsPainted>40);
  // The rocky coast (26 Dec 2026): sea to the west and south, grass, hills and a wood inland.
  foreach(var a in area){int dx=a.x-mid.x,dy=a.y-mid.y;a.woods=0;a.village=false;a.terrain=dy>=4||dx<=-5&&dy>-4?4:dx<=-2||dy>=2?18:dx<=0&&dy<-2?18:dx==2&&dy<0?1:dx>=4?2:0;}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));{var at=world.At(mid.x,mid.y+1);if(at!=null)world.Add(0,3,at.x,at.y);}world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}LookRangesForget();ClearIso();
  {// Two tiles side by side, one above the other, and the two ends of a round world must paint the same pixels where they overlap.
   System.Func<int,int,SandGround.Site> at=(c,r)=>new SandGround.Site{kind=LandGround.Crag,col=c,row=r,width=40,scale=2};var p=LandGround.Paint(at(4,6));int w=SandGround.Wide(at(4,6)),h=SandGround.Tallness(at(4,6)),same=0,other=0,round=0;
   var q=LandGround.Paint(at(5,6));for(int y=0;y<h;y++)for(int x=128;x<w;x++){uint a=p[y*w+x],b=q[y*w+x-128];if(a==0||b==0)continue;if(a==b)same++;else other++;}
   q=LandGround.Paint(at(4,7));for(int y=60;y<h;y++)for(int x=64;x<w;x++){uint a=p[y*w+x],b=q[(y-60)*w+x-64];if(a==0||b==0)continue;if(a==b)same++;else other++;}
   var west=LandGround.Paint(at(0,6));var east=LandGround.Paint(at(40,6));for(int i=0;i<west.Length;i++)if(west[i]!=east[i])round++;
   var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<4;i++)LandGround.Paint(at(9+i,9));long rock=clock.ElapsedMilliseconds;clock.Restart();for(int i=0;i<4;i++){var g=at(9+i,9);g.kind=LandGround.Grass;LandGround.Paint(g);}
   Probe("ground: rocky tiles run on without a seam ("+same+" alike, "+other+" not) and round the world ("+round+" not); "+rock/4f+" ms a tile, grass "+clock.ElapsedMilliseconds/4f,same>300&&other==0&&round*200<west.Length);}
  Probe("ground: the rocky coast has a painted ground of its own",PixelArt.PaintedKind(18)==LandGround.Crag);
  foreach(int z in new[]{128,64,32}){isoWidth=z;FocusTile(mid.x-1,mid.y+1);yield return Frames(90);yield return Shot(folder,"rocky-"+z+".bmp",20);}
  yield return JoinShots(folder,mid);
  Application.Quit();
 }
 // Owner, 27 Dec 2026: the joins between lands, and rivers that come to a lake. Lakes with a river from each of the six sides, and a corner
 // of steppe, desert and wasteland. Without a window it is put together by Sheet (HarbourShot.cs).
 IEnumerator JoinShots(string folder,Tile mid)
 {
  var area=new List<Tile>();for(int dy=-8;dy<=8;dy++)for(int dx=-12;dx<=12;dx++){var a=world.StepIn(mid.x,mid.y,dx,dy,12);if(a==null||a.realm!=0||area.Contains(a))continue;area.Add(a);a.terrain=0;a.woods=0;a.resource=0;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=false;}
  int rivers=0;for(int k=0;k<6;k++){var lake=world.StepIn(mid.x,mid.y,-8+(k%3)*7,k<3?-4:3,12);if(lake==null)continue;lake.terrain=6;var beside=world.Step(lake.x,lake.y,World.HexDi[(k+3)%6],World.HexDj[(k+3)%6]);if(beside!=null)beside.terrain=6;var t=lake;for(int n=0;n<2;n++){t=world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(t!=null)t.terrain=7;}rivers++;}
  world.units.RemoveAll(u=>area.Contains(world.At(u.x,u.y)));if(world.animals!=null)world.animals.Clear();world.ResetRiverLinks();world.seeAll=true;/* a photograph, no turn is played */world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;}for(int k=0;k<world.met.Length;k++)world.met[k]=true;Quiet();LookRangesForget();ClearIso();yield return Frames(5);Quiet();SheetKnow(mid,14);
  if(Application.isBatchMode){Sheet(folder,"mouths.bmp",world.StepIn(mid.x,mid.y,-1,0,12),11,13,2,0,0);foreach(int up in new[]{-4,3})Sheet(folder,"mouths-"+(up<0?"north":"south")+".bmp",world.StepIn(mid.x,mid.y,-1,up,12),8,3,4,0,0);}else{isoWidth=128;foreach(int side in new[]{-6,4}){FocusTile(world.StepIn(mid.x,mid.y,side,0,12).x,mid.y);yield return Frames(90);Quiet();yield return Shot(folder,"mouths-"+(side<0?"west":"east")+".bmp",20);}}
  int open=0,all=0;foreach(var a in area.Where(a=>a.terrain==7)){SeaShown e;var sh=SeaAround(a,7);if(sh.mouths==0)continue;for(int k=0;k<6;k++)if((sh.mouths>>k&1)!=0){all++;var n=world.Step(a.x,a.y,World.HexDi[k],World.HexDj[k]);if(seas.TryGetValue(n.y*world.Width+n.x,out e)&&(e.mouths>>((k+3)%6)&1)!=0&&(e.widths>>(2*((k+3)%6))&3)==(sh.widths>>(2*k)&3))open++;}}
  Probe("mouths: the river's tile and the lake's agree on every mouth and its width ("+open+" of "+all+", "+rivers+" rivers)",all>=6&&open==all);
  foreach(var a in area){int dx=a.x-mid.x,dy=a.y-mid.y;int bend=(int)Mathf.Round(Mathf.Sin(dx*1.3f));a.terrain=dy+bend<-1?20:dy+bend<=1?3:dx<0?10:dx<4?0:16;}for(int k=0;k<9;k++){var a=world.StepIn(mid.x,mid.y,-6,-4+k,12);if(a!=null)a.terrain=7;}
  world.ResetRiverLinks();foreach(var a in area)a.rememberedTerrain=a.terrain;ClearIso();yield return Frames(5);
  if(Application.isBatchMode){SheetKnow(mid,14);Sheet(folder,"joins.bmp",mid,8,5,3,0,0);}else{isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(90);Quiet();yield return Shot(folder,"joins.bmp",20);}
 }
}
}
