using System.Collections;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -riverFarmOnly" lays farms, a mine and a fort on river tiles and sees that nothing but the
// roads' bridges crosses the water (owner: "no tile improvement (excluding bridges and dams) should cross a river").
public partial class RealmGame {
 IEnumerator RiverFarmShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0){t.seen=true;t.rememberedTerrain=t.terrain;}world.Reveal();
  var rivers=world.tiles.Where(t=>t.realm==0&&t.terrain==7&&t.gateLink==0&&t.oldSite==0&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<3)).ToList();
  // Alone on a river: field pixels on one bank only.
  int looked=0,both=0,empty=0;float share=0;
  foreach(var t in rivers.Take(60)){bool was=t.farm;t.farm=true;compositeBudgetOn=false;var e=FieldsOf(t);compositeBudgetOn=true;if(e.site==null||e.site.bank==null){t.farm=was;fields.Remove(t.y*world.Width+t.x);continue;}
   var s=new FarmFields.Site{col=e.site.col,row=e.site.row,width=e.site.width,farm=e.site.farm,road=e.site.road,room=e.site.room,bank=e.site.bank,keep=e.site.keep,side=e.site.side,scale=2};var px=FarmFields.Paint(s);int w=FarmFields.Wide(s),h=FarmFields.Tallness(s);int mine=0,over=0;byte own=e.site.side[6];
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){if(px[y*w+x]>>24!=255)continue;int bx=Mathf.FloorToInt((x+.5f)/2-33+32+FarmFields.Room),by=Mathf.FloorToInt((y+.5f)/2-21+20+FarmFields.Room);if(e.site.bank[by*FarmFields.RW+bx]==own)mine++;else over++;}
   looked++;if(over>12)both++;if(mine<400)empty++;share+=mine;t.farm=was;fields.Remove(t.y*world.Width+t.x);}
  Probe("river farms: no farm lies on both banks ("+both+" of "+looked+")",looked>20&&both==0);Probe("river farms: each still has fields to show ("+empty+" nearly bare, "+(share/Mathf.Max(1,looked)).ToString("0")+" pixels on average)",empty*8<=looked);
  // A stretch of river with everything on it.
  var mid=rivers.OrderByDescending(t=>rivers.Count(q=>world.Distance(q.x,q.y,t.x,t.y)<=4)).First();int n=0;foreach(var t in rivers.Where(q=>world.Distance(q.x,q.y,mid.x,mid.y)<=6).OrderBy(q=>world.Distance(q.x,q.y,mid.x,mid.y))){int what=n++%5;t.farm=what<3;t.mine=what==3;t.fort=what==4;t.resource=0;t.woods=0;}
  foreach(int k in new[]{1,4}){var t=world.Step(mid.x,mid.y,World.HexDi[k],World.HexDj[k]);if(t!=null&&!PixelArt.IsWater(t.terrain)&&t.terrain!=5)t.farm=true;}
  world.Reveal();ClearIso();isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(20);for(int k=0;k<6;k++){while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();detailsScreen="";yield return Frames(14);}isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(60);yield return Shot(folder,"river-farms-128.bmp",10);isoWidth=64;FocusTile(mid.x,mid.y);yield return Frames(60);yield return Shot(folder,"river-farms-64.bmp",10);
  Application.Quit();
 }
}
}
