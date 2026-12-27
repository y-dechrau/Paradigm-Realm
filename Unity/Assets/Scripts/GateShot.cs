using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Dec 2026): "-hudShot <folder> -gateOnly" photographs all twelve gateway designs on the map, dormant and active,
// at the normal zoom and close up, each with a warrior beside it for scale, and a few under fog. Each design goes on a real tile of
// the game's map that already fits it (GateSites.DesignFits); only where the map has none is a small patch of land shaped to fit,
// and the log says which. The gate is moved there through MoveGateEnd, as a scripted placement would be. PROBE lines check that the
// site fits, that both states share one rectangle, and that the glow is not drawn out of sight.
public partial class RealmGame {
 static readonly int[][] GateTemplate={null,new[]{1,1},new[]{2,0},new[]{10,10},new[]{10,10},new[]{11,11},new[]{4,4},new[]{1,1},new[]{3,3},new[]{2,0},new[]{2,2},new[]{10,10},new[]{10,10}};
 IEnumerator GateShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"gate-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  selected=-1;cityId=-1;var home=world.cities.First(c=>c.owner==0);var log=new System.Text.StringBuilder();
  var gate=world.HomeGates().First();world.ForgetSiteForChecks(world.GateTwin(gate));/* since 20 Dec both ends show one design, and an Iris at the far end would be drawn in place of every design here */log.AppendLine("terrain IDs: "+string.Join(", ",Enumerable.Range(0,World.TerrainNames.Length).Select(i=>i+" "+World.TerrainNames[i])));
  Func<Tile,int,Tile> nb=(t,k)=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);
  Func<Tile,bool> free=t=>t.realm==0&&t.gateLink==0&&!t.village&&!t.ruin&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<5)&&!world.units.Any(u=>world.Distance(u.x,u.y,t.x,t.y)<5)&&Enumerable.Range(0,6).All(k=>{var n=nb(t,k);return n!=null&&n.realm==0&&n.gateLink==0;});
  for(int d=1;d<=GateDesigns.Count;d++){
   Tile site=null;int facing=-1;bool real=true;
   var facings=GateDesigns.Directional(d)?GateDesigns.Facings[d]:new[]{-1};
   foreach(var t in world.tiles.Where(free).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y))){foreach(int f in facings)if(world.DesignFits(d,t,f)){site=t;facing=f;break;}if(site!=null)break;}
   if(site==null){real=false;site=world.tiles.Where(free).Where(t=>world.Distance(t.x,t.y,home.x,home.y)>=6&&World.GateLand(t.terrain)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).First();
    var tpl=GateTemplate[d];site.terrain=tpl[0];site.woods=0;site.farm=false;site.road=false;for(int k=0;k<6;k++){var n=nb(site,k);n.terrain=tpl[1];n.woods=0;n.farm=false;n.road=false;}
    facing=d==3?4:d==12?4:d==10?1:-1;if(d==3||d==12)nb(site,4).terrain=5;if(d==12)nb(site,5).terrain=5;if(d==6)nb(site,3).terrain=0;if(d==10)nb(site,1).terrain=7;
    world.ResetRiverLinks();}
   bool placed=world.PlaceGateForChecks(gate,site,d,facing);gate=site;Probe("design "+d+" "+GateDesigns.Names[d]+": placed on a "+(real?"real":"shaped")+" "+World.TerrainNames[site.terrain]+" tile"+(facing>=0?" facing "+facing:""),placed&&world.SiteValid(site)&&world.ShownDesign(site)==d);
   log.AppendLine(d+" "+GateDesigns.Names[d]+": "+(real?"real map tile":"shaped patch")+" "+site.x+","+site.y+" "+World.TerrainNames[site.terrain]+(facing>=0?" facing "+facing+(GateDesigns.Mirrored(d,facing)?" (mirrored)":""):""));
   if(world.openedGates!=null)world.openedGates.Clear();
   var side=Enumerable.Range(0,6).Select(k=>nb(site,k)).FirstOrDefault(n=>n!=null&&World.GateLand(n.terrain)&&(facing<0||n!=nb(site,facing)));var guard=side!=null?world.Add(0,2,side.x,side.y):null;
   foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,site.x,site.y)<=2)n.seen=true;if(!world.gatesFound.Contains(site.y*world.Width+site.x))world.gatesFound.Add(site.y*world.Width+site.x);world.Reveal();gateScene=null;
   Rect r1,r2;bool m;GateSite s;GateSiteRect(site,0,0,1,out r1,out m,out s);
   FocusTile(site.x,site.y);isoWidth=96;yield return Frames(40);yield return Shot(folder,"gate-"+d.ToString("00")+"-dormant.bmp",10);
   float shut=0;if(d==4){QualitySettings.vSyncCount=0;yield return Frames(30);float from=Time.realtimeSinceStartup;yield return Frames(150);shut=(Time.realtimeSinceStartup-from)/150*1000;}
   world.OpenGate(site);gateScene=null;
   if(d==4){yield return Frames(30);int pictures=liquidPainted[4];float from=Time.realtimeSinceStartup;yield return Frames(150);float took=Time.realtimeSinceStartup-from,open=took/150*1000;QualitySettings.vSyncCount=1;Probe("a frame takes "+open.ToString("0.0")+" ms with the gateway open, "+shut.ToString("0.0")+" ms shut; "+((liquidPainted[4]-pictures)/took).ToString("0")+" pictures of the liquid a second",open<shut+2&&liquidPainted[4]-pictures>took*10);}
   GateSiteRect(site,0,0,1,out r2,out m,out s);Probe("design "+d+": the open gate keeps the dormant gate's place and size",r1==r2&&world.GateOpen(site));
   yield return Frames(20);yield return Shot(folder,"gate-"+d.ToString("00")+"-active.bmp",10);
   isoWidth=128;yield return Frames(20);{int before=liquidPainted[d];yield return Frames(40);if(world.Visible(site.x,site.y))Probe("design "+d+": the black liquid flows while in sight",liquidPainted[d]>before);else Probe("design "+d+": nobody sees it here, and the black liquid stands still",liquidPainted[d]==before);var clock=System.Diagnostics.Stopwatch.StartNew();var made=BlackLiquid.Make(d,.8);BlackLiquid.Paint(made,20,new float[made.wide*(made.h+2)],new byte[made.px.Length]);double first=clock.Elapsed.TotalMilliseconds;Probe("design "+d+": its first picture is quick ("+first.ToString("0.0")+" ms)",first<33);/* once for a design and zoom: two frames at most */}yield return Shot(folder,"gate-"+d.ToString("00")+"-active-close.bmp",10);
   if(d==1||d==6){yield return new WaitForSeconds(1.5f);yield return Shot(folder,"gate-"+d.ToString("00")+"-active-later.bmp",10);gatePanel=site;yield return Frames(20);yield return Shot(folder,"gate-"+d.ToString("00")+"-panel.bmp",10);gatePanel=null;StartGateScene(site);yield return new WaitForSeconds(4);yield return Shot(folder,"gate-"+d.ToString("00")+"-scene.bmp",10);gateScene=null;gateScenePicture=null;}
   if(d==1||d==6||d==12){if(guard!=null)world.units.Remove(guard);guard=null;world.Reveal();isoWidth=96;yield return Frames(20);Probe("design "+d+": out of sight once the warrior leaves",!world.Visible(site.x,site.y));{yield return Frames(10);int before=liquidPainted[d];yield return Frames(40);Probe("design "+d+": out of sight the black liquid stands still",liquidPainted[d]==before);}yield return Shot(folder,"gate-"+d.ToString("00")+"-fog.bmp",10);}
   if(guard!=null)world.units.Remove(guard);
  }
  // The Iris in the water both ways (owner request, 2 Dec 2026): a spit from the shore with a warrior stepping onto it, and out at sea.
  {var t=world.tiles.Where(free).Where(q=>world.Distance(q.x,q.y,home.x,home.y)>=6&&World.GateLand(q.terrain)).Skip(3).First();t.terrain=4;t.woods=0;for(int k=0;k<6;k++){var n=nb(t,k);n.terrain=4;n.woods=0;n.farm=false;n.road=false;}var shore=nb(t,3);shore.terrain=0;for(int k=0;k<6;k++){var n=nb(shore,k);if(world.Distance(n.x,n.y,t.x,t.y)>=2&&n.gateLink==0&&n.realm==0){n.terrain=0;n.woods=0;}}world.ResetRiverLinks();
   world.openedGates.Clear();Probe("iris: placed in the water as a spit from the shore",world.PlaceGateForChecks(gate,t,6,-1)&&world.SiteValid(t));gate=t;
   Probe("iris: the tile is land underneath and drawn as the sea",World.GateLand(t.terrain)&&world.ShownTerrain(t,t.terrain)==4);
   foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,t.x,t.y)<=3)n.seen=true;if(!world.gatesFound.Contains(t.y*world.Width+t.x))world.gatesFound.Add(t.y*world.Width+t.x);
   var g2=world.Add(0,2,shore.x,shore.y);world.Reveal();FocusTile(t.x,t.y);isoWidth=96;yield return Frames(30);yield return Shot(folder,"gate-06-spit.bmp",10);
   g2.moves=world.MaxMoves(g2);world.Move(g2,t.x,t.y);Probe("iris: a warrior on the shore steps onto it",g2.x==t.x&&g2.y==t.y);world.Reveal();yield return Frames(20);world.OpenGate(t);gateScene=null;yield return Frames(20);{int before=liquidPainted[6];yield return Frames(60);Probe("iris: in sight the black liquid flows",world.Visible(t.x,t.y)&&liquidPainted[6]>before);}yield return Shot(folder,"gate-06-spit-warrior.bmp",10);world.units.Remove(g2);
   // Out at sea: the shore goes back under the water.
   shore.terrain=4;foreach(var q in world.tiles)if(q.realm==0&&world.Distance(q.x,q.y,t.x,t.y)==2&&q.gateLink==0)q.terrain=4;world.ResetRiverLinks();
   Probe("iris: out at sea it still fits",world.SiteValid(t));var boat=world.Add(0,World.BoatUnit,shore.x,shore.y);world.Reveal();yield return Frames(30);yield return Shot(folder,"gate-06-at-sea.bmp",10);world.units.Remove(boat);}
  File.WriteAllText(Path.Combine(folder,"gate-shot-log.txt"),log.ToString());Application.Quit();
 }
}
}
